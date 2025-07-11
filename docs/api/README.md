# GodApi API设计文档

本文档详细说明GodApi系统的API设计，包括API结构、认证机制、错误处理和各模块API接口定义。

## API基本信息

- **基础URL**: `/api/v1`
- **数据格式**: JSON
- **认证方式**: Bearer Token
- **默认分页**: 页码从1开始，默认每页20条记录

## 统一响应格式

所有API响应都遵循以下统一格式：

```json
{
  "code": 200,               // 状态码，200表示成功
  "message": "Success",      // 状态消息
  "data": { ... },           // 响应数据，根据API不同而变化
  "meta": {                  // 元数据（可选，用于分页等）
    "page": 1,               // 当前页码
    "pageSize": 20,          // 每页记录数
    "total": 100,            // 总记录数
    "totalPages": 5          // 总页数
  }
}
```

## 认证与授权

### 认证方式

API使用基于令牌的认证机制：

1. 客户端通过特定接口获取访问令牌
2. 客户端在后续请求的Authorization头部中携带令牌
3. 服务器验证令牌的有效性和权限

```
Authorization: Bearer {token}
```

### 令牌管理接口

#### 创建令牌

```
POST /api/v1/tokens
```

请求体:
```json
{
  "name": "App Token",
  "permissions": ["route:read", "media:read"],
  "expiresAt": "2023-12-31T23:59:59Z"  // 可选，不提供则永不过期
}
```

响应:
```json
{
  "code": 200,
  "message": "Token created successfully",
  "data": {
    "id": "tk_123456789",
    "key": "god_tk_xxxxxxxxxxxxxxxxxx",  // 令牌值，仅在创建时返回一次
    "name": "App Token",
    "permissions": ["route:read", "media:read"],
    "createdAt": "2023-03-19T10:15:30Z",
    "expiresAt": "2023-12-31T23:59:59Z",
    "status": "active"
  }
}
```

## 错误处理

### 错误响应格式

错误响应遵循以下格式：

```json
{
  "code": 400,               // HTTP状态码
  "message": "Bad Request",  // 错误消息
  "errors": [                // 详细错误信息（可选）
    {
      "field": "name",
      "message": "Name is required"
    }
  ]
}
```

### 常见错误码

| 状态码 | 说明 |
|--------|------|
| 400 | 请求参数错误 |
| 401 | 未认证或认证失败 |
| 403 | 权限不足 |
| 404 | 资源不存在 |
| 409 | 资源冲突 |
| 422 | 请求内容无效 |
| 429 | 请求过于频繁 |
| 500 | 服务器内部错误 |

## API模块

### 1. 路由管理

#### 获取路由列表

```
GET /api/v1/routes
```

查询参数:
- `page`: 页码（默认1）
- `pageSize`: 每页数量（默认20）
- `status`: 状态过滤（active/inactive）
- `search`: 搜索关键词

响应:
```json
{
  "code": 200,
  "message": "Success",
  "data": [
    {
      "id": "rt_123456",
      "path": "/hello",
      "method": "GET",
      "responseType": "static",
      "responseBody": "Hello, World!",
      "statusCode": 200,
      "status": "active",
      "createdAt": "2023-03-15T08:30:00Z",
      "updatedAt": "2023-03-15T08:30:00Z"
    }
  ],
  "meta": {
    "page": 1,
    "pageSize": 20,
    "total": 1,
    "totalPages": 1
  }
}
```

#### 创建路由

```
POST /api/v1/routes
```

请求体:
```json
{
  "path": "/hello",
  "method": "GET",
  "responseType": "static",
  "responseBody": "Hello, World!",
  "statusCode": 200,
  "headers": {
    "Content-Type": "text/plain"
  }
}
```

响应:
```json
{
  "code": 200,
  "message": "Route created successfully",
  "data": {
    "id": "rt_123456",
    "path": "/hello",
    "method": "GET",
    "responseType": "static",
    "responseBody": "Hello, World!",
    "statusCode": 200,
    "status": "active",
    "createdAt": "2023-03-19T10:30:00Z",
    "updatedAt": "2023-03-19T10:30:00Z"
  }
}
```

### 2. 媒体管理

#### 上传媒体

```
POST /api/v1/media
```

请求体 (multipart/form-data):
- `file`: 文件数据
- `name`: 文件名称（可选）
- `description`: 文件描述（可选）
- `tags`: 标签，逗号分隔（可选）

响应:
```json
{
  "code": 200,
  "message": "Media uploaded successfully",
  "data": {
    "id": "md_123456",
    "name": "example.jpg",
    "description": "Example image",
    "mimeType": "image/jpeg",
    "size": 1024,
    "url": "/api/v1/media/md_123456/content",
    "tags": ["example", "image"],
    "status": "active",
    "createdAt": "2023-03-19T11:00:00Z"
  }
}
```

### 3. 访问控制

#### 获取令牌列表

```
GET /api/v1/tokens
```

查询参数:
- `page`: 页码（默认1）
- `pageSize`: 每页数量（默认20）
- `status`: 状态过滤（active/expired/revoked）

响应:
```json
{
  "code": 200,
  "message": "Success",
  "data": [
    {
      "id": "tk_123456",
      "name": "App Token",
      "permissions": ["route:read", "media:read"],
      "createdAt": "2023-03-18T10:15:30Z",
      "expiresAt": "2023-12-31T23:59:59Z",
      "status": "active"
    }
  ],
  "meta": {
    "page": 1,
    "pageSize": 20,
    "total": 1,
    "totalPages": 1
  }
}
```

### 4. 数据分析

#### 获取访问日志

```
GET /api/v1/analytics/logs
```

查询参数:
- `page`: 页码（默认1）
- `pageSize`: 每页数量（默认20）
- `startDate`: 开始日期（ISO8601格式）
- `endDate`: 结束日期（ISO8601格式）
- `path`: 路径过滤
- `method`: 方法过滤
- `statusCode`: 状态码过滤

响应:
```json
{
  "code": 200,
  "message": "Success",
  "data": [
    {
      "id": "al_123456",
      "timestamp": "2023-03-19T12:34:56Z",
      "ip": "192.168.1.1",
      "userAgent": "Mozilla/5.0...",
      "method": "GET",
      "path": "/hello",
      "statusCode": 200,
      "responseTime": 15,
      "tokenId": "tk_123456",
      "country": "US",
      "city": "New York"
    }
  ],
  "meta": {
    "page": 1,
    "pageSize": 20,
    "total": 1,
    "totalPages": 1
  }
}
```

## 权限系统

API使用基于资源和操作的权限系统，每个令牌可以被授予一组权限。

权限格式: `resource:action`

### 资源类型

- `route`: 路由资源
- `media`: 媒体资源
- `token`: 令牌资源
- `analytics`: 分析数据

### 操作类型

- `read`: 读取资源
- `write`: 创建或更新资源
- `delete`: 删除资源
- `admin`: 管理员级别权限（包含所有操作）

### 权限示例

- `route:read`: 读取路由列表和详情
- `route:write`: 创建和更新路由
- `route:delete`: 删除路由
- `media:admin`: 媒体资源的所有权限

## API版本控制

API使用URL路径版本控制策略。当前版本为v1，路径前缀为`/api/v1`。

未来版本将使用新的路径前缀，如`/api/v2`，以确保向后兼容性。 