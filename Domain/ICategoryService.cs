using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
   
        public interface ICategoryService
        {
        List<Category> Get();
        Category? GetId(int id);
        void Add(Category category);
        bool Update(Category category);
        bool Delete(int id);
        CategoryDto GetCategoryDtoById(int id);
        void AddProduct(int categoryId, int productId);
    }

    
}
