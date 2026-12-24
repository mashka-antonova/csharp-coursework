using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DatabaseContext;

public class UniversityDbContextFactory : IDesignTimeDbContextFactory<UniversityDbContext>
{
    public UniversityDbContext CreateDbContext(string[] args)
    {
        string connectionString =
            Environment.GetEnvironmentVariable("UNIVERSITY_DB_CONNECTION")
            ?? throw new InvalidOperationException(
                "Не задана переменная UNIVERSITY_DB_CONNECTION.");

        var options = new DbContextOptionsBuilder<UniversityDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new UniversityDbContext(options);
    }
}
