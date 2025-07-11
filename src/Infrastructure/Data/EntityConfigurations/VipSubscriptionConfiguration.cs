using GodApi.Domain.Models.Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations;

/// <summary>
/// VIP订阅实体配置
/// </summary>
public class VipSubscriptionConfiguration : IEntityTypeConfiguration<VipSubscription>
{
    /// <summary>
    /// 配置VIP订阅实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<VipSubscription> builder)
    {
        // 表名
        builder.ToTable("VipSubscriptions");
        
        // 主键
        builder.HasKey(x => x.Id);
        
        // 索引
        builder.HasIndex(x => x.UserId);
        builder.HasIndex(x => x.EndDate);
        builder.HasIndex(x => x.IsActive);
        
        // 属性配置
        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.PlanType).IsRequired().HasConversion<int>();
        builder.Property(x => x.StartDate).IsRequired();
        builder.Property(x => x.EndDate).IsRequired();
        builder.Property(x => x.AutoRenew).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.CustomRouteLimit).IsRequired();
        builder.Property(x => x.MediaStorageLimit).IsRequired();
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).IsRequired();
        
        // 忽略不映射的属性
        builder.Ignore(p => p.DomainEvents);
        
        
        // builder.HasOne<User>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
} 