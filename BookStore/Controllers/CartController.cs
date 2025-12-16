using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

public class CartController : Controller
{
    private readonly AppDbContext _db;

    public CartController(AppDbContext db)
    {
        _db = db;
    }

    private int GetUserId()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(id, out int uid) ? uid : 0;
    }

    public IActionResult Index()
    {
        var userId = GetUserId();

        var cart = _db.CartItems
            .Include(c => c.Book)
            .Where(c => c.UserId == userId)
            .ToList();

        return View(cart);
    }

    public IActionResult Add(int id)
    {
        var userId = GetUserId();
        if (userId == 0)
            return RedirectToAction("Login", "Account");  // <-- FIX

        var cartItem = _db.CartItems
            .FirstOrDefault(c => c.BookId == id && c.UserId == userId);

        if (cartItem == null)
        {
            _db.CartItems.Add(new CartItem
            {
                BookId = id,
                UserId = userId,
                Quantity = 1
            });
        }
        else
        {
            cartItem.Quantity += 1;
        }

        _db.SaveChanges();
        return RedirectToAction("Index");
    }


    public IActionResult Remove(int id)
    {
        var cartItem = _db.CartItems.Find(id);
        if (cartItem != null)
        {
            _db.CartItems.Remove(cartItem);
            _db.SaveChanges();
        }

        return RedirectToAction("Index");
    }
    [HttpPost]
    public IActionResult ChangeQuantity(int id, int quantity)
    {
        var item = _db.CartItems
                      .Include(c => c.Book)
                      .FirstOrDefault(c => c.Id == id);

        if (item == null)
            return RedirectToAction("Index");

        if (quantity < 1)
            quantity = 1;

        item.Quantity = quantity;

        _db.SaveChanges();

        return RedirectToAction("Index");
    }

}
