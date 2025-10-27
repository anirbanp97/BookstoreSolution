using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.Models.DTOs
{
    /// <summary>
    /// DTO used when creating a new book (from API request).
    /// DataAnnotations are optional and useful for model validation in API/MVC.
    /// </summary>
    public class CreateBookDto
    {
        [Required]
        [StringLength(250)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Author { get; set; } = string.Empty;

        [StringLength(50)]
        public string? ISBN { get; set; }

        [Range(0, 1000000)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int StockQty { get; set; }

        public string? Description { get; set; }
    }
}
