

using Microsoft.EntityFrameworkCore;
using TeFlamurat.Models;

namespace TeFlamurat.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options ) : base (options)
        {
            
        }
        public DbSet<Categorie> categories { get; set; }
        public DbSet<Item> items { get; set; }

        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }

    }
}
