using EcommerceApi.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Xml.Linq;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace EcommerceApi.Database

{
    public class ECommerceDb : DbContext
    {
        public ECommerceDb(DbContextOptions<ECommerceDb> options) :base(options){ }

        public DbSet<Users> users  { get; set; }

        public DbSet<AdminEmails> adminEmails { get; set; }

        public DbSet<Products> products { get; set; }
        public DbSet<Category> category { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> cartItems { get; set; }
        public DbSet<Order> order { get; set; }
        public DbSet<OrderItem> orderItems { get; set; }
        public DbSet<Payment> payment { get; set; }
        public DbSet<Review> review { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cart>()
                .HasOne(c => c.users)
                .WithMany()
                .HasForeignKey(c => c.userid);

            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.Productid);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Users)
                .WithMany()
                .HasForeignKey(o => o.Userid);

            
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId);


            modelBuilder.Entity<Review>()
                .HasOne(r => r.user)
                .WithMany()
                .HasForeignKey(r => r.UserId);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.product)
                .WithMany()
                .HasForeignKey(r => r.ProductId);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTime) ||
                        property.ClrType == typeof(DateTime?))
                    {
                        property.SetValueConverter(
                            new Microsoft.EntityFrameworkCore.Storage.ValueConversion
                            .ValueConverter<DateTime, DateTime>(
                                v => v,
                                v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
                            ));
                    }
                }
            }
        }
        
    }
}
