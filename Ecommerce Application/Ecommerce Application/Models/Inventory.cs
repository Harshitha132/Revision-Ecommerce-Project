
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Application.Models
{
    public class Inventory
    {
        public int InventoryId { get; set; }

        public int ProductId { get; set; }

        [Range(0, int.MaxValue)]
        public int AvailableStock { get; set; }

        [Range(0, int.MaxValue)]
        public int ReservedStock { get; set; } = 0;

        [Range(0, int.MaxValue)]
        public int ReorderLevel { get; set; } = 5;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Product? Product { get; set; }
    }
}
