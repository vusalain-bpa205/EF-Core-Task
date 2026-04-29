using LiquorShop.Models;
using Microsoft.EntityFrameworkCore;

namespace LiquorShop.Controllers.DAL.Context
{
    public class AppDbContext : DbContext
    {

      public AppDbContext(DbContextOptions options) : base(options)
        {
            
        }
        public DbSet<Product>Products { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
        }
    }

