
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryAppPerfect.Data;
using LibraryAppPerfect.Models;

namespace LibraryAppPerfect.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;
        public BooksController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index(string search)
        {
            var books = _context.Books.Include(b=>b.Author).Include(b=>b.Category).AsQueryable();
            if(!string.IsNullOrEmpty(search))
                books = books.Where(b=>b.Title.Contains(search));
            return View(await books.ToListAsync());
        }

        public IActionResult Create()
        {
            ViewBag.Authors = _context.Authors.ToList();
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Book book)
        {
            if(ModelState.IsValid)
            {
                _context.Add(book);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(book);
        }
    }
}
