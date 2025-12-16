using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

[Authorize]
public class CheckoutController : Controller
{
    private readonly AppDbContext _db;

    public CheckoutController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(new Order());
    }

    [HttpPost]
    public IActionResult Invoice(Order order)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // get cart items
        var cartItems = _db.CartItems
            .Include(c => c.Book)
            .Where(c => c.UserId == userId)
            .ToList();

        if (!cartItems.Any())
        {
            ModelState.AddModelError("", "Cart is empty");
            return View("Index", order);
        }

        // calculate totals
        order.UserId = userId;
        order.OrderDate = DateTime.Now;

        order.SubTotal = cartItems.Sum(c => c.Book!.Price * c.Quantity);
        order.Tax = Math.Round(order.SubTotal * 0.18m, 2);
        order.Shipping = 250;
        order.Total = order.SubTotal + order.Tax + order.Shipping;

        _db.Orders.Add(order);
        _db.SaveChanges();

        // save order items
        foreach (var item in cartItems)
        {
            _db.OrderItems.Add(new OrderItem
            {
                OrderId = order.Id,
                BookId = item.BookId,
                Quantity = item.Quantity,
                Price = item.Book!.Price
            });
        }

        // clear cart
        _db.CartItems.RemoveRange(cartItems);
        _db.SaveChanges();

        // load full order for invoice
        var fullOrder = _db.Orders
            .Include(o => o.OrderItems!)
            .ThenInclude(oi => oi.Book)
            .First(o => o.Id == order.Id);

        return View(fullOrder);
    }
    [HttpGet]
    public IActionResult Invoice(int id)
    {
        var order = _db.Orders
            .Include(o => o.OrderItems!)
            .ThenInclude(oi => oi.Book)
            .FirstOrDefault(o => o.Id == id);

        if (order == null)
            return NotFound();

        return View(order);
    }

}
