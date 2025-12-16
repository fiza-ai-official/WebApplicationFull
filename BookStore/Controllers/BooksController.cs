using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class BooksController : Controller
{
    private readonly AppDbContext _context;

    public BooksController(AppDbContext context)
    {
        _context = context;
    }

    // ============================
    // LIST BOOKS + SEARCH + FILTER
    // ============================
    public IActionResult Index(string search, int? categoryId)
    {
        var books = _context.Books.Include(b => b.Category).AsQueryable();

        if (!string.IsNullOrEmpty(search))
            books = books.Where(b => b.Title.Contains(search));

        if (categoryId != null)
            books = books.Where(b => b.CategoryId == categoryId);

        ViewBag.Categories = _context.Categories.ToList();
        return View(books.ToList());
    }

    // ===========
    // BOOK DETAIL
    // ===========
    public IActionResult Details(int id)
    {
        var book = _context.Books
            .Include(b => b.Category)
            .FirstOrDefault(b => b.Id == id);

        if (book == null)
            return NotFound();

        return View(book);
    }

    // ===========
    // CREATE BOOK
    // ===========
    public IActionResult Create()
    {
        ViewBag.Categories = _context.Categories.ToList();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Book book)
    {
        if (ModelState.IsValid)
        {
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction("Dashboard", "Admin");

        }

        ViewBag.Categories = _context.Categories.ToList();
        return View(book);
    }

    // ===========
    // EDIT BOOK
    // ===========
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _context.Books.FindAsync(id);
        ViewBag.Categories = _context.Categories.ToList();
        return View(book);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Book book)
    {
        _context.Books.Update(book);
        await _context.SaveChangesAsync();
        return RedirectToAction("Dashboard", "Admin");

    }

    // ===========
    // DELETE
    // ===========
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _context.Books.FindAsync(id);

        if (book == null)
            return NotFound();

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return RedirectToAction("Dashboard", "Admin");

    }
    public IActionResult CategoryList()
    {
        return View(_context.Categories.ToList());
    }

    public IActionResult ByCategory(int id)
    {
        return View("Index", _context.Books.Where(b => b.CategoryId == id).ToList());
    }



}
