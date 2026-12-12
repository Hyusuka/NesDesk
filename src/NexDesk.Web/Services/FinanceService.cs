namespace NexDesk.Web.Services;

using System.Net.Http.Json;

public class FinanceService
{
    private readonly HttpClient _httpClient;

    public FinanceService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<AccountViewModel>> GetAccountsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiSuccessResponse<List<AccountViewModel>>>("api/v1/finance/accounts");
        return response?.Data ?? new List<AccountViewModel>();
    }

    public async Task<ApiResult> CreateAccountAsync(CreateAccountRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/v1/finance/accounts", request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
            return new ApiResult(false, error?.Message ?? "Failed to create account.");
        }

        return new ApiResult(true, null);
    }
}

public record AccountViewModel
{
    public Guid Id { get; set; }
    public string AccountCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int AccountType { get; set; } // Map to enum if needed
    public bool IsActive { get; set; }
}

public record CreateAccountRequest
{
    public string AccountCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int AccountType { get; set; } 
}
