using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace GodApi.Infrastructure.Migrations
{
    /// <summary>
    /// 添加安全基础设施的数据库迁移
    /// </summary>
    public partial class AddSecurityInfrastructure : Migration
    {
        /// <summary>
        /// 应用迁移（向上）
        /// </summary>
        /// <param name="migrationBuilder">迁移构建器</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. 创建IP访问控制表
            migrationBuilder.CreateTable(
                name: "IpAccessControls",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    IpAddress = table.Column<string>(type: "TEXT", maxLength: 45, nullable: false),
                    ControlType = table.Column<int>(type: "INTEGER", nullable: false, comment: "访问控制类型：0=白名单，1=黑名单"),
                    Description = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true, comment: "描述/原因"),
                    IsEnabled = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true, comment: "是否启用"),
                    ExpiresAt = table.Column<DateTime>(type: "TEXT", nullable: true, comment: "过期时间"),
                    CreatedById = table.Column<Guid>(type: "TEXT", nullable: true, comment: "创建者ID"),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "创建时间"),
                    LastUpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "最后更新时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IpAccessControls", x => x.Id);
                    table.CheckConstraint("CK_IpAccessControls_ControlType", "[ControlType] IN (0, 1)");
                },
                comment: "IP访问控制表");

            // 2. 创建IP CIDR范围表
            migrationBuilder.CreateTable(
                name: "IpCidrRanges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    IpAccessControlId = table.Column<Guid>(type: "TEXT", nullable: false),
                    CidrNotation = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, comment: "CIDR表示法"),
                    StartIp = table.Column<string>(type: "TEXT", maxLength: 45, nullable: false, comment: "起始IP地址"),
                    EndIp = table.Column<string>(type: "TEXT", maxLength: 45, nullable: false, comment: "结束IP地址"),
                    PrefixLength = table.Column<int>(type: "INTEGER", nullable: false, comment: "前缀长度"),
                    Description = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true, comment: "描述"),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IpCidrRanges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IpCidrRanges_IpAccessControls_IpAccessControlId",
                        column: x => x.IpAccessControlId,
                        principalTable: "IpAccessControls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.CheckConstraint("CK_IpCidrRanges_PrefixLength", "[PrefixLength] >= 0 AND [PrefixLength] <= 128");
                },
                comment: "IP CIDR范围表");

            // 3. 创建频率限制规则表
            migrationBuilder.CreateTable(
                name: "RateLimitRules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false, comment: "规则名称"),
                    PathPattern = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false, comment: "请求匹配模式"),
                    ApiTokenId = table.Column<Guid>(type: "TEXT", nullable: true, comment: "针对特定API令牌的限制"),
                    IpAddress = table.Column<string>(type: "TEXT", maxLength: 45, nullable: true, comment: "针对特定IP的限制"),
                    HttpMethod = table.Column<string>(type: "TEXT", maxLength: 10, nullable: true, comment: "针对特定HTTP方法的限制"),
                    TimeWindow = table.Column<int>(type: "INTEGER", nullable: false, comment: "时间窗口值"),
                    TimeWindowUnit = table.Column<int>(type: "INTEGER", nullable: false, comment: "时间窗口单位"),
                    PolicyType = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0, comment: "限制策略类型"),
                    MaxRequests = table.Column<int>(type: "INTEGER", nullable: false, comment: "最大请求数量"),
                    Priority = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 100, comment: "优先级，数字越小优先级越高"),
                    IsEnabled = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true, comment: "是否启用"),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true, comment: "规则描述"),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "创建时间"),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "更新时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RateLimitRules", x => x.Id);
                    table.CheckConstraint("CK_RateLimitRules_TimeWindow", "[TimeWindow] > 0");
                    table.CheckConstraint("CK_RateLimitRules_MaxRequests", "[MaxRequests] > 0");
                    table.CheckConstraint("CK_RateLimitRules_Priority", "[Priority] >= 0");
                },
                comment: "频率限制规则表");

            // 4. 创建频率限制违规记录表
            migrationBuilder.CreateTable(
                name: "RateLimitViolations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    RuleId = table.Column<Guid>(type: "TEXT", nullable: false, comment: "违反的规则ID"),
                    IpAddress = table.Column<string>(type: "TEXT", maxLength: 45, nullable: false, comment: "违规IP地址"),
                    Path = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false, comment: "请求路径"),
                    Method = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false, comment: "HTTP方法"),
                    ApiTokenId = table.Column<Guid>(type: "TEXT", nullable: true, comment: "API令牌ID"),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: true, comment: "用户ID"),
                    ViolationTime = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "违规时间"),
                    RequestCount = table.Column<int>(type: "INTEGER", nullable: false, comment: "违规时的请求计数"),
                    AllowedCount = table.Column<int>(type: "INTEGER", nullable: false, comment: "允许的请求计数"),
                    UserAgent = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true, comment: "用户代理"),
                    Referer = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true, comment: "来源"),
                    BlockDuration = table.Column<int>(type: "INTEGER", nullable: true, comment: "封禁持续时间（分钟）"),
                    IsBlocked = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false, comment: "是否被封禁"),
                    UnblockedAt = table.Column<DateTime>(type: "TEXT", nullable: true, comment: "解封时间"),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RateLimitViolations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RateLimitViolations_RateLimitRules_RuleId",
                        column: x => x.RuleId,
                        principalTable: "RateLimitRules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.CheckConstraint("CK_RateLimitViolations_RequestCount", "[RequestCount] > 0");
                    table.CheckConstraint("CK_RateLimitViolations_AllowedCount", "[AllowedCount] > 0");
                },
                comment: "频率限制违规记录表");

            // 5. 创建IP访问控制索引
            migrationBuilder.CreateIndex(
                name: "IX_IpAccessControls_IpAddress_ControlType",
                table: "IpAccessControls",
                columns: new[] { "IpAddress", "ControlType" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IpAccessControls_IsEnabled",
                table: "IpAccessControls",
                column: "IsEnabled",
                filter: "[IsEnabled] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_IpAccessControls_ControlType",
                table: "IpAccessControls",
                column: "ControlType");

            migrationBuilder.CreateIndex(
                name: "IX_IpAccessControls_ExpiresAt",
                table: "IpAccessControls",
                column: "ExpiresAt",
                filter: "[ExpiresAt] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_IpAccessControls_TypeEnabledExpiry",
                table: "IpAccessControls",
                columns: new[] { "ControlType", "IsEnabled", "ExpiresAt" },
                filter: "[IsEnabled] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_IpAccessControls_IpAddress",
                table: "IpAccessControls",
                column: "IpAddress");

            migrationBuilder.CreateIndex(
                name: "IX_IpAccessControls_CreatedAt",
                table: "IpAccessControls",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_IpAccessControls_CreatedById",
                table: "IpAccessControls",
                column: "CreatedById",
                filter: "[CreatedById] IS NOT NULL");

            // 6. 创建IP CIDR范围索引
            migrationBuilder.CreateIndex(
                name: "IX_IpCidrRanges_IpAccessControlId",
                table: "IpCidrRanges",
                column: "IpAccessControlId");

            migrationBuilder.CreateIndex(
                name: "IX_IpCidrRanges_CidrNotation",
                table: "IpCidrRanges",
                column: "CidrNotation");

            migrationBuilder.CreateIndex(
                name: "IX_IpCidrRanges_StartIp_EndIp",
                table: "IpCidrRanges",
                columns: new[] { "StartIp", "EndIp" });

            // 7. 创建频率限制规则索引
            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_IsEnabled",
                table: "RateLimitRules",
                column: "IsEnabled",
                filter: "[IsEnabled] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_EnabledPriorityCreated",
                table: "RateLimitRules",
                columns: new[] { "IsEnabled", "Priority", "CreatedAt" },
                filter: "[IsEnabled] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_PathPattern",
                table: "RateLimitRules",
                column: "PathPattern");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_IpAddress",
                table: "RateLimitRules",
                column: "IpAddress",
                filter: "[IpAddress] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_ApiTokenId",
                table: "RateLimitRules",
                column: "ApiTokenId",
                filter: "[ApiTokenId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_HttpMethod",
                table: "RateLimitRules",
                column: "HttpMethod",
                filter: "[HttpMethod] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_PathMethodEnabled",
                table: "RateLimitRules",
                columns: new[] { "PathPattern", "HttpMethod", "IsEnabled" },
                filter: "[IsEnabled] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_CreatedAt",
                table: "RateLimitRules",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_UpdatedAt",
                table: "RateLimitRules",
                column: "UpdatedAt");

            // 8. 创建频率限制违规记录索引
            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_RuleId",
                table: "RateLimitViolations",
                column: "RuleId");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_IpAddress",
                table: "RateLimitViolations",
                column: "IpAddress");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_ViolationTime",
                table: "RateLimitViolations",
                column: "ViolationTime");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_IsBlocked",
                table: "RateLimitViolations",
                column: "IsBlocked");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_ApiTokenId",
                table: "RateLimitViolations",
                column: "ApiTokenId",
                filter: "[ApiTokenId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_UserId",
                table: "RateLimitViolations",
                column: "UserId",
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_UnblockedAt",
                table: "RateLimitViolations",
                column: "UnblockedAt",
                filter: "[UnblockedAt] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_IpBlocked",
                table: "RateLimitViolations",
                columns: new[] { "IpAddress", "IsBlocked", "ViolationTime" });
        }

        /// <summary>
        /// 回滚迁移（向下）
        /// </summary>
        /// <param name="migrationBuilder">迁移构建器</param>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 删除违规记录表
            migrationBuilder.DropTable(name: "RateLimitViolations");

            // 删除频率限制规则表
            migrationBuilder.DropTable(name: "RateLimitRules");

            // 删除IP CIDR范围表
            migrationBuilder.DropTable(name: "IpCidrRanges");

            // 删除IP访问控制表
            migrationBuilder.DropTable(name: "IpAccessControls");
        }
    }
}