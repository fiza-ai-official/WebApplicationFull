//using BookStore.Models;

//namespace BookStore.Data
//{
//    public static class SeedData
//    {
//        public static void Initialize(AppDbContext db)
//        {
//            if (!db.Roles.Any())
//            {
//                db.Roles.AddRange(
//                    new Role { RoleName = "Admin" },
//                    new Role { RoleName = "User" }
//                );
//            }

//            if (!db.Categories.Any())
//            {
//                db.Categories.AddRange(
//                    new Category { Name = "Fiction" },
//                    new Category { Name = "Science" },
//                    new Category { Name = "History" },
//                    new Category { Name = "Technology" },
//                    new Category { Name = "Fantasy" },
//                    new Category { Name = "Romance" }
//                );
//            }

//            if (!db.Books.Any())
//            {
//                db.Books.AddRange(
//                    new Book { Title = "The Silent Patient", Author = "Alex Michaelides", Price = 19, CategoryId = 1, ImageUrl = "/images/b1.jpg" },
//                    new Book { Title = "Atomic Habits", Author = "James Clear", Price = 25, CategoryId = 2, ImageUrl = "/images/b2.jpg" },
//                    new Book { Title = "Sapiens", Author = "Yuval Noah Harari", Price = 30, CategoryId = 3, ImageUrl = "/images/b3.jpg" },
//                    new Book { Title = "C# in Depth", Author = "Jon Skeet", Price = 45, CategoryId = 4, ImageUrl = "/images/b4.jpg" },
//                    new Book { Title = "Harry Potter", Author = "J.K. Rowling", Price = 29, CategoryId = 5, ImageUrl = "/images/b5.jpg" }
//                    // add more...
//                );
//            }

//            db.SaveChanges();
//        }
//    }
//}
namespace BookStore.Data
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext db)
        {
            // DISABLED SEEDING TO AVOID DUPLICATES
            return;
        }
    }
}
