using Laboratory_11_2.Models;
using Microsoft.EntityFrameworkCore;

namespace Laboratory_11_2
{
    public class NorthwindContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost,1433;Database=Northwind;User Id=sa;Password=2oo6fed0R;TrustServerCertificate=True;");
        }
    }
}
