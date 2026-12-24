using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseSystem.Core
{
    public class Order
    {
        public int Id { get; }

        public OrderStatus Status { get; private set; }

        public DateTimeOffset CreatedAt { get; }

        public DateTimeOffset? StartedAt { get; private set; }

        public DateTimeOffset? CompletedAt { get; private set; }

        public Order(int id)
        {
            Id = id;
            Status = OrderStatus.Created;
            CreatedAt = DateTimeOffset.UtcNow;
        }

        internal void MarkWaiting()
        {
            Status = OrderStatus.Waiting;
        }

        internal void StartProcessing()
        {
            Status = OrderStatus.Processing;
            StartedAt = DateTimeOffset.UtcNow;
        }

        internal void Complete()
        {
            Status = OrderStatus.Completed;
            CompletedAt = DateTimeOffset.UtcNow;
        }
    }
}
