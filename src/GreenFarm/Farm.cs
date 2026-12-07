using System.Data;
namespace GreenFarm;
public static class Farm
{
    public static readonly string[] Queries = {
        "SELECT Id,Name AS [Теплица] FROM greenhouses",
        "SELECT p.Id,p.Name AS [Участок],g.Name AS [Теплица],p.Area AS [Площадь м²] FROM plots p JOIN greenhouses g ON p.GreenhouseId=g.Id",
        "SELECT Id,Name AS [Культура] FROM crops WHERE Name LIKE @p0",
        "SELECT p.Id,g.Name AS [Теплица],s.Name AS [Участок],c.Name AS [Культура],p.PlantDate AS [Посадка],CASE WHEN p.IsActive=1 THEN N'Активна' ELSE N'Завершена' END AS [Статус] FROM plantings p JOIN plots s ON p.PlotId=s.Id JOIN greenhouses g ON s.GreenhouseId=g.Id JOIN crops c ON p.CropId=c.Id WHERE c.Name LIKE @p0 AND (@p1=-1 OR p.IsActive=@p1)",
        "SELECT r.Id,r.PlantingId AS [Посадка ID],c.Name AS [Культура],r.UsageDate AS [Дата],r.Resource AS [Ресурс],r.Amount AS [Количество] FROM resource_usage r JOIN plantings p ON r.PlantingId=p.Id JOIN crops c ON p.CropId=c.Id",
        "SELECT h.Id,h.PlantingId AS [Посадка ID],c.Name AS [Культура],h.HarvestDate AS [Дата],h.Weight AS [Вес кг] FROM harvests h JOIN plantings p ON h.PlantingId=p.Id JOIN crops c ON p.CropId=c.Id",
        "SELECT c.Name AS [Культура],COALESCE(SUM(h.Weight),0) AS [Урожай кг],COALESCE(SUM(CASE WHEN h.Id IS NOT NULL THEN s.Area ELSE 0 END),0) AS [Площадь сбора м²],COALESCE(SUM(h.Weight)/NULLIF(SUM(CASE WHEN h.Id IS NOT NULL THEN s.Area ELSE 0 END),0),0) AS [кг/м²],COALESCE(SUM(r.Water),0) AS [Вода л],COALESCE(SUM(r.Fertilizer),0) AS [Удобрение кг] FROM crops c LEFT JOIN plantings p ON p.CropId=c.Id LEFT JOIN plots s ON s.Id=p.PlotId LEFT JOIN harvests h ON h.PlantingId=p.Id LEFT JOIN (SELECT PlantingId,SUM(CASE WHEN Resource=N'Вода (л)' THEN Amount ELSE 0 END) Water,SUM(CASE WHEN Resource=N'Удобрение (кг)' THEN Amount ELSE 0 END) Fertilizer FROM resource_usage GROUP BY PlantingId) r ON r.PlantingId=p.Id GROUP BY c.Name"
    };
    public static void Plant(int plot,int crop,DateTime date)
    {
        using var c=Db.Open(); using var t=c.BeginTransaction(IsolationLevel.Serializable);
        try {
            using var check=Db.Command(c,"SELECT COUNT(*) FROM plantings WHERE PlotId=@p0 AND IsActive=1",t,plot);
            if((int)check.ExecuteScalar()!>0) throw new InvalidOperationException("Участок уже занят!");
            using var cmd=Db.Command(c,"INSERT plantings(PlotId,CropId,PlantDate) VALUES(@p0,@p1,@p2)",t,plot,crop,date.Date); cmd.ExecuteNonQuery(); t.Commit();
        } catch { t.Rollback(); throw; }
    }
    public static void Harvest(int id,DateTime date,decimal weight)
    {
        if(weight<=0) throw new InvalidOperationException("Вес должен быть больше нуля.");
        using var c=Db.Open(); using var t=c.BeginTransaction();
        try {
            using var check=Db.Command(c,"SELECT PlantDate FROM plantings WITH (UPDLOCK,HOLDLOCK) WHERE Id=@p0 AND IsActive=1",t,id);
            var start=check.ExecuteScalar();
            if(start is not DateTime d) throw new InvalidOperationException("Нет активной посадки с таким ID.");
            if(date.Date<d.Date) throw new InvalidOperationException("Дата сбора раньше посадки!");
            using var insert=Db.Command(c,"INSERT harvests(PlantingId,HarvestDate,Weight) VALUES(@p0,@p1,@p2)",t,id,date.Date,weight); insert.ExecuteNonQuery();
            using var update=Db.Command(c,"UPDATE plantings SET IsActive=0 WHERE Id=@p0",t,id); update.ExecuteNonQuery();
            t.Commit();
        } catch { t.Rollback(); throw; }
    }
    public static void Resource(int id,DateTime date,string resource,decimal amount)
    {
        if(amount<=0) throw new InvalidOperationException("Количество должно быть положительным.");
        Db.Write("INSERT resource_usage(PlantingId,UsageDate,Resource,Amount) SELECT Id,@p1,@p2,@p3 FROM plantings WHERE Id=@p0 AND IsActive=1 AND PlantDate<=@p1; IF @@ROWCOUNT=0 THROW 50001,N'Посадка неактивна или дата неверна',1;",id,date.Date,resource,amount);
    }
    public static void AddGreenhouse(string name)=>Db.Write("INSERT greenhouses(Name) VALUES(@p0)",name);
    public static void AddPlot(string name,int greenhouse,decimal area)=>Db.Write("INSERT plots(Name,GreenhouseId,Area) VALUES(@p0,@p1,@p2)",name,greenhouse,area);
    public static void AddCrop(string name)=>Db.Write("INSERT crops(Name) VALUES(@p0)",name);
    public static void EditGreenhouse(string name,int id)=>Db.Write("UPDATE greenhouses SET Name=@p0 WHERE Id=@p1",name,id);
    public static void EditPlot(string name,int greenhouse,decimal area,int id)=>Db.Write("UPDATE plots SET Name=@p0,GreenhouseId=@p1,Area=@p2 WHERE Id=@p3",name,greenhouse,area,id);
    public static void EditCrop(string name,int id)=>Db.Write("UPDATE crops SET Name=@p0 WHERE Id=@p1",name,id);
    public static void DeleteCatalog(int page,int id){ string table=new[]{"greenhouses","plots","crops"}[page]; Db.Write("DELETE FROM "+table+" WHERE Id=@p0",id); }
}