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
    /// Simple BookService that uses IBookRepository to perform operations.
    /// Contains light business logic (validation) before calling DAL.
    /// </summary>
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;
        private readonly ILoggerService _logger;

        public BookService(IBookRepository bookRepository, ILoggerService logger)
        {
            _bookRepository = bookRepository;
            _logger = logger;
        }

        public IEnumerable<Book> GetBooks(int page = 1, int pageSize = 20, string? q = null)
        {
            // basic validation & normalization
            if (page < 1) page = 1;
            if (pageSize <= 0) pageSize = 20;

            try
            {
                return _bookRepository.GetBooks(page, pageSize, q);
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to get books", ex);
                throw;
            }
        }

        public Book? GetBookById(int id)
        {
            if (id <= 0) return null;
            try
            {
                return _bookRepository.GetBookById(id);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to get book by id {id}", ex);
                throw;
            }
        }

        public int CreateBook(Book book)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));
            if (string.IsNullOrWhiteSpace(book.Title)) throw new ArgumentException("Title is required.");

            book.CreatedAt = DateTime.UtcNow;

            try
            {
                return _bookRepository.AddBook(book);
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to add book", ex);
                throw;
            }
        }

        public void UpdateBook(Book book)
        {
            if (book == null) throw new ArgumentNullException(nameof(book));
            if (book.BookId <= 0) throw new ArgumentException("Invalid BookId");

            book.UpdatedAt = DateTime.UtcNow;

            try
            {
                _bookRepository.UpdateBook(book);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to update book {book.BookId}", ex);
                throw;
            }
        }

        public void DeleteBook(int id)
        {
            if (id <= 0) throw new ArgumentException("Invalid BookId");

            try
            {
                _bookRepository.DeleteBook(id);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to delete book {id}", ex);
                throw;
            }
        }
    }
}
