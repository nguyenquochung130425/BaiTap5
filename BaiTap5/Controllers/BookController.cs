using BaiTap5.Data;
using BaiTap5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BaiTap5.Controllers
{
    public class BookController : Controller
    {
        private readonly BookContext _context;

        public BookController(BookContext context)
        {
            _context = context;
        }

        // DANH SÁCH SÁCH
        public IActionResult Index()
        {
            var books = _context.Books
                .Include(b => b.Category)
                .ToList();

            return View(books);
        }

        // CHI TIẾT
        public IActionResult Details(int id)
        {
            var book = _context.Books
                .Include(b => b.Category)
                .FirstOrDefault(b => b.Id == id);

            return View(book);
        }

        // CREATE GET
        public IActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name");
            return View();
        }

        // CREATE POST
        [HttpPost]
        public IActionResult Create(Book book)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }
            }

            if (ModelState.IsValid)
            {
                _context.Books.Add(book);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);
            return View(book);
        }

        // EDIT GET
        public IActionResult Edit(int id)
        {
            var book = _context.Books.Find(id);

            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);

            return View(book);
        }

        // EDIT POST
        [HttpPost]
        public IActionResult Edit(Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Books.Update(book);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CategoryId = new SelectList(_context.Categories, "Id", "Name", book.CategoryId);

            return View(book);
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            var book = _context.Books.Find(id);

            _context.Books.Remove(book);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}