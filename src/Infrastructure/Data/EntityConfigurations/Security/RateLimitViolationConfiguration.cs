using GodApi.Domain.Models.Analytics;
using GodApi.Domain.Models.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations.Security;

/// <summary>
/// 频率限制违规记录实体配置 - 优化分析查询性能
/// </summary>
public class RateLimitViolationConfiguration : IEntityTypeConfiguration<RateLimitViolation>
{
    /// <summary>
    /// 配置频率限制违规记录实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<RateLimitViolation> builder)
    {
        // 表名和主键
        builder.ToTable("RateLimitViolations");
        builder.HasKey(x => x.Id);

        // 基本属性配置
        builder.Property(x => x.RateLimitRuleId)
            .IsRequired()
            .HasComment("关联的频率限制规则ID");

        builder.Property(x => x.ApiTokenId)
            .IsRequired(false)
            .HasComment("API令牌ID");

        builder.Property(x => x.IpAddress)
            .IsRequired()
            .HasMaxLength(45) // 支持IPv6地址
            .HasComment("IP地址");

        builder.Property(x => x.RequestPath)
            .IsRequired()
            .HasMaxLength(255)
            .HasComment("请求路径");

        builder.Property(x => x.HttpMethod)
            .IsRequired()
            .HasMaxLength(10)
            .HasComment("HTTP方法");

        builder.Property(x => x.UserAgent)
            .HasMaxLength(500)
            .IsRequired(false)
            .HasComment("用户代理");

        builder.Property(x => x.ViolationTime)
            .IsRequired()
            .HasComment("违规时间");

        builder.Property(x => x.ViolationType)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("超出请求限制")
            .HasComment("违规类型");

        builder.Property(x => x.CurrentCount)
            .IsRequired()
            .HasComment("当前请求计数");

        builder.Property(x => x.LimitCount)
            .IsRequired()
            .HasComment("规则限制的最大请求数");

        // 外键关系
        builder.HasOne<RateLimitRule>()
            .WithMany()
            .HasForeignKey(x => x.RateLimitRuleId)
            .OnDelete(DeleteBehavior.Cascade);

        // 性能优化索引 - 针对分析和统计查询
        // 1. 违规时间索引（用于时间范围查询和清理）
        builder.HasIndex(x => x.ViolationTime)
            .HasDatabaseName("IX_RateLimitViolations_ViolationTime");

        // 2. IP地址索引（用于IP统计和分析）
        builder.HasIndex(x => x.IpAddress)
            .HasDatabaseName("IX_RateLimitViolations_IpAddress");

        // 3. 规则ID索引（用于按规则分析违规）
        builder.HasIndex(x => x.RateLimitRuleId)
            .HasDatabaseName("IX_RateLimitViolations_RuleId");

        // 4. API令牌ID索引（用于令牌相关分析）
        builder.HasIndex(x => x.ApiTokenId)
            .HasDatabaseName("IX_RateLimitViolations_ApiTokenId")
            .HasFilter("[ApiTokenId] IS NOT NULL");

        // 5. 复合索引：IP + 时间（最常用的查询组合）
        builder.HasIndex(x => new { x.IpAddress, x.ViolationTime })
            .HasDatabaseName("IX_RateLimitViolations_IpTime");

        // 6. 复合索引：规则ID + 时间（用于规则效果分析）
        builder.HasIndex(x => new { x.RateLimitRuleId, x.ViolationTime })
            .HasDatabaseName("IX_RateLimitViolations_RuleTime");

        // 7. 复合索引：时间 + 违规类型（用于统计分析）
        builder.HasIndex(x => new { x.ViolationTime, x.ViolationType })
            .HasDatabaseName("IX_RateLimitViolations_TimeType");

        // 8. 请求路径索引（用于路径统计）
        builder.HasIndex(x => x.RequestPath)
            .HasDatabaseName("IX_RateLimitViolations_RequestPath");

        // 9. HTTP方法索引（用于方法统计）
        builder.HasIndex(x => x.HttpMethod)
            .HasDatabaseName("IX_RateLimitViolations_HttpMethod");

        // 10. 复合索引：路径 + 方法 + 时间（用于详细分析）
        builder.HasIndex(x => new { x.RequestPath, x.HttpMethod, x.ViolationTime })
            .HasDatabaseName("IX_RateLimitViolations_PathMethodTime");

        // 忽略不映射的属性
        builder.Ignore(x => x.DomainEvents);

        // 数据验证约束
        builder.HasCheckConstraint("CK_RateLimitViolations_CurrentCount", "[CurrentCount] > 0");
        builder.HasCheckConstraint("CK_RateLimitViolations_LimitCount", "[LimitCount] > 0");
    }
}