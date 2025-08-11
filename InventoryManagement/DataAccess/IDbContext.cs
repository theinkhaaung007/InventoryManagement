using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.DataAccess
{
    public interface IDbContext
    {
        void SaveChanges();
        DbSet<T> SetEntity<T>() where T : class;
    }
}
