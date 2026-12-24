using System;
using System.IO;
using System.Text.Json;
using WarehouseSystem.Core;

namespace WarehouseSystem.App
{
    public static class ConfigReader
    {
        public static SimulationSettings Load(string path)
        {
            string json = File.ReadAllText(path);

            SimulationSettings settings =
                JsonSerializer.Deserialize<SimulationSettings>(json)
                ?? throw new InvalidDataException("Конфигурационный файл не содержит настроек");

            Validate(settings);

            return settings;
        }

        private static void Validate(SimulationSettings settings)
        {
            if (settings.OrderCount < 10)
            {
                throw new InvalidDataException("Количество заказов должно быть не менее 10");
            }

            if (settings.GenerationDelay <= 0 ||
                settings.ProcessingDelay <= 0)
            {
                throw new InvalidDataException("Основные задержки должны быть положительными");
            }

            if (settings.GenerationRandomDelay < 0 ||
                settings.ProcessingRandomDelay < 0)
            {
                throw new InvalidDataException("Случайные задержки не могут быть отрицательными");
            }

            if ((long)settings.GenerationDelay +
                settings.GenerationRandomDelay > int.MaxValue ||
                (long)settings.ProcessingDelay +
                settings.ProcessingRandomDelay > int.MaxValue)
            {
                throw new InvalidDataException("Значения задержек слишком велики");
            }
        }
    }
}
