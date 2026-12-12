namespace NexDesk.Web.Services;

using System.Net.Http.Json;

public class OrganizationService
{
    private readonly HttpClient _httpClient;

    public OrganizationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // ─── Companies ───────────────────────────────────────────

    public async Task<List<CompanyViewModel>> GetCompaniesAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiSuccessResponse<List<CompanyViewModel>>>("api/v1/organization/companies");
        return response?.Data ?? new List<CompanyViewModel>();
    }

    public async Task<ApiResult> CreateCompanyAsync(CreateCompanyRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/v1/organization/companies", request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
            return new ApiResult(false, error?.Message ?? "Failed to create company.");
        }

        return new ApiResult(true, null);
    }

    // ─── Departments ─────────────────────────────────────────

    public async Task<List<DepartmentViewModel>> GetDepartmentsAsync(Guid? branchId = null)
    {
        var url = branchId.HasValue
            ? $"api/v1/organization/departments?branchId={branchId}"
            : "api/v1/organization/departments";

        var response = await _httpClient.GetFromJsonAsync<ApiSuccessResponse<List<DepartmentViewModel>>>(url);
        return response?.Data ?? new List<DepartmentViewModel>();
    }

    public async Task<ApiResult> CreateDepartmentAsync(CreateDepartmentRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/v1/organization/departments", request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
            return new ApiResult(false, error?.Message ?? "Failed to create department.");
        }

        return new ApiResult(true, null);
    }
}

// ─── View Models ────────────────────────────────────────────────

public record ApiResult(bool Success, string? ErrorMessage);

public record CompanyViewModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public Guid? DefaultCurrencyId { get; set; }
    public string? DefaultCurrencyCode { get; set; }
    public DateTime CreatedAt { get; set; }
}

public record CreateCompanyRequest
{
    public string Name { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public string TaxNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public Guid? DefaultCurrencyId { get; set; }
}

public record DepartmentViewModel
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid BranchId { get; set; }
    public string BranchName { get; set; } = string.Empty;
    public Guid? ParentDepartmentId { get; set; }
    public string? ParentDepartmentName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public record CreateDepartmentRequest
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid BranchId { get; set; }
    public Guid? ParentDepartmentId { get; set; }
}
