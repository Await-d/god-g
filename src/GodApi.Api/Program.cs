using GodApi.Infrastructure.Extensions;
using GodApi.Api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// 添加领域事件服务
builder.Services.AddDomainEvents(
    typeof(GodApi.Domain.Class1).Assembly,  // 领域层程序集
    typeof(GodApi.Application.Class1).Assembly,  // 应用层程序集
    typeof(GodApi.Infrastructure.Class1).Assembly  // 基础设施层程序集
);

// 添加领域服务
builder.Services.AddDomainServices();

// 添加数据库服务
builder.Services.AddDatabase(builder.Configuration);

// 添加仓储服务
builder.Services.AddRepositories();

// 添加缓存服务
builder.Services.AddCacheServices();

// 添加CQRS服务
builder.Services.AddCqrs(
    typeof(GodApi.Domain.Class1).Assembly,  // 领域层程序集
    typeof(GodApi.Application.Class1).Assembly,  // 应用层程序集
    typeof(GodApi.Infrastructure.Class1).Assembly  // 基础设施层程序集
);

// 添加应用服务
builder.Services.AddApplicationServices();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// 添加全局异常处理中间件
app.UseGlobalExceptionHandling();

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
