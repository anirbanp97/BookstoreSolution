using Bookstore.API.Models;
using Bookstore.DAL.Interfaces;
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
    public class AuthControllerTests
    {
        [Fact]
        public void Register_ReturnsCreated_WhenNewUser()
        {
            var repo = new Mock<IUserRepository>();

            // repo.GetUserByEmail returns null -> ok to register
            repo.Setup(r => r.GetUserByEmail(It.IsAny<string>())).Returns((User?)null);

            // repo.AddUser returns new id
            repo.Setup(r => r.AddUser(It.IsAny<User>())).Returns(42);

            var logger = new Moq.Mock<Microsoft.Extensions.Logging.ILogger<Bookstore.API.Controllers.AuthController>>();

            var controller = new Bookstore.API.Controllers.AuthController(repo.Object, logger.Object);

            var dto = new RegisterDto
            {
                Username = "newuser",
                Email = "newuser@example.com",
                Password = "pass123"
            };

            var result = controller.Register(dto) as CreatedAtActionResult;

            Assert.NotNull(result);
            // expecting result to contain userId
            var rv = ((dynamic)result.Value);
            Assert.True(rv.userId > 0);
        }

        [Fact]
        public void Register_ReturnsConflict_WhenEmailExists()
        {
            var repo = new Mock<IUserRepository>();
            repo.Setup(r => r.GetUserByEmail(It.IsAny<string>())).Returns(TestHelpers.GetSampleUser());

            var logger = new Moq.Mock<Microsoft.Extensions.Logging.ILogger<Bookstore.API.Controllers.AuthController>>();

            var controller = new Bookstore.API.Controllers.AuthController(repo.Object, logger.Object);

            var dto = new RegisterDto { Username = "u", Email = "exists@example.com", Password = "p" };

            var result = controller.Register(dto);

            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public void Login_ReturnsOk_WhenCredentialsValid()
        {
            var repo = new Mock<IUserRepository>();
            var sampleUser = TestHelpers.GetSampleUser();
            // AuthenticateUser should return user when hashed matches — but controller hashes on its own,
            // so we set repo.AuthenticateUser to accept the hashed value.
            repo.Setup(r => r.AuthenticateUser(It.IsAny<string>(), It.IsAny<string>())).Returns(sampleUser);

            var logger = new Moq.Mock<Microsoft.Extensions.Logging.ILogger<Bookstore.API.Controllers.AuthController>>();
            var controller = new Bookstore.API.Controllers.AuthController(repo.Object, logger.Object);

            var dto = new LoginDto { Email = sampleUser.Email, Password = "plainpass" };

            var result = controller.Login(dto) as OkObjectResult;

            Assert.NotNull(result);
            var payload = Assert.IsType<AuthResultDto>(result.Value);
            Assert.Equal(sampleUser.UserId, payload.UserId);
        }

        [Fact]
        public void Login_ReturnsUnauthorized_WhenInvalid()
        {
            var repo = new Mock<IUserRepository>();
            repo.Setup(r => r.AuthenticateUser(It.IsAny<string>(), It.IsAny<string>())).Returns((User?)null);

            var logger = new Moq.Mock<Microsoft.Extensions.Logging.ILogger<Bookstore.API.Controllers.AuthController>>();
            var controller = new Bookstore.API.Controllers.AuthController(repo.Object, logger.Object);

            var dto = new LoginDto { Email = "noone@example.com", Password = "bad" };

            var result = controller.Login(dto);

            Assert.IsType<UnauthorizedResult>(result);
        }
    }
}
