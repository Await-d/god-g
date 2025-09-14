using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace GodApi.Infrastructure.Migrations
{
    /// <summary>
    /// 添加免费路由支持的数据库迁移
    /// </summary>
    public partial class AddFreeRouteSupport : Migration
    {
        /// <summary>
        /// 应用迁移（向上）
        /// </summary>
        /// <param name="migrationBuilder">迁移构建器</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. 为CustomRoutes表添加IsFreeRoute字段
            migrationBuilder.AddColumn<bool>(
                name: "IsFreeRoute",
                table: "CustomRoutes",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            // 2. 创建FreeRouteQuotas表
            migrationBuilder.CreateTable(
                name: "FreeRouteQuotas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    RouteId = table.Column<Guid>(type: "TEXT", nullable: false),
                    DailyLimit = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 1000),
                    WeeklyLimit = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 7000),
                    MonthlyLimit = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 30000),
                    IpDailyLimit = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 100),
                    RequireAuth = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FreeRouteQuotas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FreeRouteQuotas_CustomRoutes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "CustomRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.CheckConstraint("CK_FreeRouteQuotas_DailyLimit", "[DailyLimit] >= 0");
                    table.CheckConstraint("CK_FreeRouteQuotas_WeeklyLimit", "[WeeklyLimit] >= 0");
                    table.CheckConstraint("CK_FreeRouteQuotas_MonthlyLimit", "[MonthlyLimit] >= 0");
                    table.CheckConstraint("CK_FreeRouteQuotas_IpDailyLimit", "[IpDailyLimit] >= 0");
                },
                comment: "免费路由配额配置表");

            // 3. 创建FreeRouteUsages表
            migrationBuilder.CreateTable(
                name: "FreeRouteUsages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    RouteId = table.Column<Guid>(type: "TEXT", nullable: false),
                    IpAddress = table.Column<string>(type: "TEXT", maxLength: 45, nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: true),
                    AccessTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    RequestPath = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    RequestMethod = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    ResponseStatusCode = table.Column<int>(type: "INTEGER", nullable: false),
                    ResponseTime = table.Column<int>(type: "INTEGER", nullable: false),
                    UserAgent = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    RequestId = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    SessionId = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    Referer = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "TEXT", nullable: true),
                    IsDeleted = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false),
                    DeletedAt = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FreeRouteUsages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FreeRouteUsages_CustomRoutes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "CustomRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FreeRouteUsages_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.CheckConstraint("CK_FreeRouteUsages_ResponseStatusCode", "[ResponseStatusCode] >= 100 AND [ResponseStatusCode] <= 599");
                    table.CheckConstraint("CK_FreeRouteUsages_ResponseTime", "[ResponseTime] >= 0");
                },
                comment: "免费路由使用记录表");

            // 4. 创建索引以优化查询性能

            // FreeRouteQuotas表索引
            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteQuotas_RouteId",
                table: "FreeRouteQuotas",
                column: "RouteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteQuotas_IsActive",
                table: "FreeRouteQuotas",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteQuotas_IsDeleted",
                table: "FreeRouteQuotas",
                column: "IsDeleted");

            // FreeRouteUsages表索引
            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_RouteId",
                table: "FreeRouteUsages",
                column: "RouteId");

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_IpAddress",
                table: "FreeRouteUsages",
                column: "IpAddress");

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_UserId",
                table: "FreeRouteUsages",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_AccessTime",
                table: "FreeRouteUsages",
                column: "AccessTime");

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_RouteId_IpAddress_AccessTime",
                table: "FreeRouteUsages",
                columns: new[] { "RouteId", "IpAddress", "AccessTime" });

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_ResponseStatusCode",
                table: "FreeRouteUsages",
                column: "ResponseStatusCode");

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_IsDeleted",
                table: "FreeRouteUsages",
                column: "IsDeleted");

            // CustomRoutes表新字段索引
            migrationBuilder.CreateIndex(
                name: "IX_CustomRoutes_IsFreeRoute",
                table: "CustomRoutes",
                column: "IsFreeRoute");
        }

        /// <summary>
        /// 回滚迁移（向下）
        /// </summary>
        /// <param name="migrationBuilder">迁移构建器</param>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 删除索引
            migrationBuilder.DropIndex(
                name: "IX_CustomRoutes_IsFreeRoute",
                table: "CustomRoutes");

            migrationBuilder.DropIndex(
                name: "IX_FreeRouteUsages_IsDeleted",
                table: "FreeRouteUsages");

            migrationBuilder.DropIndex(
                name: "IX_FreeRouteUsages_ResponseStatusCode",
                table: "FreeRouteUsages");

            migrationBuilder.DropIndex(
                name: "IX_FreeRouteUsages_RouteId_IpAddress_AccessTime",
                table: "FreeRouteUsages");

            migrationBuilder.DropIndex(
                name: "IX_FreeRouteUsages_AccessTime",
                table: "FreeRouteUsages");

            migrationBuilder.DropIndex(
                name: "IX_FreeRouteUsages_UserId",
                table: "FreeRouteUsages");

            migrationBuilder.DropIndex(
                name: "IX_FreeRouteUsages_IpAddress",
                table: "FreeRouteUsages");

            migrationBuilder.DropIndex(
                name: "IX_FreeRouteUsages_RouteId",
                table: "FreeRouteUsages");

            migrationBuilder.DropIndex(
                name: "IX_FreeRouteQuotas_IsDeleted",
                table: "FreeRouteQuotas");

            migrationBuilder.DropIndex(
                name: "IX_FreeRouteQuotas_IsActive",
                table: "FreeRouteQuotas");

            migrationBuilder.DropIndex(
                name: "IX_FreeRouteQuotas_RouteId",
                table: "FreeRouteQuotas");

            // 删除表
            migrationBuilder.DropTable(
                name: "FreeRouteUsages");

            migrationBuilder.DropTable(
                name: "FreeRouteQuotas");

            // 删除列
            migrationBuilder.DropColumn(
                name: "IsFreeRoute",
                table: "CustomRoutes");
        }
    }
}