namespace NexDesk.Web.Services;

using System.Net.Http.Json;

public class HrService
{
    private readonly HttpClient _httpClient;

    public HrService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // ─── Employees ───────────────────────────────────────────

    public async Task<List<EmployeeViewModel>> GetEmployeesAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiSuccessResponse<List<EmployeeViewModel>>>("api/v1/hr/employees");
        return response?.Data ?? new List<EmployeeViewModel>();
    }

    public async Task<ApiResult> CreateEmployeeAsync(CreateEmployeeRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/v1/hr/employees", request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
            return new ApiResult(false, error?.Message ?? "Failed to create employee.");
        }

        return new ApiResult(true, null);
    }
}

// ─── View Models ────────────────────────────────────────────────

public record EmployeeViewModel
{
    public Guid Id { get; set; }
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime HireDate { get; set; }
    public EmploymentStatus Status { get; set; }
    public Guid? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public Guid? PositionId { get; set; }
    public string? PositionName { get; set; }
}

public record CreateEmployeeRequest
{
    public string EmployeeNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public DateTime HireDate { get; set; } = DateTime.Today;
    public EmploymentStatus Status { get; set; } = EmploymentStatus.FullTime;
    public Guid? DepartmentId { get; set; }
    public Guid? PositionId { get; set; }
    public Guid? UserId { get; set; }
}

public enum EmploymentStatus
{
    FullTime = 1,
    PartTime = 2,
    Contract = 3,
    Internship = 4,
    OnLeave = 5,
    Terminated = 6
}
