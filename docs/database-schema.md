# Структура базы данных

```mermaid
erDiagram
  greenhouses ||--o{ plots : contains
  plots ||--o{ plantings : hosts
  crops ||--o{ plantings : planted_as
  plantings ||--o{ resource_usage : consumes
  plantings ||--o{ harvests : produces
  greenhouses {
    int greenhouse_id PK
    nvarchar name
    nvarchar location
    decimal area_sq_m
  }
  plots {
    int plot_id PK
    int greenhouse_id FK
    nvarchar plot_code
    decimal area_sq_m
    bit is_active
  }
  crops {
    int crop_id PK
    nvarchar name
    nvarchar variety
    int growing_days
  }
  plantings {
    int planting_id PK
    int plot_id FK
    int crop_id FK
    date planting_date
    date planned_harvest_date
    nvarchar status
  }
  resource_usage {
    int usage_id PK
    int planting_id FK
    nvarchar resource_name
    decimal quantity
    date usage_date
  }
  harvests {
    int harvest_id PK
    int planting_id FK
    date harvest_date
    decimal quantity_kg
  }
```
