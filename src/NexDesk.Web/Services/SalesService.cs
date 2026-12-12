namespace NexDesk.Web.Services;

using System.Net.Http.Json;

public class SalesService
{
    private readonly HttpClient _httpClient;

    public SalesService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<SalesOrderViewModel>> GetSalesOrdersAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ApiSuccessResponse<List<SalesOrderViewModel>>>("api/v1/sales/orders");
        return response?.Data ?? new List<SalesOrderViewModel>();
    }

    public async Task<ApiResult> CreateSalesOrderAsync(CreateSalesOrderRequest request)
    {
        var response = await _httpClient.PostAsJsonAsync("api/v1/sales/orders", request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
            return new ApiResult(false, error?.Message ?? "Failed to create sales order.");
        }

        return new ApiResult(true, null);
    }
}

public record SalesOrderViewModel
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid? QuotationId { get; set; }
    public string? QuotationNumber { get; set; }
    public DateTime OrderDate { get; set; }
    public int Status { get; set; } // Map to enum if needed
    public decimal TotalAmount { get; set; }
    public string? Notes { get; set; }
    public List<SalesOrderItemViewModel> Items { get; set; } = new();
}

public record SalesOrderItemViewModel
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal ShippedQuantity { get; set; }
}

public record CreateSalesOrderRequest
{
    public Guid CustomerId { get; set; }
    public Guid? QuotationId { get; set; }
    public string? Notes { get; set; }
    public List<CreateSalesOrderItemRequest> Items { get; set; } = new();
}

public record CreateSalesOrderItemRequest
{
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
}
