using Core.Models;

namespace Core.Interfaces;

public interface IStudentRepository
{
    Student Add(Student student);
    Student? GetById(int id);
    List<Student> GetAll();
    bool Update(Student student);
    bool Delete(int id);

    bool ExistsByGroupId(int groupId);
}