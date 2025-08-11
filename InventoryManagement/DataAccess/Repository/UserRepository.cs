using InventoryManagement.DataAccess.Entity;
using InventoryManagement.DataAccess.Interface;
using System.Linq;

namespace InventoryManagement.DataAccess.Repository
{
    public class UserRepository : ReadWriteRepositoryBase<User>, IUserRepository
    {
        public UserRepository(IDbContext dbContext) : base(dbContext)
        {
        }

        public List<User> GetByName(string name)
        {
            return CustomQuery().Where(u=> u.name == name).ToList();
        }
    }
}
