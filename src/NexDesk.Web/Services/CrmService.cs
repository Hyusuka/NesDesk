namespace NexDesk.Web.Services;

using System.Net.Http.Json;

public class CrmService
{
    private readonly HttpClient _httpClient;

    public CrmService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<CustomerViewModel>> GetCustomersAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiSuccessResponse<List<CustomerViewModel>>>("api/v1/crm/customers");
        return response?.Data ?? new List<CustomerViewModel>();
    }

    public async Task<bool> CreateCustomerAsync(CreateCustomerRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/v1/crm/customers", request);
        return response.IsSuccessStatusCode;
    }
}

public record CustomerViewModel
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? RegistrationNumber { get; init; }
    public string? TaxNumber { get; init; }
    public string? Email { get; init; }
    public string? PhoneNumber { get; init; }
    public string? Website { get; init; }
    public CustomerCategory Category { get; init; }
    public string? Notes { get; init; }
    public DateTime CreatedAt { get; init; }
}

public record CreateCustomerRequest
{
    public string Name { get; set; } = string.Empty;
    public string? RegistrationNumber { get; set; }
    public string? TaxNumber { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Website { get; set; }
    public CustomerCategory Category { get; set; } = CustomerCategory.Corporate;
    public string? Notes { get; set; }
}

public enum CustomerCategory
{
    Retail = 1,
    Wholesale = 2,
    Corporate = 3,
    Government = 4,
    Other = 5
}
