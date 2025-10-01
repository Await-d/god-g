using GodApi.Infrastructure.Extensions;
using GodApi.Api.Middlewares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using GodApi.Api.Extensions;
using GodApi.Api.BackgroundServices;
using GodApi.Application;
using GodApi.Infrastructure;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using GodApi.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// 添加配置文件加载逻辑，支持Docker中的外部配置
builder.Configuration.AddJsonFile("/app/config/appsettings.json", optional: true, reloadOnChange: true);

// Add services to the container.
// 使用自定义扩展方法添加OpenAPI服务
GodApi.Api.Extensions.ServiceCollectionExtensions.AddOpenApi(builder.Services);

// 添加API控制器服务
builder.Services.AddControllers();
builder.Services.AddMemoryCache();  // 添加到Startup.cs或Program.cs中

// 配置文件上传大小限制
builder.Services.Configure<IISServerOptions>(options =>
{
    options.MaxRequestBodySize = 524288000; // 500MB
});

builder.Services.Configure<KestrelServerOptions>(options =>
{
    options.Limits.MaxRequestBodySize = 524288000; // 500MB 
});

builder.Services.Configure<FormOptions>(options =>
{
    options.ValueLengthLimit = 524288000; // 500MB
    options.MultipartBodyLengthLimit = 524288000; // 500MB
    options.MultipartHeadersLengthLimit = 8192;
});

// 配置JWT认证
builder.Services.Configure<GodApi.Application.Auth.JwtSettings>(builder.Configuration.GetSection("Jwt"));
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var jwtSettings = builder.Configuration.GetSection("Jwt").Get<GodApi.Application.Auth.JwtSettings>();
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSettings.Secret)),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// 添加授权策略
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("admin"));
    options.AddPolicy("RequireUserRole", policy => policy.RequireRole("user"));

    // Git认证相关策略
    options.AddPolicy("GIT_VIEW", policy => policy.RequireAuthenticatedUser());
    options.AddPolicy("GIT_CREATE", policy => policy.RequireAuthenticatedUser());
    options.AddPolicy("GIT_EDIT", policy => policy.RequireAuthenticatedUser());
    options.AddPolicy("GIT_DELETE", policy => policy.RequireAuthenticatedUser());
    options.AddPolicy("GIT_TEST", policy => policy.RequireAuthenticatedUser());
});

// 添加数据库服务
builder.Services.AddDatabase(builder.Configuration);

// 添加仓储服务
builder.Services.AddRepositories();

// 添加领域事件服务
builder.Services.AddDomainEvents(
    typeof(GodApi.Domain.Models.Technical.Entity).Assembly,  // 领域层程序集
    typeof(GodApi.Application.DependencyInjection).Assembly,  // 应用层程序集
    typeof(GodApi.Infrastructure.Extensions.ServiceCollectionExtensions).Assembly  // 基础设施层程序集
);

// 添加领域服务
builder.Services.AddDomainServices();

// 添加缓存服务
builder.Services.AddCacheServices();

// 添加文件存储服务
builder.Services.AddFileStorage(builder.Configuration);

// 添加IP访问控制中间件配置
builder.Services.AddIpAccessControl(builder.Configuration);

// 添加频率限制中间件配置
builder.Services.AddRateLimit(builder.Configuration);

// 添加免费路由配额中间件配置
builder.Services.AddFreeRouteQuota(builder.Configuration);

// 添加CQRS服务
builder.Services.AddCqrs(
    typeof(GodApi.Domain.Models.Technical.Entity).Assembly,  // 领域层程序集
    typeof(GodApi.Application.DependencyInjection).Assembly,  // 应用层程序集
    typeof(GodApi.Infrastructure.Extensions.ServiceCollectionExtensions).Assembly  // 基础设施层程序集
);

// 添加Application层服务
builder.Services.AddApplication();

// 添加激活码系统配置
builder.Services.AddActivationCodeConfiguration(builder.Configuration);

// 添加通用加密服务配置
builder.Services.AddCryptographicServiceConfiguration(builder.Configuration);

builder.Services.AddHttpContextAccessor();

// 注册HttpClient服务（Git认证提供者需要）
builder.Services.AddHttpClient();

// 注册后台服务
builder.Services.AddHostedService<SystemMetricsCollectorService>();

// 添加CORS服务，允许所有跨域请求
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    GodApi.Api.Extensions.ApplicationBuilderExtensions.MapOpenApi(app);
}

// 添加全局异常处理中间件
app.UseGlobalExceptionHandling();

app.UseHttpsRedirection();

// 配置默认文件（index.html） - 必须在UseStaticFiles之前
app.UseDefaultFiles();

// 添加静态文件支持
app.UseStaticFiles();

// 使用CORS中间件
app.UseCors("AllowAll");

// 添加路由中间件
app.UseRouting();

// 初始化数据库（自动执行迁移）
app.InitializeDatabase();

// 添加认证和授权中间件
app.UseAuthentication();
app.UseAuthorization();

// 添加IP访问控制中间件
app.UseIpAccessControl();

// 添加频率限制中间件
app.UseRateLimit();

// 添加免费路由配额中间件
app.UseFreeRouteQuota();

// 映射控制器路由
app.MapControllers();

// 添加动态路由中间件
app.UseDynamicRoutes();

// 配置SPA fallback，对于不匹配API路由的请求返回index.html
app.MapFallbackToFile("index.html");

app.Run();

/// <summary>
/// Make Program class accessible for testing
/// </summary>
public partial class Program { }
