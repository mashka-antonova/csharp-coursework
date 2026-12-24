using Core.Models;
using DatabaseModels;

namespace DatabaseContext.Converters;

public static class GroupConverter
{
    public static Group ToDomain(GroupEntity entity)
    {
        return new Group
        {
            Id = entity.Id,
            Name = entity.Name,
            CreationDate = entity.CreationDate
        };
    }

    public static GroupEntity ToEntity(Group group)
    {
        return new GroupEntity
        {
            Id = group.Id,
            Name = group.Name,
            CreationDate = group.CreationDate
        };
    }
}