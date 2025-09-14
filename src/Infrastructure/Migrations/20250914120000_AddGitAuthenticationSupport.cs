using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace GodApi.Infrastructure.Migrations
{
    /// <summary>
    /// 添加Git认证支持的数据库迁移
    /// </summary>
    public partial class AddGitAuthenticationSupport : Migration
    {
        /// <summary>
        /// 应用迁移（向上）
        /// </summary>
        /// <param name="migrationBuilder">迁移构建器</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 创建GitCredentials表
            migrationBuilder.CreateTable(
                name: "GitCredentials",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    RepositoryUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    AuthType = table.Column<string>(type: "TEXT", nullable: false),
                    EncryptedCredentialData = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: false, comment: "加密存储的凭据数据"),
                    Description = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    LastUsedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UsageCount = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0),
                    Scope = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GitCredentials", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GitCredentials_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Git凭据表");

            // 创建GitAuthConfigurations表
            migrationBuilder.CreateTable(
                name: "GitAuthConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PrimaryAuthType = table.Column<string>(type: "TEXT", nullable: false),
                    FallbackAuthTypesJson = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false, defaultValue: "[]", comment: "回退认证类型JSON数组"),
                    EnableAutoFallback = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    MaxRetryAttempts = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 3),
                    RetryIntervalSeconds = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 2),
                    DefaultRepositoryPattern = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    EnableCredentialCaching = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    CredentialCacheExpiryMinutes = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 30),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    LastUsedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    AdvancedOptionsJson = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true, comment: "高级配置选项JSON")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GitAuthConfigurations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GitAuthConfigurations_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Git认证配置表");

            // 创建GitCredentials索引
            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_UserId",
                table: "GitCredentials",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_UserId_AuthType",
                table: "GitCredentials",
                columns: new[] { "UserId", "AuthType" });

            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_UserId_RepositoryUrl",
                table: "GitCredentials",
                columns: new[] { "UserId", "RepositoryUrl" });

            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_IsActive",
                table: "GitCredentials",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_ExpiresAt",
                table: "GitCredentials",
                column: "ExpiresAt",
                filter: "ExpiresAt IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_LastUsedAt",
                table: "GitCredentials",
                column: "LastUsedAt");

            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_CreatedAt",
                table: "GitCredentials",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_UserId_IsActive_AuthType",
                table: "GitCredentials",
                columns: new[] { "UserId", "IsActive", "AuthType" });

            // 创建GitAuthConfigurations索引
            migrationBuilder.CreateIndex(
                name: "IX_GitAuthConfigurations_UserId",
                table: "GitAuthConfigurations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_GitAuthConfigurations_UserId_IsActive",
                table: "GitAuthConfigurations",
                columns: new[] { "UserId", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_GitAuthConfigurations_PrimaryAuthType",
                table: "GitAuthConfigurations",
                column: "PrimaryAuthType");

            migrationBuilder.CreateIndex(
                name: "IX_GitAuthConfigurations_LastUsedAt",
                table: "GitAuthConfigurations",
                column: "LastUsedAt");

            // 确保每个用户只有一个活跃的配置
            migrationBuilder.CreateIndex(
                name: "UX_GitAuthConfigurations_UserId_Active",
                table: "GitAuthConfigurations",
                columns: new[] { "UserId", "IsActive" },
                unique: true,
                filter: "IsActive = 1");
        }

        /// <summary>
        /// 回滚迁移（向下）
        /// </summary>
        /// <param name="migrationBuilder">迁移构建器</param>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 删除GitAuthConfigurations表
            migrationBuilder.DropTable(
                name: "GitAuthConfigurations");

            // 删除GitCredentials表
            migrationBuilder.DropTable(
                name: "GitCredentials");
        }
    }
}