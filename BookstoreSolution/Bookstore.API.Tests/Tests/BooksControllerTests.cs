using Bookstore.API.Controllers;
using Bookstore.BLL.Interfaces;
using Bookstore.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.API.Tests.Tests
{
    public class BooksControllerTests
    {
        [Fact]
        public void Get_ReturnsOk_WithListOfBooks()
        {
            // Arrange
            var mockSvc = new Mock<IBookService>();
            mockSvc.Setup(s => s.GetBooks(1, 20, null))
                   .Returns(TestHelpers.GetSampleBooks());

            var controller = new BooksController(mockSvc.Object);

            // Act
            var result = controller.Get() as OkObjectResult;

            // Assert
            Assert.NotNull(result);
            var value = Assert.IsAssignableFrom<IEnumerable<Book>>(result.Value);
            Assert.Equal(2, value.Count());
        }

        [Fact]
        public void GetById_ReturnsNotFound_WhenBookMissing()
        {
            var mockSvc = new Mock<IBookService>();
            mockSvc.Setup(s => s.GetBookById(999)).Returns((Book?)null);

            var controller = new BooksController(mockSvc.Object);

            var result = controller.GetById(999);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public void Create_ReturnsCreatedAtAction()
        {
            var book = TestHelpers.GetSampleBook();
            var mockSvc = new Mock<IBookService>();
            mockSvc.Setup(s => s.CreateBook(It.IsAny<Book>())).Returns(123);

            var controller = new BooksController(mockSvc.Object);

            var result = controller.Create(book) as CreatedAtActionResult;

            Assert.NotNull(result);
            Assert.Equal("GetById", result.ActionName);
            Assert.Equal(123, ((dynamic)result.Value).BookId);
        }

        [Fact]
        public void Update_ValidCall_ReturnsNoContent()
        {
            var book = TestHelpers.GetSampleBook();
            var mockSvc = new Mock<IBookService>();
            mockSvc.Setup(s => s.UpdateBook(It.IsAny<Book>()));

            var controller = new BooksController(mockSvc.Object);

            var result = controller.Update(book.BookId, book);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public void Delete_ReturnsNoContent()
        {
            var mockSvc = new Mock<IBookService>();
            mockSvc.Setup(s => s.DeleteBook(1));

            var controller = new BooksController(mockSvc.Object);

            var result = controller.Delete(1);

            Assert.IsType<NoContentResult>(result);
        }
    }
}
