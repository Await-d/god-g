# 激活码系统设计文档

## 系统概述

激活码系统是一个安全的许可证管理解决方案，为GodApi平台提供基于加密签名的功能解锁机制。该系统与现有VIP权益框架无缝集成，支持多种激活场景，包括VIP订阅、企业许可和试用体验。系统采用现代加密技术确保安全性，同时提供出色的用户体验和管理便利性。

## 技术架构对齐

### 技术标准
- 遵循项目现有的DDD架构模式，采用四层分离设计
- 使用Entity Framework Core进行数据持久化
- 实现领域驱动设计原则，包括聚合根、值对象和领域事件
- 继承现有的ValidationEntity基类进行数据验证
- 采用Repository模式进行数据访问抽象

### 项目结构
- Domain层：定义激活码相关实体、值对象和业务规则
- Application层：实现激活码管理应用服务和业务逻辑
- Infrastructure层：提供数据存储、缓存和加密服务实现
- API层：暴露RESTful接口和管理控制器

## 代码复用分析

### 复用现有组件
- **Entity基类**: 继承现有Entity类，获得领域事件和业务规则检查能力
- **ValidationEntity**: 利用现有验证框架进行数据校验
- **VipBenefit系统**: 与现有VIP权益管理无缝集成
- **IApplicationService**: 遵循现有应用服务接口规范
- **RepositoryBase**: 复用现有仓储基类实现数据访问
- **缓存服务**: 利用现有缓存基础设施提升性能

### 集成点
- **VIP权益系统**: 激活码可解锁特定VIP权益类型
- **用户管理**: 与现有User实体关联激活记录
- **审计日志**: 集成现有审计框架记录激活操作
- **权限系统**: 与现有Permission枚举扩展管理权限

## 系统架构

采用分层架构设计，确保关注点分离和高度可测试性。系统核心围绕ActivationCode聚合根设计，支持多种激活策略和验证机制。

### 模块化设计原则
- **单一职责**: 每个文件专注于特定领域概念或服务功能
- **组件隔离**: 激活码生成、验证、管理分离为独立组件
- **服务层分离**: 区分领域服务、应用服务和基础设施服务
- **工具模块化**: 加密、编码、格式化等功能独立封装

```mermaid
graph TD
    A[激活码管理界面] --> B[激活码应用服务]
    B --> C[激活码领域服务]
    C --> D[激活码聚合根]
    B --> E[激活码仓储]
    E --> F[数据持久化层]

    G[加密服务] --> C
    H[缓存服务] --> B
    I[VIP权益服务] --> B

    subgraph "Domain Layer"
        D --> J[激活记录值对象]
        D --> K[激活码格式化器]
        D --> L[业务规则验证]
    end

    subgraph "Application Layer"
        B --> M[激活码生成服务]
        B --> N[激活验证服务]
        B --> O[使用统计服务]
    end

    subgraph "Infrastructure Layer"
        E --> P[EF Core实现]
        G --> Q[RSA加密实现]
        H --> R[内存缓存实现]
    end
```

## 组件和接口

### 激活码聚合根 (ActivationCode)
- **用途:** 激活码的核心业务实体，管理激活码生命周期
- **接口:**
  - `Activate(userId, deviceInfo)` - 执行激活操作
  - `Deactivate()` - 停用激活码
  - `IsValidFor(userId, checkTime)` - 验证激活码有效性
  - `CanActivate()` - 检查是否可以激活
- **依赖:** ValidationEntity, 加密服务接口
- **复用:** Entity基类的领域事件和验证框架

### 激活记录值对象 (ActivationRecord)
- **用途:** 记录单次激活操作的详细信息
- **接口:**
  - `CreateRecord(userId, deviceId, timestamp)` - 创建激活记录
  - `IsActive(currentTime)` - 检查记录是否有效
- **依赖:** 无外部依赖
- **复用:** 现有值对象模式和验证机制

### 激活码应用服务 (IActivationCodeService)
- **用途:** 协调激活码业务流程，处理跨聚合操作
- **接口:**
  - `GenerateActivationCodeAsync(request)` - 生成新激活码
  - `ValidateActivationCodeAsync(code, userId)` - 验证激活码
  - `GetActivationStatisticsAsync(criteria)` - 获取使用统计
  - `BatchGenerateCodesAsync(request)` - 批量生成激活码
- **依赖:** 激活码仓储, VIP权益服务, 加密服务
- **复用:** IApplicationService接口规范和现有服务模式

### 加密服务 (ICryptographicService)
- **用途:** 提供激活码的加密签名和验证功能
- **接口:**
  - `SignActivationCode(codeData)` - 对激活码进行数字签名
  - `VerifySignature(code, signature)` - 验证激活码签名
  - `GenerateKeyPair()` - 生成RSA密钥对
- **依赖:** System.Security.Cryptography
- **复用:** 新建组件，遵循现有服务接口模式

## 数据模型

### 激活码实体 (ActivationCode)
```csharp
// 激活码主实体
- Id: Guid                           // 唯一标识
- CodeValue: string                  // 激活码字符串
- CodeType: ActivationCodeType       // 激活码类型(VIP/试用/企业)
- BenefitType: VipBenefitType?      // 关联的VIP权益类型
- UsageLimit: int                    // 最大使用次数
- CurrentUsage: int                  // 当前已使用次数
- ExpiresAt: DateTime?               // 过期时间
- IsActive: bool                     // 是否启用
- CreatedBy: Guid                    // 创建者ID
- CreatedAt: DateTime                // 创建时间
- Signature: string                  // 加密签名
- Metadata: string                   // 扩展元数据(JSON)
```

### 激活记录实体 (ActivationRecord)
```csharp
// 激活使用记录
- Id: Guid                           // 唯一标识
- ActivationCodeId: Guid             // 关联激活码ID
- UserId: Guid                       // 使用用户ID
- DeviceFingerprint: string          // 设备指纹
- IpAddress: string                  // 激活IP地址
- UserAgent: string                  // 用户代理信息
- ActivatedAt: DateTime              // 激活时间
- ExpiresAt: DateTime?               // 记录过期时间
- IsValid: bool                      // 记录是否有效
- ValidationErrors: string           // 验证错误信息
```

### 激活统计聚合 (ActivationStatistics)
```csharp
// 激活统计信息
- CodeId: Guid                       // 激活码ID
- TotalActivations: int              // 总激活次数
- UniqueUsers: int                   // 独立用户数
- SuccessRate: decimal               // 成功率百分比
- LastActivationTime: DateTime?      // 最后激活时间
- PopularDeviceTypes: List<string>   // 热门设备类型
- GeographicDistribution: Dictionary // 地理分布统计
```

## 错误处理

### 错误场景
1. **激活码无效或已过期**
   - **处理:** 抛出ActivationCodeExpiredException异常
   - **用户影响:** 显示友好的过期提示和续费建议

2. **达到最大使用次数限制**
   - **处理:** 抛出UsageLimitExceededException异常
   - **用户影响:** 提示已达使用上限，建议购买新的激活码

3. **设备指纹验证失败**
   - **处理:** 记录安全警告，拒绝激活请求
   - **用户影响:** 显示设备验证失败，建议联系支持

4. **网络连接失败(离线场景)**
   - **处理:** 启用离线验证模式，使用缓存数据
   - **用户影响:** 提示离线模式，功能可能受限

5. **加密签名验证失败**
   - **处理:** 记录安全事件，立即拒绝激活
   - **用户影响:** 显示激活码无效，建议重新获取

## 测试策略

### 单元测试
- 激活码实体业务逻辑测试（验证规则、状态转换）
- 加密服务签名和验证功能测试
- 激活记录值对象行为测试
- 应用服务核心业务流程测试
- 数据验证和格式化测试

### 集成测试
- 激活码生成到验证完整流程测试
- 与VIP权益系统集成测试
- 数据库存储和查询操作测试
- 缓存服务集成测试
- 批量操作性能测试

### 端到端测试
- 用户激活码兑换完整流程
- 管理员批量生成和管理操作
- 企业团队许可分配场景
- 试用转正式许可升级场景
- 离线激活和同步场景

### 安全测试
- 激活码伪造攻击防护测试
- 重放攻击防护验证
- 批量激活尝试防护测试
- 敏感信息泄露检查
- 加密密钥管理安全性验证

### 性能测试
- 大规模激活码生成性能测试
- 并发激活请求处理能力测试
- 激活码验证响应时间测试
- 数据库查询优化效果测试
- 缓存命中率和性能提升测试