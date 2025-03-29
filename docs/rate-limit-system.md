# 请求频率限制系统

## 1. 概述

请求频率限制系统是API安全防护的重要组成部分，用于防止API被滥用、保护服务器资源不被过度消耗。本系统支持多种限流策略，可针对不同的API路径、客户端IP、API令牌等设置不同的限制规则。

## 2. 核心功能

- **多维度限流**：支持基于API路径、HTTP方法、客户端IP地址、API令牌等多个维度进行限流
- **多种限流策略**：支持固定窗口、滑动窗口和令牌桶三种限流策略
- **可配置的时间窗口**：支持秒、分钟、小时、天等多种时间窗口单位
- **规则优先级**：通过优先级机制确保重要规则优先生效
- **IP黑名单**：支持将恶意IP加入黑名单，直接拒绝所有请求
- **违规记录**：记录所有超出限制的请求，便于后续分析和处理
- **动态调整**：支持在运行时动态添加、修改和删除限流规则

## 3. 系统架构

频率限制系统采用分层架构设计，包括：

### 3.1 领域模型层

- **RateLimitRule**：频率限制规则实体，定义限制的条件和阈值
- **RateLimitViolation**：频率限制违规记录实体，记录违规情况

### 3.2 领域服务层

- **IRateLimitService**：频率限制服务接口，定义业务逻辑操作
- **RateLimitService**：频率限制服务实现，处理具体的限流逻辑

### 3.3 仓储层

- **IRateLimitRepository**：频率限制仓储接口，定义数据访问方法

### 3.4 基础设施层（待实现）

- **RateLimitRepository**：频率限制仓储实现，负责数据的持久化
- **DistributedRateLimiter**：分布式限流器，处理分布式环境下的限流

### 3.5 应用服务层（待实现）

- **IRateLimitAppService**：频率限制应用服务接口
- **RateLimitAppService**：频率限制应用服务实现

### 3.6 API层（待实现）

- **RateLimitController**：频率限制API控制器
- **RateLimitMiddleware**：频率限制中间件，自动应用限流规则

## 4. 限流策略详解

### 4.1 固定窗口（FixedWindow）

固定窗口策略将时间划分为固定长度的区间（如每分钟或每小时），并在每个区间内限制请求数量。当时间进入新的区间时，计数器会重置。

**优点**：实现简单，易于理解
**缺点**：在窗口边界可能出现突发流量（例如，在一分钟的最后几秒和下一分钟的前几秒集中发送请求）

### 4.2 滑动窗口（SlidingWindow）

滑动窗口策略不以固定时间点为边界，而是统计过去一段时间内的请求数量。例如，限制"过去5分钟内最多100个请求"。

**优点**：避免了固定窗口边界问题
**缺点**：实现稍复杂，需要记录请求时间戳

### 4.3 令牌桶（TokenBucket）

令牌桶策略基于令牌生成速率和桶容量来限制请求。系统以固定速率向桶中添加令牌，每个请求消耗一个令牌，桶空时拒绝请求。

**优点**：可以处理突发流量，提供更平滑的限流体验
**缺点**：实现较复杂，需要定时任务生成令牌

## 5. 使用指南

### 5.1 创建限流规则

```csharp
// 示例：创建一个限制特定API路径的规则
await _rateLimitService.CreateRuleAsync(
    name: "API基本限制",
    pathPattern: "/api/v1/resources/*",
    timeWindow: 1,
    timeWindowUnit: TimeWindowUnit.Minute,
    maxRequests: 60,
    policyType: RateLimitPolicyType.FixedWindow,
    priority: 100,
    httpMethod: "GET"
);

// 示例：针对特定IP的严格限制
await _rateLimitService.CreateRuleAsync(
    name: "可疑IP限制",
    pathPattern: "/api/*",
    timeWindow: 1,
    timeWindowUnit: TimeWindowUnit.Hour,
    maxRequests: 100,
    policyType: RateLimitPolicyType.SlidingWindow,
    priority: 50,
    ipAddress: "192.168.1.100"
);
```

### 5.2 检查请求是否应该被限制

```csharp
// 在处理请求前检查
bool shouldLimit = await _rateLimitService.ShouldRateLimitRequestAsync(
    path: "/api/v1/resources/123",
    method: "GET",
    ipAddress: clientIp,
    apiTokenId: userApiTokenId
);

if (shouldLimit)
{
    // 返回429 Too Many Requests响应
    return new StatusCodeResult(429);
}

// 记录有效请求
await _rateLimitService.RecordRequestAsync(
    path: "/api/v1/resources/123",
    method: "GET",
    ipAddress: clientIp,
    apiTokenId: userApiTokenId
);

// 处理正常请求...
```

### 5.3 获取客户端当前状态

```csharp
var (currentCount, limitCount, resetTime) = await _rateLimitService.GetClientRequestCountAsync(
    path: "/api/v1/resources/123",
    method: "GET",
    ipAddress: clientIp,
    apiTokenId: userApiTokenId
);

// 可以在响应头中返回限流信息
Response.Headers.Add("X-RateLimit-Limit", limitCount.ToString());
Response.Headers.Add("X-RateLimit-Remaining", (limitCount - currentCount).ToString());
Response.Headers.Add("X-RateLimit-Reset", resetTime.TotalSeconds.ToString());
```

### 5.4 管理IP黑名单

```csharp
// 将恶意IP加入黑名单，24小时后自动解除
await _rateLimitService.BlacklistIpAsync(
    ipAddress: "192.168.1.100",
    reason: "可疑的扫描行为",
    expirationTime: DateTime.UtcNow.AddHours(24)
);

// 检查IP是否在黑名单中
bool isBlacklisted = await _rateLimitService.IsIpBlacklistedAsync("192.168.1.100");

// 从黑名单中移除IP
await _rateLimitService.RemoveIpFromBlacklistAsync("192.168.1.100");
```

## 6. 实现注意事项

### 6.1 分布式环境支持

在分布式环境中部署时，应考虑以下几点：

- 使用Redis等分布式缓存存储计数器和规则
- 确保计数器的原子性操作（使用INCR等原子操作）
- 考虑使用Lua脚本进行复杂限流逻辑的原子执行

### 6.2 性能优化

- 缓存活跃规则，避免频繁数据库查询
- 使用异步方式记录违规，不阻塞主请求流程
- 定期清理过期的计数器和违规记录

### 6.3 监控和告警

- 记录并监控被限流的请求数量
- 对频繁触发限流的客户端设置告警
- 定期分析违规记录，识别潜在的攻击模式

## 7. 未来计划

- 实现基于机器学习的自适应限流
- 支持更多限流算法（如漏桶算法）
- 提供图形化管理界面
- 增加客户端SDK，方便第三方集成

## 8. 参考资料

- [Rate Limiting Strategies and Techniques](https://cloud.google.com/solutions/rate-limiting-strategies-techniques)
- [Rate Limiting in Distributed Systems](https://konghq.com/blog/how-to-design-a-scalable-rate-limiting-algorithm/)
- [Redis Rate Limiting Pattern](https://redis.io/commands/incr#pattern-rate-limiter) 