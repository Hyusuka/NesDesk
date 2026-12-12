namespace NexDesk.Web.Services;

using System.Net.Http.Json;

public class InventoryService
{
    private readonly HttpClient _httpClient;

    public InventoryService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<WarehouseViewModel>> GetWarehousesAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiSuccessResponse<List<WarehouseViewModel>>>("api/v1/inventory/warehouses");
        return response?.Data ?? new List<WarehouseViewModel>();
    }

    public async Task<ApiResult> CreateWarehouseAsync(CreateWarehouseRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/v1/inventory/warehouses", request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
            return new ApiResult(false, error?.Message ?? "Failed to create warehouse.");
        }

        return new ApiResult(true, null);
    }
}

public record WarehouseViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
}

public record CreateWarehouseRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Address { get; set; }
}
