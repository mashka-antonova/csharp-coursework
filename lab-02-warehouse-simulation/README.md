# Warehouse Order Simulation

**Асинхронная симуляция обработки заказов на складе**

A console simulation of an order-processing queue with 1–3 workers. Orders are generated asynchronously and processed concurrently; the program records events, order timing and queue statistics.

Консольная симуляция обработки заказов на складе с 1–3 сотрудниками. Заказы асинхронно генерируются и параллельно обрабатываются; программа фиксирует события, время обработки и статистику очереди.

## Implementation / Реализация

- Producer-consumer queue coordinated by `SemaphoreSlim` and `lock` / Очередь производителя и потребителей, синхронизация.
- Asynchronous workers and event-based notifications / Асинхронные сотрудники и события.
- JSON configuration with input validation / Конфигурация JSON и валидация.
- Graceful completion after generation and processing / Завершение после генерации и обработки заказов.
- Total and average completion time, throughput counts, maximum queue size and simulation duration / Суммарное и среднее время выполнения, число заказов, максимальная очередь и длительность симуляции.

## Structure / Структура

- `WarehouseSystem.Core/` — domain types, generation, processing, queue coordination, statistics / модели, обработка, очередь и статистика.
- `WarehouseSystem.App/` — application entry point, configuration and logger / запуск, конфигурация и логирование.

## Run / Запуск

Requires .NET 10 SDK. Run from the repository root. / Требуется .NET 10 SDK. Команда выполняется из корневой папки репозитория.

```bash
dotnet run --project lab-02-warehouse-simulation/WarehouseSystem.App/WarehouseSystem.App.csproj
```

Choose 1–3 workers when prompted. The original [config.json](WarehouseSystem.App/config.json) is copied to the build output by the project file. Adjust the order count and generation/processing delays (milliseconds) before launching if needed. Logs are created alongside the executable and are excluded from version control.

Введите количество сотрудников от 1 до 3. Оригинальный [config.json](WarehouseSystem.App/config.json) автоматически копируется в папку сборки. При необходимости измените число заказов и задержки генерации/обработки (в миллисекундах) до запуска. Логи создаются рядом с исполняемым файлом и исключены из Git.

The configuration and project references have been validated; running the application from this repository has not been verified. / Конфигурация и ссылки между проектами проверены; запуск приложения из этого репозитория пока не проверялся.
