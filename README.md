# GreenFarm — учёт тепличного хозяйства

Учебное WPF-приложение на C# / .NET 8 для учёта теплиц, участков, культур, посадок, расхода ресурсов и урожая. Данные хранятся в Microsoft SQL Server, доступ к БД выполняется через ADO.NET (`Microsoft.Data.SqlClient`).

## Требования
- Windows 10/11 x64;
- SQL Server (например, SQL Server Express) и доступный экземпляр сервера;
- для запуска из исходников: .NET 8 SDK и Visual Studio 2022 с компонентом «Разработка классических приложений .NET»;
- для запуска опубликованного EXE Visual Studio и .NET SDK не требуются: сборка self-contained включает .NET runtime.

## 1. Создание базы данных
В SQL Server Management Studio подключитесь к своему экземпляру SQL Server и выполните по очереди:
1. `database/schema.sql`
2. `database/seed.sql` (только один раз на пустой базе, чтобы не добавить повторные тестовые записи).

Скрипты создают базу `GreenFarmDb` и таблицы:
`greenhouses`, `plots`, `crops`, `plantings`, `resource_usage`, `harvests`.

## 2. Настройка строки подключения
Скопируйте `GreenFarm/appsettings.example.json` в `GreenFarm/appsettings.local.json` и укажите имя своего SQL Server.

Для SQL Server Express с экземпляром `SQLEXPRESS` пример:
```json
{
  "ConnectionString": "Server=.\\SQLEXPRESS;Database=GreenFarmDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```
Для локального экземпляра по умолчанию может использоваться `Server=localhost`. Выберите фактическое имя, которое указано в окне подключения SSMS.

`appsettings.local.json` исключён из Git через `.gitignore`. Для опубликованного EXE этот файл должен находиться рядом с `GreenFarm.exe`.

## 3. Запуск из Visual Studio
Откройте `GreenFarm/GreenFarm.csproj`, восстановите NuGet-пакеты и нажмите `F5`.

Или в PowerShell:
```powershell
dotnet restore GreenFarm/GreenFarm.csproj
dotnet run --project GreenFarm/GreenFarm.csproj
```

## 4. Сборка автономного EXE для Windows x64
На Windows установите .NET 8 SDK, настройте `GreenFarm/appsettings.local.json`, затем:
- дважды щёлкните `СОБРАТЬ_EXE.bat`, или
- откройте PowerShell в корне проекта и выполните:
```powershell
.\publish-windows.ps1
```

Результат: `publish/win-x64/GreenFarm.exe`. Это self-contained сборка; отдельная установка .NET Runtime на целевом ПК не нужна. SQL Server по-прежнему необходим.

## 5. GitHub
Инструкция по созданию репозитория и публикации проекта находится в `GITHUB_ЗАГРУЗКА.md`.
После загрузки в ветку `main` GitHub Actions автоматически соберёт Windows-приложение. Готовый артефакт `GreenFarm-win-x64` можно скачать в успешном запуске workflow на вкладке **Actions**.

## Функции
- просмотр, добавление, изменение и удаление записей;
- поиск по отображаемым таблицам;
- проверки бизнес-правил для посадок;
- транзакционная регистрация урожая;
- сводный отчёт по урожайности и расходу ресурсов.

## Структура
- `GreenFarm/` — WPF-приложение;
- `database/` — SQL-скрипты;
- `docs/` — требования, описание схемы БД и тестовые сценарии;
- `.github/workflows/` — автоматическая сборка Windows EXE на GitHub Actions.

> Примечание: сборку необходимо проверить на Windows и с тем экземпляром SQL Server, который будет использоваться при демонстрации. Не добавляйте в публичный репозиторий пароли и локальные строки подключения.
