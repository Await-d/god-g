using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GodApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ActivationCodeSystem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "License");

            migrationBuilder.CreateTable(
                name: "ActivationCodes",
                schema: "License",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "激活码唯一标识"),
                    CodeValue = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "激活码字符串值"),
                    CodeType = table.Column<int>(type: "int", nullable: false, comment: "激活码类型"),
                    BenefitType = table.Column<int>(type: "int", nullable: true, comment: "关联的VIP权益类型"),
                    UsageLimit = table.Column<int>(type: "int", nullable: false, defaultValue: 1, comment: "最大使用次数限制"),
                    CurrentUsage = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "当前已使用次数"),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "过期时间"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "是否启用状态"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "创建者用户ID"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "创建时间"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "更新时间"),
                    Signature = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false, comment: "加密签名"),
                    Metadata = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false, comment: "扩展元数据（JSON格式）"),
                    BatchId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "批次ID（用于批量管理）"),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "备注信息")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivationCodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ApiAccessLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ApiTokenId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Path = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Method = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    RequestParams = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    ResponseBody = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StatusCode = table.Column<int>(type: "int", nullable: false),
                    IsSuccess = table.Column<bool>(type: "bit", nullable: false),
                    ResponseTimeMs = table.Column<double>(type: "float", nullable: false),
                    ResponseSizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    ErrorMessage = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    RequestId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SessionId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApiAccessLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuthProviders",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Enabled = table.Column<bool>(type: "bit", nullable: false),
                    ClientId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ClientSecret = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    RedirectUri = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Scope = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IconUrl = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Order = table.Column<int>(type: "int", nullable: false),
                    AutoRegister = table.Column<bool>(type: "bit", nullable: false),
                    DefaultRole = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Config = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuthProviders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "IpAccessControls",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false, comment: "IP地址"),
                    ControlType = table.Column<int>(type: "int", nullable: false, comment: "访问控制类型：0=白名单，1=黑名单"),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true, comment: "描述/原因"),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "是否启用"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "过期时间"),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "创建者ID"),
                    LastUpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "最后更新时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IpAccessControls", x => x.Id);
                    table.CheckConstraint("CK_IpAccessControls_ControlType", "[ControlType] IN (0, 1)");
                });

            migrationBuilder.CreateTable(
                name: "MediaCategories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ParentId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Path = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Level = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MediaCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MediaCategories_MediaCategories_ParentId",
                        column: x => x.ParentId,
                        principalTable: "MediaCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ResourceType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ActionType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RateLimitRules",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "规则名称"),
                    PathPattern = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false, comment: "请求匹配模式"),
                    ApiTokenId = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "针对特定API令牌的限制"),
                    IpAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: true, comment: "针对特定IP的限制"),
                    HttpMethod = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true, comment: "针对特定HTTP方法的限制"),
                    TimeWindow = table.Column<int>(type: "int", nullable: false, comment: "时间窗口值"),
                    TimeWindowUnit = table.Column<int>(type: "int", nullable: false, comment: "时间窗口单位"),
                    PolicyType = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "限制策略类型"),
                    MaxRequests = table.Column<int>(type: "int", nullable: false, comment: "最大请求数量"),
                    Priority = table.Column<int>(type: "int", nullable: false, defaultValue: 100, comment: "优先级，数字越小优先级越高"),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "是否启用"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "规则描述"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "更新时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RateLimitRules", x => x.Id);
                    table.CheckConstraint("CK_RateLimitRules_MaxRequests", "[MaxRequests] > 0");
                    table.CheckConstraint("CK_RateLimitRules_Priority", "[Priority] >= 0");
                    table.CheckConstraint("CK_RateLimitRules_TimeWindow", "[TimeWindow] > 0");
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsSystem = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemMetrics",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemMetrics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserResourceUsages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CustomRouteUsed = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    MediaStorageUsed = table.Column<long>(type: "bigint", nullable: false, defaultValue: 0L),
                    LastChecked = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastWarningDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserResourceUsages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AvatarUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsEmailVerified = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    VipLevel = table.Column<int>(type: "int", nullable: false),
                    LastLoginAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false, defaultValue: "Active"),
                    DisabledReason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VipBenefitTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false, comment: "模板名称"),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "模板描述"),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "默认", comment: "模板类别"),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "是否为默认模板"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "是否启用"),
                    Version = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "1.0.0", comment: "版本号"),
                    Tags = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "模板标签"),
                    ConfigurationJson = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: false, comment: "模板配置JSON"),
                    SortOrder = table.Column<int>(type: "int", nullable: false, defaultValue: 0, comment: "排序顺序"),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "创建人ID"),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "更新人ID"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "更新时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VipBenefitTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VipBenefits",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BenefitType = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BenefitValue = table.Column<int>(type: "int", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IconUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ConfigurationJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tags = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsTemplate = table.Column<bool>(type: "bit", nullable: false),
                    ConditionExpression = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VipBenefits", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VipSubscriptions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlanType = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AutoRenew = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CustomRouteLimit = table.Column<int>(type: "int", nullable: false),
                    MediaStorageLimit = table.Column<long>(type: "bigint", nullable: false),
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VipSubscriptions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActivationRecords",
                schema: "License",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "激活记录唯一标识"),
                    ActivationCodeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "关联的激活码ID"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "激活用户ID"),
                    DeviceFingerprint = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "设备指纹"),
                    IpAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false, comment: "激活时的IP地址"),
                    UserAgent = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false, comment: "用户代理信息"),
                    ActivatedAt1 = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "激活时间"),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "记录过期时间（用于临时激活）"),
                    IsValid = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "记录是否有效"),
                    ValidationErrors = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "验证错误信息"),
                    GeoLocation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "地理位置信息"),
                    OperatingSystem = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "操作系统信息"),
                    BrowserInfo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false, comment: "浏览器信息"),
                    LastValidatedAt1 = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "最后验证时间"),
                    ActivationCodeId1 = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ActivatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastValidatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActivationRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActivationRecords_ActivationCodes",
                        column: x => x.ActivationCodeId,
                        principalSchema: "License",
                        principalTable: "ActivationCodes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActivationRecords_ActivationCodes_ActivationCodeId1",
                        column: x => x.ActivationCodeId1,
                        principalSchema: "License",
                        principalTable: "ActivationCodes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "IpCidrRanges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IpAccessControlId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CidrNotation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, comment: "CIDR网段表示法"),
                    NetworkAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrefixLength = table.Column<int>(type: "int", nullable: false),
                    StartIp = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EndIp = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ControlType = table.Column<int>(type: "int", nullable: false, comment: "访问控制类型：0=白名单，1=黑名单"),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true, comment: "网段描述"),
                    IsEnabled = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "是否启用"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "过期时间"),
                    CreatedById = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "创建者ID"),
                    LastUpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "更新时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IpCidrRanges", x => x.Id);
                    table.CheckConstraint("CK_IpCidrRanges_CidrFormat", "[CidrNotation] LIKE '%/%'");
                    table.CheckConstraint("CK_IpCidrRanges_ControlType", "[ControlType] IN (0, 1)");
                    table.ForeignKey(
                        name: "FK_IpCidrRanges_IpAccessControls_IpAccessControlId",
                        column: x => x.IpAccessControlId,
                        principalTable: "IpAccessControls",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MediaFiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    FileType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SizeInMB = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Checksum = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MediaFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MediaFiles_MediaCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "MediaCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "RateLimitViolations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RateLimitRuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "关联的频率限制规则ID"),
                    RuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApiTokenId = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "API令牌ID"),
                    IpAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false, comment: "IP地址"),
                    RequestPath = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false, comment: "请求路径"),
                    HttpMethod = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, comment: "HTTP方法"),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true, comment: "用户代理"),
                    ViolationTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "违规时间"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UnblockedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ViolationType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "超出请求限制", comment: "违规类型"),
                    CurrentCount = table.Column<int>(type: "int", nullable: false, comment: "当前请求计数"),
                    LimitCount = table.Column<int>(type: "int", nullable: false, comment: "规则限制的最大请求数")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RateLimitViolations", x => x.Id);
                    table.CheckConstraint("CK_RateLimitViolations_CurrentCount", "[CurrentCount] > 0");
                    table.CheckConstraint("CK_RateLimitViolations_LimitCount", "[LimitCount] > 0");
                    table.ForeignKey(
                        name: "FK_RateLimitViolations_RateLimitRules_RateLimitRuleId",
                        column: x => x.RateLimitRuleId,
                        principalTable: "RateLimitRules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RateLimitViolations_RateLimitRules_RuleId",
                        column: x => x.RuleId,
                        principalTable: "RateLimitRules",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    PermissionsId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => new { x.PermissionsId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionsId",
                        column: x => x.PermissionsId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CustomRoutes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Path = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ResponseType = table.Column<int>(type: "int", nullable: false),
                    TargetType = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TargetUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    IsRandom = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    CacheSeconds = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    IsFreeRoute = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AccessControl = table.Column<int>(type: "int", nullable: false),
                    AccessPassword = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AccessLimit = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    AccessCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    ResponseTemplate = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomRoutes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomRoutes_MediaCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "MediaCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_CustomRoutes_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GitAuthConfigurations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PrimaryAuthType = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FallbackAuthTypesJson = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false, defaultValue: "[]", comment: "回退认证类型JSON数组"),
                    EnableAutoFallback = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    MaxRetryAttempts = table.Column<int>(type: "int", nullable: false, defaultValue: 3),
                    RetryIntervalSeconds = table.Column<int>(type: "int", nullable: false, defaultValue: 2),
                    DefaultRepositoryPattern = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EnableCredentialCaching = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    CredentialCacheExpiryMinutes = table.Column<int>(type: "int", nullable: false, defaultValue: 30),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastUsedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AdvancedOptionsJson = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true, comment: "高级配置选项JSON")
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
                });

            migrationBuilder.CreateTable(
                name: "GitCredentials",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RepositoryUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AuthType = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    EncryptedCredentialData = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false, comment: "加密存储的凭据数据"),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    LastUsedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UsageCount = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Scope = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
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
                });

            migrationBuilder.CreateTable(
                name: "UserActivities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SessionId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ActivityType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserAgent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PageTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReferrerUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ResourceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ResourceType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DeviceType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Browser = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OperatingSystem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: true),
                    EventData = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsSuccessful = table.Column<bool>(type: "bit", nullable: true),
                    ErrorMessage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserActivities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserActivities_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    RolesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.RolesId, x.UserId });
                    table.ForeignKey(
                        name: "FK_UserRoles_Roles_RolesId",
                        column: x => x.RolesId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CustomRouteFilters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileTypeFilter = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FileNameFilter = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    TagFilter = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MinSize = table.Column<long>(type: "bigint", nullable: true),
                    MaxSize = table.Column<long>(type: "bigint", nullable: true),
                    MinCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MaxCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MaxResults = table.Column<int>(type: "int", nullable: true),
                    OrderBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsAscending = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomRouteFilters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomRouteFilters_CustomRoutes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "CustomRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CustomRouteParameters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    DefaultValue = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsRequired = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    ValidationRule = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomRouteParameters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomRouteParameters_CustomRoutes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "CustomRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CustomRouteResponseStrategies",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SelectionStrategy = table.Column<int>(type: "int", nullable: false),
                    EnsureDistinct = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    UseWeightedRandom = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    WeightField = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    RotationIntervalSeconds = table.Column<int>(type: "int", nullable: false, defaultValue: 300),
                    CacheDurationSeconds = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    CacheKey = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SupportPagination = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    DefaultPageSize = table.Column<int>(type: "int", nullable: false, defaultValue: 10),
                    UsePopularityBased = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    PopularityField = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TimeSpecificRules = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    UseSeasonalRules = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    SeasonalRulesConfig = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    SessionSticky = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    UserSticky = table.Column<bool>(type: "bit", nullable: false, defaultValue: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomRouteResponseStrategies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomRouteResponseStrategies_CustomRoutes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "CustomRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FreeRouteQuotas",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "关联的路由ID"),
                    DailyLimit = table.Column<int>(type: "int", nullable: false, defaultValue: 1000, comment: "每日请求限制"),
                    WeeklyLimit = table.Column<int>(type: "int", nullable: false, defaultValue: 5000, comment: "每周请求限制"),
                    MonthlyLimit = table.Column<int>(type: "int", nullable: false, defaultValue: 20000, comment: "每月请求限制"),
                    IpDailyLimit = table.Column<int>(type: "int", nullable: false, defaultValue: 100, comment: "每IP每日请求限制"),
                    RequireAuth = table.Column<bool>(type: "bit", nullable: false, defaultValue: false, comment: "是否需要用户认证"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true, comment: "配额配置是否启用"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "更新时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FreeRouteQuotas", x => x.Id);
                    table.CheckConstraint("CK_FreeRouteQuotas_DailyLimit", "[DailyLimit] > 0");
                    table.CheckConstraint("CK_FreeRouteQuotas_IpDailyLimit", "[IpDailyLimit] > 0");
                    table.CheckConstraint("CK_FreeRouteQuotas_IpLimitValid", "[IpDailyLimit] <= [DailyLimit]");
                    table.CheckConstraint("CK_FreeRouteQuotas_LimitHierarchy", "[WeeklyLimit] >= [DailyLimit] AND [MonthlyLimit] >= [WeeklyLimit]");
                    table.CheckConstraint("CK_FreeRouteQuotas_MonthlyLimit", "[MonthlyLimit] > 0");
                    table.CheckConstraint("CK_FreeRouteQuotas_WeeklyLimit", "[WeeklyLimit] > 0");
                    table.ForeignKey(
                        name: "FK_FreeRouteQuotas_CustomRoutes",
                        column: x => x.RouteId,
                        principalTable: "CustomRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FreeRouteUsages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false, comment: "关联的路由ID"),
                    IpAddress = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false, comment: "访问IP地址"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true, comment: "用户ID(可选，如果用户已认证)"),
                    AccessTime = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "访问时间"),
                    RequestMethod = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false, comment: "请求方法 (GET, POST, etc.)"),
                    RequestPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false, comment: "请求路径"),
                    ResponseStatus = table.Column<int>(type: "int", nullable: false, comment: "响应状态码"),
                    ResponseTime = table.Column<long>(type: "bigint", nullable: false, comment: "响应时间（毫秒）"),
                    UserAgent = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false, defaultValue: "", comment: "用户代理字符串"),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, comment: "创建时间"),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true, comment: "更新时间")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FreeRouteUsages", x => x.Id);
                    table.CheckConstraint("CK_FreeRouteUsages_RequestMethod", "[RequestMethod] IN ('GET', 'POST', 'PUT', 'DELETE', 'PATCH', 'HEAD', 'OPTIONS')");
                    table.CheckConstraint("CK_FreeRouteUsages_ResponseStatus", "[ResponseStatus] >= 100 AND [ResponseStatus] <= 599");
                    table.CheckConstraint("CK_FreeRouteUsages_ResponseTime", "[ResponseTime] >= 0");
                    table.ForeignKey(
                        name: "FK_FreeRouteUsages_CustomRoutes",
                        column: x => x.RouteId,
                        principalTable: "CustomRoutes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "免费路由使用记录表 - 建议按 AccessTime 进行分区以优化查询性能");

            migrationBuilder.CreateIndex(
                name: "IX_ActivationCodes_BatchId",
                schema: "License",
                table: "ActivationCodes",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivationCodes_CodeType",
                schema: "License",
                table: "ActivationCodes",
                column: "CodeType");

            migrationBuilder.CreateIndex(
                name: "IX_ActivationCodes_CodeType_IsActive",
                schema: "License",
                table: "ActivationCodes",
                columns: new[] { "CodeType", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_ActivationCodes_CodeValue",
                schema: "License",
                table: "ActivationCodes",
                column: "CodeValue",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ActivationCodes_CreatedAt",
                schema: "License",
                table: "ActivationCodes",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_ActivationCodes_CreatedBy",
                schema: "License",
                table: "ActivationCodes",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_ActivationCodes_ExpiresAt",
                schema: "License",
                table: "ActivationCodes",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_ActivationCodes_IsActive",
                schema: "License",
                table: "ActivationCodes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_ActivationCodes_IsActive_ExpiresAt",
                schema: "License",
                table: "ActivationCodes",
                columns: new[] { "IsActive", "ExpiresAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ActivationRecords_ActivatedAt",
                schema: "License",
                table: "ActivationRecords",
                column: "ActivatedAt1");

            migrationBuilder.CreateIndex(
                name: "IX_ActivationRecords_ActivationCodeId",
                schema: "License",
                table: "ActivationRecords",
                column: "ActivationCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivationRecords_ActivationCodeId1",
                schema: "License",
                table: "ActivationRecords",
                column: "ActivationCodeId1");

            migrationBuilder.CreateIndex(
                name: "IX_ActivationRecords_ActivationCodeId_UserId",
                schema: "License",
                table: "ActivationRecords",
                columns: new[] { "ActivationCodeId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_ActivationRecords_DeviceFingerprint",
                schema: "License",
                table: "ActivationRecords",
                column: "DeviceFingerprint");

            migrationBuilder.CreateIndex(
                name: "IX_ActivationRecords_ExpiresAt",
                schema: "License",
                table: "ActivationRecords",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_ActivationRecords_IpAddress",
                schema: "License",
                table: "ActivationRecords",
                column: "IpAddress");

            migrationBuilder.CreateIndex(
                name: "IX_ActivationRecords_IsValid",
                schema: "License",
                table: "ActivationRecords",
                column: "IsValid");

            migrationBuilder.CreateIndex(
                name: "IX_ActivationRecords_IsValid_ActivatedAt",
                schema: "License",
                table: "ActivationRecords",
                columns: new[] { "IsValid", "ActivatedAt1" });

            migrationBuilder.CreateIndex(
                name: "IX_ActivationRecords_UserId",
                schema: "License",
                table: "ActivationRecords",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ActivationRecords_UserId_DeviceFingerprint",
                schema: "License",
                table: "ActivationRecords",
                columns: new[] { "UserId", "DeviceFingerprint" });

            migrationBuilder.CreateIndex(
                name: "IX_AuthProviders_Type",
                table: "AuthProviders",
                column: "Type",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomRouteFilters_RouteId",
                table: "CustomRouteFilters",
                column: "RouteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomRouteParameters_RouteId",
                table: "CustomRouteParameters",
                column: "RouteId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomRouteParameters_RouteId_Name",
                table: "CustomRouteParameters",
                columns: new[] { "RouteId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomRouteResponseStrategies_RouteId",
                table: "CustomRouteResponseStrategies",
                column: "RouteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomRouteResponseStrategies_SelectionStrategy",
                table: "CustomRouteResponseStrategies",
                column: "SelectionStrategy");

            migrationBuilder.CreateIndex(
                name: "IX_CustomRoutes_AccessControl",
                table: "CustomRoutes",
                column: "AccessControl");

            migrationBuilder.CreateIndex(
                name: "IX_CustomRoutes_CategoryId",
                table: "CustomRoutes",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomRoutes_IsActive",
                table: "CustomRoutes",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_CustomRoutes_IsFreeRoute",
                table: "CustomRoutes",
                column: "IsFreeRoute");

            migrationBuilder.CreateIndex(
                name: "IX_CustomRoutes_Path",
                table: "CustomRoutes",
                column: "Path",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomRoutes_UserId",
                table: "CustomRoutes",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteQuotas_CreatedAt",
                table: "FreeRouteQuotas",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteQuotas_IsActive",
                table: "FreeRouteQuotas",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteQuotas_IsActive_RequireAuth",
                table: "FreeRouteQuotas",
                columns: new[] { "IsActive", "RequireAuth" });

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteQuotas_RouteId",
                table: "FreeRouteQuotas",
                column: "RouteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteQuotas_UpdatedAt",
                table: "FreeRouteQuotas",
                column: "UpdatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_AccessTime",
                table: "FreeRouteUsages",
                column: "AccessTime");

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_CreatedAt",
                table: "FreeRouteUsages",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_IpAddress",
                table: "FreeRouteUsages",
                column: "IpAddress");

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_ResponseStatus",
                table: "FreeRouteUsages",
                column: "ResponseStatus");

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_RouteId",
                table: "FreeRouteUsages",
                column: "RouteId");

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_RouteId_AccessTime",
                table: "FreeRouteUsages",
                columns: new[] { "RouteId", "AccessTime" });

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_RouteId_IpAddress_AccessTime",
                table: "FreeRouteUsages",
                columns: new[] { "RouteId", "IpAddress", "AccessTime" });

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_RouteId_Status_Time",
                table: "FreeRouteUsages",
                columns: new[] { "RouteId", "ResponseStatus", "AccessTime" });

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_Time_RouteId_ResponseTime",
                table: "FreeRouteUsages",
                columns: new[] { "AccessTime", "RouteId", "ResponseTime" });

            migrationBuilder.CreateIndex(
                name: "IX_FreeRouteUsages_UserId",
                table: "FreeRouteUsages",
                column: "UserId",
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GitAuthConfigurations_LastUsedAt",
                table: "GitAuthConfigurations",
                column: "LastUsedAt");

            migrationBuilder.CreateIndex(
                name: "IX_GitAuthConfigurations_PrimaryAuthType",
                table: "GitAuthConfigurations",
                column: "PrimaryAuthType");

            migrationBuilder.CreateIndex(
                name: "IX_GitAuthConfigurations_UserId",
                table: "GitAuthConfigurations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "UX_GitAuthConfigurations_UserId_Active",
                table: "GitAuthConfigurations",
                columns: new[] { "UserId", "IsActive" },
                unique: true,
                filter: "IsActive = 1");

            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_CreatedAt",
                table: "GitCredentials",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_ExpiresAt",
                table: "GitCredentials",
                column: "ExpiresAt",
                filter: "ExpiresAt IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_IsActive",
                table: "GitCredentials",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_LastUsedAt",
                table: "GitCredentials",
                column: "LastUsedAt");

            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_UserId",
                table: "GitCredentials",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_UserId_AuthType",
                table: "GitCredentials",
                columns: new[] { "UserId", "AuthType" });

            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_UserId_IsActive_AuthType",
                table: "GitCredentials",
                columns: new[] { "UserId", "IsActive", "AuthType" });

            migrationBuilder.CreateIndex(
                name: "IX_GitCredentials_UserId_RepositoryUrl",
                table: "GitCredentials",
                columns: new[] { "UserId", "RepositoryUrl" });

            migrationBuilder.CreateIndex(
                name: "IX_IpAccessControls_ControlType",
                table: "IpAccessControls",
                column: "ControlType");

            migrationBuilder.CreateIndex(
                name: "IX_IpAccessControls_CreatedAt",
                table: "IpAccessControls",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_IpAccessControls_CreatedById",
                table: "IpAccessControls",
                column: "CreatedById",
                filter: "[CreatedById] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_IpAccessControls_ExpiresAt",
                table: "IpAccessControls",
                column: "ExpiresAt",
                filter: "[ExpiresAt] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_IpAccessControls_IpAddress",
                table: "IpAccessControls",
                column: "IpAddress");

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
                name: "IX_IpAccessControls_TypeEnabledExpiry",
                table: "IpAccessControls",
                columns: new[] { "ControlType", "IsEnabled", "ExpiresAt" },
                filter: "[IsEnabled] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_IpCidrRanges_CidrNotation",
                table: "IpCidrRanges",
                column: "CidrNotation",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IpCidrRanges_ControlType",
                table: "IpCidrRanges",
                column: "ControlType");

            migrationBuilder.CreateIndex(
                name: "IX_IpCidrRanges_CreatedAt",
                table: "IpCidrRanges",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_IpCidrRanges_CreatedById",
                table: "IpCidrRanges",
                column: "CreatedById",
                filter: "[CreatedById] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_IpCidrRanges_EnabledType",
                table: "IpCidrRanges",
                columns: new[] { "IsEnabled", "ControlType" },
                filter: "[IsEnabled] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_IpCidrRanges_ExpiresAt",
                table: "IpCidrRanges",
                column: "ExpiresAt",
                filter: "[ExpiresAt] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_IpCidrRanges_IpAccessControlId",
                table: "IpCidrRanges",
                column: "IpAccessControlId");

            migrationBuilder.CreateIndex(
                name: "IX_IpCidrRanges_IsEnabled",
                table: "IpCidrRanges",
                column: "IsEnabled",
                filter: "[IsEnabled] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_IpCidrRanges_TypeEnabledExpiry",
                table: "IpCidrRanges",
                columns: new[] { "ControlType", "IsEnabled", "ExpiresAt" },
                filter: "[IsEnabled] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_MediaCategories_Name_ParentId",
                table: "MediaCategories",
                columns: new[] { "Name", "ParentId" },
                unique: true,
                filter: "[ParentId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MediaCategories_ParentId",
                table: "MediaCategories",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_MediaCategories_Path",
                table: "MediaCategories",
                column: "Path",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MediaFiles_CategoryId",
                table: "MediaFiles",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_MediaFiles_FilePath",
                table: "MediaFiles",
                column: "FilePath");

            migrationBuilder.CreateIndex(
                name: "IX_MediaFiles_UserId_FileName",
                table: "MediaFiles",
                columns: new[] { "UserId", "FileName" });

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Name",
                table: "Permissions",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Permissions_ResourceType_ActionType",
                table: "Permissions",
                columns: new[] { "ResourceType", "ActionType" });

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_ApiTokenId",
                table: "RateLimitRules",
                column: "ApiTokenId",
                filter: "[ApiTokenId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_CreatedAt",
                table: "RateLimitRules",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_EnabledPriorityCreated",
                table: "RateLimitRules",
                columns: new[] { "IsEnabled", "Priority", "CreatedAt" },
                filter: "[IsEnabled] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_HttpMethod",
                table: "RateLimitRules",
                column: "HttpMethod",
                filter: "[HttpMethod] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_IpAddress",
                table: "RateLimitRules",
                column: "IpAddress",
                filter: "[IpAddress] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_IsEnabled",
                table: "RateLimitRules",
                column: "IsEnabled",
                filter: "[IsEnabled] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_PathMethodEnabled",
                table: "RateLimitRules",
                columns: new[] { "PathPattern", "HttpMethod", "IsEnabled" },
                filter: "[IsEnabled] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_PathPattern",
                table: "RateLimitRules",
                column: "PathPattern");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitRules_UpdatedAt",
                table: "RateLimitRules",
                column: "UpdatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_ApiTokenId",
                table: "RateLimitViolations",
                column: "ApiTokenId",
                filter: "[ApiTokenId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_HttpMethod",
                table: "RateLimitViolations",
                column: "HttpMethod");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_IpAddress",
                table: "RateLimitViolations",
                column: "IpAddress");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_IpTime",
                table: "RateLimitViolations",
                columns: new[] { "IpAddress", "ViolationTime" });

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_PathMethodTime",
                table: "RateLimitViolations",
                columns: new[] { "RequestPath", "HttpMethod", "ViolationTime" });

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_RequestPath",
                table: "RateLimitViolations",
                column: "RequestPath");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_RuleId",
                table: "RateLimitViolations",
                column: "RateLimitRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_RuleId1",
                table: "RateLimitViolations",
                column: "RuleId");

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_RuleTime",
                table: "RateLimitViolations",
                columns: new[] { "RateLimitRuleId", "ViolationTime" });

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_TimeType",
                table: "RateLimitViolations",
                columns: new[] { "ViolationTime", "ViolationType" });

            migrationBuilder.CreateIndex(
                name: "IX_RateLimitViolations_ViolationTime",
                table: "RateLimitViolations",
                column: "ViolationTime");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_RoleId",
                table: "RolePermissions",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemMetrics_Category",
                table: "SystemMetrics",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_SystemMetrics_Name_Timestamp",
                table: "SystemMetrics",
                columns: new[] { "Name", "Timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_UserActivities_UserId",
                table: "UserActivities",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserResourceUsages_UserId",
                table: "UserResourceUsages",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_UserId",
                table: "UserRoles",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_Category",
                table: "VipBenefitTemplates",
                column: "Category");

            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_Category_IsActive",
                table: "VipBenefitTemplates",
                columns: new[] { "Category", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_CreatedAt",
                table: "VipBenefitTemplates",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_IsActive",
                table: "VipBenefitTemplates",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_IsDefault",
                table: "VipBenefitTemplates",
                column: "IsDefault");

            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_IsDefault_IsActive",
                table: "VipBenefitTemplates",
                columns: new[] { "IsDefault", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_Name",
                table: "VipBenefitTemplates",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_SortOrder",
                table: "VipBenefitTemplates",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "IX_VipBenefitTemplates_UpdatedAt",
                table: "VipBenefitTemplates",
                column: "UpdatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_VipSubscriptions_EndDate",
                table: "VipSubscriptions",
                column: "EndDate");

            migrationBuilder.CreateIndex(
                name: "IX_VipSubscriptions_IsActive",
                table: "VipSubscriptions",
                column: "IsActive");

            migrationBuilder.CreateIndex(
                name: "IX_VipSubscriptions_UserId",
                table: "VipSubscriptions",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActivationRecords",
                schema: "License");

            migrationBuilder.DropTable(
                name: "ApiAccessLogs");

            migrationBuilder.DropTable(
                name: "AuthProviders");

            migrationBuilder.DropTable(
                name: "CustomRouteFilters");

            migrationBuilder.DropTable(
                name: "CustomRouteParameters");

            migrationBuilder.DropTable(
                name: "CustomRouteResponseStrategies");

            migrationBuilder.DropTable(
                name: "FreeRouteQuotas");

            migrationBuilder.DropTable(
                name: "FreeRouteUsages");

            migrationBuilder.DropTable(
                name: "GitAuthConfigurations");

            migrationBuilder.DropTable(
                name: "GitCredentials");

            migrationBuilder.DropTable(
                name: "IpCidrRanges");

            migrationBuilder.DropTable(
                name: "MediaFiles");

            migrationBuilder.DropTable(
                name: "RateLimitViolations");

            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "SystemMetrics");

            migrationBuilder.DropTable(
                name: "UserActivities");

            migrationBuilder.DropTable(
                name: "UserResourceUsages");

            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropTable(
                name: "VipBenefitTemplates");

            migrationBuilder.DropTable(
                name: "VipBenefits");

            migrationBuilder.DropTable(
                name: "VipSubscriptions");

            migrationBuilder.DropTable(
                name: "ActivationCodes",
                schema: "License");

            migrationBuilder.DropTable(
                name: "CustomRoutes");

            migrationBuilder.DropTable(
                name: "IpAccessControls");

            migrationBuilder.DropTable(
                name: "RateLimitRules");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "MediaCategories");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
