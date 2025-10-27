using Bookstore.BLL.Interfaces;
using Bookstore.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _svc;

        public BooksController(IBookService svc)
        {
            _svc = svc;
        }

        [HttpGet]
        public IActionResult Get([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? q = null)
        {
            var books = _svc.GetBooks(page, pageSize, q);
            return Ok(books);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var book = _svc.GetBookById(id);
            if (book == null) return NotFound();
            return Ok(book);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Book book)
        {
            if (book == null) return BadRequest("Book data required.");
            var newId = _svc.CreateBook(book);
            return CreatedAtAction(nameof(GetById), new { id = newId }, new { BookId = newId });
        }

        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] Book book)
        {
            if (book == null || id != book.BookId) return BadRequest();
            _svc.UpdateBook(book);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            _svc.DeleteBook(id);
            return NoContent();
        }
    }
}
