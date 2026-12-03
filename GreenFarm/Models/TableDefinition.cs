namespace GreenFarm.Models;

public sealed record TableDefinition(string Key, string Title, string Table, string[] Fields, string[] Labels)
{
    public static readonly IReadOnlyList<TableDefinition> All = new[]
    {
        new TableDefinition("greenhouses","Теплицы","dbo.greenhouses",
            new[]{"name","location","area_sq_m","description"},
            new[]{"Название","Расположение","Площадь, м²","Описание"}),
        new TableDefinition("plots","Участки","dbo.plots",
            new[]{"greenhouse_id","plot_code","area_sq_m","is_active"},
            new[]{"ID теплицы","Код участка","Площадь, м²","Активен (1/0)"}),
        new TableDefinition("crops","Культуры","dbo.crops",
            new[]{"name","variety","growing_days","description"},
            new[]{"Название","Сорт","Срок выращивания, дней","Описание"}),
        new TableDefinition("plantings","Посадки","dbo.plantings",
            new[]{"plot_id","crop_id","planting_date","planned_harvest_date","status","notes"},
            new[]{"ID участка","ID культуры","Дата посадки (ГГГГ-ММ-ДД)","Плановая дата сбора","Статус","Примечание"}),
        new TableDefinition("resource_usage","Расход ресурсов","dbo.resource_usage",
            new[]{"planting_id","resource_name","quantity","unit","usage_date"},
            new[]{"ID посадки","Ресурс","Количество","Единица","Дата расхода (ГГГГ-ММ-ДД)"}),
        new TableDefinition("harvests","Урожай","dbo.harvests",
            new[]{"planting_id","harvest_date","quantity_kg","quality","notes"},
            new[]{"ID посадки","Дата сбора (ГГГГ-ММ-ДД)","Количество, кг","Качество","Примечание"})
    };
}
