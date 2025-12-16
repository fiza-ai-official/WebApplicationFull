using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Admin")]
public class AdminBooksController : Controller
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public AdminBooksController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _db.Books.Include(b => b.Category).ToListAsync();
        return View(books);
    }

    public IActionResult Create()
    {
        ViewBag.Categories = _db.Categories.ToList();
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Book book, IFormFile? ImageFile)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = _db.Categories.ToList();
            return View(book);
        }

        if (ImageFile != null)
        {
            string uploads = Path.Combine(_env.WebRootPath, "uploads/books");
            Directory.CreateDirectory(uploads); // ✅ important

            string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
            string path = Path.Combine(uploads, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await ImageFile.CopyToAsync(stream);

            book.ImageUrl = "/uploads/books/" + fileName;
        }

        _db.Books.Add(book);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null) return NotFound();

        ViewBag.Categories = _db.Categories.ToList();
        return View(book);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Book book, IFormFile? ImageFile)
    {
        var dbBook = await _db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == book.Id);
        if (dbBook == null) return NotFound();

        if (ImageFile != null)
        {
            string uploads = Path.Combine(_env.WebRootPath, "uploads/books");
            Directory.CreateDirectory(uploads);

            string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
            string path = Path.Combine(uploads, fileName);

            using var stream = new FileStream(path, FileMode.Create);
            await ImageFile.CopyToAsync(stream);

            book.ImageUrl = "/uploads/books/" + fileName;
        }
        else
        {
            book.ImageUrl = dbBook.ImageUrl; // ✅ keep old image
        }

        _db.Books.Update(book);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null) return NotFound();

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
