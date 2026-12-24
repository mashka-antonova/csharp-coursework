using System;
using System.Collections.Generic;
using System.Text;

namespace WarehouseSystem.Core
{
    public class SimulationSettings
    {
        public int OrderCount { get; init; } = -1;

        public int GenerationDelay { get; init; } = -1;

        public int GenerationRandomDelay { get; init; } = -1;

        public int ProcessingDelay { get; init; } = -1;

        public int ProcessingRandomDelay { get; init; } = -1;
    }
}