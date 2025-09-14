using GodApi.Domain.Models.Access;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GodApi.Infrastructure.Data.EntityConfigurations.Access;

/// <summary>
/// VIP权益模板实体配置
/// </summary>
public class VipBenefitTemplateConfiguration : IEntityTypeConfiguration<VipBenefitTemplate>
{
    /// <summary>
    /// 配置VIP权益模板实体
    /// </summary>
    /// <param name="builder">实体类型构建器</param>
    public void Configure(EntityTypeBuilder<VipBenefitTemplate> builder)
    {
        // 表名
        builder.ToTable("VipBenefitTemplates");
        
        // 主键
        builder.HasKey(x => x.Id);
        
        // 索引
        builder.HasIndex(x => x.Name).IsUnique();
        builder.HasIndex(x => x.Category);
        builder.HasIndex(x => x.IsDefault);
        builder.HasIndex(x => x.IsActive);
        builder.HasIndex(x => new { x.Category, x.IsActive });
        builder.HasIndex(x => new { x.IsDefault, x.IsActive });
        builder.HasIndex(x => x.SortOrder);
        builder.HasIndex(x => x.CreatedAt);
        builder.HasIndex(x => x.UpdatedAt);
        
        // 属性配置
        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100)
            .HasComment("模板名称");
        
        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .HasComment("模板描述");
        
        builder.Property(x => x.Category)
            .IsRequired()
            .HasMaxLength(50)
            .HasDefaultValue("默认")
            .HasComment("模板类别");
        
        builder.Property(x => x.IsDefault)
            .IsRequired()
            .HasDefaultValue(false)
            .HasComment("是否为默认模板");
        
        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true)
            .HasComment("是否启用");
        
        builder.Property(x => x.Version)
            .IsRequired()
            .HasMaxLength(20)
            .HasDefaultValue("1.0.0")
            .HasComment("版本号");
        
        builder.Property(x => x.Tags)
            .HasMaxLength(200)
            .HasComment("模板标签");
        
        builder.Property(x => x.ConfigurationJson)
            .IsRequired()
            .HasMaxLength(5000)
            .HasComment("模板配置JSON");
        
        builder.Property(x => x.SortOrder)
            .IsRequired()
            .HasDefaultValue(0)
            .HasComment("排序顺序");
        
        builder.Property(x => x.CreatedBy)
            .HasComment("创建人ID");
        
        builder.Property(x => x.UpdatedBy)
            .HasComment("更新人ID");
        
        builder.Property(x => x.CreatedAt)
            .IsRequired()
            .HasComment("创建时间");
        
        builder.Property(x => x.UpdatedAt)
            .HasComment("更新时间");
        
        // 忽略不映射的属性
        builder.Ignore(p => p.DomainEvents);
        
        // 外键关系 (如果需要与User表建立关系)
        // builder.HasOne<User>().WithMany().HasForeignKey(x => x.CreatedBy).OnDelete(DeleteBehavior.SetNull);
        // builder.HasOne<User>().WithMany().HasForeignKey(x => x.UpdatedBy).OnDelete(DeleteBehavior.SetNull);
    }
}