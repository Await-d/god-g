<!--
 * @Author: Await
 * @Date: 2025-03-29 16:50:21
 * @LastEditors: Await
 * @LastEditTime: 2025-03-29 17:21:43
 * @Description: 免费路由管理功能文档
-->

# 免费路由管理功能

## 概述

免费路由功能允许管理员将指定的路由标记为免费，用户可以在一定的配额限制内免费访问这些路由。该功能支持精细的访问控制，包括IP白名单、用户认证要求、各种时间维度的使用限制等。

## 核心功能

- **路由免费标记**：将特定路由标记为免费路由
- **配额限制**：设置各种维度的访问配额
  - 每日总访问限制
  - 每周总访问限制
  - 每月总访问限制
  - 每个IP的每日访问限制
- **访问控制**：
  - IP白名单管理
  - 用户认证要求
  - 有效期控制
- **使用统计**：记录和查询免费路由的使用情况

## 架构设计

免费路由管理功能采用领域驱动设计（DDD）的架构思想，按照四层架构进行设计：

### 1. 领域层

#### 模型设计

- **FreeRouteQuota**：免费路由配额模型，定义各种访问限制
  - 每日总访问限制
  - 每周总访问限制
  - 每月总访问限制
  - 每个IP的每日访问限制
  - 用户认证要求
  - 白名单启用标记
  - 有效期控制

- **FreeRouteInfo**：免费路由信息模型，存储路由与免费标记之间的关联信息
  - 是否为免费路由
  - 关联的配额信息
  - 备注信息

- **FreeRouteIpWhitelist**：IP白名单模型，管理允许访问的IP地址
  - IP地址
  - 描述信息

- **FreeRouteUsage**：免费路由使用记录模型，记录路由的使用情况
  - 使用日期
  - IP地址
  - 用户信息（可选）
  - 请求详情

#### 服务设计

- **IFreeRouteService**：免费路由领域服务接口，定义核心业务逻辑
  - 路由免费标记管理
  - 配额设置与更新
  - IP白名单管理
  - 访问权限检查
  - 使用记录与统计

### 2. 应用层

- **IFreeRouteAppService**：免费路由应用服务接口，协调领域对象实现用例
  - 提供给API层的功能接口
  - 封装领域服务，简化调用
  - 实现用例特定的业务流程

### 3. 基础设施层

- **IFreeRouteRepository**：免费路由仓储接口，定义数据访问方法
  - 免费路由信息的增删改查
  - 配额信息的管理
  - IP白名单的管理
  - 使用记录的存储和统计查询

- **FreeRouteRepository**：仓储接口的实现
  - 使用EF Core实现数据持久化
  - 实现高效的统计查询

### 4. API层

- **FreeRouteController**：免费路由管理API控制器
  - 提供RESTful API接口
  - 使用应用服务实现功能
  - 处理用户请求和响应

## 数据模型

### FreeRouteQuota

```csharp
public class FreeRouteQuota
{
    public Guid Id { get; private set; }
    public Guid RouteId { get; private set; }
    public int DailyLimit { get; private set; }
    public int WeeklyLimit { get; private set; }
    public int MonthlyLimit { get; private set; }
    public int DailyLimitPerIp { get; private set; }
    public bool RequireAuthentication { get; private set; }
    public bool EnableWhitelist { get; private set; }
    public DateTime? EffectiveFrom { get; private set; }
    public DateTime? EffectiveTo { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    
    // 方法省略...
}
```

### FreeRouteInfo

```csharp
public class FreeRouteInfo
{
    public Guid Id { get; private set; }
    public Guid RouteId { get; private set; }
    public bool IsFreeRoute { get; private set; }
    public Guid? QuotaId { get; private set; }
    public FreeRouteQuota Quota { get; private set; }
    public IReadOnlyCollection<FreeRouteIpWhitelist> IpWhitelists { get; }
    public string Remarks { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    
    // 方法省略...
}
```

### FreeRouteIpWhitelist

```csharp
public class FreeRouteIpWhitelist
{
    public Guid Id { get; private set; }
    public Guid FreeRouteInfoId { get; private set; }
    public string IpAddress { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    // 方法省略...
}
```

### FreeRouteUsage

```csharp
public class FreeRouteUsage
{
    public Guid Id { get; private set; }
    public Guid RouteId { get; private set; }
    public Guid? UserId { get; private set; }
    public string IpAddress { get; private set; }
    public DateTime UsageDate { get; private set; }
    public string RequestId { get; private set; }
    public string RequestPath { get; private set; }
    public string RequestMethod { get; private set; }
    public int StatusCode { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    // 方法省略...
}
```

## API 接口

### 免费路由管理

| 方法 | 路径 | 描述 |
|-----|------|------|
| GET | `/api/freeroute` | 获取所有免费路由 |
| GET | `/api/freeroute/active` | 获取有效的免费路由 |
| GET | `/api/freeroute/{routeId}` | 获取指定路由的免费信息 |
| POST | `/api/freeroute/{routeId}` | 将路由设置为免费 |
| PUT | `/api/freeroute/{routeId}` | 更新免费路由配额 |
| DELETE | `/api/freeroute/{routeId}` | 取消免费路由 |

### 白名单管理

| 方法 | 路径 | 描述 |
|-----|------|------|
| GET | `/api/freeroute/{routeId}/whitelist` | 获取IP白名单 |
| POST | `/api/freeroute/{routeId}/whitelist` | 添加IP到白名单 |
| DELETE | `/api/freeroute/{routeId}/whitelist/{ip}` | 从白名单中移除IP |

### 使用统计

| 方法 | 路径 | 描述 |
|-----|------|------|
| GET | `/api/freeroute/{routeId}/stats` | 获取使用统计 |
| GET | `/api/freeroute/{routeId}/usage` | 获取详细使用记录 |

## 使用示例

### 1. 将路由标记为免费

```http
POST /api/freeroute/3fa85f64-5717-4562-b3fc-2c963f66afa6
Content-Type: application/json

{
  "dailyLimit": 1000,
  "weeklyLimit": 5000,
  "monthlyLimit": 20000,
  "dailyLimitPerIp": 10,
  "requireAuthentication": false,
  "enableWhitelist": true,
  "effectiveFrom": "2025-04-01T00:00:00Z",
  "effectiveTo": "2025-04-30T23:59:59Z",
  "remarks": "四月特别活动，免费访问"
}
```

### 2. 更新免费路由配额

```http
PUT /api/freeroute/3fa85f64-5717-4562-b3fc-2c963f66afa6
Content-Type: application/json

{
  "dailyLimit": 2000,
  "weeklyLimit": 10000,
  "monthlyLimit": 30000,
  "dailyLimitPerIp": 20,
  "requireAuthentication": true,
  "enableWhitelist": false
}
```

### 3. 添加IP到白名单

```http
POST /api/freeroute/3fa85f64-5717-4562-b3fc-2c963f66afa6/whitelist
Content-Type: application/json

{
  "ipAddress": "192.168.1.1",
  "description": "测试服务器"
}
```

### 4. 获取使用统计

```http
GET /api/freeroute/3fa85f64-5717-4562-b3fc-2c963f66afa6/stats
```

响应:

```json
{
  "todayUsage": 123,
  "weeklyUsage": 456,
  "monthlyUsage": 789,
  "todayPercentage": 12.3,
  "weeklyPercentage": 9.1,
  "monthlyPercentage": 3.9,
  "dailyLimit": 1000,
  "weeklyLimit": 5000,
  "monthlyLimit": 20000
}
```

## 实现注意事项

1. **数据库索引**：为提高查询性能，需要为以下字段添加索引：
   - `FreeRouteUsage.RouteId`
   - `FreeRouteUsage.UsageDate`
   - `FreeRouteUsage.IpAddress`
   - `FreeRouteInfo.RouteId`
   - `FreeRouteIpWhitelist.FreeRouteInfoId`

2. **使用记录表分区**：随着时间推移，使用记录表的数据量会不断增长，建议按照日期进行表分区，以提高查询效率。

3. **缓存策略**：对于频繁访问的数据，如免费路由信息、IP白名单等，建议使用缓存机制减轻数据库压力。

4. **性能考虑**：对于高并发场景，考虑使用异步方式记录使用情况，避免影响主要业务流程。

5. **安全考虑**：管理API需要严格的权限控制，只允许管理员操作。

## 未来扩展

1. **高级统计**：实现更复杂的统计功能，如按时段、按用户群体等维度进行分析。

2. **智能配额**：根据系统负载自动调整配额，在低峰期提供更高的免费额度。

3. **IP解析**：根据IP地址解析地理位置，提供基于地区的免费策略。

4. **个性化免费策略**：根据用户行为、历史使用情况等制定个性化的免费策略。

5. **API集成**：提供第三方集成API，允许合作伙伴管理自己的免费路由配额。 