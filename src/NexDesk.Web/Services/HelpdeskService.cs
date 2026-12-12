namespace NexDesk.Web.Services;

using System.Net.Http.Json;

public class HelpdeskService
{
    private readonly HttpClient _httpClient;

    public HelpdeskService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<TicketViewModel>> GetTicketsAsync(
        int? status = null,
        int? priority = null,
        int? category = null,
        string? search = null)
    {
        var queryParams = new List<string>();
        if (status.HasValue) queryParams.Add($"status={status.Value}");
        if (priority.HasValue) queryParams.Add($"priority={priority.Value}");
        if (category.HasValue) queryParams.Add($"category={category.Value}");
        if (!string.IsNullOrWhiteSpace(search)) queryParams.Add($"search={Uri.EscapeDataString(search)}");

        var url = "api/v1/helpdesk/tickets";
        if (queryParams.Count > 0)
        {
            url += "?" + string.Join("&", queryParams);
        }

        var response = await _httpClient.GetFromJsonAsync<ApiSuccessResponse<List<TicketViewModel>>>(url);
        return response?.Data ?? [];
    }

    public async Task<TicketDetailViewModel?> GetTicketByIdAsync(Guid id)
    {
        var response = await _httpClient.GetFromJsonAsync<ApiSuccessResponse<TicketDetailViewModel>>($"api/v1/helpdesk/tickets/{id}");
        return response?.Data;
    }

    public async Task<ApiResult> CreateTicketAsync(CreateTicketRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/v1/helpdesk/tickets", request);
        return await ToApiResultAsync(response, "Failed to create ticket.");
    }

    public async Task<ApiResult> AssignTicketAsync(Guid ticketId, Guid assigneeId)
    {
        var response = await _httpClient.PostAsJsonAsync($"api/v1/helpdesk/tickets/{ticketId}/assign", new { AssigneeId = assigneeId });
        return await ToApiResultAsync(response, "Failed to assign ticket.");
    }

    public async Task<ApiResult> UpdateTicketStatusAsync(Guid ticketId, int status)
    {
        var response = await _httpClient.PostAsJsonAsync($"api/v1/helpdesk/tickets/{ticketId}/status", new { Status = status });
        return await ToApiResultAsync(response, "Failed to update ticket status.");
    }

    public async Task<ApiResult> AddTicketCommentAsync(Guid ticketId, string content, bool isInternal)
    {
        var response = await _httpClient.PostAsJsonAsync($"api/v1/helpdesk/tickets/{ticketId}/comments", new
        {
            Content = content,
            IsInternal = isInternal
        });
        return await ToApiResultAsync(response, "Failed to add comment.");
    }

    public async Task<List<KnowledgeArticleViewModel>> GetKnowledgeArticlesAsync(
        string? category = null,
        bool? publishedOnly = null,
        string? search = null)
    {
        var queryParams = new List<string>();
        if (!string.IsNullOrWhiteSpace(category)) queryParams.Add($"category={Uri.EscapeDataString(category)}");
        if (publishedOnly.HasValue) queryParams.Add($"publishedOnly={publishedOnly.Value.ToString().ToLowerInvariant()}");
        if (!string.IsNullOrWhiteSpace(search)) queryParams.Add($"search={Uri.EscapeDataString(search)}");

        var url = "api/v1/helpdesk/knowledge-articles";
        if (queryParams.Count > 0)
        {
            url += "?" + string.Join("&", queryParams);
        }

        var response = await _httpClient.GetFromJsonAsync<ApiSuccessResponse<List<KnowledgeArticleViewModel>>>(url);
        return response?.Data ?? [];
    }

    public async Task<ApiResult> CreateKnowledgeArticleAsync(CreateKnowledgeArticleRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/v1/helpdesk/knowledge-articles", request);
        return await ToApiResultAsync(response, "Failed to create knowledge article.");
    }

    public async Task<ApiResult> SetKnowledgeArticlePublishedAsync(Guid id, bool isPublished)
    {
        var response = await _httpClient.PatchAsJsonAsync($"api/v1/helpdesk/knowledge-articles/{id}/publish", new { IsPublished = isPublished });
        return await ToApiResultAsync(response, "Failed to update publication status.");
    }

    private static async Task<ApiResult> ToApiResultAsync(HttpResponseMessage response, string fallbackMessage)
    {
        if (response.IsSuccessStatusCode)
        {
            return new ApiResult(true, null);
        }

        try
        {
            var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
            return new ApiResult(false, error?.Message ?? fallbackMessage);
        }
        catch
        {
            return new ApiResult(false, fallbackMessage);
        }
    }
}

public record TicketViewModel
{
    public Guid Id { get; set; }
    public string TicketNumber { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Status { get; set; }
    public int Priority { get; set; }
    public int Category { get; set; }
    public Guid ReporterId { get; set; }
    public string ReporterName { get; set; } = string.Empty;
    public Guid? AssigneeId { get; set; }
    public string? AssigneeName { get; set; }
    public Guid? AssetId { get; set; }
    public string? AssetTag { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; }
}

public record TicketDetailViewModel : TicketViewModel
{
    public List<TicketCommentViewModel> Comments { get; set; } = [];
    public List<TicketHistoryViewModel> History { get; set; } = [];
}

public record TicketCommentViewModel
{
    public Guid Id { get; set; }
    public Guid TicketId { get; set; }
    public Guid AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public bool IsInternal { get; set; }
    public DateTime CreatedAt { get; set; }
}

public record TicketHistoryViewModel
{
    public Guid Id { get; set; }
    public Guid TicketId { get; set; }
    public Guid ChangedById { get; set; }
    public string ChangedByName { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public DateTime ChangedAt { get; set; }
}

public record CreateTicketRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Priority { get; set; } = 2;
    public int Category { get; set; } = 3;
    public Guid? ReporterId { get; set; }
    public Guid? AssigneeId { get; set; }
    public Guid? AssetId { get; set; }
    public DateTime? DueDate { get; set; }
}

public record KnowledgeArticleViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public Guid AuthorId { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public bool IsPublished { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public record CreateKnowledgeArticleRequest
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public Guid? AuthorId { get; set; }
    public bool IsPublished { get; set; }
}
