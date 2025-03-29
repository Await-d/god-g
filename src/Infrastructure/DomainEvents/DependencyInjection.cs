using Microsoft.Extensions.DependencyInjection;

namespace GodApi.Infrastructure.DomainEvents
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDomainServices(this IServiceCollection services)
        {
            // 已经在 Application 层的 DependencyInjection 中注册
            // services.AddScoped<GodApi.Domain.Services.Content.IRandomContentSelectionService, GodApi.Domain.Services.Content.RandomContentSelectionService>();
            return services;
        }
    }
}