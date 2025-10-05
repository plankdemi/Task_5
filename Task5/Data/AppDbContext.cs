using Microsoft.EntityFrameworkCore;

using Task5.Models;

namespace Task5.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<User> Users { get; set; } = null!;
    }
}

