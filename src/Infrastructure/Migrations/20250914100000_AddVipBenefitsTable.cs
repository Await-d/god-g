using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace GodApi.Infrastructure.Migrations
{
    /// <summary>
    /// 添加VIP权益表的数据库迁移
    /// </summary>
    public partial class AddVipBenefitsTable : Migration
    {
        /// <summary>
        /// 应用迁移（向上）
        /// </summary>
        /// <param name="migrationBuilder">迁移构建器</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 创建VipBenefits表
            migrationBuilder.CreateTable(
                name: "VipBenefits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    PlanId = table.Column<Guid>(type: "TEXT", nullable: false, comment: "关联的VIP计划ID"),
                    BenefitType = table.Column<int>(type: "INTEGER", nullable: false, comment: "权益类型"),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false, comment: "权益名称"),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true, comment: "权益描述"),
                    BenefitValue = table.Column<int>(type: "INTEGER", nullable: false, comment: "权益数值"),
                    Unit = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true, comment: "权益单位"),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true, comment: "是否启用"),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0, comment: "排序顺序"),
                    IconUrl = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true, comment: "权益图标URL"),
                    TemplateId = table.Column<Guid>(type: "TEXT", nullable: true, comment: "配置模板ID"),
                    Priority = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0, comment: "配置优先级"),
                    ValidFrom = table.Column<DateTime>(type: "TEXT", nullable: true, comment: "生效开始时间"),
                    ValidTo = table.Column<DateTime>(type: "TEXT", nullable: true, comment: "生效结束时间"),
                    ConfigurationJson = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true, comment: "高级配置JSON"),
                    Tags = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true, comment: "标签"),
                    IsTemplate = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false, comment: "是否为模板配置"),
                    ConditionExpression = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true, comment: "条件表达式JSON"),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "创建时间"),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true, comment: "更新时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VipBenefits", x => x.Id);
                    
                    // 检查约束
                    table.CheckConstraint("CK_VipBenefits_BenefitValue", "[BenefitValue] >= 0");
                    table.CheckConstraint("CK_VipBenefits_Priority", "[Priority] >= 0");
                    table.CheckConstraint("CK_VipBenefits_SortOrder", "[SortOrder] >= 0");
                    
                    // 外键约束 - VipSubscription
                    table.ForeignKey(
                        name: "FK_VipBenefits_VipSubscriptions_PlanId",
                        column: x => x.PlanId,
                        principalTable: "VipSubscriptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                        
                    // 外键约束 - VipBenefitTemplate（可选）
                    table.ForeignKey(
                        name: "FK_VipBenefits_VipBenefitTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "VipBenefitTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                },
                comment: "VIP权益配置表");

            // 创建索引以优化查询性能
            
            // 普通索引 - 计划ID
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefits_PlanId",
                table: "VipBenefits",
                column: "PlanId");

            // 普通索引 - 权益类型
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefits_BenefitType",
                table: "VipBenefits",
                column: "BenefitType");

            // 普通索引 - 活跃状态
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefits_IsActive",
                table: "VipBenefits",
                column: "IsActive");

            // 复合索引 - 计划ID和活跃状态
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefits_PlanId_IsActive",
                table: "VipBenefits",
                columns: new[] { "PlanId", "IsActive" });

            // 复合索引 - 权益类型和活跃状态
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefits_BenefitType_IsActive",
                table: "VipBenefits",
                columns: new[] { "BenefitType", "IsActive" });

            // 普通索引 - 模板ID
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefits_TemplateId",
                table: "VipBenefits",
                column: "TemplateId");

            // 普通索引 - 优先级
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefits_Priority",
                table: "VipBenefits",
                column: "Priority");

            // 普通索引 - 排序顺序
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefits_SortOrder",
                table: "VipBenefits",
                column: "SortOrder");

            // 普通索引 - 生效时间范围
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefits_ValidFrom",
                table: "VipBenefits",
                column: "ValidFrom");

            migrationBuilder.CreateIndex(
                name: "IX_VipBenefits_ValidTo",
                table: "VipBenefits",
                column: "ValidTo");

            // 复合索引 - 生效时间范围
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefits_ValidFrom_ValidTo",
                table: "VipBenefits",
                columns: new[] { "ValidFrom", "ValidTo" });

            // 普通索引 - 创建时间
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefits_CreatedAt",
                table: "VipBenefits",
                column: "CreatedAt");

            // 普通索引 - 更新时间
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefits_UpdatedAt",
                table: "VipBenefits",
                column: "UpdatedAt");
        }

        /// <summary>
        /// 回滚迁移（向下）
        /// </summary>
        /// <param name="migrationBuilder">迁移构建器</param>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 删除索引
            migrationBuilder.DropIndex(
                name: "IX_VipBenefits_UpdatedAt",
                table: "VipBenefits");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefits_CreatedAt",
                table: "VipBenefits");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefits_ValidFrom_ValidTo",
                table: "VipBenefits");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefits_ValidTo",
                table: "VipBenefits");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefits_ValidFrom",
                table: "VipBenefits");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefits_SortOrder",
                table: "VipBenefits");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefits_Priority",
                table: "VipBenefits");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefits_TemplateId",
                table: "VipBenefits");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefits_BenefitType_IsActive",
                table: "VipBenefits");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefits_PlanId_IsActive",
                table: "VipBenefits");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefits_IsActive",
                table: "VipBenefits");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefits_BenefitType",
                table: "VipBenefits");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefits_PlanId",
                table: "VipBenefits");

            // 删除表
            migrationBuilder.DropTable(
                name: "VipBenefits");
        }
    }
}