using System.Data;
using Microsoft.Data.SqlClient;
using GreenFarm.Models;

namespace GreenFarm.Services;

public sealed class DatabaseService
{
    private readonly string _connectionString;
    public DatabaseService(string connectionString) => _connectionString = connectionString;

    private SqlConnection CreateConnection() => new(_connectionString);

    public async Task<DataTable> GetTableAsync(TableDefinition definition)
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = definition.Key switch
        {
            "plots" => @"SELECT p.plot_id, p.greenhouse_id, g.name AS greenhouse, p.plot_code, p.area_sq_m, p.is_active
                         FROM dbo.plots p JOIN dbo.greenhouses g ON g.greenhouse_id=p.greenhouse_id ORDER BY p.plot_id",
            "plantings" => @"SELECT p.planting_id,p.plot_id,pl.plot_code,p.crop_id,c.name AS crop,p.planting_date,
                                    p.planned_harvest_date,p.status,p.notes
                             FROM dbo.plantings p JOIN dbo.plots pl ON pl.plot_id=p.plot_id
                             JOIN dbo.crops c ON c.crop_id=p.crop_id ORDER BY p.planting_id",
            "resource_usage" => @"SELECT r.usage_id,r.planting_id,r.resource_name,r.quantity,r.unit,r.usage_date
                                  FROM dbo.resource_usage r ORDER BY r.usage_id",
            "harvests" => @"SELECT h.harvest_id,h.planting_id,h.harvest_date,h.quantity_kg,h.quality,h.notes
                            FROM dbo.harvests h ORDER BY h.harvest_id",
            _ => $"SELECT * FROM {definition.Table} ORDER BY 1"
        };
        var table = new DataTable();
        await using var reader = await command.ExecuteReaderAsync();
        table.Load(reader);
        return table;
    }

    public async Task SaveAsync(TableDefinition d, Dictionary<string,string> values, int? id)
    {
        Validate(d, values);
        await using var connection = CreateConnection();
        await connection.OpenAsync();

        if (d.Key == "plantings")
        {
            await using var check = connection.CreateCommand();
            check.CommandText = @"SELECT COUNT(*) FROM dbo.plantings
                WHERE plot_id=@plot AND status IN (N'Активна',N'Запланирована')
                AND (@id IS NULL OR planting_id<>@id)";
            check.Parameters.AddWithValue("@plot", int.Parse(values["plot_id"]));
            check.Parameters.AddWithValue("@id", (object?)id ?? DBNull.Value);
            if ((int)await check.ExecuteScalarAsync()! > 0)
                throw new InvalidOperationException("На этом участке уже есть активная посадка.");
            if (DateTime.Parse(values["planned_harvest_date"]) < DateTime.Parse(values["planting_date"]))
                throw new InvalidOperationException("Плановая дата сбора не может быть раньше даты посадки.");
        }

        var names = d.Fields;
        await using var cmd = connection.CreateCommand();
        if (id is null)
        {
            cmd.CommandText = $"INSERT INTO {d.Table} ({string.Join(",", names)}) VALUES ({string.Join(",", names.Select((_,i)=>"@p"+i))})";
        }
        else
        {
            var idColumn = d.Key switch { "greenhouses"=>"greenhouse_id", "plots"=>"plot_id", "crops"=>"crop_id", "plantings"=>"planting_id", "resource_usage"=>"usage_id", _=>"harvest_id" };
            cmd.CommandText = $"UPDATE {d.Table} SET {string.Join(",", names.Select((n,i)=>n+"=@p"+i))} WHERE {idColumn}=@id";
            cmd.Parameters.AddWithValue("@id", id.Value);
        }
        for (int i=0;i<names.Length;i++) AddParameter(cmd, "@p"+i, names[i], values[names[i]]);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteAsync(TableDefinition d, int id)
    {
        var idColumn = d.Key switch { "greenhouses"=>"greenhouse_id", "plots"=>"plot_id", "crops"=>"crop_id", "plantings"=>"planting_id", "resource_usage"=>"usage_id", _=>"harvest_id" };
        await using var connection = CreateConnection();
        await connection.OpenAsync();
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = $"DELETE FROM {d.Table} WHERE {idColumn}=@id";
        cmd.Parameters.AddWithValue("@id", id);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task RegisterHarvestAsync(int plantingId, DateTime date, decimal kg, string quality, string notes)
    {
        if (kg <= 0) throw new ArgumentException("Масса урожая должна быть больше нуля.");
        await using var connection = CreateConnection();
        await connection.OpenAsync();
        await using var tx = (SqlTransaction)await connection.BeginTransactionAsync();
        try
        {
            await using var check = new SqlCommand(
                "SELECT planting_date,status FROM dbo.plantings WITH (UPDLOCK,HOLDLOCK) WHERE planting_id=@id", connection, tx);
            check.Parameters.AddWithValue("@id", plantingId);
            await using var reader = await check.ExecuteReaderAsync();
            if (!await reader.ReadAsync()) throw new InvalidOperationException("Посадка не найдена.");
            var plantingDate = reader.GetDateTime(0);
            var status = reader.GetString(1);
            await reader.CloseAsync();
            if (date.Date < plantingDate.Date) throw new InvalidOperationException("Дата сбора не может быть раньше посадки.");
            if (status == "Завершена") throw new InvalidOperationException("По этой посадке сбор уже завершён.");

            await using var insert = new SqlCommand(
                @"INSERT INTO dbo.harvests(planting_id,harvest_date,quantity_kg,quality,notes)
                  VALUES(@id,@date,@kg,@quality,@notes)", connection, tx);
            insert.Parameters.AddWithValue("@id", plantingId);
            insert.Parameters.AddWithValue("@date", date.Date);
            insert.Parameters.AddWithValue("@kg", kg);
            insert.Parameters.AddWithValue("@quality", quality);
            insert.Parameters.AddWithValue("@notes", notes);
            await insert.ExecuteNonQueryAsync();

            await using var update = new SqlCommand(
                "UPDATE dbo.plantings SET status=N'Завершена' WHERE planting_id=@id", connection, tx);
            update.Parameters.AddWithValue("@id", plantingId);
            await update.ExecuteNonQueryAsync();
            await tx.CommitAsync();
        }
        catch { await tx.RollbackAsync(); throw; }
    }

    public async Task<DataTable> GetReportAsync()
    {
        await using var connection = CreateConnection();
        await connection.OpenAsync();
        await using var cmd = connection.CreateCommand();
        cmd.CommandText = @"SELECT c.name AS Культура, COUNT(DISTINCT p.planting_id) AS КоличествоПосадок,
            COALESCE(SUM(h.quantity_kg),0) AS УрожайКг,
            COALESCE((SELECT SUM(r.quantity) FROM dbo.resource_usage r
              JOIN dbo.plantings p2 ON p2.planting_id=r.planting_id
              WHERE p2.crop_id=c.crop_id),0) AS РасходРесурсов
            FROM dbo.crops c LEFT JOIN dbo.plantings p ON p.crop_id=c.crop_id
            LEFT JOIN dbo.harvests h ON h.planting_id=p.planting_id
            GROUP BY c.crop_id,c.name ORDER BY c.name";
        var dt = new DataTable();
        await using var reader = await cmd.ExecuteReaderAsync();
        dt.Load(reader);
        return dt;
    }

    private static void Validate(TableDefinition d, Dictionary<string,string> v)
    {
        foreach (var field in d.Fields)
            if (!v.TryGetValue(field,out var value) || string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"Поле «{d.Labels[Array.IndexOf(d.Fields,field)]}» обязательно.");
        foreach (var f in new[]{"area_sq_m","growing_days","greenhouse_id","plot_id","crop_id","planting_id","quantity","quantity_kg"})
            if (v.ContainsKey(f) && (!decimal.TryParse(v[f],out var n) || n <= 0))
                throw new ArgumentException($"Поле {f}: требуется положительное число.");
    }

    private static void AddParameter(SqlCommand cmd, string parameter, string field, string value)
    {
        object parsed = field switch
        {
            "greenhouse_id" or "plot_id" or "crop_id" or "planting_id" or "growing_days" => int.Parse(value),
            "area_sq_m" or "quantity" or "quantity_kg" => decimal.Parse(value),
            "is_active" => value == "1" || value.Equals("true",StringComparison.OrdinalIgnoreCase),
            "planting_date" or "planned_harvest_date" or "usage_date" or "harvest_date" => DateTime.Parse(value).Date,
            _ => value.Trim()
        };
        cmd.Parameters.AddWithValue(parameter, parsed);
    }
}
