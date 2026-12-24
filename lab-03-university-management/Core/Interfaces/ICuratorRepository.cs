using Core.Models;

namespace Core.Interfaces;

public interface ICuratorRepository
{
    Curator Add(Curator curator);
    Curator? GetById(int id);
    List<Curator> GetAll();
    bool Update(Curator curator);
    bool Delete(int id);

    bool ExistsByGroupId(int groupId, int excludedCuratorId = 0);
}