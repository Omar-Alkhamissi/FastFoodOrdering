using FastFoodAPI.Controllers;
using FastFoodAPI.DAL.DomainClasses;
using Microsoft.EntityFrameworkCore;
namespace FastFoodAPI.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public virtual DbSet<MenuItem>? MenuItems { get; set; }
        public virtual DbSet<Category>? Categories { get; set; }
        public DbSet<User>? Users { get; set; }
        public DbSet<Tray>? Trays { get; set; }
        public DbSet<TrayItem>? TrayItems { get; set; }
    }
}