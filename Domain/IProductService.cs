using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public interface IProductService
    {
        List<Product> Get();
        ProductDto GetProductDtoById(int id);
        void Add(Product product);
        bool Update(Product product);
        bool Delete(int id);
     

        void AddCategory(int productId, int categoryId);
        

    }
}
