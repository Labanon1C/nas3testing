using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Book> Books { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
               .Property(e => e.CreatedOnutc)
               .HasDefaultValueSql("CURRENT_TIMESTAMP()");

            modelBuilder.Entity<Book>()
                .Property(e => e.UpdatedOnUtc)
                .ValueGeneratedOnAddOrUpdate()
                .HasDefaultValueSql("CURRENT_TIMESTAMP()");
        }
    }
}
