using Microsoft.EntityFrameworkCore;

namespace BooksAPI_Microservice_DAY_25.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Book> Books { get; set; }

    }
}
