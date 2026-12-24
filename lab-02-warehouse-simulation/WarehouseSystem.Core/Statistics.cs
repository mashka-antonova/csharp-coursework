using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseSystem.Core
{
    public class Statistics
    {
        public int CreatedCount { get; }

        public int CompletedCount { get; }

        public int MaxQueueLength { get; }

        public TimeSpan TotalCompletionTime { get; }

        public TimeSpan ElapsedTime { get; }

        public TimeSpan AverageCompletionTime
        {
            get
            {
                if (CompletedCount == 0)
                {
                    return TimeSpan.Zero;
                }

                return TotalCompletionTime / CompletedCount;
            }
        }

        public Statistics(int createdCount, int completedCount, int maxQueueLength,
                          TimeSpan totalCompletionTime, TimeSpan elapsedTime)
        {
            CreatedCount = createdCount;
            CompletedCount = completedCount;
            MaxQueueLength = maxQueueLength;
            TotalCompletionTime = totalCompletionTime;
            ElapsedTime = elapsedTime;
        }
    }
}
