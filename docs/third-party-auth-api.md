# 第三方认证接口文档

## 1. 概述

本文档描述了GodApi系统中第三方认证提供商管理的API接口，包括创建、获取、更新和删除认证提供商的功能。这些接口用于管理系统支持的所有第三方登录服务。

## 2. 基础信息

- 基础路径: `/api/auth-providers`
- 授权要求: 除特殊说明外，所有接口需要管理员权限
- 返回格式: 所有API返回统一的`ApiResult`结构

## 3. 接口列表

### 3.1 获取所有认证提供商

获取系统中配置的所有第三方认证提供商。

- **URL**: `/api/auth-providers`
- **方法**: `GET`
- **授权**: 管理员
- **返回**: 
  ```json
  {
    "success": true,
    "message": "操作成功",
    "data": [
      {
        "id": "c7e5d3a2-b10e-4d8f-a8c9-f7e6d5c4b3a2",
        "type": "github",
        "name": "GitHub",
        "enabled": true,
        "clientId": "your-github-client-id",
        "clientSecret": "your-github-client-secret",
        "redirectUri": "http://localhost:3000/auth/github/callback",
        "scope": ["user:email", "read:user"],
        "iconUrl": null,
        "color": "#24292e",
        "order": 0,
        "autoRegister": true,
        "defaultRole": "user",
        "config": {}
      },
      // 其他认证提供商...
    ]
  }
  ```

### 3.2 获取启用的认证提供商

获取系统中已启用的所有第三方认证提供商，用于前端登录页展示。

- **URL**: `/api/auth-providers/enabled`
- **方法**: `GET`
- **授权**: 匿名访问
- **返回**: 同上，但只包含enabled=true的提供商

### 3.3 根据ID获取认证提供商

获取特定ID的认证提供商详情。

- **URL**: `/api/auth-providers/{id}`
- **方法**: `GET`
- **授权**: 管理员
- **参数**: 
  - `id`: 认证提供商ID (Guid)
- **返回**: 
  ```json
  {
    "success": true,
    "message": "操作成功",
    "data": {
      "id": "c7e5d3a2-b10e-4d8f-a8c9-f7e6d5c4b3a2",
      "type": "github",
      "name": "GitHub",
      "enabled": true,
      "clientId": "your-github-client-id",
      "clientSecret": "your-github-client-secret",
      "redirectUri": "http://localhost:3000/auth/github/callback",
      "scope": ["user:email", "read:user"],
      "iconUrl": null,
      "color": "#24292e",
      "order": 0,
      "autoRegister": true,
      "defaultRole": "user",
      "config": {}
    }
  }
  ```

### 3.4 根据类型获取认证提供商

获取特定类型的认证提供商详情。

- **URL**: `/api/auth-providers/type/{type}`
- **方法**: `GET`
- **授权**: 管理员
- **参数**: 
  - `type`: 认证类型 (string)，如"github"、"google"等
- **返回**: 与3.3格式相同

### 3.5 创建认证提供商

创建新的第三方认证提供商。

- **URL**: `/api/auth-providers`
- **方法**: `POST`
- **授权**: 管理员
- **请求体**: 
  ```json
  {
    "type": "google",
    "name": "Google",
    "enabled": true,
    "clientId": "your-google-client-id",
    "clientSecret": "your-google-client-secret",
    "redirectUri": "http://localhost:3000/auth/google/callback",
    "scope": ["email", "profile"],
    "iconUrl": null,
    "color": "#4285F4",
    "order": 1,
    "autoRegister": true,
    "defaultRole": "user",
    "config": {}
  }
  ```
- **返回**: 
  ```json
  {
    "success": true,
    "message": "创建认证提供商成功",
    "data": "d8f9e0c1-a2b3-4c5d-6e7f-8g9h0i1j2k3l"  // 新创建的提供商ID
  }
  ```

### 3.6 更新认证提供商

更新现有的第三方认证提供商信息。

- **URL**: `/api/auth-providers/{id}`
- **方法**: `PUT`
- **授权**: 管理员
- **参数**: 
  - `id`: 认证提供商ID (Guid)
- **请求体**: 
  ```json
  {
    "id": "d8f9e0c1-a2b3-4c5d-6e7f-8g9h0i1j2k3l",
    "name": "Google OAuth",
    "enabled": true,
    "clientId": "updated-google-client-id",
    "clientSecret": "updated-google-client-secret",
    "redirectUri": "http://localhost:3000/auth/google/callback",
    "scope": ["email", "profile", "openid"],
    "iconUrl": "https://example.com/google-icon.png",
    "color": "#4285F4",
    "order": 1,
    "autoRegister": true,
    "defaultRole": "user",
    "config": {"additional_param": "value"}
  }
  ```
- **返回**: 
  ```json
  {
    "success": true,
    "message": "更新认证提供商成功"
  }
  ```

### 3.7 启用认证提供商

启用特定的认证提供商。

- **URL**: `/api/auth-providers/{id}/enable`
- **方法**: `PATCH`
- **授权**: 管理员
- **参数**: 
  - `id`: 认证提供商ID (Guid)
- **返回**: 
  ```json
  {
    "success": true,
    "message": "启用认证提供商成功"
  }
  ```

### 3.8 禁用认证提供商

禁用特定的认证提供商。

- **URL**: `/api/auth-providers/{id}/disable`
- **方法**: `PATCH`
- **授权**: 管理员
- **参数**: 
  - `id`: 认证提供商ID (Guid)
- **返回**: 
  ```json
  {
    "success": true,
    "message": "禁用认证提供商成功"
  }
  ```

### 3.9 删除认证提供商

删除特定的认证提供商。

- **URL**: `/api/auth-providers/{id}`
- **方法**: `DELETE`
- **授权**: 管理员
- **参数**: 
  - `id`: 认证提供商ID (Guid)
- **返回**: 
  ```json
  {
    "success": true,
    "message": "删除认证提供商成功"
  }
  ```

## 4. 数据模型

### 4.1 认证提供商 (AuthProvider)

| 字段 | 类型 | 描述 |
|------|------|------|
| id | string (Guid) | 认证提供商唯一标识 |
| type | string | 认证类型，如github、google等 |
| name | string | 提供商显示名称 |
| enabled | boolean | 是否启用 |
| clientId | string | 客户端ID（应用标识） |
| clientSecret | string | 客户端密钥 |
| redirectUri | string | 回调URI |
| scope | string[] | 授权范围 |
| iconUrl | string | 图标URL |
| color | string | 品牌颜色（十六进制） |
| order | number | 显示顺序 |
| autoRegister | boolean | 是否自动注册新用户 |
| defaultRole | string | 自动注册用户的默认角色 |
| config | object | 额外配置项 |

## 5. 错误处理

所有接口可能返回的错误包括但不限于：

| 错误信息 | 描述 |
|---------|------|
| "未找到指定的认证提供商" | 请求的ID或类型不存在 |
| "类型为 {type} 的认证提供商已存在" | 创建时指定的类型已存在 |
| "提供的ID与路径中的ID不匹配" | 更新请求体中的ID与URL中的ID不匹配 |

## 6. 示例

### 创建GitHub认证提供商

**请求**:
```http
POST /api/auth-providers HTTP/1.1
Host: api.example.com
Authorization: Bearer {token}
Content-Type: application/json

{
  "type": "github",
  "name": "GitHub",
  "enabled": true,
  "clientId": "github-client-id",
  "clientSecret": "github-client-secret",
  "redirectUri": "https://example.com/auth/github/callback",
  "scope": ["user:email", "read:user"],
  "color": "#24292e",
  "order": 0,
  "autoRegister": true,
  "defaultRole": "user"
}
```

**响应**:
```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "success": true,
  "message": "创建认证提供商成功",
  "data": "a1b2c3d4-e5f6-g7h8-i9j0-k1l2m3n4o5p6"
}
``` 