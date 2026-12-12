namespace NexDesk.Web.Services;

using System.Net.Http.Json;
using Blazored.LocalStorage;

public class AuthService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;

    public AuthService(HttpClient httpClient, ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }

    public async Task<AuthResult> LoginAsync(string username, string password)
    {
        var response = await _httpClient.PostAsJsonAsync("api/v1/auth/login", new
        {
            Username = username,
            Password = password
        });

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ApiErrorResponse>();
            return new AuthResult(false, error?.Message ?? "Login failed.");
        }

        var result = await response.Content.ReadFromJsonAsync<ApiSuccessResponse<TokenData>>();
        if (result?.Data is null)
        {
            return new AuthResult(false, "Invalid response from server.");
        }

        await _localStorage.SetItemAsStringAsync("accessToken", result.Data.AccessToken);
        await _localStorage.SetItemAsStringAsync("refreshToken", result.Data.RefreshToken);

        return new AuthResult(true, null);
    }

    public async Task<AuthResult> RefreshTokenAsync()
    {
        var refreshToken = await _localStorage.GetItemAsStringAsync("refreshToken");
        if (string.IsNullOrEmpty(refreshToken))
        {
            return new AuthResult(false, "No refresh token available.");
        }

        var response = await _httpClient.PostAsJsonAsync("api/v1/auth/refresh", new
        {
            RefreshToken = refreshToken
        });

        if (!response.IsSuccessStatusCode)
        {
            return new AuthResult(false, "Token refresh failed.");
        }

        var result = await response.Content.ReadFromJsonAsync<ApiSuccessResponse<TokenData>>();
        if (result?.Data is null)
        {
            return new AuthResult(false, "Invalid response from server.");
        }

        await _localStorage.SetItemAsStringAsync("accessToken", result.Data.AccessToken);
        await _localStorage.SetItemAsStringAsync("refreshToken", result.Data.RefreshToken);

        return new AuthResult(true, null);
    }

    public async Task LogoutAsync()
    {
        await _localStorage.RemoveItemAsync("accessToken");
        await _localStorage.RemoveItemAsync("refreshToken");
    }

    public async Task<string?> GetAccessTokenAsync()
    {
        return await _localStorage.GetItemAsStringAsync("accessToken");
    }
}

public record AuthResult(bool Success, string? ErrorMessage);

public record TokenData(string AccessToken, string RefreshToken, DateTime ExpiresAt);

public class ApiSuccessResponse<T>
{
    public bool IsSuccess { get; set; }
    public T? Data { get; set; }
    public string? Message { get; set; }
}

public class ApiErrorResponse
{
    public bool IsSuccess { get; set; }
    public string? Message { get; set; }
}
