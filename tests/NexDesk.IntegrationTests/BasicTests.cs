using FluentAssertions;

namespace NexDesk.IntegrationTests;

public class BasicTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public BasicTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task SwaggerEndpoint_ReturnsSuccessAndCorrectContentType()
    {
        // Act
        var response = await _client.GetAsync("/swagger/v1/swagger.json");

        // Assert
        response.EnsureSuccessStatusCode(); 
        response.Content.Headers.ContentType?.ToString().Should().Contain("application/json");
    }
}
