USE GreenFarmDb;
GO
INSERT INTO dbo.greenhouses(name,location,area_sq_m,description) VALUES
(N'Теплица №1',N'Северный участок',500,N'Основная теплица'),
(N'Теплица №2',N'Южный участок',350,N'Сезонная теплица');

INSERT INTO dbo.plots(greenhouse_id,plot_code,area_sq_m,is_active) VALUES
(1,N'A-01',100,1),(1,N'A-02',120,1),(2,N'B-01',90,1);

INSERT INTO dbo.crops(name,variety,growing_days,description) VALUES
(N'Томат',N'Красный крупный',100,N'Тепличный сорт'),
(N'Огурец',N'Зелёный длинный',55,N'Ранний сорт'),
(N'Перец',N'Сладкий',85,N'Сладкий перец');

INSERT INTO dbo.plantings(plot_id,crop_id,planting_date,planned_harvest_date,status,notes) VALUES
(1,1,'2026-10-01','2027-01-09',N'Активна',N'Контроль влажности'),
(2,2,'2026-10-10','2026-12-04',N'Активна',N'Первая партия'),
(3,3,'2026-09-15','2026-12-09',N'Завершена',N'Тестовая посадка');

INSERT INTO dbo.resource_usage(planting_id,resource_name,quantity,unit,usage_date) VALUES
(1,N'Вода',120.0,N'л','2026-10-05'),
(1,N'Удобрение',2.5,N'кг','2026-10-06'),
(2,N'Вода',80.0,N'л','2026-10-12');

INSERT INTO dbo.harvests(planting_id,harvest_date,quantity_kg,quality,notes) VALUES
(3,'2026-12-01',42.5,N'Отличное',N'Пробный сбор');
GO
