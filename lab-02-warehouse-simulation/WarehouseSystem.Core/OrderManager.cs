using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;

namespace WarehouseSystem.Core
{
    public class OrderManager
    {
        private readonly Queue<Order> _orders = new Queue<Order>();

        private readonly List<WarehouseWorker> _workers = new List<WarehouseWorker>();

        private readonly object _locker = new object();

        private readonly SemaphoreSlim _availableOrders = new SemaphoreSlim(0);

        private int _createdCount;

        private int _maxQueueLength;

        public event EventHandler<string>? LogMessage;

        private bool _generationCompleted;

        private int _completedCount;

        private TimeSpan _totalCompletionTime;

        private TimeSpan _elapsedTime;

        public OrderManager(SimulationSettings settings, int workerCount)
        {
            if (workerCount < 1 || workerCount > 3)
            {
                throw new ArgumentOutOfRangeException(nameof(workerCount));
            }

            for (int i = 1; i <= workerCount; i++)
            {
                WarehouseWorker worker = new WarehouseWorker(i, settings);

                worker.OrderCompleted += OnOrderCompleted;

                _workers.Add(worker);
            }
        }

        public void AddToQueue(object? sender, Order order)
        {
            int queueLength;

            lock (_locker)
            {
                order.MarkWaiting();

                _orders.Enqueue(order);

                _createdCount++;

                queueLength = _orders.Count;

                _maxQueueLength = Math.Max(_maxQueueLength, queueLength);
            }

            try
            {
                LogMessage?.Invoke(this,
                    $"Создан заказ {order.Id}. Добавлен в очередь. " +
                    $"Длина очереди: {queueLength}");
            }
            finally
            {
                _availableOrders.Release();
            }
        }

        private async Task RunWorkerAsync(WarehouseWorker worker)
        {
            while (true)
            {
                await _availableOrders.WaitAsync();

                Order order;
                int queueLength;

                lock (_locker)
                {
                    if (_orders.Count == 0 && _generationCompleted)
                    {
                        return;
                    }

                    order = _orders.Dequeue();
                    queueLength = _orders.Count;
                }

                LogMessage?.Invoke(this,
                    $"Сотрудник {worker.Id} начинает обработку заказа {order.Id}. " +
                    $"Длина очереди: {queueLength}");

                await worker.ProcessOrderAsync(order);
            }
        }

        private void CompleteAdding()
        {
            lock (_locker)
            {
                _generationCompleted = true;
            }

            _availableOrders.Release(_workers.Count);
        }

        private void OnOrderCompleted(object? sender, Order order)
        {
            if (sender is not WarehouseWorker worker)
            {
                throw new InvalidOperationException("Неизвестный обработчик заказа");
            }

            DateTimeOffset completedAt = order.CompletedAt
                ?? throw new InvalidOperationException("Заказ не завершён");

            TimeSpan duration = completedAt - order.CreatedAt;

            lock (_locker)
            {
                _completedCount++;
                _totalCompletionTime += duration;
            }

            LogMessage?.Invoke(this,
                $"Сотрудник {worker.Id} завершил обработку заказа {order.Id}. " +
                $"Заказ передан в доставку. " +
                $"Полное время выполнения: {duration.TotalSeconds:F2} с.");
        }

        public async Task RunAsync(OrderGenerator generator)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            generator.OrderCreated += AddToQueue;

            List<Task> workerTasks = new List<Task>();

            foreach (WarehouseWorker worker in _workers)
            {
                workerTasks.Add(RunWorkerAsync(worker));
            }

            try
            {
                await generator.GenerateAsync();
            }
            finally
            {
                generator.OrderCreated -= AddToQueue;

                CompleteAdding();

                await Task.WhenAll(workerTasks);
            }

            stopwatch.Stop();

            _elapsedTime = stopwatch.Elapsed;
        }

        public Statistics GetStatistics()
        {
            return new Statistics( _createdCount, _completedCount, _maxQueueLength, 
                                       _totalCompletionTime, _elapsedTime);
        }

    }
}
