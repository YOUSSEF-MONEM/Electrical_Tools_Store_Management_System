using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Infrastructure.EntitiesConfigurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Electrical_Tools_Store_Management_System.EF.Repository
{
    public class ElectricalToolsStoreDbContext : DbContext
    {
        public ElectricalToolsStoreDbContext(DbContextOptions<ElectricalToolsStoreDbContext> options) : base(options)
        {
            

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            new UserConfiguration().Configure(modelBuilder.Entity<User>());
            new UserRolesConfiguration().Configure(modelBuilder.Entity<UserRoles>());
            new RefreshTokenConfiguration().Configure(modelBuilder.Entity<RefreshToken>());
            new BrandConfiguration().Configure(modelBuilder.Entity<Brand>());
            new CategoryConfiguration().Configure(modelBuilder.Entity<Category>());
            new ProductConfiguration().Configure(modelBuilder.Entity<Product>());
            new ProductImageConfiguration().Configure(modelBuilder.Entity<ProductImage>());
            new CartConfiguration().Configure(modelBuilder.Entity<Cart>());
            new CartItemConfiguration().Configure(modelBuilder.Entity<CartItem>());
            new OrderConfiguration().Configure(modelBuilder.Entity<Order>());
            new OrderItemConfiguration().Configure(modelBuilder.Entity<OrderItem>());
            new InvoiceConfiguration().Configure(modelBuilder.Entity<Invoice>());

        }



        public DbSet<User> Users { get; set; }//
        public DbSet<UserRoles> UserRoles { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        public DbSet<Cart> Carts { get; set; }//
        public DbSet<CartItem> CartItems { get; set; }


        public DbSet<Order> Orders { get; set; }//
        public DbSet<OrderItem> OrderItems { get; set; }

        public DbSet<Invoice> Invoices { get; set; }








    }
}
