# IP白名单/黑名单系统

## 概述

IP白名单/黑名单系统是API安全架构的重要组成部分，用于控制特定IP地址或IP段的访问权限。系统支持精确的IP地址匹配和CIDR网段匹配，可以配置永久性或临时性的访问控制规则。

## 功能特性

### 核心功能

1. **IP白名单**：
   - 允许特定IP地址或IP段访问，即使其他安全规则（如频率限制）可能会禁止访问
   - 可以为整个系统或特定API路径设置白名单

2. **IP黑名单**：
   - 禁止特定IP地址或IP段访问系统
   - 手动添加或由系统自动添加（例如因频繁违反频率限制规则）

3. **CIDR范围支持**：
   - 支持使用CIDR表示法（例如192.168.1.0/24）添加整个IP段到白名单或黑名单
   - 高效匹配IP是否在指定网段中

4. **过期机制**：
   - 支持为白名单/黑名单条目设置过期时间
   - 系统会自动清理过期的访问控制规则

5. **优先级规则**：
   - 白名单优先于黑名单（如果一个IP同时在白名单和黑名单中，将允许访问）
   - 特定IP规则优先于CIDR范围规则

### 高级功能

1. **原因记录**：
   - 记录添加IP到黑名单/白名单的原因，便于审计和管理
   - 支持查看特定IP的访问控制历史

2. **权限控制**：
   - 不同角色有不同的管理权限（例如，查看、添加、移除黑白名单）
   - 记录谁添加了特定的访问控制规则

3. **后台维护**：
   - 自动清理过期记录
   - 定期合并重叠的CIDR范围以优化性能

4. **与其他安全系统集成**：
   - 与频率限制系统集成
   - 与安全审计日志系统集成
   - 与可疑活动检测系统集成

## 领域模型

### IpAccessControl

单一IP地址的访问控制记录，包含以下属性：

- **Id**：唯一标识符（GUID）
- **IpAddress**：IP地址
- **ControlType**：访问控制类型（白名单/黑名单）
- **Description**：描述/原因
- **IsEnabled**：是否启用
- **CreatedAt**：创建时间
- **ExpiresAt**：过期时间（可选）
- **CreatedById**：创建者ID（可选）
- **LastUpdatedAt**：最后更新时间

### IpCidrRange

IP段（CIDR范围）的访问控制记录，包含以下属性：

- **Id**：唯一标识符（GUID）
- **CidrNotation**：CIDR表示法（如192.168.1.0/24）
- **NetworkAddress**：网络地址
- **PrefixLength**：子网掩码长度
- **ControlType**：访问控制类型（白名单/黑名单）
- **Description**：描述/原因
- **IsEnabled**：是否启用
- **CreatedAt**：创建时间
- **ExpiresAt**：过期时间（可选）
- **CreatedById**：创建者ID（可选）
- **LastUpdatedAt**：最后更新时间

## 服务接口

### IIpAccessControlService

IP访问控制服务接口，提供以下功能：

#### IP单地址控制
- **AddToWhitelistAsync**：将IP地址添加到白名单
- **AddToBlacklistAsync**：将IP地址添加到黑名单
- **RemoveFromWhitelistAsync**：从白名单中移除IP地址
- **RemoveFromBlacklistAsync**：从黑名单中移除IP地址
- **GetIpAccessControlAsync**：获取IP访问控制记录
- **GetByIpAddressAsync**：根据IP地址获取访问控制记录
- **GetAllIpAccessControlsAsync**：获取所有IP访问控制记录
- **UpdateIpAccessControlAsync**：更新IP访问控制记录
- **EnableIpAccessControlAsync**：启用IP访问控制记录
- **DisableIpAccessControlAsync**：禁用IP访问控制记录
- **DeleteIpAccessControlAsync**：删除IP访问控制记录

#### IP段(CIDR)控制
- **AddCidrToWhitelistAsync**：将IP段添加到白名单
- **AddCidrToBlacklistAsync**：将IP段添加到黑名单
- **GetIpCidrRangeAsync**：获取IP CIDR范围访问控制记录
- **GetAllIpCidrRangesAsync**：获取所有IP CIDR范围访问控制记录
- **UpdateIpCidrRangeAsync**：更新IP CIDR范围访问控制记录
- **EnableIpCidrRangeAsync**：启用IP CIDR范围访问控制记录
- **DisableIpCidrRangeAsync**：禁用IP CIDR范围访问控制记录
- **DeleteIpCidrRangeAsync**：删除IP CIDR范围访问控制记录

#### 访问检查
- **IsIpWhitelistedAsync**：检查IP地址是否在白名单中
- **IsIpBlacklistedAsync**：检查IP地址是否在黑名单中
- **IsIpAllowedAsync**：检查IP地址是否允许访问

#### 系统维护
- **CleanExpiredRecordsAsync**：清理过期的IP访问控制记录

## 仓储接口

### IIpAccessControlRepository

IP访问控制仓储接口，提供数据持久化功能：

- **GetByIdAsync**：获取单个IP访问控制记录
- **GetByIpAddressAsync**：根据IP地址获取访问控制记录
- **GetAllAsync**：获取所有IP访问控制记录
- **AddAsync**：添加IP访问控制记录
- **UpdateAsync**：更新IP访问控制记录
- **DeleteAsync**：删除IP访问控制记录
- **GetCidrRangeByIdAsync**：获取IP CIDR范围访问控制记录
- **GetAllCidrRangesAsync**：获取所有IP CIDR范围访问控制记录
- **AddCidrRangeAsync**：添加IP CIDR范围访问控制记录
- **UpdateCidrRangeAsync**：更新IP CIDR范围访问控制记录
- **DeleteCidrRangeAsync**：删除IP CIDR范围访问控制记录
- **IsIpWhitelistedAsync**：检查IP地址是否在白名单中
- **IsIpBlacklistedAsync**：检查IP地址是否在黑名单中
- **CleanExpiredRecordsAsync**：清理过期的IP访问控制记录

## 系统集成

### 与频率限制系统集成

IP白名单/黑名单系统已经与频率限制系统（RateLimitService）集成，实现：

- 频率限制检查前先检查IP黑名单
- 频率限制违规可以触发自动将IP加入黑名单
- 白名单中的IP可以免除频率限制

### 与API网关集成

在API网关中间件中：

1. 在请求处理管道的早期阶段检查IP访问控制
2. 白名单IP可以跳过某些认证和授权步骤
3. 黑名单IP直接拒绝并返回403 Forbidden响应

## 使用示例

### 添加IP到白名单

```csharp
// 添加IP到白名单，永久有效
await _ipAccessControlService.AddToWhitelistAsync(
    ipAddress: "203.0.113.42",
    reason: "内部开发IP地址");

// 添加IP到白名单，有效期为7天
await _ipAccessControlService.AddToWhitelistAsync(
    ipAddress: "198.51.100.73",
    reason: "临时测试环境",
    expiresAt: DateTime.UtcNow.AddDays(7));
```

### 添加IP段到黑名单

```csharp
// 将整个IP段添加到黑名单
await _ipAccessControlService.AddCidrToBlacklistAsync(
    cidrNotation: "192.0.2.0/24",
    reason: "恶意流量来源");
```

### 检查IP是否允许访问

```csharp
// 在API控制器或中间件中检查IP访问权限
public async Task<IActionResult> SomeApiEndpoint()
{
    var ipAddress = HttpContext.Connection.RemoteIpAddress.ToString();
    
    bool isAllowed = await _ipAccessControlService.IsIpAllowedAsync(
        ipAddress,
        defaultAllow: true); // 默认允许未在黑/白名单中的IP
        
    if (!isAllowed)
    {
        return Forbid("您的IP地址已被禁止访问");
    }
    
    // 继续处理请求...
}
```

## 最佳实践

1. **定期审核白名单和黑名单**：
   - 检查长期未使用的白名单记录
   - 验证临时例外是否已删除或已过期

2. **避免过度黑名单**：
   - 对于共享IP(如大型组织或公共NAT)应谨慎使用黑名单
   - 考虑使用更精细的控制，如与API密钥结合

3. **性能考虑**：
   - 利用分层缓存减少数据库查询
   - 定期清理过期记录减少数据库大小
   - 避免过多的CIDR范围重叠，可能导致匹配性能下降

4. **安全最佳实践**：
   - 为所有修改访问控制的操作保留完整审计日志
   - 实施变更通知，当添加或删除访问控制规则时通知相关人员
   - 定期备份访问控制数据

## 未来扩展

1. **地理位置限制**：基于国家/地区的访问控制
2. **行为分析集成**：基于用户行为自动调整访问控制
3. **集成第三方威胁情报**：自动将已知恶意IP添加到黑名单
4. **客户自助管理**：允许API客户自行管理其IP白名单
5. **分布式黑名单共享**：跨多个系统实例共享黑名单数据 