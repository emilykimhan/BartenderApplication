using Microsoft.EntityFrameworkCore;
using BartenderApplication.Models;

namespace BartenderApplication.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Tables in the databases
        public DbSet<Menu> Menus { get; set; } // DbSet for Menu items
        public DbSet<Order> Orders { get; set; } // DbSet for Orders
        public DbSet<OrderItem> OrderItems { get; set; } // DbSet for OrderItems
    }
}