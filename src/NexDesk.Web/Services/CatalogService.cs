namespace NexDesk.Web.Services;

using System.Net.Http.Json;

public class CatalogService
{
    private readonly HttpClient _httpClient;

    public CatalogService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<ProductViewModel>> GetProductsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiSuccessResponse<List<ProductViewModel>>>("api/v1/catalog/products");
        return response?.Data ?? new List<ProductViewModel>();
    }

    public async Task<ApiResult> CreateProductAsync(CreateProductRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/v1/catalog/products", request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
            return new ApiResult(false, error?.Message ?? "Failed to create product.");
        }

        return new ApiResult(true, null);
    }
}

public record ProductViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? SKU { get; set; }
    public string? Barcode { get; set; }
    public bool IsActive { get; set; }
    public Guid CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public Guid DefaultUnitId { get; set; }
    public string? DefaultUnitName { get; set; }
    public bool IsSerialNumberTracked { get; set; }
    public bool IsBatchTracked { get; set; }
    public bool HasExpirationDate { get; set; }
}

public record CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? SKU { get; set; }
    public string? Barcode { get; set; }
    public Guid CategoryId { get; set; }
    public Guid DefaultUnitId { get; set; }
    public bool IsSerialNumberTracked { get; set; }
    public bool IsBatchTracked { get; set; }
    public bool HasExpirationDate { get; set; }
}
