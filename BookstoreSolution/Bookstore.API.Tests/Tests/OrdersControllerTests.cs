using Bookstore.API.Controllers;
using Bookstore.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.API.Tests.Tests
{
    public class OrdersControllerTests
    {
        [Fact]
        public void PlaceOrder_ReturnsCreated_WhenOrderPlaced()
        {
            var dto = TestHelpers.GetSamplePlaceOrderDto();

            var mockSvc = new Mock<IOrderService>();
            mockSvc.Setup(s => s.PlaceOrder(dto)).Returns(555);

            var controller = new OrdersController(mockSvc.Object);

            var result = controller.PlaceOrder(dto) as CreatedAtActionResult;

            Assert.NotNull(result);
            Assert.Equal("GetOrder", result.ActionName);
            Assert.Equal(555, ((dynamic)result.Value).OrderId);
        }

        [Fact]
        public void GetOrdersByUser_ReturnsOkList()
        {
            var mockSvc = new Mock<IOrderService>();
            var orders = new List<Bookstore.Models.Entities.Order>
            {
                new Bookstore.Models.Entities.Order { OrderId = 1, UserId = 10 },
                new Bookstore.Models.Entities.Order { OrderId = 2, UserId = 10 }
            };

            mockSvc.Setup(s => s.GetOrdersByUser(10)).Returns(orders);

            var controller = new OrdersController(mockSvc.Object);
            var result = controller.GetOrdersByUser(10) as OkObjectResult;

            Assert.NotNull(result);
            var list = Assert.IsAssignableFrom<IEnumerable<Bookstore.Models.Entities.Order>>(result.Value);
            Assert.Equal(2, ((IEnumerable<Bookstore.Models.Entities.Order>)list).AsList().Count);
        }

        [Fact]
        public void GetOrder_ReturnsNotFound_WhenMissing()
        {
            var mockSvc = new Mock<IOrderService>();
            mockSvc.Setup(s => s.GetOrderById(999)).Returns((Bookstore.Models.Entities.Order?)null);

            var controller = new OrdersController(mockSvc.Object);
            var result = controller.GetOrder(999);

            Assert.IsType<NotFoundResult>(result);
        }
    }

    // small extension helper to convert IEnumerable to List safely in asserts
    internal static class EnumerableExtensions
    {
        public static List<T> AsList<T>(this IEnumerable<T> src) => new List<T>(src);
    }
}
