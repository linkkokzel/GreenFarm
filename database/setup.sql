IF DB_ID(N'GreenFarm') IS NULL CREATE DATABASE GreenFarm;
GO
USE GreenFarm;
GO
-- Запускать один раз в новой базе.
CREATE TABLE greenhouses (Id int IDENTITY PRIMARY KEY, Name nvarchar(100) NOT NULL UNIQUE);
CREATE TABLE plots (Id int IDENTITY PRIMARY KEY, GreenhouseId int NOT NULL REFERENCES greenhouses(Id), Name nvarchar(100) NOT NULL, Area decimal(10,2) NOT NULL CHECK(Area>0), UNIQUE(GreenhouseId,Name));
CREATE TABLE crops (Id int IDENTITY PRIMARY KEY, Name nvarchar(100) NOT NULL UNIQUE);
CREATE TABLE plantings (Id int IDENTITY PRIMARY KEY, PlotId int NOT NULL REFERENCES plots(Id), CropId int NOT NULL REFERENCES crops(Id), PlantDate date NOT NULL, IsActive bit NOT NULL DEFAULT 1);
CREATE UNIQUE INDEX UX_ActivePlot ON plantings(PlotId) WHERE IsActive=1;
CREATE TABLE resource_usage (Id int IDENTITY PRIMARY KEY, PlantingId int NOT NULL REFERENCES plantings(Id), UsageDate date NOT NULL, Resource nvarchar(30) NOT NULL CHECK(Resource IN (N'Вода (л)',N'Удобрение (кг)')), Amount decimal(10,2) NOT NULL CHECK(Amount>0));
CREATE TABLE harvests (Id int IDENTITY PRIMARY KEY, PlantingId int NOT NULL UNIQUE REFERENCES plantings(Id), HarvestDate date NOT NULL, Weight decimal(10,2) NOT NULL CHECK(Weight>0));
GO
INSERT greenhouses(Name) VALUES(N'Теплица 1'),(N'Теплица 2');
INSERT plots(GreenhouseId,Name,Area) VALUES(1,N'А1',10),(1,N'А2',12),(2,N'Б1',15);
INSERT crops(Name) VALUES(N'Томат'),(N'Огурец'),(N'Перец');
INSERT plantings(PlotId,CropId,PlantDate,IsActive) VALUES(1,1,'20261001',1),(2,2,'20260901',0);
INSERT resource_usage(PlantingId,UsageDate,Resource,Amount) VALUES(1,'20261002',N'Вода (л)',20),(2,'20260903',N'Вода (л)',30),(2,'20260904',N'Удобрение (кг)',2);
INSERT harvests(PlantingId,HarvestDate,Weight) VALUES(2,'20261001',25);
