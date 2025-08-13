using DotNetDrinksWebUI.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DotNetDrinksWebUI.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        private DbContextOptionsBuilder<ApplicationDbContext> options;

        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public ApplicationDbContext(DbContextOptionsBuilder<ApplicationDbContext> options)
        {
            this.options = options;
        }
    }
}
