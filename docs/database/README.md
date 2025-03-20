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