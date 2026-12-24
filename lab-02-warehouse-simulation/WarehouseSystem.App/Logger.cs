using System;
using System.IO;

namespace WarehouseSystem.App
{
    public class Logger
    {
        private readonly string _filePath;

        private readonly object _locker = new object();

        public Logger(string filePath)
        {
            _filePath = filePath;

            File.WriteAllText(_filePath, string.Empty);
        }

        public void OnLogMessage(object? sender, string message)
        {
            Write(message);
        }

        public void Write(string message)
        {
            lock (_locker)
            {
                string logEntry = $"{DateTimeOffset.Now:HH:mm:ss.fff} - {message}";

                Console.WriteLine(logEntry);

                File.AppendAllText(
                    _filePath, logEntry + Environment.NewLine);
            }
        }
    }
}