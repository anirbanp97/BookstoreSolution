using Bookstore.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.DAL.Interfaces
{
    public interface IUserRepository
    {
        User? GetUserByEmail(string email);
        int AddUser(User user); // returns new UserId
        User? AuthenticateUser(string email, string passwordHash); // simple example using stored proc
    }
}
