using FoodMgmt.Domain.Entity;
using Microsoft.EntityFrameworkCore;

namespace FoodMgmt.Infrastructure.Context
{
    public class AppDBContext : DbContext
    {

        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options) 
        {

        }
        public DbSet<Brand> Brand { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<ProductImage>ProductImage { get; set; }


    }

}
