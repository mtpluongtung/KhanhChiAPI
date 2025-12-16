using Microsoft.EntityFrameworkCore;
using Models;

namespace KhanhChiAPI.Data
{
    public class BookContext : DbContext
    {
        public BookContext(DbContextOptions<BookContext> options)
            : base(options) { }

        public DbSet<Book> Books { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "C# Basic", Author = "Microsoft", Price = 100, PublishedYear = 2020 },
                new Book { Id = 2, Title = "ASP.NET Core", Author = "MS", Price = 150, PublishedYear = 2021 },
                new Book { Id = 3, Title = "EF Core", Author = "DotNet", Price = 200, PublishedYear = 2022 }
            );
        }
    }
}
