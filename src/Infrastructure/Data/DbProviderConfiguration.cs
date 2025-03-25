namespace GodApi.Infrastructure.Data;

/// <summary>
/// 数据库提供程序类型
/// </summary>
public enum DbProviderType
{
    /// <summary>
    /// SQLite
    /// </summary>
    SQLite,
    
    /// <summary>
    /// SQL Server
    /// </summary>
    SqlServer,
    
    /// <summary>
    /// PostgreSQL
    /// </summary>
    PostgreSQL,
    
    /// <summary>
    /// MySQL
    /// </summary>
    MySQL,
    
    /// <summary>
    /// 内存数据库（用于测试）
    /// </summary>
    InMemory
}

/// <summary>
/// 数据库提供程序配置
/// </summary>
public class DbProviderConfiguration
{
    /// <summary>
    /// 数据库提供程序类型
    /// </summary>
    public DbProviderType ProviderType { get; set; } = DbProviderType.SQLite;
    
    /// <summary>
    /// 连接字符串
    /// </summary>
    public string ConnectionString { get; set; }
    
    /// <summary>
    /// 连接字符串名称
    /// </summary>
    public string ConnectionStringName { get; set; } = "SqliteConnection";
    
    /// <summary>
    /// 是否启用敏感数据日志
    /// </summary>
    public bool EnableSensitiveDataLogging { get; set; } = false;
    
    /// <summary>
    /// 是否启用详细错误消息
    /// </summary>
    public bool EnableDetailedErrors { get; set; } = false;
    
    /// <summary>
    /// 迁移程序集名称（可选）
    /// </summary>
    public string MigrationsAssembly { get; set; }
    
    /// <summary>
    /// 命令超时（秒）
    /// </summary>
    public int? CommandTimeout { get; set; }
    
    /// <summary>
    /// MySQL服务器版本（仅对MySQL有效）
    /// </summary>
    public string MySqlServerVersion { get; set; } = "8.0.0";
} 