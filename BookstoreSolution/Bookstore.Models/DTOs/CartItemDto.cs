using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.Models.DTOs
{
    /// <summary>
    /// DTO representing an item in user's cart.
    /// </summary>
    public class CartItemDto
    {
        public int CartItemId { get; set; } // optional if cart stored server-side
        public int BookId { get; set; }
        public string? BookTitle { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public decimal SubTotal => UnitPrice * Quantity;
    }
}
