// // ******************************************************************
// //       /\ /|       @file       FreeRouteQuotaConfiguration.cs
// //       \ V/        @brief      免费路由配额实体配置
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
/// 免费路由配额实体配置
/// </summary>
public class FreeRouteQuotaConfiguration : IEntityTypeConfiguration<FreeRouteQuota>
{
    /// <summary>
    /// 配置免费路由配额实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<FreeRouteQuota> builder)
    {
        // 表名
        builder.ToTable("FreeRouteQuotas");

        // 主键
        builder.HasKey(x => x.Id);

        // 索引配置 - 优化查询性能
        builder.HasIndex(x => x.RouteId)
            .IsUnique()
            .HasDatabaseName("IX_FreeRouteQuotas_RouteId");

        builder.HasIndex(x => x.IsActive)
            .HasDatabaseName("IX_FreeRouteQuotas_IsActive");

        builder.HasIndex(x => new { x.IsActive, x.RequireAuth })
            .HasDatabaseName("IX_FreeRouteQuotas_IsActive_RequireAuth");

        builder.HasIndex(x => x.CreatedAt)
            .HasDatabaseName("IX_FreeRouteQuotas_CreatedAt");

        builder.HasIndex(x => x.UpdatedAt)
            .HasDatabaseName("IX_FreeRouteQuotas_UpdatedAt");

        // 属性配置
        builder.Property(x => x.Id)
            .IsRequired()
            .ValueGeneratedNever(); // 使用 Guid.NewGuid() 生成

        builder.Property(x => x.RouteId)
            .IsRequired()
            .HasComment("关联的路由ID");

        builder.Property(x => x.DailyLimit)
            .IsRequired()
            .HasDefaultValue(1000)
            .HasComment("每日请求限制");

        builder.Property(x => x.WeeklyLimit)
            .IsRequired()
            .HasDefaultValue(5000)
            .HasComment("每周请求限制");

        builder.Property(x => x.MonthlyLimit)
            .IsRequired()
            .HasDefaultValue(20000)
            .HasComment("每月请求限制");

        builder.Property(x => x.IpDailyLimit)
            .IsRequired()
            .HasDefaultValue(100)
            .HasComment("每IP每日请求限制");

        builder.Property(x => x.RequireAuth)
            .IsRequired()
            .HasDefaultValue(false)
            .HasComment("是否需要用户认证");

        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true)
            .HasComment("配额配置是否启用");

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasComment("创建时间");

        builder.Property(x => x.UpdatedAt)
            .HasComment("更新时间");

        // 关系配置
        builder.HasOne(x => x.Route)
            .WithOne(x => x.FreeRouteQuota)
            .HasForeignKey<FreeRouteQuota>(x => x.RouteId)
            .OnDelete(DeleteBehavior.Cascade)
            .HasConstraintName("FK_FreeRouteQuotas_CustomRoutes");

        // 忽略不映射的属性
        builder.Ignore(x => x.DomainEvents);

        // 检查约束
        builder.HasCheckConstraint("CK_FreeRouteQuotas_DailyLimit", "[DailyLimit] > 0");
        builder.HasCheckConstraint("CK_FreeRouteQuotas_WeeklyLimit", "[WeeklyLimit] > 0");
        builder.HasCheckConstraint("CK_FreeRouteQuotas_MonthlyLimit", "[MonthlyLimit] > 0");
        builder.HasCheckConstraint("CK_FreeRouteQuotas_IpDailyLimit", "[IpDailyLimit] > 0");
        builder.HasCheckConstraint("CK_FreeRouteQuotas_LimitHierarchy", 
            "[WeeklyLimit] >= [DailyLimit] AND [MonthlyLimit] >= [WeeklyLimit]");
        builder.HasCheckConstraint("CK_FreeRouteQuotas_IpLimitValid", 
            "[IpDailyLimit] <= [DailyLimit]");
    }
}