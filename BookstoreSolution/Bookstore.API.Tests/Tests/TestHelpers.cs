using Bookstore.BLL.DTOs;
using Bookstore.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.API.Tests.Tests
{
    public static class TestHelpers
    {
        public static IEnumerable<Book> GetSampleBooks()
        {
            return new List<Book>
            {
                new Book { BookId = 1, Title = "C# in Depth", Author = "Jon Skeet", Price = 499.00M, StockQty = 10, Description = "Deep dive into C#" },
                new Book { BookId = 2, Title = "Clean Code", Author = "Robert C. Martin", Price = 399.00M, StockQty = 5, Description = "Code quality" }
            };
        }

        public static IEnumerable<Bookstore.Models.DTOs.BookDto> GetSampleBookDtos()
        {
            return new List<Bookstore.Models.DTOs.BookDto>
            {
                new Bookstore.Models.DTOs.BookDto { BookId = 1, Title = "C# in Depth", Author = "Jon Skeet", Price = 499.00M, StockQty = 10 },
                new Bookstore.Models.DTOs.BookDto { BookId = 2, Title = "Clean Code", Author = "Robert C. Martin", Price = 399.00M, StockQty = 5 }
            };
        }

        public static Book GetSampleBook() => new Book { BookId = 1, Title = "C# in Depth", Author = "Jon Skeet", Price = 499.00M, StockQty = 10, Description = "Deep dive" };

        public static Bookstore.Models.Entities.User GetSampleUser()
            => new Bookstore.Models.Entities.User
            {
                UserId = 10,
                Username = "testuser",
                Email = "test@example.com",
                PasswordHash = "hashed",
                Role = "Customer",
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

        public static PlaceOrderDto GetSamplePlaceOrderDto()
        {
            return new PlaceOrderDto
            {
                UserId = 10,
                ShippingAddress = "Test Address",
                Items = new List<OrderItemDto>
                {
                    new OrderItemDto { BookId = 1, Quantity = 1, UnitPrice = 100 },
                    new OrderItemDto { BookId = 2, Quantity = 2, UnitPrice = 200 }
                }
            };
        }
    }
}
