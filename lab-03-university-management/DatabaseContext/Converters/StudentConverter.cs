using Core.Models;
using DatabaseModels;

namespace DatabaseContext.Converters;

public static class StudentConverter
{
    public static Student ToDomain(StudentEntity entity)
    {
        return new Student
        {
            Id = entity.Id,
            GroupId = entity.GroupId,
            Name = entity.Name,
            Age = entity.Age
        };
    }

    public static StudentEntity ToEntity(Student student)
    {
        return new StudentEntity
        {
            Id = student.Id,
            GroupId = student.GroupId,
            Name = student.Name,
            Age = student.Age
        };
    }
}