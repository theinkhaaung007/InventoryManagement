using InventoryManagement.Infrastructure;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagement.DataAccess.Entity
{
    [Table("tbl_product")]
    public class Product : BaseEntity
    {
        public string name {  get; set; }
        public string? sku { get; set; } = string.Empty;
        public string description { get; set; }= string.Empty;
        public decimal price { get; set; } = decimal.Zero;
        public string image {  get; set; } = string.Empty;
        public int category_id { get; set; } = 0;
        [ForeignKey("category_id")]
        public virtual Category? Category { get; set; }
        public string? barcode {  get; set; } = string.Empty;
        public byte[]? barcode_image { get; set; } 
    }
}
