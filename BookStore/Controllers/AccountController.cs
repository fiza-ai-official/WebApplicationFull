using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

public class AccountController : Controller
{
    private readonly AppDbContext _db;
    private readonly PasswordHasher<User> _hasher;

    public AccountController(AppDbContext db)
    {
        _db = db;
        _hasher = new PasswordHasher<User>();
    }

    public IActionResult Login() => View();
    public IActionResult Register() => View();

    [HttpPost]
    public IActionResult Register(User u)
    {
        if (!ModelState.IsValid)
            return View(u);

        u.RoleId = _db.Roles.First(r => r.RoleName == "User").Id;
        u.PasswordHash = _hasher.HashPassword(u, u.PasswordHash);

        _db.Users.Add(u);
        _db.SaveChanges();

        return RedirectToAction("Login");
    }

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ViewBag.Error = "Enter email and password.";
            return View();
        }

        // include Role so we can read RoleId/RoleName
        var user = _db.Users.Include(u => u.Role).FirstOrDefault(x => x.Email == email);

        if (user == null)
        {
            ViewBag.Error = "Invalid email or password";   // don't leak which one
                                                           // for local debug only: ViewBag.Debug = "user==null";
            return View();
        }

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);

        if (result == PasswordVerificationResult.Failed)
        {
            ViewBag.Error = "Invalid email or password";
            // for local debug only: ViewBag.Debug = "hash failed: " + user.PasswordHash;
            return View();
        }

        // create claims (IMPORTANT: include NameIdentifier)
        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Name),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role?.RoleName ?? "User"),
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
    };

        var identity = new ClaimsIdentity(claims, "cookie");
        await HttpContext.SignInAsync("cookie", new ClaimsPrincipal(identity));

        // redirect admin to dashboard
        if (user.RoleId == 1 || string.Equals(user.Role?.RoleName, "Admin", StringComparison.OrdinalIgnoreCase))
            return RedirectToAction("Dashboard", "Admin");

        return RedirectToAction("Index", "Home");
    }

    public IActionResult TestHash()
    {
        // find the admin row
        var user = _db.Users.FirstOrDefault(u => u.Email == "admin@example.com");
        if (user == null) return Content("no admin user found");

        var ok = _hasher.VerifyHashedPassword(user, user.PasswordHash, "admin123");
        return Content($"verify result = {ok}. StoredHash = {user.PasswordHash}");
    }
    public IActionResult GenerateAdminHash()
    {
        var user = new User
        {
            Name = "Admin",
            Email = "admin@example.com",
            PasswordHash = "",   // temporary – required by model
            RoleId = 1           // admin role
        };

        var hasher = new PasswordHasher<User>();
        var hash = hasher.HashPassword(user, "admin123");

        return Content(hash);

       

    }


    [HttpGet]
    public IActionResult Profile()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (userIdClaim == null)
            return RedirectToAction("Login");

        int userId = int.Parse(userIdClaim);

        var user = _db.Users.FirstOrDefault(u => u.Id == userId);
        if (user == null)
            return RedirectToAction("Login");

        var orders = _db.Orders
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToList();

        var vm = new ProfileViewModel
        {
            User = user,
            Orders = orders
        };

        return View(vm);
    }

    public IActionResult Logout()
    {
        HttpContext.SignOutAsync("cookie");
        return RedirectToAction("Index", "Home");
    }
}
