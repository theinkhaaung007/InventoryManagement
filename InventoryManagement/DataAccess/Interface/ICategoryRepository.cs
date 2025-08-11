using InventoryManagement.DataAccess.Entity;
using InventoryManagement.Infrastructure;

namespace InventoryManagement.DataAccess.Interface
{
    public interface ICategoryRepository : IReadWriteRepositoryBase<Category>
    {
    }
}
