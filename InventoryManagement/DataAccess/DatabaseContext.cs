using Microsoft.EntityFrameworkCore;

namespace InventoryManagement.DataAccess
{
    public class DatabaseContext : DbContext, IDbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext>options) : base(options) { }
        public DbSet<T> SetEntity<T>() where T : class
        {
            return base.Set<T>();
        }

        void IDbContext.SaveChanges()
        {
            base.SaveChanges();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DatabaseContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
