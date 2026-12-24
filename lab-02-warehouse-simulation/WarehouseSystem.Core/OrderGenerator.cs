using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseSystem.Core
{
    public class OrderGenerator
    {
        private readonly SimulationSettings _settings;

        public event EventHandler<Order>? OrderCreated;

        public OrderGenerator(SimulationSettings settings)
        {
            _settings = settings;
        }

        public async Task GenerateAsync()
        {
            for (int i = 1; i <= _settings.OrderCount; i++)
            {
                int delay = _settings.GenerationDelay + Random.Shared.Next(0, _settings.GenerationRandomDelay + 1);

                await Task.Delay(delay);

                Order order = new Order(i);

                OrderCreated?.Invoke(this, order);
            }
        }
    }
}
