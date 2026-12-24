using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DatabaseContext.Repositories;

public class UniversityAnalyticsRepository : IUniversityAnalyticsRepository
{
    private readonly UniversityDbContext _context;

    public UniversityAnalyticsRepository(UniversityDbContext context)
    {
        _context = context;
    }

    public int GetStudentCountByGroupId(int groupId)
    {
        return _context.Students.Count(s => s.GroupId == groupId);
    }

    public string? GetCuratorNameByStudentId(int studentId)
    {
        return _context.Students
            .Where(s => s.Id == studentId)
            .Select(s => s.Group.Curator == null
                ? null
                : s.Group.Curator.Name)
            .FirstOrDefault();
    }

    public double? GetAverageAgeByCuratorId(int curatorId)
    {
        return _context.Students
            .Where(s => s.Group.Curator != null &&
                        s.Group.Curator.Id == curatorId)
            .Average(s => (double?)s.Age);
    }
}

