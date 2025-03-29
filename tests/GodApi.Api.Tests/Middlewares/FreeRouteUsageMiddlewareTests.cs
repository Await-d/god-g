using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using GodApi.Api.Middlewares;
using GodApi.Domain.Models.Access;
using GodApi.Domain.Repositories;
using GodApi.Domain.Services;

namespace GodApi.Api.Tests.Middlewares;

public class FreeRouteUsageMiddlewareTests
{
    private readonly Mock<ILogger<FreeRouteUsageMiddleware>> _mockLogger;
    private readonly Mock<IFreeRouteService> _mockFreeRouteService;
    private readonly Mock<ICustomRouteRepository> _mockCustomRouteRepository;
    private readonly RequestDelegate _nextMiddleware;

    public FreeRouteUsageMiddlewareTests()
    {
        _mockLogger = new Mock<ILogger<FreeRouteUsageMiddleware>>();
        _mockFreeRouteService = new Mock<IFreeRouteService>();
        _mockCustomRouteRepository = new Mock<ICustomRouteRepository>();
        _nextMiddleware = (HttpContext httpContext) => Task.CompletedTask;
    }

    [Fact]
    public async Task InvokeAsync_RouteNotFound_ShouldCallNextMiddleware()
    {
        // Arrange
        var middleware = new FreeRouteUsageMiddleware(_nextMiddleware, _mockLogger.Object);
        var context = new DefaultHttpContext();
        context.Request.Path = "/api/test-route";

        _mockCustomRouteRepository.Setup(repo => repo.GetAllActiveAsync())
            .ReturnsAsync(new List<CustomRoute>());

        // Act
        await middleware.InvokeAsync(context, _mockFreeRouteService.Object, _mockCustomRouteRepository.Object);

        // Assert
        _mockCustomRouteRepository.Verify(repo => repo.GetAllActiveAsync(), Times.Once);
        _mockFreeRouteService.Verify(service => service.IsFreeRouteAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task InvokeAsync_NotFreeRoute_ShouldCallNextMiddleware()
    {
        // Arrange
        var middleware = new FreeRouteUsageMiddleware(_nextMiddleware, _mockLogger.Object);
        var context = new DefaultHttpContext();
        context.Request.Path = "/api/test-route";

        var routeId = Guid.NewGuid();
        var customRoute = new CustomRoute(Guid.NewGuid(), "Test Route", "/api/test-route", "test", "Test Route Description", "application/json", "{}");
        customRoute.GetType().GetProperty("Id").SetValue(customRoute, routeId);

        _mockCustomRouteRepository.Setup(repo => repo.GetAllActiveAsync())
            .ReturnsAsync(new List<CustomRoute> { customRoute });

        _mockFreeRouteService.Setup(service => service.IsFreeRouteAsync(routeId))
            .ReturnsAsync(false);

        // Act
        await middleware.InvokeAsync(context, _mockFreeRouteService.Object, _mockCustomRouteRepository.Object);

        // Assert
        _mockCustomRouteRepository.Verify(repo => repo.GetAllActiveAsync(), Times.Once);
        _mockFreeRouteService.Verify(service => service.IsFreeRouteAsync(routeId), Times.Once);
        _mockFreeRouteService.Verify(service => service.CheckFreeRouteAccessAllowedAsync(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<Guid?>()), Times.Never);
    }

    [Fact]
    public async Task InvokeAsync_FreeRouteAccessDenied_ShouldReturn429()
    {
        // Arrange
        var middleware = new FreeRouteUsageMiddleware(_nextMiddleware, _mockLogger.Object);
        var context = new DefaultHttpContext();
        context.Request.Path = "/api/test-route";
        context.Response.Body = new MemoryStream();

        var routeId = Guid.NewGuid();
        var customRoute = new CustomRoute(Guid.NewGuid(), "Test Route", "/api/test-route", "test", "Test Route Description", "application/json", "{}");
        customRoute.GetType().GetProperty("Id").SetValue(customRoute, routeId);

        _mockCustomRouteRepository.Setup(repo => repo.GetAllActiveAsync())
            .ReturnsAsync(new List<CustomRoute> { customRoute });

        _mockFreeRouteService.Setup(service => service.IsFreeRouteAsync(routeId))
            .ReturnsAsync(true);

        _mockFreeRouteService.Setup(service => service.CheckFreeRouteAccessAllowedAsync(routeId, It.IsAny<string>(), It.IsAny<Guid?>()))
            .ReturnsAsync(false);

        // Act
        await middleware.InvokeAsync(context, _mockFreeRouteService.Object, _mockCustomRouteRepository.Object);

        // Assert
        Assert.Equal(StatusCodes.Status429TooManyRequests, context.Response.StatusCode);
        _mockFreeRouteService.Verify(service => service.RecordFreeRouteUsageAsync(
            It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(),
            It.IsAny<Guid?>()), Times.Never);
    }

    [Fact]
    public async Task InvokeAsync_FreeRouteAccessAllowed_ShouldCallNextAndRecordUsage()
    {
        // Arrange
        var middleware = new FreeRouteUsageMiddleware(_nextMiddleware, _mockLogger.Object);
        var context = new DefaultHttpContext();
        context.Request.Path = "/api/test-route";
        context.Request.Method = "GET";
        context.Response.Body = new MemoryStream();

        var routeId = Guid.NewGuid();
        var customRoute = new CustomRoute(Guid.NewGuid(), "Test Route", "/api/test-route", "test", "Test Route Description", "application/json", "{}");
        customRoute.GetType().GetProperty("Id").SetValue(customRoute, routeId);

        _mockCustomRouteRepository.Setup(repo => repo.GetAllActiveAsync())
            .ReturnsAsync(new List<CustomRoute> { customRoute });

        _mockFreeRouteService.Setup(service => service.IsFreeRouteAsync(routeId))
            .ReturnsAsync(true);

        _mockFreeRouteService.Setup(service => service.CheckFreeRouteAccessAllowedAsync(routeId, It.IsAny<string>(), It.IsAny<Guid?>()))
            .ReturnsAsync(true);

        _mockFreeRouteService.Setup(service => service.RecordFreeRouteUsageAsync(
            It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>(),
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(),
            It.IsAny<Guid?>()))
            .ReturnsAsync(true);

        // Act
        await middleware.InvokeAsync(context, _mockFreeRouteService.Object, _mockCustomRouteRepository.Object);

        // Assert
        _mockFreeRouteService.Verify(service => service.RecordFreeRouteUsageAsync(
            routeId, It.IsAny<string>(), It.IsAny<string>(),
            "/api/test-route", "GET", 200,
            It.IsAny<Guid?>()), Times.Once);
    }
}