using backend.DTOs.Products;
using backend.Models.Products;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly ProductServices _productService;

    public ProductController(ProductServices productService)
    {
        _productService = productService;
    }

    // GET: api/product
    [HttpGet("GetAll")]
    public async Task<IActionResult> GetProducts(
        [FromQuery] ProductPaginationRequest request)
    {
        var products = await _productService.GetProducts(request);
        return Ok(products);
    }

    // GET: api/product/categories
    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
    {
        var categories = await _productService.GetCategories();
        return Ok(categories);
    }

    [HttpGet("GetById/{id}")]
    public async Task<IActionResult> GetProductById(string id)
    {
        var result = await _productService.GetProductById(id);

        if (result.Status == ProductLookupStatus.InvalidId)
        {
            return BadRequest(new
            {
                status = 400,
                message = "Invalid product ID"
            });
        }

        if (result.Status == ProductLookupStatus.NotFound)
        {
            return NotFound(new
            {
                status = 404,
                message = "Product not found"
            });
        }

        if (result.Product is not null)
        {
            return Ok(result.Product);
        }

        return StatusCode(500, new
        {
            status = 500,
            message = "Unexpected product lookup result"
        });
    }
    [HttpPost("save")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public async Task<IActionResult> SaveProduct([FromBody] SaveProductRequest request)
    {
        var result = await _productService.SaveProduct(request);

        if (result.Error == "Invalid product ID.")
            return BadRequest(new { message = result.Error });

        if (result.Error == "Product not found.")
            return NotFound(new { message = result.Error });

        return Ok(result.Product);
    }

    // PATCH: api/product/{id}

    [HttpPost("delete/{id}")]
    [Authorize(Policy = "ActiveUser", Roles = "Admin")]
    public async Task<IActionResult> DeleteProduct(
        [FromRoute] string id)
    {
        var result = await _productService.DeleteProduct(id);

        if (result.Status == ProductDeleteStatus.InvalidId)
        {
            return BadRequest(new
            {
                status = 400,
                message = "Invalid product ID"
            });
        }

        if (result.Status == ProductDeleteStatus.NotFound)
        {
            return NotFound(new
            {
                status = 404,
                message = "Product not found"
            });
        }

        return Ok(new
        {
            status = 200,
            message = "Product deleted successfully"
        });
    }
}