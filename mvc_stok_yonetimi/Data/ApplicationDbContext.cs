using Microsoft.EntityFrameworkCore;
using mvc_stok_yonetimi.Models;

namespace mvc_stok_yonetimi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
}

