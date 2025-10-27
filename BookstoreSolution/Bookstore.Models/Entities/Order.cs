using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.Models.Entities
{
    public class Order
    {
        public int OrderId { get; set; }             // PK
        public int UserId { get; set; }              // FK to Users
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending"; // e.g., Pending, Confirmed, Shipped
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public string? ShippingAddress { get; set; }
    }
}
