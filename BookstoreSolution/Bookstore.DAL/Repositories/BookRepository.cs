using Bookstore.Common.Constants;
using Bookstore.Common.Interfaces;
using Bookstore.DAL.Interfaces;
using Bookstore.DAL.Mappers;
using Bookstore.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.DAL.Repositories
{
    /// <summary>
    /// ADO.NET based repository that calls stored procedures defined in StoredProcNames.
    /// Uses IDbConnectionFactory to obtain a connection.
    /// </summary>
    public class BookRepository : IBookRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILoggerService _logger;

        public BookRepository(IDbConnectionFactory connectionFactory, ILoggerService logger)
        {
            _connectionFactory = connectionFactory;
            _logger = logger;
        }

        public IEnumerable<Book> GetBooks(int page = 1, int pageSize = 20, string? q = null)
        {
            var list = new List<Book>();
            try
            {
                using var conn = _connectionFactory.CreateConnection();
                using var cmd = conn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = StoredProcNames.SpGetBooks;

                var paramPage = cmd.CreateParameter();
                paramPage.ParameterName = "@Page";
                paramPage.Value = page;
                cmd.Parameters.Add(paramPage);

                var paramPageSize = cmd.CreateParameter();
                paramPageSize.ParameterName = "@PageSize";
                paramPageSize.Value = pageSize;
                cmd.Parameters.Add(paramPageSize);

                var paramQ = cmd.CreateParameter();
                paramQ.ParameterName = "@Query";
                paramQ.Value = (object?)q ?? DBNull.Value;
                cmd.Parameters.Add(paramQ);

                if (conn.State != ConnectionState.Open) conn.Open();
                using var rdr = cmd.ExecuteReader();
                while (rdr.Read())
                {
                    list.Add(BookMapper.Map(rdr));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in GetBooks", ex);
                throw;
            }

            return list;
        }

        public Book? GetBookById(int bookId)
        {
            try
            {
                using var conn = _connectionFactory.CreateConnection();
                using var cmd = conn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = StoredProcNames.SpGetBookById;

                var p = cmd.CreateParameter();
                p.ParameterName = "@BookId";
                p.Value = bookId;
                cmd.Parameters.Add(p);

                if (conn.State != ConnectionState.Open) conn.Open();
                using var rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    return BookMapper.Map(rdr);
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetBookById ({bookId})", ex);
                throw;
            }
        }

        public int AddBook(Book book)
        {
            try
            {
                using var conn = _connectionFactory.CreateConnection();
                using var cmd = (SqlCommand)conn.CreateCommand(); // cast to SqlCommand to use ReturnValue easily
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = StoredProcNames.SpAddBook;

                cmd.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 250) { Value = book.Title });
                cmd.Parameters.Add(new SqlParameter("@Author", SqlDbType.NVarChar, 150) { Value = book.Author });
                cmd.Parameters.Add(new SqlParameter("@ISBN", SqlDbType.NVarChar, 50) { Value = (object?)book.ISBN ?? DBNull.Value });
                cmd.Parameters.Add(new SqlParameter("@Price", SqlDbType.Decimal) { Value = book.Price, Precision = 18, Scale = 2 });
                cmd.Parameters.Add(new SqlParameter("@StockQty", SqlDbType.Int) { Value = book.StockQty });
                cmd.Parameters.Add(new SqlParameter("@Description", SqlDbType.NVarChar, -1) { Value = (object?)book.Description ?? DBNull.Value });

                // If the stored proc returns SCOPE_IDENTITY() as NewBookId, capture it
                var outParam = new SqlParameter("@NewBookId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(outParam);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();

                var newId = outParam.Value != DBNull.Value ? Convert.ToInt32(outParam.Value) : 0;
                return newId;
            }
            catch (Exception ex)
            {
                _logger.LogError("Error in AddBook", ex);
                throw;
            }
        }

        public void UpdateBook(Book book)
        {
            try
            {
                using var conn = _connectionFactory.CreateConnection();
                using var cmd = conn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = StoredProcNames.SpUpdateBook;

                var pId = cmd.CreateParameter();
                pId.ParameterName = "@BookId";
                pId.Value = book.BookId;
                cmd.Parameters.Add(pId);

                var pTitle = cmd.CreateParameter();
                pTitle.ParameterName = "@Title";
                pTitle.Value = book.Title;
                cmd.Parameters.Add(pTitle);

                var pAuthor = cmd.CreateParameter();
                pAuthor.ParameterName = "@Author";
                pAuthor.Value = book.Author;
                cmd.Parameters.Add(pAuthor);

                var pISBN = cmd.CreateParameter();
                pISBN.ParameterName = "@ISBN";
                pISBN.Value = (object?)book.ISBN ?? DBNull.Value;
                cmd.Parameters.Add(pISBN);

                var pPrice = cmd.CreateParameter();
                pPrice.ParameterName = "@Price";
                pPrice.Value = book.Price;
                cmd.Parameters.Add(pPrice);

                var pQty = cmd.CreateParameter();
                pQty.ParameterName = "@StockQty";
                pQty.Value = book.StockQty;
                cmd.Parameters.Add(pQty);

                var pDesc = cmd.CreateParameter();
                pDesc.ParameterName = "@Description";
                pDesc.Value = (object?)book.Description ?? DBNull.Value;
                cmd.Parameters.Add(pDesc);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in UpdateBook ({book.BookId})", ex);
                throw;
            }
        }

        public void DeleteBook(int bookId)
        {
            try
            {
                using var conn = _connectionFactory.CreateConnection();
                using var cmd = conn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = StoredProcNames.SpDeleteBook;

                var p = cmd.CreateParameter();
                p.ParameterName = "@BookId";
                p.Value = bookId;
                cmd.Parameters.Add(p);

                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in DeleteBook ({bookId})", ex);
                throw;
            }
        }
    }
}
