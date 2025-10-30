using Microsoft.EntityFrameworkCore;
using KT.Models;

namespace KT.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) {}

        public DbSet<Product> Products { get; set; }

        // ✅ Thêm dữ liệu mẫu khi tạo database
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Name = "Bánh Mì Thịt",
                    Price = 15000,
                    Stock = 20,
                    Description = "Bánh mì kẹp thịt heo ngon miệng"
                },
                new Product
                {
                    Id = 2,
                    Name = "Coca Cola",
                    Price = 10000,
                    Stock = 50,
                    Description = "Thức uống có gas mát lạnh"
                },
                new Product
                {
                    Id = 3,
                    Name = "Khoai Tây Chiên",
                    Price = 20000,
                    Stock = 30,
                    Description = "Khoai tây chiên giòn rụm"
                }
            );
        }
    }
}
