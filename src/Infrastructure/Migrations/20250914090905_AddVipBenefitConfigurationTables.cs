using Microsoft.EntityFrameworkCore.Migrations;
using System;

#nullable disable

namespace GodApi.Infrastructure.Migrations
{
    /// <summary>
    /// 添加VIP权益配置表的数据库迁移
    /// </summary>
    public partial class AddVipBenefitConfigurationTables : Migration
    {
        /// <summary>
        /// 应用迁移（向上）
        /// </summary>
        /// <param name="migrationBuilder">迁移构建器</param>
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 创建VipBenefitTemplates表
            migrationBuilder.CreateTable(
                name: "VipBenefitTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false, comment: "模板名称"),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true, comment: "模板描述"),
                    Category = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false, defaultValue: "默认", comment: "模板类别"),
                    IsDefault = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: false, comment: "是否为默认模板"),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true, comment: "是否启用"),
                    Version = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false, defaultValue: "1.0.0", comment: "版本号"),
                    Tags = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true, comment: "模板标签"),
                    ConfigurationJson = table.Column<string>(type: "TEXT", maxLength: 5000, nullable: false, comment: "模板配置JSON"),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false, defaultValue: 0, comment: "排序顺序"),
                    CreatedBy = table.Column<Guid>(type: "TEXT", nullable: true, comment: "创建人ID"),
                    UpdatedBy = table.Column<Guid>(type: "TEXT", nullable: true, comment: "更新人ID"),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false, comment: "创建时间"),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: true, comment: "更新时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VipBenefitTemplates", x => x.Id);
                    
                    // 检查约束
                    table.CheckConstraint("CK_VipBenefitTemplates_SortOrder", "[SortOrder] >= 0");
                    
                    // 外键约束（如果需要与Users表建立关系，可以取消注释）
                    // table.ForeignKey(
                    //     name: "FK_VipBenefitTemplates_Users_CreatedBy",
                    //     column: x => x.CreatedBy,
                    //     principalTable: "Users",
                    //     principalColumn: "Id",
                    //     onDelete: ReferentialAction.SetNull);
                    // 
                    // table.ForeignKey(
                    //     name: "FK_VipBenefitTemplates_Users_UpdatedBy",
                    //     column: x => x.UpdatedBy,
                    //     principalTable: "Users",
                    //     principalColumn: "Id",
                    //     onDelete: ReferentialAction.SetNull);
                },
                comment: "VIP权益模板配置表");

            // 创建索引以优化查询性能
            
            // 唯一索引 - 模板名称
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_Name",
                table: "VipBenefitTemplates",
                column: "Name",
                unique: true);

            // 普通索引 - 类别
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_Category",
                table: "VipBenefitTemplates",
                column: "Category");

            // 普通索引 - 默认模板标记
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_IsDefault",
                table: "VipBenefitTemplates",
                column: "IsDefault");

            // 普通索引 - 活跃状态
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_IsActive",
                table: "VipBenefitTemplates",
                column: "IsActive");

            // 复合索引 - 类别和活跃状态
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_Category_IsActive",
                table: "VipBenefitTemplates",
                columns: new[] { "Category", "IsActive" });

            // 复合索引 - 默认和活跃状态
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_IsDefault_IsActive",
                table: "VipBenefitTemplates",
                columns: new[] { "IsDefault", "IsActive" });

            // 普通索引 - 排序顺序
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_SortOrder",
                table: "VipBenefitTemplates",
                column: "SortOrder");

            // 普通索引 - 创建时间
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_CreatedAt",
                table: "VipBenefitTemplates",
                column: "CreatedAt");

            // 普通索引 - 更新时间
            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_UpdatedAt",
                table: "VipBenefitTemplates",
                column: "UpdatedAt");

            // 插入默认的VIP权益模板数据
            migrationBuilder.InsertData(
                table: "VipBenefitTemplates",
                columns: new[] { "Id", "Name", "Description", "Category", "IsDefault", "IsActive", "Version", "Tags", "ConfigurationJson", "SortOrder", "CreatedAt" },
                values: new object[,]
                {
                    {
                        Guid.Parse("11111111-1111-1111-1111-111111111111"),
                        "基础VIP权益",
                        "基础VIP用户权益配置模板",
                        "基础",
                        true,
                        true,
                        "1.0.0",
                        "基础,VIP,权益",
                        @"{
                            ""customRoutes"": {
                                ""limit"": 10,
                                ""description"": ""自定义路由数量限制""
                            },
                            ""mediaStorage"": {
                                ""limit"": ""1GB"",
                                ""description"": ""媒体存储空间限制""
                            },
                            ""apiRequests"": {
                                ""dailyLimit"": 10000,
                                ""description"": ""每日API请求次数限制""
                            },
                            ""features"": {
                                ""analytics"": true,
                                ""customDomain"": false,
                                ""prioritySupport"": false,
                                ""description"": ""可用功能列表""
                            }
                        }",
                        100,
                        DateTime.UtcNow
                    },
                    {
                        Guid.Parse("22222222-2222-2222-2222-222222222222"),
                        "高级VIP权益",
                        "高级VIP用户权益配置模板",
                        "高级",
                        false,
                        true,
                        "1.0.0",
                        "高级,VIP,权益",
                        @"{
                            ""customRoutes"": {
                                ""limit"": 50,
                                ""description"": ""自定义路由数量限制""
                            },
                            ""mediaStorage"": {
                                ""limit"": ""10GB"",
                                ""description"": ""媒体存储空间限制""
                            },
                            ""apiRequests"": {
                                ""dailyLimit"": 100000,
                                ""description"": ""每日API请求次数限制""
                            },
                            ""features"": {
                                ""analytics"": true,
                                ""customDomain"": true,
                                ""prioritySupport"": true,
                                ""description"": ""可用功能列表""
                            }
                        }",
                        200,
                        DateTime.UtcNow
                    },
                    {
                        Guid.Parse("33333333-3333-3333-3333-333333333333"),
                        "企业VIP权益",
                        "企业VIP用户权益配置模板",
                        "企业",
                        false,
                        true,
                        "1.0.0",
                        "企业,VIP,权益",
                        @"{
                            ""customRoutes"": {
                                ""limit"": 200,
                                ""description"": ""自定义路由数量限制""
                            },
                            ""mediaStorage"": {
                                ""limit"": ""100GB"",
                                ""description"": ""媒体存储空间限制""
                            },
                            ""apiRequests"": {
                                ""dailyLimit"": 1000000,
                                ""description"": ""每日API请求次数限制""
                            },
                            ""features"": {
                                ""analytics"": true,
                                ""customDomain"": true,
                                ""prioritySupport"": true,
                                ""whiteLabeling"": true,
                                ""description"": ""可用功能列表""
                            }
                        }",
                        300,
                        DateTime.UtcNow
                    }
                });
        }

        /// <summary>
        /// 回滚迁移（向下）
        /// </summary>
        /// <param name="migrationBuilder">迁移构建器</param>
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 删除索引
            migrationBuilder.DropIndex(
                name: "IX_VipBenefitTemplates_UpdatedAt",
                table: "VipBenefitTemplates");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefitTemplates_CreatedAt",
                table: "VipBenefitTemplates");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefitTemplates_SortOrder",
                table: "VipBenefitTemplates");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefitTemplates_IsDefault_IsActive",
                table: "VipBenefitTemplates");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefitTemplates_Category_IsActive",
                table: "VipBenefitTemplates");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefitTemplates_IsActive",
                table: "VipBenefitTemplates");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefitTemplates_IsDefault",
                table: "VipBenefitTemplates");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefitTemplates_Category",
                table: "VipBenefitTemplates");

            migrationBuilder.DropIndex(
                name: "IX_VipBenefitTemplates_Name",
                table: "VipBenefitTemplates");

            // 删除表
            migrationBuilder.DropTable(
                name: "VipBenefitTemplates");
        }
    }
}