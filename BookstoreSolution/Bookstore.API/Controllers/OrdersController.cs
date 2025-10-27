using Bookstore.BLL.DTOs;
using Bookstore.BLL.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _svc;

        public OrdersController(IOrderService svc)
        {
            _svc = svc;
        }

        [HttpPost]
        public IActionResult PlaceOrder([FromBody] PlaceOrderDto dto)
        {
            if (dto == null) return BadRequest("Order data required.");
            // Note: OrderService currently throws NotImplementedException until DAL order persistence is implemented.
            var newOrderId = _svc.PlaceOrder(dto);
            return CreatedAtAction(nameof(GetOrder), new { id = newOrderId }, new { OrderId = newOrderId });
        }

        [HttpGet("user/{userId:int}")]
        public IActionResult GetOrdersByUser(int userId)
        {
            var orders = _svc.GetOrdersByUser(userId);
            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetOrder(int id)
        {
            var order = _svc.GetOrderById(id);
            if (order == null) return NotFound();
            return Ok(order);
        }
    }
}
