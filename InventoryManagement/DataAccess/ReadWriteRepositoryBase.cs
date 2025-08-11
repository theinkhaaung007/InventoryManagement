using InventoryManagement.Infrastructure;
using InventoryManagement.Infrastructure.Enumeration;
using InventoryManagement.Infrastructure.Utilities;

namespace InventoryManagement.DataAccess
{
    public class ReadWriteRepositoryBase<T> : IReadWriteRepositoryBase<T> where T : BaseEntity
    {
        IDbContext context;
        public ReadWriteRepositoryBase(IDbContext dbContext)
        {
            context = dbContext;
        }
        public CommandResult<T> Delete(T entity)
        {
            CommandResult<T> result= new CommandResult<T>();
            try
            {
                context.SetEntity<T>();
                context.SetEntity<T>().Remove(entity);
                context.SetEntity<T>().Entry(entity).State=Microsoft.EntityFrameworkCore.EntityState.Deleted;
                context.SaveChanges();
                result.success=true;
                result.message=Constant.deleteMessage;
            }
            catch (Exception ex)
            {
                result.success=false;
                result.message=ex.Message;
            }
            return result;
        }

        public List<T> GetAll()
        {
            return context.SetEntity<T>().ToList();
        }

        public PageResult<T> GetAll(QueryOptions<T> option)
        {
            PageResult<T> result = new PageResult<T>();
            int skip = (option.page - 1) * option.length;
            if (option.filter != null)
            {
                result.total = context.SetEntity<T>().Where(option.filter).Count();
            }
            else
            {
                result.total = context.SetEntity<T>().Count();
            }
            if (result.total > 0)
            {
                if (option.filter != null)
                {
                    if (option.sortOrder==SortOrder.ASC)
                    {
                        result.data = context.SetEntity<T>().OrderBy(option.sortBy).Where(option.filter).Skip(skip).Take(option.length).ToList();
                    }
                    else
                    {
                        result.data = context.SetEntity<T>().OrderByDescending(option.sortBy).Where(option.filter).Skip(skip).Take(option.length).ToList();
                    }
                }
                else
                {
                    if (option.sortOrder == SortOrder.ASC)
                    {
                        result.data = context.SetEntity<T>().OrderBy(option.sortBy).Skip(skip).Take(option.length).ToList();
                    }
                    else
                    {
                        result.data = context.SetEntity<T>().OrderByDescending(option.sortBy).Skip(skip).Take(option.length).ToList();
                    }
                }
            }
            return result;
        }

        public T? GetById(int id)
        {
            return context.SetEntity<T>().Where(x => x.id == id).FirstOrDefault();
        }

        public CommandResult<T> Save(T entity)
        {
            CommandResult<T> result = new CommandResult<T>();
            try
            {
                context.SetEntity<T>().Add(entity);
                if (entity.id > 0)
                {
                    context.SetEntity<T>().Entry(entity).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                    result.message = Constant.updateMessage;
                }
                else
                {
                    context.SetEntity<T>().Entry(entity).State = Microsoft.EntityFrameworkCore.EntityState.Added;
                    result.message = Constant.saveMessage;
                }
                context.SaveChanges();
                int saveId = (int)entity.GetType().GetProperty("id").GetValue(entity);
                result.success = true;
                entity.id = saveId;
                result.data = entity;
            }
            catch (Exception ex)
            {
                result.success = false;
                result.message = ex.Message;
            }
            return result;
        }

        protected IQueryable<T> CustomQuery()
        {
            return context.SetEntity<T>().AsQueryable();
        }
    }
}
