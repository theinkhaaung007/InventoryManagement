using InventoryManagement.DataAccess.Entity;
using InventoryManagement.DataAccess.Interface;

namespace InventoryManagement.DataAccess.Repository
{
    public class CategoryRepository : ReadWriteRepositoryBase<Category>, ICategoryRepository
    {
        public CategoryRepository(IDbContext dbContext) : base(dbContext)
        {
        }
    }
}
