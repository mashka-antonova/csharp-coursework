# C# / .NET Coursework

**МГТУ им. Н. Э. Баумана · Учебные проекты по C#**

A collection of university programming projects: object-oriented design and unit testing, asynchronous order processing, and a PostgreSQL-backed information system.

Сборник университетских работ по C#: ООП и модульное тестирование, асинхронная обработка заказов и информационная система на PostgreSQL.

## Projects / Проекты

| Project / Проект | Description / Описание | Technologies / Технологии |
| :--- | :--- | :--- |
| [01 · MathVector](lab-01-math-vector/) | Vector arithmetic, scalar product, Euclidean distance and unit tests / Векторные операции, скалярное произведение, расстояние и тесты | C#, OOP, xUnit |
| [02 · Warehouse simulation](lab-02-warehouse-simulation/) | Asynchronous order queue, concurrent workers and operational statistics / Асинхронная очередь заказов, параллельная работа сотрудников и статистика | async/await, events, SemaphoreSlim, JSON |
| [03 · University management](lab-03-university-management/) | CRUD, relational data modeling and university statistics / CRUD, реляционная модель данных и университетская статистика | EF Core, PostgreSQL, LINQ, Repository, Facade |

Each directory contains the original C# sources and documentation. See its README for architecture and launch instructions.

В каждой папке сохранены исходные файлы C# и документация. Подробнее об архитектуре и запуске — в README конкретной работы.

## Technology stack / Технологии

`C#` · `.NET` · `xUnit` · `LINQ` · `async/await` · `EF Core` · `PostgreSQL`

## Notes / Примечания

The directory numbering follows the supplied archive. These are university exercises, not production systems.

Нумерация папок соответствует переданному архиву. Это учебные работы, а не готовые промышленные системы.

### Build status / Статус сборки

This snapshot contains the supplied source files only. Original `.csproj` and `.sln` files (and the warehouse simulator's `config.json`) were not included in the archive and will be added when available. The projects have not been built or tested from this repository.

В этой версии опубликованы предоставленные исходники. Оригинальные файлы `.csproj`, `.sln` и `config.json` симулятора склада отсутствовали в архиве; они будут добавлены позже. Сборка и тесты из этого репозитория пока не выполнялись.
