using InventoryManagement.Infrastructure;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagement.DataAccess.Entity
{
    [Table("tbl_user")]
    public class User : BaseEntity
    {
        public string name { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string image {  get; set; }=string.Empty;
    }
}
