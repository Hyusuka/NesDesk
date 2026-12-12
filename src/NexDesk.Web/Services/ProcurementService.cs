namespace NexDesk.Web.Services;

using System.Net.Http.Json;

public class ProcurementService
{
    private readonly HttpClient _httpClient;

    public ProcurementService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<SupplierViewModel>> GetSuppliersAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiSuccessResponse<List<SupplierViewModel>>>("api/v1/procurement/suppliers");
        return response?.Data ?? new List<SupplierViewModel>();
    }

    public async Task<ApiResult> CreateSupplierAsync(CreateSupplierRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/v1/procurement/suppliers", request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
            return new ApiResult(false, error?.Message ?? "Failed to create supplier.");
        }

        return new ApiResult(true, null);
    }
}

public record SupplierViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? TaxId { get; set; }
    public bool IsActive { get; set; }
}

public record CreateSupplierRequest
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? TaxId { get; set; }
}
