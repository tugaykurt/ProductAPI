using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProductsAPI.Models;

namespace ProductsAPI.Data
{
    public class ProductContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public ProductContext(DbContextOptions<ProductContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aşağıdaki HasData() metodu database'de buradaki datalar var mı? yok mu? kontrol eder. Yoksa buradaki dataları proje her ayağa kalktığında database'e aktarır. 

            modelBuilder.Entity<Product>().HasData(new Product { Id = 1, Name = "Porselen Tabak Seti", Price = 45000 , IsActive = true});
            modelBuilder.Entity<Product>().HasData(new Product { Id = 2, Name = "Çelik Tencere Seti", Price = 35000 , IsActive = true});
            modelBuilder.Entity<Product>().HasData(new Product { Id = 3, Name = "Çatal Bıçak Seti", Price = 25000 , IsActive = true});
            modelBuilder.Entity<Product>().HasData(new Product { Id = 4, Name = "Mutfak Robotu", Price = 23000 , IsActive = true});
            modelBuilder.Entity<Product>().HasData(new Product { Id = 5, Name = "Kahve Makinası", Price = 34000 , IsActive = true});
            modelBuilder.Entity<Product>().HasData(new Product { Id = 6, Name = "Teflon Tencere Seti", Price = 40000 , IsActive = true});
            modelBuilder.Entity<Product>().HasData(new Product { Id = 7, Name = "Air Fryer", Price = 15000 , IsActive = true});
        }

        public DbSet<Product> Products { get; set; }
    }
}
