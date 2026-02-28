using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentDirectoryApp.Models;

namespace StudentDirectoryApp.Data
{
    // public class ApplicationDbContext :DbContext
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public required DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().HasData(
                new Student { Id = 1, Name = "Alice Smith", Email = "alice@example.com", PhoneNumber = "09123456789"},
                new Student { Id = 2, Name = "Bob Johnson", Email = "bob@example.com", PhoneNumber = "09987654321"},
                new Student { Id = 3, Name = "Carol Davis", Email = "carol@example.com", PhoneNumber = "09567812345" }
            );
        }
    }
}
