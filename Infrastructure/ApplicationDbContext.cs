using Domain;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Infrastructure
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            //        modelBuilder.Entity<ProductCategory>()
            //.HasKey(bc => new { bc.ProductId, bc.CategoryId });

            //        modelBuilder.Entity<ProductCategory>()
            //            .HasOne(bc => bc.Product)
            //            .WithMany(b => b.ProductCategories)
            //            .HasForeignKey(bc => bc.ProductId);

            //        modelBuilder.Entity<ProductCategory>()
            //            .HasOne(bc => bc.Category)
            //            .WithMany(c => c.ProductCategories)
            //            .HasForeignKey(bc => bc.CategoryId);

            modelBuilder.Entity<Product>()
               .HasMany(e => e.Categories)
               .WithMany(e => e.Products)
               .UsingEntity(
                   "ProductCategory",
                j => j.HasKey("ProductsId", "CategoriesId"));

            // --- SEED KATEGORİLER ---
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Elektronik", Description = "Elektronik ürünler" },
                new Category { Id = 2, Name = "Giyim", Description = "Giyim ürünleri" },
                new Category { Id = 3, Name = "Aksesuar", Description = "Takı ve aksesuarlar" },
                new Category { Id = 4, Name = "Oyun", Description = "Oyun ve oyuncaklar" }
            );

            // --- SEED ÜRÜNLER ---
            modelBuilder.Entity<Product>().HasData(
                new Product
                {
                    Id = 10,
                    Name = "Kahve Makinesi",
                    Description = "Otomatik kahve makinesi",
                    Price = 2500,
                    Rate = 5,
                    CommentCount = 12,
                    Stock = 15
                },
                new Product
                {
                    Id = 20,
                    Name = "Elbise",
                    Description = "Kadın yazlık elbise",
                    Price = 500,
                    Rate = 4,
                    CommentCount = 8,
                    Stock = 25
                },
                new Product
                {
                    Id = 30,
                    Name = "Saat",
                    Description = "Klasik kol saati",
                    Price = 1500,
                    Rate = 5,
                    CommentCount = 20,
                    Stock = 10
                },
                new Product
                {
                    Id = 40,
                    Name = "Monopoly",
                    Description = "Klasik masa oyunu",
                    Price = 350,
                    Rate = 5,
                    CommentCount = 5,
                    Stock = 50
                }
            );

            // --- ÜRÜN-KATEGORİ İLİŞKİLERİ ---
            modelBuilder.Entity("ProductCategory").HasData(
                new { ProductsId = 10, CategoriesId = 10 }, // Kahve Makinesi - Elektronik
                new { ProductsId = 20, CategoriesId = 20 }, // Elbise - Giyim
                new { ProductsId = 30, CategoriesId = 30 }, // Saat - Aksesuar
                new { ProductsId = 40, CategoriesId = 40 }  // Monopoly - Oyun
            );

        }
    }
}
