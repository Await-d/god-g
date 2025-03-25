# GodApi 数据库设计文档

本文档详细说明GodApi系统的数据库设计，包括数据库表结构、字段定义、索引和关系。

## 数据库概览

GodApi采用关系型数据库设计，主要包含以下表：

1. **Routes** - 存储API路由信息
2. **Media** - 存储媒体文件信息
3. **Tokens** - 存储访问令牌信息
4. **TokenPermissions** - 存储令牌权限关系
5. **AccessLogs** - 存储API访问日志
6. **MediaTags** - 存储媒体标签关系
7. **SystemSettings** - 存储系统设置

## 表结构设计

### Routes表

存储所有API路由的定义信息。

| 字段名 | 类型 | 描述 | 约束 |
|--------|------|------|------|
| id | VARCHAR(20) | 路由ID | PRIMARY KEY |
| path | VARCHAR(255) | API路径 | NOT NULL |
| method | VARCHAR(10) | HTTP方法 | NOT NULL |
| response_type | VARCHAR(20) | 响应类型(static/dynamic/proxy) | NOT NULL |
| response_body | TEXT | 响应内容 | NULL |
| response_code | INT | HTTP状态码 | NOT NULL, DEFAULT 200 |
| headers | JSON | 响应头 | NULL |
| proxy_url | VARCHAR(255) | 代理URL(仅代理类型) | NULL |
| script | TEXT | 动态响应脚本(仅动态类型) | NULL |
| status | VARCHAR(10) | 状态(active/inactive) | NOT NULL, DEFAULT 'active' |
| rate_limit | INT | 速率限制(每分钟请求数) | NULL |
| created_at | TIMESTAMP | 创建时间 | NOT NULL |
| updated_at | TIMESTAMP | 更新时间 | NOT NULL |

索引：
- 主键: `id`
- 唯一索引: `(path, method)`
- 普通索引: `status`, `created_at`

### Media表

存储上传的媒体文件信息。

| 字段名 | 类型 | 描述 | 约束 |
|--------|------|------|------|
| id | VARCHAR(20) | 媒体ID | PRIMARY KEY |
| name | VARCHAR(255) | 文件名 | NOT NULL |
| description | TEXT | 描述 | NULL |
| mime_type | VARCHAR(100) | MIME类型 | NOT NULL |
| size | BIGINT | 文件大小(字节) | NOT NULL |
| path | VARCHAR(255) | 存储路径 | NOT NULL |
| status | VARCHAR(10) | 状态(active/inactive) | NOT NULL, DEFAULT 'active' |
| created_at | TIMESTAMP | 创建时间 | NOT NULL |
| updated_at | TIMESTAMP | 更新时间 | NOT NULL |

索引：
- 主键: `id`
- 普通索引: `name`, `mime_type`, `status`, `created_at`

### Tokens表

存储API访问令牌信息。

| 字段名 | 类型 | 描述 | 约束 |
|--------|------|------|------|
| id | VARCHAR(20) | 令牌ID | PRIMARY KEY |
| key | VARCHAR(64) | 令牌值(加密存储) | UNIQUE, NOT NULL |
| name | VARCHAR(100) | 令牌名称 | NOT NULL |
| status | VARCHAR(10) | 状态(active/inactive/revoked) | NOT NULL, DEFAULT 'active' |
| expires_at | TIMESTAMP | 过期时间 | NULL (空表示永不过期) |
| created_at | TIMESTAMP | 创建时间 | NOT NULL |
| updated_at | TIMESTAMP | 更新时间 | NOT NULL |
| last_used_at | TIMESTAMP | 最后使用时间 | NULL |

索引：
- 主键: `id`
- 唯一索引: `key`
- 普通索引: `name`, `status`, `expires_at`, `created_at`

### TokenPermissions表

存储令牌与权限的关系。

| 字段名 | 类型 | 描述 | 约束 |
|--------|------|------|------|
| id | BIGINT | 记录ID | PRIMARY KEY, AUTO_INCREMENT |
| token_id | VARCHAR(20) | 令牌ID | NOT NULL, FOREIGN KEY |
| resource | VARCHAR(20) | 资源类型 | NOT NULL |
| action | VARCHAR(20) | 操作类型 | NOT NULL |
| created_at | TIMESTAMP | 创建时间 | NOT NULL |

索引：
- 主键: `id`
- 唯一索引: `(token_id, resource, action)`
- 外键约束: `token_id` 关联 `Tokens.id`

### AccessLogs表

存储API访问日志。

| 字段名 | 类型 | 描述 | 约束 |
|--------|------|------|------|
| id | VARCHAR(20) | 日志ID | PRIMARY KEY |
| token_id | VARCHAR(20) | 令牌ID | NULL, FOREIGN KEY |
| route_id | VARCHAR(20) | 路由ID | NULL, FOREIGN KEY |
| method | VARCHAR(10) | HTTP方法 | NOT NULL |
| path | VARCHAR(255) | 请求路径 | NOT NULL |
| query_params | TEXT | 查询参数 | NULL |
| headers | JSON | 请求头 | NULL |
| body | TEXT | 请求体 | NULL |
| ip | VARCHAR(45) | IP地址 | NOT NULL |
| user_agent | TEXT | 用户代理 | NULL |
| status_code | INT | 状态码 | NOT NULL |
| response_time | INT | 响应时间(ms) | NOT NULL |
| timestamp | TIMESTAMP | 请求时间 | NOT NULL |
| country | VARCHAR(2) | 国家代码 | NULL |
| city | VARCHAR(100) | 城市 | NULL |

索引：
- 主键: `id`
- 外键约束: `token_id` 关联 `Tokens.id`, `route_id` 关联 `Routes.id`
- 普通索引: `timestamp`, `path`, `status_code`, `ip`

### MediaTags表

存储媒体与标签的关系。

| 字段名 | 类型 | 描述 | 约束 |
|--------|------|------|------|
| id | BIGINT | 记录ID | PRIMARY KEY, AUTO_INCREMENT |
| media_id | VARCHAR(20) | 媒体ID | NOT NULL, FOREIGN KEY |
| tag | VARCHAR(50) | 标签名 | NOT NULL |
| created_at | TIMESTAMP | 创建时间 | NOT NULL |

索引：
- 主键: `id`
- 唯一索引: `(media_id, tag)`
- 外键约束: `media_id` 关联 `Media.id`
- 普通索引: `tag`

### SystemSettings表

存储系统全局设置。

| 字段名 | 类型 | 描述 | 约束 |
|--------|------|------|------|
| key | VARCHAR(50) | 设置键 | PRIMARY KEY |
| value | TEXT | 设置值 | NOT NULL |
| description | TEXT | 设置描述 | NULL |
| updated_at | TIMESTAMP | 更新时间 | NOT NULL |

索引：
- 主键: `key`

## 关系图

```
Routes --|< AccessLogs
Tokens --|< AccessLogs
Tokens --|< TokenPermissions
Media --|< MediaTags
```

## ID生成策略

系统采用前缀+随机字符串的ID生成策略：

- 路由ID: `rt_` + 随机字符
- 媒体ID: `md_` + 随机字符
- 令牌ID: `tk_` + 随机字符
- 日志ID: `al_` + 随机字符

## 数据迁移策略

数据库变更通过迁移脚本管理，每个迁移脚本包含：

1. UP脚本 - 用于应用变更
2. DOWN脚本 - 用于回滚变更

迁移版本在专门的`migrations`表中跟踪。

## 数据备份策略

系统自动执行以下备份：

1. 每日增量备份
2. 每周完整备份
3. 备份文件保留30天

备份文件使用AES-256加密并存储在安全位置。

# 数据库支持

GodApi支持多种数据库，默认配置为使用SQLite数据库。项目设计支持在不同的环境中轻松切换数据库提供程序。

## 支持的数据库

- **SQLite**：默认配置，适合开发和小型部署
- **SQL Server**：适合Windows环境和企业应用
- **PostgreSQL**：适合需要高级功能的生产环境
- **MySQL**：适合Web应用和中小型部署
- **InMemory**：仅用于测试

## 配置数据库

在`appsettings.json`文件中，通过修改`Database`部分来配置数据库：

```json
"ConnectionStrings": {
  "SqliteConnection": "Data Source=GodApi.db",
  "SqlServerConnection": "Server=(localdb)\\mssqllocaldb;Database=GodApi;Trusted_Connection=True;MultipleActiveResultSets=true",
  "PostgreSqlConnection": "Host=localhost;Database=GodApi;Username=postgres;Password=postgres",
  "MySqlConnection": "Server=localhost;Database=GodApi;User=root;Password=root;"
},
"Database": {
  "ProviderType": "SQLite",
  "ConnectionStringName": "SqliteConnection",
  "EnableSensitiveDataLogging": false,
  "EnableDetailedErrors": false,
  "CommandTimeout": 30,
  "MySqlServerVersion": "8.0.0"
}
```

### 配置选项

- **ProviderType**：数据库提供程序类型，可选值：`SQLite`、`SqlServer`、`PostgreSQL`、`MySQL`、`InMemory`
- **ConnectionStringName**：连接字符串名称，对应于`ConnectionStrings`中的键
- **EnableSensitiveDataLogging**：是否启用敏感数据日志记录，仅推荐在开发环境中使用
- **EnableDetailedErrors**：是否启用详细错误信息
- **CommandTimeout**：命令超时时间（秒）
- **MySqlServerVersion**：MySQL服务器版本（仅对MySQL有效）

## 切换数据库提供程序

要切换到不同的数据库提供程序，只需修改`Database.ProviderType`和`Database.ConnectionStringName`即可：

```json
"Database": {
  "ProviderType": "PostgreSQL",
  "ConnectionStringName": "PostgreSqlConnection"
}
```

## 数据库迁移

GodApi会在应用程序启动时自动执行以下操作：

1. 尝试应用数据库迁移（使用EF Core的Migration功能）
2. 如果迁移失败，尝试创建数据库（适用于SQLite等简单数据库）
3. 可以通过实现`SeedData`方法来初始化基础数据

### 手动执行迁移

开发过程中，可以使用EF Core CLI工具手动执行迁移：

```bash
# 添加新迁移
dotnet ef migrations add <迁移名称> -p src/Infrastructure -s src/GodApi.Api

# 更新数据库
dotnet ef database update -p src/Infrastructure -s src/GodApi.Api
```

## 数据库提供程序特定配置

### SQLite

SQLite数据库文件会默认创建在应用程序根目录，通过修改连接字符串可以改变其位置：

```json
"SqliteConnection": "Data Source=Data/GodApi.db"
```

### SQL Server

SQL Server连接支持完整的连接字符串选项，并配置了自动重试以提高可靠性。

### PostgreSQL

PostgreSQL配置支持所有Npgsql参数，包括自动重试功能。

### MySQL

MySQL配置使用Pomelo.EntityFrameworkCore.MySql库，需要指定服务器版本。 