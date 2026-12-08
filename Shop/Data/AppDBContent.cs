using Microsoft.EntityFrameworkCore;
using Shop.Data.Sqlite;
using Shop.Data.Models;

namespace Shop.Data
{
    public class AppDBContent : DbContext
    {
        public AppDBContent(DbContextOptions<AppDBContent> options) : base(options)
        {
        }

        public DbSet<Painter> Painter { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<ShopPaintertItem> ShopPaintertItem { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<OrderDetail> OrderDetail { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var lowerU = typeof(SqliteFunctions).GetMethod(nameof(SqliteFunctions.LowerU));
            if (lowerU != null)
            {
                modelBuilder.HasDbFunction(lowerU).HasName("lower_u");
            }

            modelBuilder.Entity<OrderDetail>()
                .Property(d => d.quantity)
                .HasDefaultValue(1);
        }
    }
}
