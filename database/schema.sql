IF DB_ID(N'GreenFarmDb') IS NULL CREATE DATABASE GreenFarmDb;
GO
USE GreenFarmDb;
GO

CREATE TABLE dbo.greenhouses(
 greenhouse_id INT IDENTITY(1,1) PRIMARY KEY,
 name NVARCHAR(100) NOT NULL UNIQUE,
 location NVARCHAR(200) NOT NULL,
 area_sq_m DECIMAL(10,2) NOT NULL CHECK(area_sq_m>0),
 description NVARCHAR(500) NULL
);
CREATE TABLE dbo.plots(
 plot_id INT IDENTITY(1,1) PRIMARY KEY,
 greenhouse_id INT NOT NULL REFERENCES dbo.greenhouses(greenhouse_id),
 plot_code NVARCHAR(30) NOT NULL,
 area_sq_m DECIMAL(10,2) NOT NULL CHECK(area_sq_m>0),
 is_active BIT NOT NULL DEFAULT 1,
 CONSTRAINT UQ_plots_greenhouse_code UNIQUE(greenhouse_id,plot_code)
);
CREATE TABLE dbo.crops(
 crop_id INT IDENTITY(1,1) PRIMARY KEY,
 name NVARCHAR(100) NOT NULL,
 variety NVARCHAR(100) NOT NULL,
 growing_days INT NOT NULL CHECK(growing_days>0),
 description NVARCHAR(500) NULL
);
CREATE TABLE dbo.plantings(
 planting_id INT IDENTITY(1,1) PRIMARY KEY,
 plot_id INT NOT NULL REFERENCES dbo.plots(plot_id),
 crop_id INT NOT NULL REFERENCES dbo.crops(crop_id),
 planting_date DATE NOT NULL,
 planned_harvest_date DATE NOT NULL,
 status NVARCHAR(30) NOT NULL DEFAULT N'Активна'
   CHECK(status IN (N'Активна',N'Запланирована',N'Завершена',N'Отменена')),
 notes NVARCHAR(500) NULL,
 CONSTRAINT CK_planting_dates CHECK(planned_harvest_date>=planting_date)
);
CREATE TABLE dbo.resource_usage(
 usage_id INT IDENTITY(1,1) PRIMARY KEY,
 planting_id INT NOT NULL REFERENCES dbo.plantings(planting_id),
 resource_name NVARCHAR(100) NOT NULL,
 quantity DECIMAL(12,3) NOT NULL CHECK(quantity>0),
 unit NVARCHAR(30) NOT NULL,
 usage_date DATE NOT NULL
);
CREATE TABLE dbo.harvests(
 harvest_id INT IDENTITY(1,1) PRIMARY KEY,
 planting_id INT NOT NULL REFERENCES dbo.plantings(planting_id),
 harvest_date DATE NOT NULL,
 quantity_kg DECIMAL(12,3) NOT NULL CHECK(quantity_kg>0),
 quality NVARCHAR(50) NOT NULL,
 notes NVARCHAR(500) NULL
);
GO
