using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Infrastructure
{
    public abstract class BaseEntity
    {
        [Key]
        public int id {  get; set; }
    }
}
