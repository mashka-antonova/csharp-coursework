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

The original project manifests and `config.json` are pending. The configuration must include `OrderCount`, `GenerationDelay`, `GenerationRandomDelay`, `ProcessingDelay` and `ProcessingRandomDelay`; the code validates these settings. The program expects the file alongside its executable.

Оригинальные файлы проектов и `config.json` будут добавлены позже. Конфигурация должна содержать перечисленные параметры и находиться рядом с исполняемым файлом; их проверяет конфигурационный модуль.
