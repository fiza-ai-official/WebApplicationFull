using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BookStore.Data;

namespace BookStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        // HOME PAGE (featured books)
        public IActionResult Index()
        {
            var featuredBooks = _context.Books
                .Include(b => b.Category)
                .OrderByDescending(b => b.Id)  
                .Take(4)
                .ToList();

            return View(featuredBooks);
        }

        // SHOP PAGE (all books)
        public async Task<IActionResult> Shop()
        {
            var books = await _context.Books.Include(b => b.Category).ToListAsync();
            return View(books);
        }

        // BOOK DETAILS PAGE
        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books
                                     .Include(b => b.Category)
                                     .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
                return NotFound();

            return View(book);
        }
    }
}
