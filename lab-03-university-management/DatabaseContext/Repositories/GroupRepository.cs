using Core.Interfaces;
using Core.Models;
using DatabaseContext.Converters;
using Microsoft.EntityFrameworkCore;

namespace DatabaseContext.Repositories;

public class GroupRepository : IGroupRepository
{
    private readonly UniversityDbContext _context;

    public GroupRepository(UniversityDbContext context)
    {
        _context = context;
    }

    public Group Add(Group group)
    {
        var entity = GroupConverter.ToEntity(group);

        _context.Groups.Add(entity);
        _context.SaveChanges();

        return GroupConverter.ToDomain(entity);
    }

    public Group? GetById(int id)
    {
        var entity = _context.Groups
            .AsNoTracking()
            .FirstOrDefault(g => g.Id == id);

        return entity == null
            ? null
            : GroupConverter.ToDomain(entity);
    }

    public List<Group> GetAll()
    {
        return _context.Groups
            .AsNoTracking()
            .Select(g => new Group
            {
                Id = g.Id,
                Name = g.Name,
                CreationDate = g.CreationDate
            })
            .ToList();
    }

    public bool Update(Group group)
    {
        var entity = _context.Groups
            .FirstOrDefault(g => g.Id == group.Id);

        if (entity == null)
            return false;

        entity.Name = group.Name;
        entity.CreationDate = group.CreationDate;

        _context.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        var entity = _context.Groups
            .FirstOrDefault(g => g.Id == id);

        if (entity == null)
            return false;

        _context.Groups.Remove(entity);
        _context.SaveChanges();

        return true;
    }
}
