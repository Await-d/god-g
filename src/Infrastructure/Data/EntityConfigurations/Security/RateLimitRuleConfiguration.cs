using GodApi.Domain.Models.Analytics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations.Security;

/// <summary>
/// 频率限制规则实体配置 - 优化高频查询性能
/// </summary>
public class RateLimitRuleConfiguration : IEntityTypeConfiguration<RateLimitRule>
{
    /// <summary>
    /// 配置频率限制规则实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<RateLimitRule> builder)
    {
        // 表名和主键
        builder.ToTable("RateLimitRules");
        builder.HasKey(x => x.Id);

        // 基本属性配置
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100)
            .HasComment("规则名称");

        builder.Property(x => x.PathPattern)
            .IsRequired()
            .HasMaxLength(255)
            .HasComment("请求匹配模式");

        builder.Property(x => x.ApiTokenId)
            .IsRequired(false)
            .HasComment("针对特定API令牌的限制");

        builder.Property(x => x.IpAddress)
            .HasMaxLength(45) // 支持IPv6地址
            .IsRequired(false)
            .HasComment("针对特定IP的限制");

        builder.Property(x => x.HttpMethod)
            .HasMaxLength(10)
            .IsRequired(false)
            .HasComment("针对特定HTTP方法的限制");

        builder.Property(x => x.TimeWindow)
            .IsRequired()
            .HasComment("时间窗口值");

        builder.Property(x => x.TimeWindowUnit)
            .IsRequired()
            .HasConversion<int>()
            .HasComment("时间窗口单位");

        builder.Property(x => x.PolicyType)
            .IsRequired()
            .HasConversion<int>()
            .HasDefaultValue(RateLimitPolicyType.FixedWindow)
            .HasComment("限制策略类型");

        builder.Property(x => x.MaxRequests)
            .IsRequired()
            .HasComment("最大请求数量");

        builder.Property(x => x.Priority)
            .IsRequired()
            .HasDefaultValue(100)
            .HasComment("优先级，数字越小优先级越高");

        builder.Property(x => x.IsEnabled)
            .IsRequired()
            .HasDefaultValue(true)
            .HasComment("是否启用");

        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .IsRequired(false)
            .HasComment("规则描述");

        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasComment("创建时间");

        builder.Property(x => x.UpdatedAt)
            .IsRequired()
            .HasComment("更新时间");

        // 性能优化索引 - 针对高频查询场景
        // 1. 用于快速查找启用的规则
        builder.HasIndex(x => x.IsEnabled)
            .HasDatabaseName("IX_RateLimitRules_IsEnabled")
            .HasFilter("[IsEnabled] = 1");

        // 2. 复合索引：启用状态 + 优先级 + 创建时间（用于排序查询）
        builder.HasIndex(x => new { x.IsEnabled, x.Priority, x.CreatedAt })
            .HasDatabaseName("IX_RateLimitRules_EnabledPriorityCreated")
            .HasFilter("[IsEnabled] = 1");

        // 3. 路径模式索引（用于路径匹配查询）
        builder.HasIndex(x => x.PathPattern)
            .HasDatabaseName("IX_RateLimitRules_PathPattern");

        // 4. IP地址索引（用于特定IP限制查询）
        builder.HasIndex(x => x.IpAddress)
            .HasDatabaseName("IX_RateLimitRules_IpAddress")
            .HasFilter("[IpAddress] IS NOT NULL");

        // 5. API令牌ID索引（用于特定令牌限制查询）
        builder.HasIndex(x => x.ApiTokenId)
            .HasDatabaseName("IX_RateLimitRules_ApiTokenId")
            .HasFilter("[ApiTokenId] IS NOT NULL");

        // 6. HTTP方法索引（用于方法过滤）
        builder.HasIndex(x => x.HttpMethod)
            .HasDatabaseName("IX_RateLimitRules_HttpMethod")
            .HasFilter("[HttpMethod] IS NOT NULL");

        // 7. 复合索引：路径 + 方法 + 启用状态（最常用查询组合）
        builder.HasIndex(x => new { x.PathPattern, x.HttpMethod, x.IsEnabled })
            .HasDatabaseName("IX_RateLimitRules_PathMethodEnabled")
            .HasFilter("[IsEnabled] = 1");

        // 时间戳索引用于维护和清理
        builder.HasIndex(x => x.CreatedAt)
            .HasDatabaseName("IX_RateLimitRules_CreatedAt");

        builder.HasIndex(x => x.UpdatedAt)
            .HasDatabaseName("IX_RateLimitRules_UpdatedAt");

        // 忽略不映射的属性
        builder.Ignore(x => x.DomainEvents);

        // 数据验证约束
        builder.HasCheckConstraint("CK_RateLimitRules_TimeWindow", "[TimeWindow] > 0");
        builder.HasCheckConstraint("CK_RateLimitRules_MaxRequests", "[MaxRequests] > 0");
        builder.HasCheckConstraint("CK_RateLimitRules_Priority", "[Priority] >= 0");
    }
}