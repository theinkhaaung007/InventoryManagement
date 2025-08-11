using InventoryManagement.DataAccess.Entity;
using InventoryManagement.DataAccess.Interface;

namespace InventoryManagement.DataAccess.Repository
{
    public class ProductRepository : ReadWriteRepositoryBase<Product>, IProductRepository
    {
        public ProductRepository(IDbContext dbContext) : base(dbContext)
        {
        }
    }
}
