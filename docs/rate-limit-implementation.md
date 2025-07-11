# 频率限制中间件实现文档

## 概述

频率限制中间件是一个强大的请求控制系统，用于防止API被恶意攻击或过度使用。该系统支持多种限制策略、灵活的规则配置和实时监控。

## 架构设计

### 核心组件

1. **RateLimitMiddleware** - 核心中间件
   - 位置：`src/GodApi.Api/Middleware/RateLimitMiddleware.cs`
   - 功能：拦截HTTP请求，执行频率限制检查

2. **IRateLimitService** - 业务逻辑接口
   - 位置：`src/Domain/Services/Analytics/IRateLimitService.cs`
   - 功能：定义频率限制的核心业务方法

3. **RateLimitService** - 业务逻辑实现
   - 位置：`src/Domain/Services/Analytics/RateLimitService.cs`
   - 功能：实现频率限制的核心业务逻辑

4. **IRateLimitRepository** - 数据访问接口
   - 位置：`src/Domain/Repositories/Analytics/IRateLimitRepository.cs`
   - 功能：定义频率限制数据操作方法

5. **RateLimitRepository** - 数据访问实现
   - 位置：`src/Infrastructure/Data/Repositories/RateLimitRepository.cs`
   - 功能：实现频率限制数据存储和计数器管理

### 数据模型

1. **RateLimitRule** - 频率限制规则
   - 支持路径模式匹配
   - 支持HTTP方法筛选
   - 支持IP地址和API令牌筛选
   - 支持时间窗口配置
   - 支持优先级设置

2. **RateLimitViolation** - 违规记录
   - 记录触发频率限制的请求信息
   - 用于统计和分析

## 功能特性

### 1. 灵活的规则配置
- **路径模式匹配**：支持精确匹配和通配符匹配
- **HTTP方法筛选**：可以针对特定HTTP方法设置限制
- **IP地址筛选**：可以针对特定IP设置不同的限制
- **API令牌筛选**：可以针对特定API令牌设置限制
- **优先级控制**：支持规则优先级，低数字优先级更高

### 2. 多种限制策略
- **固定窗口（FixedWindow）**：每个时间段内限制固定请求数
- **滑动窗口（SlidingWindow）**：过去一段时间内的请求数限制
- **令牌桶（TokenBucket）**：平滑处理突发流量

### 3. 高性能缓存
- **内存缓存**：使用IMemoryCache进行快速计数
- **缓存键策略**：基于规则ID、IP、API令牌和路径生成唯一键
- **自动过期**：计数器支持TTL自动清理

### 4. 实时监控
- **请求计数**：实时统计当前请求数量
- **违规记录**：记录所有触发限制的请求
- **重置时间**：提供计数器重置的剩余时间

### 5. 管理API
- **规则管理**：增删改查频率限制规则
- **计数查询**：查询客户端当前请求计数
- **计数器重置**：手动重置特定客户端的计数器
- **违规查询**：查询频率限制违规记录
- **规则测试**：测试请求是否会触发频率限制

## 配置选项

### appsettings.json 配置
```json
{
  "RateLimit": {
    "Enabled": true,
    "EnableDistributedCache": false,
    "CacheExpirationSeconds": 300,
    "IncludeRateLimitHeaders": true,
    "TooManyRequestsMessage": "Too many requests. Please try again later.",
    "ExcludedPaths": [
      "/health",
      "/swagger",
      "/api/health"
    ],
    "TrustedHeaders": [
      "CF-Connecting-IP",
      "X-Forwarded-For",
      "X-Real-IP"
    ],
    "GlobalConfig": {
      "Enabled": true,
      "TimeWindowSeconds": 60,
      "MaxRequests": 100
    }
  }
}
```

### 配置说明
- **Enabled**：是否启用频率限制
- **EnableDistributedCache**：是否启用分布式缓存（Redis）
- **CacheExpirationSeconds**：缓存过期时间
- **IncludeRateLimitHeaders**：是否在响应头中包含限制信息
- **TooManyRequestsMessage**：触发限制时的响应消息
- **ExcludedPaths**：排除的路径列表
- **TrustedHeaders**：信任的代理头部字段
- **GlobalConfig**：全局默认限制配置

## API接口

### 规则管理
- `GET /api/ratelimit/rules` - 获取所有规则
- `GET /api/ratelimit/rules/{id}` - 获取特定规则
- `POST /api/ratelimit/rules` - 创建规则
- `PUT /api/ratelimit/rules/{id}` - 更新规则
- `DELETE /api/ratelimit/rules/{id}` - 删除规则
- `POST /api/ratelimit/rules/{id}/enable` - 启用规则
- `POST /api/ratelimit/rules/{id}/disable` - 禁用规则

### 监控和测试
- `POST /api/ratelimit/client-count` - 获取客户端请求计数
- `POST /api/ratelimit/reset-counters` - 重置客户端计数器
- `GET /api/ratelimit/violations` - 获取违规记录
- `POST /api/ratelimit/test` - 测试频率限制

## 响应头

当启用响应头功能时，中间件会添加以下头部：
- `X-RateLimit-Limit`：限制数量
- `X-RateLimit-Remaining`：剩余请求数
- `X-RateLimit-Reset`：重置时间戳

## 使用示例

### 1. 创建基础API限制规则
```json
{
  "name": "API基础限制",
  "pathPattern": "/api/*",
  "timeWindow": 1,
  "timeWindowUnit": 1,
  "maxRequests": 60,
  "policyType": 0,
  "priority": 100,
  "description": "API接口每分钟最多60次请求"
}
```

### 2. 创建严格的登录限制
```json
{
  "name": "登录限制",
  "pathPattern": "/api/auth/login",
  "timeWindow": 5,
  "timeWindowUnit": 1,
  "maxRequests": 5,
  "policyType": 0,
  "priority": 10,
  "description": "登录接口每5分钟最多5次请求"
}
```

### 3. 创建特定IP的限制
```json
{
  "name": "可疑IP限制",
  "pathPattern": "*",
  "ipAddress": "192.168.1.100",
  "timeWindow": 1,
  "timeWindowUnit": 1,
  "maxRequests": 10,
  "policyType": 0,
  "priority": 50,
  "description": "特定IP的严格限制"
}
```

## 性能优化

### 1. 缓存策略
- 使用内存缓存减少数据库查询
- 规则缓存：缓存所有激活的规则
- 计数器缓存：使用TTL自动清理过期计数

### 2. 数据库优化
- 规则查询使用索引优化
- 违规记录异步写入
- 计数器操作尽量使用缓存

### 3. 算法优化
- 规则匹配使用优先级排序
- 短路评估避免不必要的计算
- 缓存键设计避免冲突

## 扩展功能

### 1. Redis支持（待实现）
- 分布式计数器
- 集群环境下的一致性
- 更强大的过期策略

### 2. 高级策略（待实现）
- 滑动窗口算法
- 令牌桶算法
- 自适应限制

### 3. 监控集成
- 与现有监控系统集成
- 实时报警
- 性能指标收集

## 测试

### 运行测试脚本
```bash
# 使频率限制测试脚本可执行
chmod +x test-rate-limit.sh

# 运行测试（默认使用 http://localhost:5101）
./test-rate-limit.sh

# 或者指定API地址
./test-rate-limit.sh http://your-api-url
```

### 测试覆盖
- 规则创建和管理
- 频率限制触发验证
- 计数器功能测试
- 路径匹配测试
- 多IP独立性测试
- 违规记录功能

## 故障排除

### 常见问题
1. **中间件未生效**
   - 检查Program.cs中是否正确注册了中间件
   - 确认配置文件中Enabled为true
   - 验证中间件的执行顺序

2. **计数器不准确**
   - 检查缓存配置
   - 验证时间窗口设置
   - 确认IP获取逻辑

3. **性能问题**
   - 优化规则数量
   - 调整缓存过期时间
   - 考虑使用Redis

### 调试技巧
- 启用详细日志记录
- 使用测试API验证规则
- 监控缓存命中率
- 检查数据库查询性能

## 安全考虑

1. **管理API安全**：所有管理接口都需要管理员权限
2. **输入验证**：严格验证所有输入参数
3. **日志记录**：记录所有敏感操作
4. **错误处理**：避免泄露内部信息

## 总结

频率限制中间件提供了一个完整的请求控制解决方案，具有以下优势：

- **高性能**：使用内存缓存实现快速响应
- **灵活配置**：支持多种规则类型和匹配模式
- **易于管理**：提供完整的管理API
- **监控友好**：支持实时监控和统计
- **扩展性强**：支持未来功能扩展

该实现为GodApi项目提供了强大的安全防护能力，能够有效防止API滥用和恶意攻击。