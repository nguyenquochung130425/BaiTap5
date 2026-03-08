using BaiTap5.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaiTap5.Controllers
{
    public class HomeController : Controller
    {
        private readonly BookContext _context;

        public HomeController(BookContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var books = _context.Books
                .Include(b => b.Category)
                .ToList();

            ViewBag.Categories = _context.Categories
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    Count = _context.Books.Count(b => b.CategoryId == c.Id)
                }).ToList();

            return View(books);
        }

        public IActionResult Details(int id)
        {
            var book = _context.Books
                .Include(b => b.Category)
                .FirstOrDefault(b => b.Id == id);

            return View(book);
        }
    }
}