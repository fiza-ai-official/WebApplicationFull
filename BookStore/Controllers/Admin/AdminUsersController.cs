using BookStore.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Admin")]
public class AdminUsersController : Controller
{
    private readonly AppDbContext _db;

    public AdminUsersController(AppDbContext db)
    {
        _db = db;
    }

    // USERS LIST
    public async Task<IActionResult> Index()
    {
        var users = await _db.Users
            .Include(u => u.Role)
            .ToListAsync();

        return View(users);
    }

    // USER ORDER HISTORY
    public async Task<IActionResult> Orders(int id)
    {
        var user = await _db.Users
            .FirstOrDefaultAsync(u => u.Id == id);

        if (user == null) return NotFound();

        ViewBag.UserName = user.Name;

        var orders = await _db.Orders
            .Where(o => o.UserId == id)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return View(orders);
    }
}
