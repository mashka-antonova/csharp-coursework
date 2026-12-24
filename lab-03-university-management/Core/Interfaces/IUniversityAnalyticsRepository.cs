namespace Core.Interfaces;

public interface IUniversityAnalyticsRepository
{
    int GetStudentCountByGroupId(int groupId);
    string? GetCuratorNameByStudentId(int studentId);
    double? GetAverageAgeByCuratorId(int curatorId);
}
