using System.Text;
using System.Text.Json;
using Xunit;

namespace Api.IntegrationTests;

public class TestControllerTests : IClassFixture<WebApplicationFactoryWithContainers>
{
    private readonly WebApplicationFactoryWithContainers _factory;

    public TestControllerTests(WebApplicationFactoryWithContainers factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task HealthCheck_ShouldReturnOk()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/health");
        
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task RootEndpoint_ShouldReturnMessage()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/");
        
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        
        Assert.Equal("Report Service is running!", content);
    }

    [Fact]
    public async Task CreateReport_ShouldReturnOk()
    {
        var client = _factory.CreateClient();

        var request = new
        {
            productId = 123,
            orderId = 456,
            periodFrom = "2024-01-01T00:00:00",
            periodTo = "2024-01-31T23:59:59"
        };

        var content = new StringContent(
            JsonSerializer.Serialize(request),
            Encoding.UTF8,
            "application/json");

        var response = await client.PostAsync("/api/test/create", content);
        
        var responseContent = await response.Content.ReadAsStringAsync();
        
        // Выводим ошибку для диагностики
        System.Console.WriteLine($"Status Code: {response.StatusCode}");
        System.Console.WriteLine($"Response: {responseContent}");
        
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("requestId", responseContent);
    }
}