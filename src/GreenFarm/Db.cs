using System.Data;
using Microsoft.Data.SqlClient;
namespace GreenFarm;
public static class Db
{
    public static string ConnectionString = Environment.GetEnvironmentVariable("GREENFARM_CONNECTION") ?? @"Server=(localdb)\MSSQLLocalDB;Database=GreenFarm;Integrated Security=True;TrustServerCertificate=True";
    public static SqlConnection Open() { var c = new SqlConnection(ConnectionString); try { c.Open(); return c; } catch { c.Dispose(); throw; } }
    public static SqlCommand Command(SqlConnection c, string sql, SqlTransaction? tx, params object[] values)
    {
        var cmd = new SqlCommand(sql,c,tx);
        for(int i=0;i<values.Length;i++) cmd.Parameters.AddWithValue("@p"+i,values[i]);
        return cmd;
    }
    public static DataTable Read(string sql, params object[] values)
    {
        using var c=Open(); using var cmd=Command(c,sql,null,values);
        using var reader=cmd.ExecuteReader(); var table=new DataTable(); table.Load(reader); return table;
    }
    public static void Write(string sql, params object[] values)
    { using var c=Open(); using var cmd=Command(c,sql,null,values); cmd.ExecuteNonQuery(); }
}
