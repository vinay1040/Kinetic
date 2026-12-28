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

    // GET: api/product
    [HttpGet("GetAll")]
    public async Task<ActionResult<ApiResponse<PaginationResponse>>> GetProducts(
        [FromQuery] ProductPaginationRequest request)
    {
        var products = await _productService.GetProducts(request);

        return Ok(ApiResponse<PaginationResponse>.SuccessResponse(
            products,
            "Products retrieved successfully"
        ));
    }
    [HttpGet("categories")]
    public async Task<ActionResult<ApiResponse<List<CategoryResponce>>>> GetCategories()
    {
        var categories = await _productService.GetCategories();

        return Ok(ApiResponse<List<CategoryResponce>>.SuccessResponse(
            categories,
            "Categories retrieved successfully"
        ));
    }
    [HttpGet("GetById/{id}")]
    public async Task<ApiResponse<ProductResponse>> GetProductById(string id)
    {
        return await _productService.GetProductById(id);
    }
    [HttpPost("save")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public async Task<ActionResult<ApiResponse<ProductResponse>>> SaveProduct(
        [FromBody] SaveProductRequest request)
    {
        var result = await _productService.SaveProduct(request);

        if (result.Error == "Invalid product ID.")
        {
            return BadRequest(
                ApiResponse<ProductResponse>.FailureResponse(
                    "Invalid product ID"
                )
            );
        }

        if (result.Error == "Product not found.")
        {
            return NotFound(
                ApiResponse<ProductResponse>.FailureResponse(
                    "Product not found"
                )
            );
        }

        return Ok(
            ApiResponse<ProductResponse>.SuccessResponse(
                result.Product,
                "Product saved successfully"
            )
        );
    }
    [HttpPost("delete/{id}")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public async Task<ApiResponse<bool>> DeleteProduct([FromRoute] string id)
    {
        return await _productService.DeleteProduct(id);
    }
}