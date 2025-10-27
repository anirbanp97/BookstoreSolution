using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.Models.Entities
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }         // PK
        public int OrderId { get; set; }             // FK to Orders
        public int BookId { get; set; }              // FK to Books
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal => UnitPrice * Quantity;
    }
}
