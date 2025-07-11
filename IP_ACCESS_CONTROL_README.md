# IP访问控制中间件使用指南

## 🔒 功能概述

IP访问控制中间件提供了基于IP地址的访问控制功能，支持：

- **白名单模式**：只允许特定IP访问
- **黑名单模式**：禁止特定IP访问
- **IP段控制**：支持CIDR格式的网段控制
- **智能缓存**：使用内存缓存提高性能
- **代理支持**：正确获取经过代理/负载均衡器的真实IP
- **灵活配置**：可配置排除路径、错误处理策略等

## ⚙️ 配置说明

### 1. appsettings.json配置

```json
{
  "IpAccessControl": {
    "Enabled": true,
    "DefaultAllow": true,
    "AllowOnError": true,
    "CacheExpirationSeconds": 300,
    "CacheSlidingExpirationSeconds": 60,
    "ExcludedPaths": [
      "/health",
      "/swagger",
      "/api/health",
      "/api/auth/login",
      "/api/auth/register"
    ],
    "TrustedHeaders": [
      "CF-Connecting-IP",
      "X-Forwarded-For", 
      "X-Real-IP"
    ]
  }
}
```

### 2. 配置参数说明

| 参数 | 类型 | 默认值 | 说明 |
|------|------|--------|------|
| `Enabled` | bool | true | 是否启用IP访问控制 |
| `DefaultAllow` | bool | true | 当IP不在任何名单中时是否允许访问 |
| `AllowOnError` | bool | true | 检查过程中发生错误时是否允许访问 |
| `CacheExpirationSeconds` | int | 300 | 缓存绝对过期时间（秒） |
| `CacheSlidingExpirationSeconds` | int | 60 | 缓存滑动过期时间（秒） |
| `ExcludedPaths` | string[] | - | 不进行IP检查的路径列表 |
| `TrustedHeaders` | string[] | - | 用于获取真实IP的可信任头部列表 |

## 🚀 快速开始

### 1. 服务注册

在 `Program.cs` 中添加以下代码：

```csharp
// 添加IP访问控制中间件配置
builder.Services.AddIpAccessControl(builder.Configuration);

// 在中间件管道中使用
app.UseIpAccessControl();
```

### 2. 基本使用

中间件会自动拦截所有请求，根据配置进行IP检查：

```csharp
// 白名单优先：如果IP在白名单中，允许访问
// 黑名单次之：如果IP在黑名单中，拒绝访问  
// 默认策略：根据DefaultAllow配置决定
```

## 📋 API使用示例

### 1. 测试当前IP访问状态

```bash
GET /api/ipaccesscontrol/test
```

响应：
```json
{
  "success": true,
  "data": {
    "clientIp": "192.168.1.100",
    "isAllowed": true,
    "isWhitelisted": false,
    "isBlacklisted": false,
    "message": "IP被允许访问"
  }
}
```

### 2. 添加IP到白名单

```bash
POST /api/ipaccesscontrol/whitelist
Content-Type: application/json

{
  "ipAddress": "192.168.1.100",
  "reason": "开发团队IP",
  "expiresAt": "2024-12-31T23:59:59Z"
}
```

### 3. 添加IP到黑名单

```bash
POST /api/ipaccesscontrol/blacklist
Content-Type: application/json

{
  "ipAddress": "10.0.0.1",
  "reason": "恶意访问",
  "expiresAt": null
}
```

### 4. 从名单中移除IP

```bash
DELETE /api/ipaccesscontrol/whitelist/192.168.1.100
DELETE /api/ipaccesscontrol/blacklist/10.0.0.1
```

## 🔧 高级功能

### 1. IP段控制（CIDR）

```csharp
// 添加整个网段到白名单
await ipAccessControlService.AddCidrToWhitelistAsync(
    "192.168.0.0/24", 
    "内网网段", 
    null);

// 添加网段到黑名单
await ipAccessControlService.AddCidrToBlacklistAsync(
    "10.0.0.0/8", 
    "禁止的内网段", 
    DateTime.UtcNow.AddDays(30));
```

### 2. 代理环境配置

对于使用Nginx、Cloudflare等代理的环境，确保配置正确的头部：

```json
{
  "IpAccessControl": {
    "TrustedHeaders": [
      "CF-Connecting-IP",     // Cloudflare
      "X-Forwarded-For",      // 标准代理头部
      "X-Real-IP",            // Nginx代理
      "X-Client-IP"           // 其他代理
    ]
  }
}
```

### 3. 性能优化

- **缓存策略**：热点IP检查结果会被缓存，减少数据库查询
- **异步处理**：所有IP检查都是异步执行
- **批量操作**：支持批量添加/删除IP规则

## 🎯 最佳实践

### 1. 安全建议

- **最小权限原则**：只将必需的IP添加到白名单
- **定期清理**：设置合理的过期时间，定期清理无效规则
- **监控告警**：监控被拒绝的访问，及时发现异常

### 2. 性能优化

- **合理的缓存时间**：根据业务需求调整缓存过期时间
- **排除静态资源**：将静态资源路径添加到排除列表
- **数据库索引**：确保IP地址字段有适当的索引

### 3. 部署注意事项

- **负载均衡器配置**：确保真实IP正确传递
- **防火墙配合**：与网络层防火墙配合使用
- **日志监控**：关注中间件的日志输出

## 🐛 故障排除

### 1. 常见问题

**问题：无法获取真实IP**
- 检查代理配置是否正确
- 验证TrustedHeaders配置
- 查看请求头部是否包含IP信息

**问题：缓存不生效**
- 检查缓存配置参数
- 确认MemoryCache服务已注册
- 验证缓存键值是否正确

**问题：数据库连接错误**
- 检查数据库连接字符串
- 确认数据库表已创建
- 验证Entity Framework配置

### 2. 日志分析

中间件会记录以下关键日志：

```
[Warning] IP 192.168.1.1 被拒绝访问 /api/test GET
[Error] IP访问控制检查过程中发生错误，IP: 192.168.1.1
[Information] IP 192.168.1.100 被允许访问
```

## 📊 监控和统计

### 1. 性能指标

- IP检查响应时间
- 缓存命中率
- 数据库查询次数
- 被拒绝的请求数量

### 2. 业务指标

- 白名单/黑名单规则数量
- 活跃IP数量
- 访问模式分析
- 安全事件统计

## 🔄 版本兼容性

- .NET 9.0+
- Entity Framework Core 9.0+
- ASP.NET Core 9.0+

## 📝 更新日志

### v1.0.0
- ✅ 基础IP白名单/黑名单功能
- ✅ CIDR网段支持
- ✅ 内存缓存优化
- ✅ 代理IP获取
- ✅ 灵活配置选项
- ✅ 完整的API接口

---

**注意**：IP访问控制是安全策略的一部分，建议结合其他安全措施（如身份认证、授权、限流等）一起使用。