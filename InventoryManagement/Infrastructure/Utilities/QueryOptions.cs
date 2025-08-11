using InventoryManagement.Infrastructure.Enumeration;
using System.Linq.Expressions;

namespace InventoryManagement.Infrastructure.Utilities
{
    public class QueryOptions<T> where T : BaseEntity
    {
        public int page { get; set; } = 1;
        public int length { get; set; } = 10;
        public Expression<Func<T,bool>>? filter { get; set; }
        public Expression<Func<T, object>> sortBy { get; set; } = x => x.id;
        public SortOrder sortOrder { get; set; } = SortOrder.DESC;
    }
}
