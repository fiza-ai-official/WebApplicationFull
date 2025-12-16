using BookStore.Data;
using BookStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// Cookie auth
builder.Services.AddAuthentication("cookie")
    .AddCookie("cookie", options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
    });

// ---------------------------
// DATABASE CONFIG (FIXED)
// ---------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// ---------------------------
// SEED ADMIN USER
// ---------------------------
//using (var scope = app.Services.CreateScope())
//{
//    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

//    if (!db.Users.Any(u => u.Email == "admin@example.com"))
//    {
//        var hasher = new PasswordHasher<User>();

//        var admin = new User
//        {
//            Name = "Admin",
//            Email = "admin@example.com",
//            RoleId = 1,
//            PasswordHash = "temp"
//        };

//        admin.PasswordHash = hasher.HashPassword(admin, "admin123");

//        db.Users.Add(admin);
//        db.SaveChanges();
//    }
//}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();


app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
