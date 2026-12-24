using Core.Interfaces;
using Core.Models;
using DatabaseContext.Converters;
using Microsoft.EntityFrameworkCore;

namespace DatabaseContext.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly UniversityDbContext _context;

    public StudentRepository(UniversityDbContext context)
    {
        _context = context;
    }

    public Student Add(Student student)
    {
        var entity = StudentConverter.ToEntity(student);

        _context.Students.Add(entity);
        _context.SaveChanges();

        return StudentConverter.ToDomain(entity);
    }

    public Student? GetById(int id)
    {
        var entity = _context.Students
            .FirstOrDefault(s => s.Id == id);

        return entity == null
            ? null
            : StudentConverter.ToDomain(entity);
    }

    public List<Student> GetAll()
    {
        return _context.Students
            .AsNoTracking()
            .Select(s => new Student
            {
                Id = s.Id,
                GroupId = s.GroupId,
                Name = s.Name,
                Age = s.Age
            })
            .ToList();
    }

    public bool Update(Student student)
    {
        var entity = _context.Students
            .FirstOrDefault(s => s.Id == student.Id);

        if (entity == null)
            return false;

        entity.Name = student.Name;
        entity.Age = student.Age;
        entity.GroupId = student.GroupId;

        _context.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        var entity = _context.Students
            .FirstOrDefault(s => s.Id == id);

        if (entity == null)
            return false;

        _context.Students.Remove(entity);
        _context.SaveChanges();

        return true;
    }

    public bool ExistsByGroupId(int groupId)
    {
        return _context.Students.Any(s => s.GroupId == groupId);
    }
}
