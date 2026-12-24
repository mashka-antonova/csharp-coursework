using Core.Interfaces;
using Core.Models;
using DatabaseContext.Converters;
using Microsoft.EntityFrameworkCore;

namespace DatabaseContext.Repositories;

public class CuratorRepository : ICuratorRepository
{
    private readonly UniversityDbContext _context;

    public CuratorRepository(UniversityDbContext context)
    {
        _context = context;
    }

    public Curator Add(Curator curator)
    {
        var entity = CuratorConverter.ToEntity(curator);

        _context.Curators.Add(entity);
        _context.SaveChanges();

        return CuratorConverter.ToDomain(entity);
    }

    public Curator? GetById(int id)
    {
        var entity = _context.Curators
            .AsNoTracking()
            .FirstOrDefault(c => c.Id == id);

        return entity == null
            ? null
            : CuratorConverter.ToDomain(entity);
    }

    public List<Curator> GetAll()
    {
        return _context.Curators
            .AsNoTracking()
            .Select(c => new Curator
            {
                Id = c.Id,
                GroupId = c.GroupId,
                Name = c.Name,
                Email = c.Email
            })
            .ToList();
    }

    public bool Update(Curator curator)
    {
        var entity = _context.Curators
            .FirstOrDefault(c => c.Id == curator.Id);

        if (entity == null)
            return false;

        entity.Name = curator.Name;
        entity.Email = curator.Email;
        entity.GroupId = curator.GroupId;

        _context.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        var entity = _context.Curators
            .FirstOrDefault(c => c.Id == id);

        if (entity == null)
            return false;

        _context.Curators.Remove(entity);
        _context.SaveChanges();

        return true;
    }

    public bool ExistsByGroupId(int groupId, int excludedCuratorId = 0)
    {
        return _context.Curators.Any(c => c.GroupId == groupId && c.Id != excludedCuratorId);
    }
}