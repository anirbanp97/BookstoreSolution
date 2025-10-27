using Bookstore.BLL.DTOs;
using Bookstore.BLL.Interfaces;
using Bookstore.Common.Interfaces;
using Bookstore.DAL.Interfaces;
using Bookstore.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.BLL.Services
{
    /// <summary>
    /// OrderService skeleton.
    /// NOTE: This implementation contains TODOs because persistence of orders
    /// requires an IOrderRepository in DAL (which is not yet present).
    /// The methods here show the business-flow and currently throw NotImplementedException
    /// so the project compiles; once you add an OrderRepository, implement the TODOs below.
    /// </summary>
    public class OrderService : IOrderService
    {
        private readonly IBookRepository _bookRepository;
        private readonly IUserRepository _userRepository;
        private readonly ILoggerService _logger;
        // When you add IOrderRepository in DAL, inject it here:
        // private readonly IOrderRepository _orderRepository;

        public OrderService(
            IBookRepository bookRepository,
            IUserRepository userRepository,
            ILoggerService logger
            /*, IOrderRepository orderRepository */)
        {
            _bookRepository = bookRepository;
            _userRepository = userRepository;
            _logger = logger;
            // _orderRepository = orderRepository;
        }

        public int PlaceOrder(PlaceOrderDto order)
        {
            if (order == null) throw new ArgumentNullException(nameof(order));
            if (order.Items == null || order.Items.Count == 0) throw new ArgumentException("Order must have at least one item.");

            // Business flow (high level):
            // 1. Validate user exists (use IUserRepository.GetUserByEmail / GetById if available)
            // 2. For each item -> validate stock using IBookRepository.GetBookById
            // 3. Calculate totals
            // 4. Begin transaction (DB-level) -> create Order, insert OrderItems, decrement stock
            // 5. Commit transaction -> return new OrderId

            // Because we do not have IOrderRepository yet, we cannot persist here.
            // Throw NotImplementedException with a clear message for next steps.
            _logger.LogInfo($"PlaceOrder requested for user {order.UserId} with {order.Items.Count} items.");
            throw new NotImplementedException("PlaceOrder is not implemented because IOrderRepository is not available in DAL. Add IOrderRepository/OrderRepository and implement the persistence logic here (create order, insert order items, update stock in transaction).");
        }

        public IEnumerable<Order> GetOrdersByUser(int userId)
        {
            if (userId <= 0) return new List<Order>();

            // TODO: Implement using IOrderRepository.GetOrdersByUser(userId)
            _logger.LogInfo($"GetOrdersByUser requested for user {userId}");
            throw new NotImplementedException("GetOrdersByUser requires IOrderRepository in DAL. Implement when repository is added.");
        }

        public Order? GetOrderById(int orderId)
        {
            if (orderId <= 0) return null;

            // TODO: Implement using IOrderRepository.GetOrderById(orderId)
            _logger.LogInfo($"GetOrderById requested for order {orderId}");
            throw new NotImplementedException("GetOrderById requires IOrderRepository in DAL. Implement when repository is added.");
        }
    }
}
