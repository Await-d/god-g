// // ******************************************************************
// //       /\ /|       @file       FreeRouteUsageConfiguration.cs
// //       \ V/        @brief      免费路由使用记录实体配置
// //       | "")       @author     Await, 285283010@qq.com
// //       /  |
// //      /  \\        @Modified   2025-09-13 20:27
// //    *(__\_\        @Copyright  Copyright (c) , 2025-09-13 20:27 Await
// // ******************************************************************

using GodApi.Domain.Models.Content;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations.Content;

/// <summary>
/// 免费路由使用记录实体配置
/// </summary>
public class FreeRouteUsageConfiguration : IEntityTypeConfiguration<FreeRouteUsage>
{
    /// <summary>
    /// 配置免费路由使用记录实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<FreeRouteUsage> builder)
    {
        // 表名
        builder.ToTable("FreeRouteUsages");

        // 主键
        builder.HasKey(x => x.Id);

        // 索引配置 - 优化查询和统计性能
        builder.HasIndex(x => x.RouteId)
            .HasDatabaseName("IX_FreeRouteUsages_RouteId");

        builder.HasIndex(x => new { x.RouteId, x.AccessTime })
            .HasDatabaseName("IX_FreeRouteUsages_RouteId_AccessTime");

        builder.HasIndex(x => new { x.RouteId, x.IpAddress, x.AccessTime })
            .HasDatabaseName("IX_FreeRouteUsages_RouteId_IpAddress_AccessTime");

        builder.HasIndex(x => x.AccessTime)
            .HasDatabaseName("IX_FreeRouteUsages_AccessTime");

        builder.HasIndex(x => x.IpAddress)
            .HasDatabaseName("IX_FreeRouteUsages_IpAddress");

        builder.HasIndex(x => x.UserId)
            .HasDatabaseName("IX_FreeRouteUsages_UserId")
            .HasFilter("[UserId] IS NOT NULL");

        builder.HasIndex(x => x.ResponseStatus)
            .HasDatabaseName("IX_FreeRouteUsages_ResponseStatus");

        builder.HasIndex(x => x.CreatedAt)
            .HasDatabaseName("IX_FreeRouteUsages_CreatedAt");

        // 复合索引用于统计查询优化
        builder.HasIndex(x => new { x.RouteId, x.ResponseStatus, x.AccessTime })
            .HasDatabaseName("IX_FreeRouteUsages_RouteId_Status_Time");

        builder.HasIndex(x => new { x.AccessTime, x.RouteId, x.ResponseTime })
            .HasDatabaseName("IX_FreeRouteUsages_Time_RouteId_ResponseTime");

        // 属性配置
        builder.Property(x => x.Id)
            .IsRequired()
            .ValueGeneratedNever(); // 使用 Guid.NewGuid() 生成

        builder.Property(x => x.RouteId)
            .IsRequired()
            .HasComment("关联的路由ID");

        builder.Property(x => x.IpAddress)
            .IsRequired()
            .HasMaxLength(45) // 支持 IPv6
            .HasComment("访问IP地址");

        builder.Property(x => x.UserId)
            .HasComment("用户ID(可选，如果用户已认证)");

        builder.Property(x => x.AccessTime)
            .IsRequired()
            .HasComment("访问时间");

        builder.Property(x => x.RequestMethod)
            .IsRequired()
            .HasMaxLength(10)
            .HasComment("请求方法 (GET, POST, etc.)");

        builder.Property(x => x.RequestPath)
            .IsRequired()
            .HasMaxLength(500)
            .HasComment("请求路径");

        builder.Property(x => x.ResponseStatus)
            .IsRequired()
            .HasComment("响应状态码");

        builder.Property(x => x.ResponseTime)
            .IsRequired()
            .HasComment("响应时间（毫秒）");

        builder.Property(x => x.UserAgent)
            .HasMaxLength(1000)
            .HasDefaultValue("")
            .HasComment("用户代理字符串");

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasComment("创建时间");

        builder.Property(x => x.UpdatedAt)
            .HasComment("更新时间");

        // 关系配置
        builder.HasOne(x => x.Route)
            .WithMany()
            .HasForeignKey(x => x.RouteId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_FreeRouteUsages_CustomRoutes");

        // 忽略不映射的属性
        builder.Ignore(x => x.DomainEvents);
        builder.Ignore(x => x.IsSuccessful);
        builder.Ignore(x => x.IsClientError);
        builder.Ignore(x => x.IsServerError);
        builder.Ignore(x => x.IsSlowRequest);
        builder.Ignore(x => x.AccessDate);
        builder.Ignore(x => x.AccessHour);

        // 检查约束
        builder.HasCheckConstraint("CK_FreeRouteUsages_ResponseStatus", 
            "[ResponseStatus] >= 100 AND [ResponseStatus] <= 599");
        
        builder.HasCheckConstraint("CK_FreeRouteUsages_ResponseTime", 
            "[ResponseTime] >= 0");

        builder.HasCheckConstraint("CK_FreeRouteUsages_RequestMethod", 
            "[RequestMethod] IN ('GET', 'POST', 'PUT', 'DELETE', 'PATCH', 'HEAD', 'OPTIONS')");

        // 分区方案（如果需要处理大量数据）
        // 注意：分区需要在数据库级别配置，这里只是示例
        builder.HasComment("免费路由使用记录表 - 建议按 AccessTime 进行分区以优化查询性能");
    }
}