# Как загрузить GreenFarm на GitHub

## 1. Создать репозиторий
1. Войдите на https://github.com
2. Нажмите **New repository**.
3. Название: `GreenFarm`.
4. Выберите Public или Private.
5. Не добавляйте автоматически README, .gitignore или лицензию — они уже есть в проекте.
6. Нажмите **Create repository**.

## 2. Загрузить проект через GitHub Desktop (самый простой способ)
1. Установите GitHub Desktop: https://desktop.github.com/
2. Откройте GitHub Desktop и войдите в аккаунт.
3. Выберите **File → Add local repository**.
4. Укажите папку `GreenFarm_GitHub` (папку, в которой лежит этот файл).
5. Если GitHub Desktop предлагает создать репозиторий в этой папке, выберите соответствующую команду.
6. Введите Summary: `Initial GreenFarm project`.
7. Нажмите **Commit to main**.
8. Нажмите **Publish repository** и выберите созданный на сайте репозиторий.

Если локальный репозиторий уже существует, используйте **Repository → Repository settings → Remote** или **Publish repository**.

## 3. Получить EXE через GitHub Actions
После публикации откройте вкладку **Actions** в репозитории.
Дождитесь зелёной галочки у задания **Build GreenFarm for Windows**.
Откройте успешный запуск и скачайте артефакт `GreenFarm-win-x64` внизу страницы.

В архиве будет `GreenFarm.exe`. Для работы ему нужна доступная база SQL Server `GreenFarmDb` и файл `appsettings.local.json` рядом с EXE. Не публикуйте свой локальный файл настроек, если в нём есть секреты.

## 4. Важно
GitHub Actions собирает приложение, но не создаёт и не размещает базу данных. Пользователь EXE должен отдельно установить/иметь доступ к SQL Server и выполнить SQL-скрипты из `database/`.
