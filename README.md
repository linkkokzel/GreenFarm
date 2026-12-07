# GreenFarm — тепличное хозяйство
Учебный пример варианта 15. Автор: укажите своё имя и фактический вклад.

## Возможности
Теплицы, участки и культуры: CRUD. Посадки: поиск по культуре и фильтр статуса. Расход воды и удобрений, завершение посадки при сборе урожая, отчёт по культурам.

## Запуск на Windows
1. Установите Visual Studio 2022 с компонентом «Разработка классических приложений .NET», .NET 8 SDK, SQL Server Express LocalDB и SSMS.
2. В SSMS подключитесь к `(localdb)\MSSQLLocalDB` с проверкой подлинности Windows. Если LocalDB не создана, выполните `sqllocaldb create MSSQLLocalDB` и `sqllocaldb start MSSQLLocalDB` в терминале Windows.
3. Откройте database/setup.sql в SSMS и выполните весь скрипт (F5) один раз. Используйте новую учебную базу; повторный запуск на существующих таблицах не предусмотрен.
4. Откройте src/GreenFarm/GreenFarm.csproj в Visual Studio. Восстановите NuGet-пакеты и нажмите F5.
5. Если используется другой экземпляр SQL Server, задайте переменную среды GREENFARM_CONNECTION со строкой подключения Windows Authentication, например `Server=localhost\SQLEXPRESS;Database=GreenFarm;Integrated Security=True;TrustServerCertificate=True`. Перезапустите Visual Studio. Не публикуйте секреты. TrustServerCertificate здесь только для локальной учебной среды.

Стек: C#, .NET 8, WPF, SQL Server, Microsoft.Data.SqlClient 5.2.2 (ADO.NET), Git.

## Скриншоты
После реального запуска сохраните 2–4 снимка в screenshots/ и добавьте ссылки сюда. Пока снимки не сделаны: Windows и SQL Server в среде подготовки недоступны.

## Документы
- [Требования](docs/requirements.md)
- [ER-диаграмма](docs/database-schema.svg)
- [Тестирование](docs/testing.md)
- [Подготовка к защите](docs/defense.md)

Сборка и интеграционные тесты на Windows ещё не выполнены. Проверьте перед сдачей. Используйте этот пример для самостоятельного изучения и доработки, а не как подтверждение выполненной самостоятельно работы.
