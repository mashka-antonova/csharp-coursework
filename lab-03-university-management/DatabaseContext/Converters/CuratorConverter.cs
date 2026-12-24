using Core.Models;
using DatabaseModels;

namespace DatabaseContext.Converters;

public static class CuratorConverter
{
    public static Curator ToDomain(CuratorEntity entity)
    {
        return new Curator
        {
            Id = entity.Id,
            GroupId = entity.GroupId,
            Name = entity.Name,
            Email = entity.Email
        };
    }

    public static CuratorEntity ToEntity(Curator curator)
    {
        return new CuratorEntity
        {
            Id = curator.Id,
            GroupId = curator.GroupId,
            Name = curator.Name,
            Email = curator.Email
        };
    }
}
