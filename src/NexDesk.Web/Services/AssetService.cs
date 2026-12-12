namespace NexDesk.Web.Services;

using System.Net.Http.Json;

public class AssetService
{
    private readonly HttpClient _httpClient;

    public AssetService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<AssetViewModel>> GetAssetsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiSuccessResponse<List<AssetViewModel>>>("api/v1/assets");
        return response?.Data ?? new List<AssetViewModel>();
    }

    public async Task<ApiResult> CreateAssetAsync(CreateAssetRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/v1/assets", request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
            return new ApiResult(false, error?.Message ?? "Failed to create asset.");
        }

        return new ApiResult(true, null);
    }
}

public record AssetViewModel
{
    public Guid Id { get; set; }
    public string AssetTag { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public decimal PurchasePrice { get; set; }
    public int Status { get; set; }
    public string? LocationId { get; set; }
}

public record CreateAssetRequest
{
    public string AssetTag { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal PurchasePrice { get; set; }
    public string? LocationId { get; set; }
}
