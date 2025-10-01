# Design Document

## Overview

门户页面数据真实化功能的设计旨在将现有的静态展示数据替换为从后端API获取的真实数据，同时保持优秀的用户体验和系统性能。该设计复用现有的Dashboard数据服务架构，通过创建专用的Portal数据服务来适配门户页面的特殊需求，包括公开访问、缓存优化和优雅降级等特性。

设计采用模块化架构，将门户数据逻辑与Dashboard管理功能分离，确保代码可维护性的同时支持未来的功能扩展。

## Steering Document Alignment

### Technical Standards (product.md)
该设计完全符合产品文档中定义的技术标准：
- **数据驱动决策**：通过展示真实数据提升决策质量
- **用户体验优先**：保持快速响应和直观展示
- **安全第一**：确保门户只能访问公开统计信息
- **性能优化**：通过缓存和优雅降级保证高性能

### Project Structure
遵循项目现有的DDD架构模式：
- **表示层**：Portal页面组件和数据服务
- **应用层**：Portal专用的应用服务
- **领域层**：复用现有的分析和统计领域服务
- **基础设施层**：扩展现有的数据访问和缓存服务

## Code Reuse Analysis

### Existing Components to Leverage
- **DashboardController**: 作为参考模式，创建类似的Portal专用控制器
- **dashboardService.ts**: 复用数据获取模式，适配门户页面需求
- **AnalyticsService**: 直接复用系统指标和统计数据获取逻辑
- **StatCard组件**: 复用统计卡片展示组件
- **OverviewChart组件**: 复用图表展示组件，优化加载状态

### Integration Points
- **现有Dashboard API**: 通过适配器模式集成现有的统计API
- **缓存基础设施**: 扩展现有的缓存服务以支持Portal专用缓存策略
- **认证系统**: 集成但允许匿名访问公开数据
- **数据库访问**: 复用现有的Repository模式和数据访问层

## Architecture

整体架构采用分层设计，在现有Dashboard数据流基础上添加Portal专用的数据处理层：

```mermaid
graph TD
    A[Portal Home Page] --> B[Portal Data Service]
    A2[Free API Showcase] --> B
    B --> C[Portal API Controller]
    C --> D[Portal Application Service]
    D --> E[Analytics Domain Services]
    D --> F[Cache Service]
    E --> G[Database Repositories]
    F --> H[Memory Cache]

    subgraph "Existing Infrastructure"
        E
        G
    end

    subgraph "New Portal Layer"
        B
        C
        D
        F
    end

    subgraph "Frontend Components"
        A
        A2
    end
```

### Modular Design Principles
- **单一文件职责**：Portal数据服务只负责门户页面数据获取和格式化
- **组件隔离**：Portal组件与Dashboard组件独立，避免相互依赖
- **服务层分离**：创建Portal专用的应用服务层，与Dashboard服务解耦
- **工具模块化**：数据转换和缓存逻辑拆分为独立的工具模块

## Components and Interfaces

### Portal Data Service (前端)
- **Purpose:** 为门户页面提供真实数据获取服务
- **Interfaces:**
  - `getPortalStatistics(): Promise<PortalStatistics>`
  - `getAvailableAPIs(): Promise<PublicAPI[]>`
  - `getSystemHealth(): Promise<SystemHealthStatus>`
- **Dependencies:** 基础API服务层，缓存管理器
- **Reuses:** 现有的HTTP client和错误处理逻辑

### Portal API Controller (后端)
- **Purpose:** 提供门户页面专用的公开API端点
- **Interfaces:**
  - `GET /api/portal/statistics` - 获取公开统计数据
  - `GET /api/portal/system-health` - 获取系统健康状态
  - `GET /api/portal/apis` - 获取可用API列表
- **Dependencies:** Portal Application Service，缓存服务
- **Reuses:** 现有的控制器基类和响应格式模式

### Portal Application Service (后端)
- **Purpose:** 处理门户专用的业务逻辑和数据聚合
- **Interfaces:**
  - `GetPublicStatisticsAsync(): Promise<PortalStatisticsDto>`
  - `GetSystemHealthStatusAsync(): Promise<SystemHealthDto>`
  - `GetAvailableAPIsAsync(): Promise<PublicAPIDto[]>`
- **Dependencies:** 现有的Analytics服务，Repository层
- **Reuses:** 现有的DomainService和DTO映射模式

### Portal Cache Service
- **Purpose:** 为门户数据提供专用的缓存策略
- **Interfaces:**
  - `GetCachedPortalStats(): Promise<PortalStatistics>`
  - `InvalidatePortalCache(): void`
  - `SetCacheStrategy(key: string, ttl: number): void`
- **Dependencies:** 内存缓存提供者
- **Reuses:** 现有的缓存基础设施和配置模式

### Portal Statistics Aggregator
- **Purpose:** 聚合多个数据源生成门户展示数据
- **Interfaces:**
  - `AggregateSystemStats(): Promise<SystemStats>`
  - `AggregateUserStats(): Promise<UserStats>`
  - `AggregateAPIStats(): Promise<APIStats>`
- **Dependencies:** 多个现有的Analytics服务
- **Reuses:** 现有的数据聚合模式和计算逻辑

## Data Models

### PortalStatistics
```typescript
interface PortalStatistics {
  // 系统统计
  systemHealth: {
    status: 'healthy' | 'warning' | 'error';
    uptime: number;
    responseTime: number;
  };

  // API统计
  apiStats: {
    totalAPIs: number;
    activeAPIs: number;
    dailyRequests: number;
    averageResponseTime: number;
  };

  // 用户统计
  userStats: {
    totalUsers: number;
    activeUsers: number;
    newUsersToday: number;
  };

  // 服务统计
  serviceStats: {
    availability: number;
    totalMediaFiles: number;
    storageUsed: number;
  };

  // 元数据
  lastUpdated: string;
  dataFreshness: number; // seconds
}
```

### PublicAPI
```typescript
interface PublicAPI {
  id: string;
  name: string;
  description: string;
  category: APICategory;
  status: 'active' | 'maintenance' | 'deprecated';
  usage: {
    requestsToday: number;
    averageResponseTime: number;
    errorRate: number;
    rateLimit: string;
  };
  popularity: number;
  documentation: string;
  endpoints: APIEndpoint[];
}
```

### SystemHealthStatus
```typescript
interface SystemHealthStatus {
  overall: 'healthy' | 'warning' | 'error';
  components: {
    name: string;
    status: 'up' | 'down' | 'degraded';
    responseTime?: number;
    lastCheck: string;
  }[];
  performance: {
    cpuUsage: number;
    memoryUsage: number;
    diskUsage: number;
  };
  uptime: {
    current: number;
    percentage: number;
  };
}
```

### PortalStatisticsDto (后端)
```csharp
public class PortalStatisticsDto
{
    public SystemHealthDto SystemHealth { get; set; }
    public ApiStatisticsDto ApiStats { get; set; }
    public UserStatisticsDto UserStats { get; set; }
    public ServiceStatisticsDto ServiceStats { get; set; }
    public DateTime LastUpdated { get; set; }
    public int DataFreshnessSeconds { get; set; }
}

public class SystemHealthDto
{
    public string Status { get; set; } // "healthy", "warning", "error"
    public long UptimeSeconds { get; set; }
    public double ResponseTimeMs { get; set; }
}
```

## Error Handling

### Error Scenarios

1. **Backend Service Unavailable**
   - **Handling:** 降级到缓存数据，显示数据时效性警告
   - **User Impact:** 用户看到稍旧的数据和"数据可能不是最新"的提示

2. **Partial Data Load Failure**
   - **Handling:** 显示可用的数据部分，标记失败的数据区域
   - **User Impact:** 部分统计卡片显示"数据加载失败"，其他正常显示

3. **Cache Service Failure**
   - **Handling:** 直接从后端获取数据，记录错误但不阻断用户体验
   - **User Impact:** 稍微较长的加载时间，但功能正常

4. **Authentication Issues**
   - **Handling:** 对于公开数据，绕过认证；对于需要权限的数据，显示登录提示
   - **User Impact:** 基础数据正常显示，高级统计提示需要登录

5. **Data Format Validation Errors**
   - **Handling:** 记录错误详情，使用默认值或隐藏异常数据
   - **User Impact:** 显示"数据格式异常"而不是崩溃

6. **Network Timeout**
   - **Handling:** 实现重试机制(最多3次)，超时后降级到缓存
   - **User Impact:** 显示加载状态，最终显示可用数据或友好的错误信息

## Testing Strategy

### Unit Testing
- **Portal Data Service测试**：模拟API响应，验证数据转换逻辑
- **Portal Application Service测试**：验证业务逻辑和数据聚合
- **缓存服务测试**：验证缓存策略和过期逻辑
- **数据转换工具测试**：验证DTO与前端模型的转换精度

### Integration Testing
- **API端点集成测试**：验证Portal控制器与现有服务的集成
- **数据库集成测试**：验证Portal服务能正确访问现有数据源
- **缓存集成测试**：验证缓存层与数据层的协同工作
- **错误恢复测试**：验证各种故障场景下的降级策略

### End-to-End Testing
- **门户页面完整加载测试**：验证从用户访问到数据显示的完整流程
- **数据刷新测试**：验证数据自动刷新和手动刷新功能
- **性能测试**：验证在高并发访问下的响应时间和稳定性
- **错误场景测试**：模拟各种故障情况验证用户体验