using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using GodApi.Domain.Models.Auth;
using System.Text.Json;

namespace GodApi.Infrastructure.Data.EntityConfigurations.Auth
{
    /// <summary>
    /// 第三方认证提供商实体配置
    /// </summary>
    public class AuthProviderConfiguration : IEntityTypeConfiguration<AuthProvider>
    {
        public void Configure(EntityTypeBuilder<AuthProvider> builder)
        {
            builder.ToTable("auth_providers");

            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).ValueGeneratedNever();

            builder.Property(p => p.Type)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.Enabled)
                .IsRequired();

            builder.Property(p => p.ClientId)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.ClientSecret)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.RedirectUri)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(p => p.Scope)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, new JsonSerializerOptions()),
                    v => JsonSerializer.Deserialize<List<string>>(v, new JsonSerializerOptions()));

            builder.Property(p => p.IconUrl)
                .HasMaxLength(255);

            builder.Property(p => p.Color)
                .HasMaxLength(20);

            builder.Property(p => p.Order)
                .IsRequired();

            builder.Property(p => p.AutoRegister)
                .IsRequired();

            builder.Property(p => p.DefaultRole)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(p => p.Config)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, new JsonSerializerOptions()),
                    v => JsonSerializer.Deserialize<Dictionary<string, object>>(v, new JsonSerializerOptions()));

            builder.Property(p => p.CreatedAt)
                .IsRequired();

            builder.Property(p => p.UpdatedAt)
                .IsRequired();

            // 创建唯一索引
            builder.HasIndex(p => p.Type).IsUnique();
        }
    }
}