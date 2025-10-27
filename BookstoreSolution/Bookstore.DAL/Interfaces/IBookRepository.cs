using Bookstore.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.DAL.Interfaces
{
    public interface IBookRepository
    {
        IEnumerable<Book> GetBooks(int page = 1, int pageSize = 20, string? q = null);
        Book? GetBookById(int bookId);
        int AddBook(Book book);
        void UpdateBook(Book book);
        void DeleteBook(int bookId);
    }
}
