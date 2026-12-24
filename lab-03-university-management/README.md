# University Management System

**Информационная система университета с PostgreSQL**

A console application for managing students, academic groups and curators, built with a domain layer, repositories, Entity Framework Core and PostgreSQL.

Консольная информационная система управления студентами, учебными группами и кураторами: предметная область, репозитории, Entity Framework Core и PostgreSQL.

## Features / Возможности

- CRUD for students, groups and curators / CRUD для студентов, групп и кураторов.
- One-to-many group–student and one-to-one group–curator relationships / Связи один-ко-многим и один-к-одному.
- Business validation and restricted deletion / Бизнес-валидация и ограничение удаления.
- LINQ analytics: students per group, curator lookup and average student age by curator / Аналитика LINQ: число студентов в группе, поиск куратора и средний возраст студентов по куратору.
- EF Core migrations and a design-time DbContext factory / Миграции и фабрика контекста EF Core.
- Connection configured through `UNIVERSITY_DB_CONNECTION`, not hard-coded credentials / Подключение через переменную окружения, без паролей в исходниках.

## Structure / Структура

- `Core/` — domain models, service facade, interfaces / модели, фасад, интерфейсы.
- `DatabaseModels/` — database entities / сущности базы данных.
- `DatabaseContext/` — DbContext, migrations, converters and repository implementations / контекст, миграции, преобразователи, репозитории.
- `Presentation/` — application entry point and console menu / запуск и консольное меню.

## Run / Запуск

Requires .NET 10 SDK, PostgreSQL and the EF Core CLI tools matching the project dependencies. Create a local PostgreSQL database and configure the connection environment variable without committing credentials.

Требуются .NET 10 SDK, PostgreSQL и CLI-инструменты EF Core, совместимые с версиями зависимостей проекта. Создайте локальную базу данных PostgreSQL и задайте переменную окружения со строкой подключения; реальные учётные данные не публикуйте.

Example in PowerShell (replace placeholders with your local settings; run commands from the repository root). / Пример для PowerShell (замените параметры на локальные; команды выполняются из корня репозитория).

```powershell
$env:UNIVERSITY_DB_CONNECTION = "Host=localhost;Port=5432;Database=university;Username=YOUR_USER;Password=YOUR_PASSWORD"

dotnet ef database update --project lab-03-university-management/DatabaseContext/DatabaseContext.csproj --startup-project lab-03-university-management/Presentation/Presentation.csproj

dotnet run --project lab-03-university-management/Presentation/Presentation.csproj
```

If `dotnet ef` is not installed, install the corresponding EF Core CLI tool first (the included project files specify EF Core 10.0.15). The migrations create the necessary database tables. The connection, migration and application build have not been tested from this repository.

Если команда `dotnet ef` недоступна, сначала установите соответствующий CLI-инструмент EF Core (в переданных файлах проектов указана версия EF Core 10.0.15). Миграции создают необходимые таблицы. Подключение, выполнение миграций и сборка приложения из этого репозитория пока не проверялись.
