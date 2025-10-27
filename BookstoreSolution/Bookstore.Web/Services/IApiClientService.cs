using System.Collections.Generic;
using System.Threading.Tasks;
using Bookstore.Models.DTOs;

namespace Bookstore.Web.Services
{
    public interface IApiClientService
    {
        Task<IEnumerable<BookDto>> GetBooksAsync(int page = 1, int pageSize = 20, string? q = null);
        Task<BookDto?> GetBookByIdAsync(int id);
    }
}
