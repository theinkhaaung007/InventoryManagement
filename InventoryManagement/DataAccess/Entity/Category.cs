using InventoryManagement.Infrastructure;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagement.DataAccess.Entity
{
    [Table("tbl_category")]
    public class Category : BaseEntity
    {
        public string name { get; set; }
    }
}
