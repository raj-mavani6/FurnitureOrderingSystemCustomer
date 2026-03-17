using FurnitureOrderingSystemCustomer.Models;
using System.ComponentModel.DataAnnotations;

namespace FurnitureOrderingSystemCustomer.Models
{
    public class CartItem
    {
        public int Id { get; set; }

        [Required]
        public int Quantity { get; set; }

        public DateTime? CreatedAt { get; set; } = DateTime.Now;

        [Required]
        public decimal UnitPrice { get; set; }

        // Foreign Keys
        public int CustomerId { get; set; }
        public virtual Customer Customer { get; set; } = null!;

        public int FurnitureId { get; set; }
        public virtual Furniture Furniture { get; set; } = null!;
    }
}
