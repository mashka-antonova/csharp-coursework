using Core.Interfaces;
using Core.Services;
using DatabaseContext;
using DatabaseContext.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Presentation;

internal class Program
{
    private static void Main(string[] args)
    {
        string? connectionString = Environment.GetEnvironmentVariable("UNIVERSITY_DB_CONNECTION");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            Console.WriteLine("Не задана строка подключения к базе данных.");
            return;
        }

        try
        {
            var options = new DbContextOptionsBuilder<UniversityDbContext>()
                .UseNpgsql(connectionString)
                .Options;

            using var context = new UniversityDbContext(options);

            if (!context.Database.CanConnect())
            {
                Console.WriteLine("Не удалось подключиться к PostgreSQL.");
                return;
            }

            IStudentRepository students = new StudentRepository(context);
            IGroupRepository groups = new GroupRepository(context);
            ICuratorRepository curators = new CuratorRepository(context);
            IUniversityAnalyticsRepository analytics = new UniversityAnalyticsRepository(context);

            IUniversityFacade facade = new UniversityFacade(
                students,
                groups,
                curators,
                analytics
            );

            var menu = new ConsoleMenu(facade);
            menu.Run();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка запуска приложения: {ex.Message}");
        }
    }
}

