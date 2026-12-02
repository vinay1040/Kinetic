namespace backend.DTOs.Products;

public class ProductSaveResult
{
    public ProductResponse? Product { get; set; }
    public string? Error { get; set; }
}