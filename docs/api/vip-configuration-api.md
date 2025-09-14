# VIP权益配置API文档

## 1. API概述

本文档描述了VIP权益配置系统的REST API接口。所有API端点均遵循RESTful设计原则，使用标准HTTP方法进行资源操作。

### 1.1 基本信息

- **基础URL**: `/api/vip`
- **认证方式**: JWT Bearer Token
- **响应格式**: JSON
- **错误处理**: 标准`ApiResult<T>`包装器

## 2. 认证与授权

### 2.1 认证要求

- 所有API端点需要有效的JWT令牌
- 管理员权限（`admin`角色）用于敏感操作
- VIP管理员拥有部分配置权限

### 2.2 权限级别

- `SYSTEM_ADMIN`：完全访问权限
- `VIP_MANAGER`：权益配置管理
- `VIP_VIEWER`：只读权限

## 3. VIP权益管理API

### 3.1 创建VIP权益

**POST** `/api/vip/benefits`

#### 请求体

```json
{
  "planId": "123e4567-e89b-12d3-a456-426614174000",
  "benefitType": "CustomRouteQuota",
  "name": "高级路由配额",
  "description": "每月50个自定义路由配额",
  "benefitValue": 50,
  "unit": "routes/month",
  "validFrom": "2025-01-01T00:00:00Z",
  "validTo": "2025-12-31T23:59:59Z",
  "configurationJson": "{\"advanced\": true}",
  "priority": 10
}
```

#### 响应

```json
{
  "success": true,
  "data": {
    "id": "789f1234-e89b-12d3-a456-426614174001",
    "name": "高级路由配额"
  }
}
```

### 3.2 更新VIP权益

**PUT** `/api/vip/benefits/{benefitId}`

#### 请求体

```json
{
  "name": "超级路由配额",
  "description": "每月100个自定义路由配额",
  "benefitValue": 100
}
```

### 3.3 查询VIP权益

**GET** `/api/vip/benefits`

#### 查询参数

- `type`: 权益类型
- `planId`: VIP计划ID
- `activeOnly`: 是否仅返回活跃权益
- `page`: 分页页码
- `pageSize`: 每页数量

#### 响应示例

```json
{
  "success": true,
  "data": {
    "items": [
      {
        "id": "123e4567-e89b-12d3-a456-426614174000",
        "name": "高级路由配额",
        "benefitType": "CustomRouteQuota"
      }
    ],
    "total": 1,
    "page": 1,
    "pageSize": 10
  }
}
```

## 4. 权益模板管理

### 4.1 创建权益模板

**POST** `/api/vip/templates`

#### 请求体

```json
{
  "name": "标准存储模板",
  "description": "基础存储权益模板",
  "benefits": [
    {
      "benefitType": "MediaStorage",
      "benefitValue": 50,
      "unit": "GB"
    }
  ]
}
```

### 4.2 从模板批量创建权益

**POST** `/api/vip/benefits/from-template`

#### 请求体

```json
{
  "templateId": "456g7890-e89b-12d3-a456-426614174002",
  "planId": "123e4567-e89b-12d3-a456-426614174000"
}
```

## 5. 高级配置与条件管理

### 5.1 设置条件表达式

**PATCH** `/api/vip/benefits/{benefitId}/conditions`

#### 请求体

```json
{
  "conditionExpression": "{\"userLevel\": \">=3\", \"accountAge\": \">=180\"}"
}
```

## 6. 性能与使用情况API

### 6.1 VIP权益使用统计

**GET** `/api/vip/analytics`

#### 查询参数

- `startDate`: 开始日期
- `endDate`: 结束日期
- `benefitType`: 权益类型

#### 响应示例

```json
{
  "success": true,
  "data": {
    "totalBenefitsUsed": 1234,
    "topBenefits": [
      {
        "benefitType": "CustomRouteQuota",
        "usagePercentage": 45.5
      }
    ]
  }
}
```

## 7. 错误码

### 7.1 通用错误码

- `VIP_001`: 权益创建失败
- `VIP_002`: 无效的权益类型
- `VIP_003`: 权益配置验证失败
- `VIP_004`: 权益模板不存在
- `VIP_005`: 权限不足

### 7.2 示例错误响应

```json
{
  "success": false,
  "errorCode": "VIP_003",
  "message": "权益配置验证未通过",
  "details": [
    "权益名称不能为空",
    "权益数值必须大于0"
  ]
}
```

## 8. SDK和客户端库

### 8.1 推荐客户端库

- **C#/.NET**: `GodApi.VipBenefits.Client`
- **TypeScript/React**: `@godapi/vip-benefits-sdk`
- **Python**: `godapi-vip-client`

### 8.2 基本使用示例（C#）

```csharp
var vipClient = new VipBenefitsClient(options);
var benefit = await vipClient.CreateBenefitAsync(new CreateBenefitRequest {
    Name = "高级路由配额",
    BenefitType = VipBenefitType.CustomRouteQuota,
    BenefitValue = 50
});
```

## 9. 最佳实践

1. 使用条件表达式实现复杂权益规则
2. 合理利用权益模板
3. 定期审核和清理过期权益
4. 监控权益使用情况
5. 使用缓存优化性能

## 10. 性能建议

- 启用响应缓存
- 使用批量操作API
- 利用异步处理
- 实施分页查询

## 更多信息

详细的系统架构和设计请参考 `/docs/vip-benefits-system.md`。