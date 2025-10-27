using Bookstore.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bookstore.Web.Controllers
{
    public class BookController : Controller
    {
        private readonly IApiClientService _api;
        public BookController(IApiClientService api) => _api = api;

        // GET /Book/Details/5
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0) return BadRequest();
            Bookstore.Models.DTOs.BookDto? model = null;
            try
            {
                model = await _api.GetBookByIdAsync(id);
            }
            catch
            {
                // ignore - view will fallback to client-side AJAX if necessary
            }

            return View(model);
        }
    }
}
