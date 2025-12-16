using BookStore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;


[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly AppDbContext _db;
    public AdminController(AppDbContext db) { _db = db; }

    public async Task<IActionResult> Dashboard()
    {
        var booksCount = await _db.Books.CountAsync();
        var usersCount = await _db.Users.CountAsync();
        var categoriesCount = await _db.Categories.CountAsync();
        var recentBooks = await _db.Books.OrderByDescending(b => b.Id).Take(6).ToListAsync();

        ViewBag.BooksCount = booksCount;
        ViewBag.UsersCount = usersCount;
        ViewBag.CategoriesCount = categoriesCount;
        return View(recentBooks);
    }
    public async Task<IActionResult> Users()
    {
        var users = await _db.Users
            .OrderByDescending(u => u.Id)
            .ToListAsync();

        return View(users);
    }


}