using GodApi.Application;
using GodApi.Domain.Repositories;
using GodApi.Infrastructure.Data;
using GodApi.Infrastructure.Data.Repositories;
using GodApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace GodApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // 不再重复注册数据库上下文，已在 AddDatabase 中注册

        // 注册仓储
        services.AddScoped<IApiAccessLogRepository, ApiAccessLogRepository>();
        services.AddScoped<ISystemMetricRepository, SystemMetricRepository>();

        return services;
    }
}