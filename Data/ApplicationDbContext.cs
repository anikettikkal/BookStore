using BookStore.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
           DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {
        }
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    modelBuilder.Entity<Category>()
        //        .Property(c => c.Id)
        //        .ValueGeneratedNever();

        //    modelBuilder.Entity<Book>()
        //        .Property(b => b.Id)
        //        .ValueGeneratedNever();

        //    // Seed Categories
        //    modelBuilder.Entity<Category>().HasData(
        //        new Category { Id = 1, Name = "Programming" },
        //        new Category { Id = 2, Name = "Databases" },
        //        new Category { Id = 3, Name = "Design" }
        //    );

        //    // Seed Books
        //    var books = new List<Book>();
        //    for (int i = 1; i <= 100; i++)
        //    {
        //        books.Add(new Book
        //        {
        //            Id = i,
        //            Title = $"Book {i}",
        //            Author = $"Author {i}",
        //            Price = 100 + i,
        //            Description = $"Description for book {i}",
        //            CategoryId = (i % 3) + 1 // valid FK
        //        });
        //    }
        //    modelBuilder.Entity<Book>().HasData(books);
        //}


        public DbSet<Book> Books
        {
            get;
            set;
        }

        public DbSet<Category> Categories
        {
            get;
            set;
        }
    }
}
