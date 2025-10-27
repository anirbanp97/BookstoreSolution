using Bookstore.Models.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.Models.ViewModels
{
    /// <summary>
    /// ViewModel for the book listing page (Razor view).
    /// </summary>
    public class BookListViewModel
    {
        public IEnumerable<BookDto> Books { get; set; } = new List<BookDto>();
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public int TotalItems { get; set; } = 0;
        public string? SearchQuery { get; set; }
    }
}
