using EntityFrameworkHomework.Data.Modules;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkHomework.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost;Database=EntityFrameworkHomework;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
