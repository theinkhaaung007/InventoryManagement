using InventoryManagement.DataAccess.Entity;
using InventoryManagement.Infrastructure;

namespace InventoryManagement.DataAccess.Interface
{
    public interface IProductRepository : IReadWriteRepositoryBase<Product>
    {

    }
}
