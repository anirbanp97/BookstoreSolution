using Bookstore.Models.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.DAL.Mappers
{
    /// <summary>
    /// Small mapper to convert IDataRecord/IDataReader rows to Book entity.
    /// </summary>
    public static class BookMapper
    {
        public static Book Map(IDataRecord record)
        {
            return new Book
            {
                BookId = record["BookId"] != DBNull.Value ? Convert.ToInt32(record["BookId"]) : 0,
                Title = record["Title"]?.ToString() ?? string.Empty,
                Author = record["Author"]?.ToString() ?? string.Empty,
                ISBN = record["ISBN"]?.ToString() ?? string.Empty,
                Price = record["Price"] != DBNull.Value ? Convert.ToDecimal(record["Price"]) : 0m,
                StockQty = record["StockQty"] != DBNull.Value ? Convert.ToInt32(record["StockQty"]) : 0,
                Description = record["Description"]?.ToString(),
                CreatedAt = record["CreatedAt"] != DBNull.Value ? Convert.ToDateTime(record["CreatedAt"]) : DateTime.UtcNow,
            };
        }
    }
}
