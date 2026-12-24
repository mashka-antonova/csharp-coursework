using Core.Models;

namespace Core.Interfaces;

public interface IGroupRepository
{
    Group Add(Group group);
    Group? GetById(int id);
    List<Group> GetAll();
    bool Update(Group group);
    bool Delete(int id);
}
