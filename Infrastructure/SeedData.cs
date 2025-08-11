using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure
{
   public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            if (context.Categories.Any() || context.Products.Any())
                return; // Daha önce eklendiyse tekrar ekleme

            var category1 = new Category { Name = "Elektronik", Description = "Elektronik ürünler" };
            var category2 = new Category { Name = "Giyim", Description = "Giyim ürünleri" };

            var product1 = new Product { Name = "Laptop", Price = 15000,Description="Masaüstü Bilgisyar", Categories = new List<Category> { category1 } };
            var product2 = new Product { Name = "Tişört", Price = 250, Description="Sıfır Kol Tişört", Categories = new List<Category> { category2 } };

            context.Categories.AddRange(category1, category2);
            context.Products.AddRange(product1, product2);

            context.SaveChanges();
        }

    }
}
