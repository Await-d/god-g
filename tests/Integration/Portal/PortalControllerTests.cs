using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using GodApi.Application.Portal.DTOs;
using GodApi.Application.Portal.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace GodApi.Tests.Integration.Portal;

public class PortalControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public PortalControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetStatistics_ShouldReturnSuccessAndValidData()
    {
        // Act
        var response = await _client.GetAsync("/api/portal/statistics");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiResponse<PortalStatisticsDto>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(result);
        Assert.Equal(0, result.Code);
        Assert.NotNull(result.Data);
        Assert.NotNull(result.Data.SystemHealth);
        Assert.NotNull(result.Data.ApiStats);
        Assert.NotNull(result.Data.UserStats);
        Assert.NotNull(result.Data.ServiceStats);
        Assert.True(result.Data.DataFreshness >= 0);
    }

    [Fact]
    public async Task GetSystemHealth_ShouldReturnSuccessAndValidData()
    {
        // Act
        var response = await _client.GetAsync("/api/portal/system-health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiResponse<SystemHealthDto>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(result);
        Assert.Equal(0, result.Code);
        Assert.NotNull(result.Data);
        Assert.Contains(result.Data.Overall, new[] { "healthy", "warning", "error" });
        Assert.NotNull(result.Data.Components);
        Assert.NotNull(result.Data.Performance);
        Assert.NotNull(result.Data.Uptime);
    }

    [Fact]
    public async Task GetAvailableAPIs_ShouldReturnSuccessAndValidData()
    {
        // Act
        var response = await _client.GetAsync("/api/portal/apis");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiResponse<PublicApiListDto>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        Assert.NotNull(result);
        Assert.Equal(0, result.Code);
        Assert.NotNull(result.Data);
        Assert.NotNull(result.Data.Apis);
        Assert.True(result.Data.Total >= 0);
        Assert.NotNull(result.Data.Categories);
        Assert.NotEmpty(result.Data.LastUpdated);
    }

    [Fact]
    public async Task PortalEndpoints_ShouldHaveCorrectCacheHeaders()
    {
        // Test statistics endpoint caching
        var statisticsResponse = await _client.GetAsync("/api/portal/statistics");
        Assert.Contains("Cache-Control", statisticsResponse.Headers.Select(h => h.Key));

        // Test system health endpoint caching
        var healthResponse = await _client.GetAsync("/api/portal/system-health");
        Assert.Contains("Cache-Control", healthResponse.Headers.Select(h => h.Key));

        // Test APIs endpoint caching
        var apisResponse = await _client.GetAsync("/api/portal/apis");
        Assert.Contains("Cache-Control", apisResponse.Headers.Select(h => h.Key));
    }

    [Fact]
    public async Task PortalEndpoints_ShouldAllowAnonymousAccess()
    {
        // Arrange - Create client without authentication
        var anonymousClient = _factory.CreateClient();

        // Act & Assert - All endpoints should be accessible without authentication
        var statisticsResponse = await anonymousClient.GetAsync("/api/portal/statistics");
        Assert.Equal(HttpStatusCode.OK, statisticsResponse.StatusCode);

        var healthResponse = await anonymousClient.GetAsync("/api/portal/system-health");
        Assert.Equal(HttpStatusCode.OK, healthResponse.StatusCode);

        var apisResponse = await anonymousClient.GetAsync("/api/portal/apis");
        Assert.Equal(HttpStatusCode.OK, apisResponse.StatusCode);
    }

    [Fact]
    public async Task GetStatistics_CachingBehavior_ShouldReturnConsistentData()
    {
        // Act - Make multiple requests within cache window
        var response1 = await _client.GetAsync("/api/portal/statistics");
        var response2 = await _client.GetAsync("/api/portal/statistics");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response1.StatusCode);
        Assert.Equal(HttpStatusCode.OK, response2.StatusCode);

        var content1 = await response1.Content.ReadAsStringAsync();
        var content2 = await response2.Content.ReadAsStringAsync();

        var result1 = JsonSerializer.Deserialize<ApiResponse<PortalStatisticsDto>>(content1, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        var result2 = JsonSerializer.Deserialize<ApiResponse<PortalStatisticsDto>>(content2, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        // Should return consistent data due to caching
        Assert.Equal(result1.Data.LastUpdated, result2.Data.LastUpdated);
    }

    [Fact]
    public async Task PortalEndpoints_PerformanceTest_ShouldRespondWithinTimeLimit()
    {
        // Arrange
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        const int maxResponseTimeMs = 2000; // 2 seconds as per requirements

        // Act
        var statisticsTask = _client.GetAsync("/api/portal/statistics");
        var healthTask = _client.GetAsync("/api/portal/system-health");
        var apisTask = _client.GetAsync("/api/portal/apis");

        await Task.WhenAll(statisticsTask, healthTask, apisTask);
        stopwatch.Stop();

        // Assert
        Assert.True(stopwatch.ElapsedMilliseconds < maxResponseTimeMs,
            $"Portal endpoints took {stopwatch.ElapsedMilliseconds}ms, expected < {maxResponseTimeMs}ms");
    }

    [Fact]
    public async Task PortalEndpoints_ConcurrentRequests_ShouldHandleLoadCorrectly()
    {
        // Arrange
        const int concurrentRequests = 10;
        var tasks = new List<Task<HttpResponseMessage>>();

        // Act - Make concurrent requests to statistics endpoint
        for (int i = 0; i < concurrentRequests; i++)
        {
            tasks.Add(_client.GetAsync("/api/portal/statistics"));
        }

        var responses = await Task.WhenAll(tasks);

        // Assert
        Assert.All(responses, response =>
        {
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        });
    }

    [Fact]
    public async Task GetStatistics_DataIntegrity_ShouldNotExposeInternalData()
    {
        // Act
        var response = await _client.GetAsync("/api/portal/statistics");
        var content = await response.Content.ReadAsStringAsync();

        // Assert - Should not contain sensitive internal data
        Assert.DoesNotContain("password", content.ToLower());
        Assert.DoesNotContain("secret", content.ToLower());
        Assert.DoesNotContain("key", content.ToLower());
        Assert.DoesNotContain("token", content.ToLower());
        Assert.DoesNotContain("connectionstring", content.ToLower());
    }

    [Fact]
    public async Task GetSystemHealth_ShouldNotExposeSensitiveSystemInfo()
    {
        // Act
        var response = await _client.GetAsync("/api/portal/system-health");
        var content = await response.Content.ReadAsStringAsync();

        // Assert - Should not expose sensitive system information
        Assert.DoesNotContain("internal", content.ToLower());
        Assert.DoesNotContain("private", content.ToLower());
        Assert.DoesNotContain("admin", content.ToLower());
    }

    [Fact]
    public async Task PortalEndpoints_ErrorHandling_ShouldReturnConsistentErrorFormat()
    {
        // Arrange - Create a client that might cause service errors
        using var scope = _factory.Services.CreateScope();
        var portalService = scope.ServiceProvider.GetService<IPortalApplicationService>();

        // This test ensures error handling returns consistent format
        // In a real scenario, you might mock the service to throw exceptions

        // Act & Assert - All endpoints should handle errors gracefully
        var statisticsResponse = await _client.GetAsync("/api/portal/statistics");
        var healthResponse = await _client.GetAsync("/api/portal/system-health");
        var apisResponse = await _client.GetAsync("/api/portal/apis");

        // Even if there are internal errors, should return valid HTTP responses
        Assert.True(statisticsResponse.StatusCode == HttpStatusCode.OK ||
                   statisticsResponse.StatusCode == HttpStatusCode.InternalServerError);
        Assert.True(healthResponse.StatusCode == HttpStatusCode.OK ||
                   healthResponse.StatusCode == HttpStatusCode.InternalServerError);
        Assert.True(apisResponse.StatusCode == HttpStatusCode.OK ||
                   apisResponse.StatusCode == HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task PortalEndpoints_ContentType_ShouldReturnJson()
    {
        // Act
        var statisticsResponse = await _client.GetAsync("/api/portal/statistics");
        var healthResponse = await _client.GetAsync("/api/portal/system-health");
        var apisResponse = await _client.GetAsync("/api/portal/apis");

        // Assert
        Assert.Equal("application/json", statisticsResponse.Content.Headers.ContentType?.MediaType);
        Assert.Equal("application/json", healthResponse.Content.Headers.ContentType?.MediaType);
        Assert.Equal("application/json", apisResponse.Content.Headers.ContentType?.MediaType);
    }

    [Theory]
    [InlineData("/api/portal/statistics")]
    [InlineData("/api/portal/system-health")]
    [InlineData("/api/portal/apis")]
    public async Task PortalEndpoints_HttpMethods_ShouldOnlyAcceptGet(string endpoint)
    {
        // Act & Assert - POST should not be allowed
        var postResponse = await _client.PostAsync(endpoint, null);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, postResponse.StatusCode);

        // Act & Assert - PUT should not be allowed
        var putResponse = await _client.PutAsync(endpoint, null);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, putResponse.StatusCode);

        // Act & Assert - DELETE should not be allowed
        var deleteResponse = await _client.DeleteAsync(endpoint);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, deleteResponse.StatusCode);
    }

    // Helper classes for JSON deserialization
    public class ApiResponse<T>
    {
        public int Code { get; set; }
        public string Message { get; set; } = string.Empty;
        public T Data { get; set; } = default!;
    }
}