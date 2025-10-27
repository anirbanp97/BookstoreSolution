using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.BLL.DTOs
{
    /// <summary>
    /// DTO used by callers (API) to request placing an order.
    /// </summary>
    public class PlaceOrderDto
    {
        public int UserId { get; set; }
        public string? ShippingAddress { get; set; }
        public List<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
        // You can add PaymentInfo, CouponCode, etc. later
    }
}
