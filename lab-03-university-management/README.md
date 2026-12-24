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

The original project manifests are pending. Once restored, a compatible .NET SDK, EF Core and PostgreSQL are required. Create a local database, configure the `UNIVERSITY_DB_CONNECTION` environment variable (do not commit the actual connection string), apply the included migrations and start the Presentation project.

Оригинальные файлы проектов будут добавлены позже. Для запуска потребуется совместимый .NET SDK, EF Core и PostgreSQL. Создайте локальную БД, задайте переменную окружения `UNIVERSITY_DB_CONNECTION` без публикации строки подключения, примените включённые миграции и запустите проект Presentation.
