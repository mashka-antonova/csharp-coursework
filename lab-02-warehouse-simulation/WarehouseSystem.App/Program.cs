using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using WarehouseSystem.Core;

namespace WarehouseSystem.App
{
    internal class Program
    {
        static async Task Main()
        {
            try
            {
                string configPath = Path.Combine(AppContext.BaseDirectory, "config.json");

                SimulationSettings settings = ConfigReader.Load(configPath);

                int workerCount = ReadWorkerCount();

                string logPath = Path.Combine(AppContext.BaseDirectory, $"log_{workerCount}.txt");

                Logger logger = new Logger(logPath);

                OrderGenerator generator = new OrderGenerator(settings);

                OrderManager manager = new OrderManager(settings, workerCount);

                manager.LogMessage += logger.OnLogMessage;

                logger.Write($"Симуляция запущена. Сотрудников: {workerCount}");

                await manager.RunAsync(generator);

                Statistics statistics = manager.GetStatistics();

                PrintStatistics(statistics, logger);

                manager.LogMessage -= logger.OnLogMessage;

                Console.WriteLine($"\nЛог сохранён в файл: {logPath}");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Ошибка: конфигурационный файл не найден.");
            }
            catch (JsonException)
            {
                Console.WriteLine("Ошибка: некорректный формат JSON.");
            }
            catch (InvalidDataException ex)
            {
                Console.WriteLine($"Ошибка конфигурации: {ex.Message}");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Ошибка: отсутствует доступ к файлу.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Ошибка работы с файлом: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        private static int ReadWorkerCount()
        {
            while (true)
            {
                Console.Write("Введите количество сотрудников (1-3): ");

                string? input = Console.ReadLine();

                if (input == null)
                {
                    throw new InvalidOperationException("Ввод завершён.");
                }

                if (int.TryParse(input, out int count) && count >= 1 && count <= 3)
                {
                    return count;
                }

                Console.WriteLine("Введите целое число от 1 до 3.");
            }
        }

        private static void PrintStatistics(Statistics statistics, Logger logger)
        {
            logger.Write("Симуляция завершена.");
            logger.Write("Итоговая статистика:");

            logger.Write(
                $"Создано заказов: {statistics.CreatedCount}");

            logger.Write(
                $"Обработано заказов: {statistics.CompletedCount}");

            logger.Write(
                $"Суммарное время выполнения заказов: " +
                $"{statistics.TotalCompletionTime.TotalSeconds:F2} с.");

            logger.Write(
                $"Среднее время выполнения заказа: " +
                $"{statistics.AverageCompletionTime.TotalSeconds:F2} с.");

            logger.Write(
                $"Максимальная длина очереди: {statistics.MaxQueueLength}");

            logger.Write(
                $"Продолжительность симуляции: " +
                $"{statistics.ElapsedTime.TotalSeconds:F2} с.");
        }
    }
}
