using InventoryManagement.Infrastructure.Utilities;

namespace InventoryManagement.Infrastructure
{
    public interface IReadWriteRepositoryBase<T> where T : BaseEntity
    {
        List<T> GetAll();
        T? GetById(int id);
        CommandResult<T> Save(T entity);
        CommandResult<T> Delete(T entity);
       
        PageResult<T> GetAll(QueryOptions<T> option);
    }
}
