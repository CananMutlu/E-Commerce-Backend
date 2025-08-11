using Microsoft.AspNetCore.Mvc;
using Domain;
using Infrastructure;
namespace Ecommerce.Controllers
{




    [ApiController]
    [Route("api/[controller]/[action]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var result = _categoryService.Get();
            if (result == null || result.Count == 0)
                return NotFound(ApiResponse<List<Category>>.FailResponse("Hiç kategori bulunamadı."));

            return Ok(ApiResponse<List<Category>>.SuccessResponse(result));
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = _categoryService.GetId(id);
            if (result == null)
                return NotFound(ApiResponse<Category>.FailResponse("Kategori bulunamadı."));

            return Ok(ApiResponse<Category>.SuccessResponse(result));
        }

        [HttpPost("GetCategoryDtoById")]
        public IActionResult GetCategoryDtoById(int id)
        {
            var result = _categoryService.GetCategoryDtoById(id);
            if (result == null)
                return NotFound(ApiResponse<CategoryDto>.FailResponse("Kategori DTO bulunamadı."));

            return Ok(ApiResponse<CategoryDto>.SuccessResponse(result));
        }

        [HttpPost]
        public IActionResult Add([FromBody] Category category)
        {
            if (category == null || string.IsNullOrWhiteSpace(category.Name))
                return BadRequest(ApiResponse<string>.FailResponse("Kategori adı boş olamaz."));

            _categoryService.Add(category);
            return Ok(ApiResponse<string>.SuccessResponse("Kategori başarıyla eklendi."));
        }

        [HttpPut]
        public IActionResult Update([FromBody] Category category)
        {
            if (category == null || category.Id <= 0)
                return BadRequest(ApiResponse<string>.FailResponse("Geçerli bir kategori gönderilmedi."));

            var success = _categoryService.Update(category);
            if (!success)
                return BadRequest(ApiResponse<string>.FailResponse("Kategori güncellenemedi."));

            return Ok(ApiResponse<string>.SuccessResponse("Kategori güncellendi."));
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var success = _categoryService.Delete(id);
            if (!success)
                return BadRequest(ApiResponse<string>.FailResponse("Kategori silinemedi."));

            return Ok(ApiResponse<string>.SuccessResponse("Kategori silindi."));
        }

        [HttpPost(Name = "AddProductToCategory")]
        public IActionResult AddProductToCategory(int productId, int categoryId)
        {
            if (productId <= 0 || categoryId <= 0)
                return BadRequest(ApiResponse<string>.FailResponse("Geçerli ürün ya da kategori ID girilmedi."));

            _categoryService.AddProduct(productId, categoryId);
            return Ok(ApiResponse<string>.SuccessResponse("Ürün kategoriye eklendi."));
        }
    }
}
     
  