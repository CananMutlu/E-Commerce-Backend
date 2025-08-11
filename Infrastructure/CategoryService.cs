using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public class CategoryService : ICategoryService
    {
        private readonly ApplicationDbContext _dbContext;

        public CategoryService(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Category> Get()
        {
            return _dbContext.Set<Category>().ToList();
        }

        public Category? GetId(int id)
        {
            return _dbContext.Set<Category>().Find(id);
        }
        public CategoryDto GetCategoryDtoById(int id)
        {
            var category = _dbContext.Set<Category>()
                .Include(c => c.Products)
                .First(c => c.Id == id);

            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Products = category.Products.Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price
                }).ToList()
            };
        }


        public void Add(Category category)
        {
            _dbContext.Set<Category>().Add(category);
            _dbContext.SaveChanges();
        }

        public void AddProduct(int productId, int categoryId)
        {
            var category = _dbContext.Set<Category>().Find(categoryId);
            var product = _dbContext.Set<Product>().Find(productId);

            if (product == null || category == null)
                throw new Exception();

            if (!product.Categories.Contains(category))
                product.Categories.Add(category);

            if (!category.Products.Contains(product))
                category.Products.Add(product);

            _dbContext.Entry(category).State = EntityState.Modified;
            _dbContext.Entry(product).State = EntityState.Modified;

            _dbContext.SaveChanges();


        }
        public bool Update(Category category)
        {
            var existingCategory = _dbContext.Set<Category>().Find(category.Id);
            if (existingCategory == null)
                return false;

            existingCategory.Name = category.Name;
            existingCategory.Description = category.Description;
            _dbContext.Entry(existingCategory).State = EntityState.Modified;
            _dbContext.SaveChanges();
            return true;
        }



        public bool Delete(int id)
        {
            var category = _dbContext.Set<Category>().Find(id);
            if (category == null)
                return false;

            _dbContext.Set<Category>().Remove(category);
            _dbContext.SaveChanges();
            return true;
        }
    }
}
