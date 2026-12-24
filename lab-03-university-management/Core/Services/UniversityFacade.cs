using Core.Interfaces;
using Core.Models;
using System.Linq;

namespace Core.Services;

public class UniversityFacade : IUniversityFacade
{
    private readonly IStudentRepository _students;
    private readonly IGroupRepository _groups;
    private readonly ICuratorRepository _curators;

    private readonly IUniversityAnalyticsRepository _analytics;

    public UniversityFacade(
    IStudentRepository students,
    IGroupRepository groups,
    ICuratorRepository curators,
    IUniversityAnalyticsRepository analytics)
    {
        _students = students;
        _groups = groups;
        _curators = curators;
        _analytics = analytics;
    }

    public Student AddStudent(Student student)
    {
        ValidateStudent(student);

        if (_groups.GetById(student.GroupId) == null)
            throw new ArgumentException("Указанная группа не существует.");

        return _students.Add(student);
    }

    public Student? GetStudentById(int id)
    {
        ValidateId(id);

        return _students.GetById(id);
    }

    public List<Student> GetAllStudents()
    {
        return _students.GetAll();
    }

    public bool UpdateStudent(Student student)
    {
        ValidateStudent(student);
        ValidateId(student.Id);

        if (_groups.GetById(student.GroupId) == null)
            throw new ArgumentException("Указанная группа не существует.");

        return _students.Update(student);
    }

    public bool DeleteStudent(int id)
    {
        ValidateId(id);

        return _students.Delete(id);
    }

    public Group AddGroup(Group group)
    {
        ValidateGroup(group);

        return _groups.Add(group);
    }

    public Group? GetGroupById(int id)
    {
        ValidateId(id);

        return _groups.GetById(id);
    }

    public List<Group> GetAllGroups()
    {
        return _groups.GetAll();
    }

    public bool UpdateGroup(Group group)
    {
        ValidateGroup(group);
        ValidateId(group.Id);

        return _groups.Update(group);
    }

    public bool DeleteGroup(int id)
    {
        ValidateId(id);

        if (_groups.GetById(id) == null)
            return false;

        if (_students.ExistsByGroupId(id))
            throw new InvalidOperationException(
                "Нельзя удалить группу, в которой есть студенты.");

        if (_curators.ExistsByGroupId(id))
            throw new InvalidOperationException(
                "Нельзя удалить группу, у которой есть куратор.");

        return _groups.Delete(id);
    }

    public Curator AddCurator(Curator curator)
    {
        ValidateCurator(curator);

        if (_groups.GetById(curator.GroupId) == null)
            throw new ArgumentException("Указанная группа не существует.");

        if (_curators.ExistsByGroupId(curator.GroupId))
            throw new InvalidOperationException(
                "У указанной группы уже есть куратор.");

        return _curators.Add(curator);
    }

    public Curator? GetCuratorById(int id)
    {
        ValidateId(id);

        return _curators.GetById(id);
    }

    public List<Curator> GetAllCurators()
    {
        return _curators.GetAll();
    }

    public bool UpdateCurator(Curator curator)
    {
        ValidateCurator(curator);
        ValidateId(curator.Id);

        if (_curators.GetById(curator.Id) == null)
            return false;

        if (_groups.GetById(curator.GroupId) == null)
            throw new ArgumentException("Указанная группа не существует.");

        if (_curators.ExistsByGroupId(curator.GroupId, curator.Id))
        {
            throw new InvalidOperationException(
                "У указанной группы уже есть другой куратор.");
        }

        return _curators.Update(curator);
    }

    public bool DeleteCurator(int id)
    {
        ValidateId(id);

        return _curators.Delete(id);
    }

    private static void ValidateId(int id)
    {
        if (id <= 0)
            throw new ArgumentException(
                "Идентификатор должен быть положительным.");
    }

    private static void ValidateStudent(Student student)
    {
        if (student == null)
            throw new ArgumentNullException(nameof(student));

        if (string.IsNullOrWhiteSpace(student.Name))
            throw new ArgumentException(
                "Имя студента не может быть пустым.");

        if (student.Age <= 0)
            throw new ArgumentException(
                "Возраст студента должен быть положительным.");

        ValidateId(student.GroupId);
    }

    private static void ValidateGroup(Group group)
    {
        if (group == null)
            throw new ArgumentNullException(nameof(group));

        if (string.IsNullOrWhiteSpace(group.Name))
            throw new ArgumentException(
                "Название группы не может быть пустым.");

        if (group.CreationDate == default)
            throw new ArgumentException(
                "Необходимо указать дату создания группы.");
    }

    private static void ValidateCurator(Curator curator)
    {
        if (curator == null)
            throw new ArgumentNullException(nameof(curator));

        if (string.IsNullOrWhiteSpace(curator.Name))
            throw new ArgumentException(
                "Имя куратора не может быть пустым.");

        if (string.IsNullOrWhiteSpace(curator.Email))
            throw new ArgumentException(
                "Email куратора не может быть пустым.");

        ValidateId(curator.GroupId);
    }

    public int GetStudentCountByGroupId(int groupId)
    {
        ValidateId(groupId);

        if (_groups.GetById(groupId) == null)
            throw new ArgumentException("Указанная группа не существует.");

        return _analytics.GetStudentCountByGroupId(groupId);
    }

    public string? GetCuratorNameByStudentId(int studentId)
    {
        ValidateId(studentId);

        if (_students.GetById(studentId) == null)
            throw new ArgumentException("Указанный студент не существует.");

        return _analytics.GetCuratorNameByStudentId(studentId);
    }

    public double? GetAverageAgeByCuratorId(int curatorId)
    {
        ValidateId(curatorId);

        if (_curators.GetById(curatorId) == null)
            throw new ArgumentException("Указанный куратор не существует.");

        return _analytics.GetAverageAgeByCuratorId(curatorId);
    }
}

