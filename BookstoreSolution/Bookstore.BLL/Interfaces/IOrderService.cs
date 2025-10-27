using Bookstore.BLL.DTOs;
using Bookstore.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.BLL.Interfaces
{
    /// <summary>
    /// Business-layer contract for order-related operations.
    /// Note: Implementation will require an OrderRepository in DAL to persist orders.
    /// </summary>
    public interface IOrderService
    {
        /// <summary>
        /// Places an order for a user based on items in the PlaceOrderDto.
        /// Returns new OrderId on success.
        /// </summary>
        int PlaceOrder(PlaceOrderDto order);

        /// <summary>
        /// Returns orders for a user.
        /// </summary>
        IEnumerable<Order> GetOrdersByUser(int userId);

        /// <summary>
        /// Returns detail for a specific order.
        /// </summary>
        Order? GetOrderById(int orderId);
    }
}
