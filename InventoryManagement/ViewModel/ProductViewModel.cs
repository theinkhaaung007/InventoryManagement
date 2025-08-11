using InventoryManagement.DataAccess.Entity;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryManagement.ViewModel
{
    public class ProductViewModel
    {
        public int id { get; set; } = 0;
        public string name { get; set; }
        public string? sku { get; set; } = string.Empty;
        public string description { get; set; } = string.Empty;
        public decimal price { get; set; } = decimal.Zero;
        public string image { get; set; } = string.Empty;
        public int category_id { get; set; } = 0;
        public string? barcode { get; set; } = string.Empty;
        public byte[]? barcode_image { get; set; }
    }
}
