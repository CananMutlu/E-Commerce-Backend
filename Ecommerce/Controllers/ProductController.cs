using Microsoft.AspNetCore.Mvc;
using Domain;
using Infrastructure;
using AutoMapper;
using static System.Net.Mime.MediaTypeNames;
namespace Ecommerce.Controllers;
using Infrastructure.Mapping;
[ApiController]
[Route("api/[controller]/[action]")]
public class ProductController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly ILogger<ProductController> _logger;
    private readonly IMapper _mapper;

    public ProductController(IProductService productService, ILogger<ProductController> logger, IMapper mapper)
    {
        _productService = productService;
        _logger = logger;
        _mapper = mapper;
    }

    [HttpGet(Name = "GetProduct")]
    public IActionResult Get()
    {
        var products = _productService.Get();
        if (products == null || products.Count == 0)
            return NotFound(ApiResponse<List<ProductDto>>.FailResponse("Ürün bulunamadý."));

        var result = _mapper.Map<List<ProductDto>>(products);
        return Ok(ApiResponse<List<ProductDto>>.SuccessResponse(result));
    }

    [HttpGet("{id}", Name = "ByIdProduct")]
    public IActionResult GetById(int id)
    {
        if (id <= 0)
            return BadRequest(ApiResponse<string>.FailResponse("Geçersiz ürün ID."));

        var result = _productService.GetProductDtoById(id);
        if (result == null)
            return NotFound(ApiResponse<string>.FailResponse("Ürün bulunamadý."));

        return Ok(ApiResponse<ProductDto>.SuccessResponse(result));
    }

    [HttpPost(Name = "AddProduct")]
    public IActionResult Add([FromBody] Product product)
    {
        if (product == null || string.IsNullOrWhiteSpace(product.Name) || product.Price <= 0)
            return BadRequest(ApiResponse<string>.FailResponse("Geçersiz ürün bilgisi."));

        _productService.Add(product);
        return Ok(ApiResponse<string>.SuccessResponse("Ürün baþarýyla eklendi."));
    }

    [HttpPut(Name = "UpdateProduct")]
    public IActionResult Update([FromBody] Product product)
    {
        if (product == null || product.Id <= 0 || string.IsNullOrWhiteSpace(product.Name) || product.Price <= 0)
            return BadRequest(ApiResponse<string>.FailResponse("Güncelleme için geçersiz ürün bilgisi."));

        var updated = _productService.Update(product);
        if (!updated)
            return BadRequest(ApiResponse<string>.FailResponse("Ürün güncellenemedi."));

        return Ok(ApiResponse<string>.SuccessResponse("Ürün güncellendi."));
    }

    [HttpDelete("{id}", Name = "DeleteProduct")]
    public IActionResult Delete(int id)
    {
        if (id <= 0)
            return BadRequest(ApiResponse<string>.FailResponse("Geçersiz ürün ID."));

        var success = _productService.Delete(id);
        if (!success)
            return BadRequest(ApiResponse<string>.FailResponse("Ürün silinemedi."));

        return Ok(ApiResponse<string>.SuccessResponse("Ürün silindi."));
    }

    [HttpPost(Name = "AddCategoryToProduct")]
    public IActionResult AddCategoryToProduct(int productId, int categoryId)
    {
        if (productId <= 0 || categoryId <= 0)
            return BadRequest(ApiResponse<string>.FailResponse("Geçersiz ürün veya kategori ID."));

        var productExists = _productService.Get().Any(p => p.Id == productId);
        if (!productExists)
            return NotFound(ApiResponse<string>.FailResponse("Ürün bulunamadý."));

        _productService.AddCategory(productId, categoryId);
        return Ok(ApiResponse<string>.SuccessResponse("Kategori ürüne eklendi."));
    }




}

