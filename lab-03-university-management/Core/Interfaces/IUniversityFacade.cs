using Core.Models;

namespace Core.Interfaces;

public interface IUniversityFacade
{
    Student AddStudent(Student student);
    Student? GetStudentById(int id);
    List<Student> GetAllStudents();
    bool UpdateStudent(Student student);
    bool DeleteStudent(int id);

    Group AddGroup(Group group);
    Group? GetGroupById(int id);
    List<Group> GetAllGroups();
    bool UpdateGroup(Group group);
    bool DeleteGroup(int id);

    Curator AddCurator(Curator curator);
    Curator? GetCuratorById(int id);
    List<Curator> GetAllCurators();
    bool UpdateCurator(Curator curator);
    bool DeleteCurator(int id);

    int GetStudentCountByGroupId(int groupId);
    string? GetCuratorNameByStudentId(int studentId);
    double? GetAverageAgeByCuratorId(int curatorId);
}
