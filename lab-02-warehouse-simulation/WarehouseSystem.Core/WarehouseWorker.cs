using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseSystem.Core
{
    public class WarehouseWorker
    {
        private readonly SimulationSettings _settings;

        public int Id { get; }

        public event EventHandler<Order>? OrderCompleted;

        public WarehouseWorker(int id, SimulationSettings settings)
        {
            Id = id;
            _settings = settings;
        }

        public async Task ProcessOrderAsync(Order order)
        {
            order.StartProcessing();

            int delay = _settings.ProcessingDelay +
                Random.Shared.Next(0, _settings.ProcessingRandomDelay + 1);

            await Task.Delay(delay);

            order.Complete();

            OrderCompleted?.Invoke(this, order);
        }
    }
}