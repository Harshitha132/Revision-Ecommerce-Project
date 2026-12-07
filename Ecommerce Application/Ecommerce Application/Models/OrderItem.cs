
using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Application.Models
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Range(0, double.MaxValue)]
        public decimal UnitPrice { get; set; }

        [Range(0, double.MaxValue)]
        public decimal SubTotal { get; set; }

        // Navigation properties
        public Order? Order { get; set; }

        public Product? Product { get; set; }
    }
}
