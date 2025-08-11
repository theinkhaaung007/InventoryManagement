using InventoryManagement.DataAccess.Entity;
using InventoryManagement.Infrastructure;

namespace InventoryManagement.DataAccess.Interface
{
    public interface IUserRepository : IReadWriteRepositoryBase<User>
    {
        List<User> GetByName(string name);
    }
  
}
