using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly IMapper _mapper;
        public ProductService(ApplicationDbContext dbContext,IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }

        public List<Product> Get()
        {
            return _dbContext.Set<Product>().ToList();
        }

        public ProductDto GetProductDtoById(int id)
        {
            var product = _dbContext.Set<Product>()
                .Include(p => p.Categories)
                .First(p => p.Id == id);

            return _mapper.Map<ProductDto>(product);


            //    new ProductDto
            // {
            //    Id = product.Id,
            //  Name = product.Name,
            // Description = product.Description,
            // Price = product.Price,
            // Rate = product.Rate,
            // CommentCount = product.CommentCount,
            // Stock = product.Stock,
            // Categories = [.. product.Categories.Select(c => new CategoryDto { Id = c.Id, Description = c.Description, Name = c.Name})]
        }


        public void Add(Product product)
        {
            _dbContext.Set<Product>().Add(product);
            _dbContext.SaveChanges();
        }

        public bool Update(Product product)
        {
            var existingProduct = _dbContext.Set<Product>().Find(product.Id);
            if (existingProduct == null) return false;

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;
            existingProduct.Description = product.Description;
            existingProduct.Rate = product.Rate;
            existingProduct.CommentCount = product.CommentCount;

            _dbContext.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var product = _dbContext.Set<Product>().Find(id);
            if (product == null) return false;

            _dbContext.Set<Product>().Remove(product);
            _dbContext.SaveChanges();
            return true;
        }

        public void AddCategory(int productId, int categoryId)
        {
            var product = _dbContext.Set<Product>().Find(productId);
            var category = _dbContext.Set<Category>().Find(categoryId);

            if (category == null || product == null)
                return;

            if (!product.Categories.Contains(category))
                product.Categories.Add(category);

            if (!category.Products.Contains(product))
                category.Products.Add(product);
            //product.Categories.Add(category);
            //category.Products.Add(product);
            _dbContext.Entry(product).State = EntityState.Modified;
            _dbContext.Entry(category).State = EntityState.Modified;

            _dbContext.SaveChanges();


        }

       
    }
}
