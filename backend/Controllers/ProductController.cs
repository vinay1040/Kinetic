using backend.DTOs.Common;
using backend.DTOs.Products;
using backend.Models.Products;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/Product")]
public class ProductController : ControllerBase
{
    private readonly ProductServices _productService;

    public ProductController(ProductServices productService)
    {
        _productService = productService;
    }
    [HttpGet("GetAll")]
    public async Task<ApiResponse<PaginationResponse>> GetProducts(
    [FromQuery] ProductPaginationRequest request)
    {
        return await _productService.GetProducts(request);
    }

    [HttpGet("categories")]
    public async Task<ApiResponse<List<CategoryResponce>>> GetCategories()
    {
        return await _productService.GetCategories();
    }

    [HttpGet("GetById/{id}")]
    public async Task<ApiResponse<ProductResponse>> GetProductById(string id)
    {
        return await _productService.GetProductById(id);
    }

    [HttpPost("save")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public async Task<ApiResponse<ProductResponse>> SaveProduct(
        [FromBody] SaveProductRequest request)
    {
        return await _productService.SaveProduct(request);
    }

    [HttpPost("delete/{id}")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public async Task<ApiResponse<bool>> DeleteProduct([FromRoute] string id)
    {
        return await _productService.DeleteProduct(id);
    }
}