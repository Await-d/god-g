# 用户与认证系统开发规划

本文档详细规划用户与认证系统的实现步骤、功能依赖关系和开发策略。

## 1. 功能概述

用户与认证系统负责管理用户账户、权限控制和认证授权，主要包含三大子模块：
- 用户管理
- VIP用户管理
- 认证授权管理

## 2. 技术栈选择

- 状态管理：Zustand
- 表单处理：React Hook Form + Yup（验证）
- UI组件：Ant Design（表格、表单、弹窗等）
- 数据可视化：ECharts（统计图表）
- 加密处理：crypto-js / bcrypt-js
- 权限控制：自定义权限组件

## 3. 详细实现计划

### 3.1 用户管理

#### 阶段一：用户活动日志（预计4天）

1. **登录历史**
   - 开发登录记录列表界面
   - 实现登录详情展示（IP、设备、地区等）
   - 添加可疑登录标记与处理
   - 支持历史数据导出

2. **操作记录**
   - 创建用户操作日志组件
   - 实现操作类型分类筛选
   - 添加详细操作信息查看
   - 支持操作轨迹可视化

3. **安全审计日志**
   - 开发安全事件记录界面
   - 实现安全风险等级划分
   - 添加关联事件分析
   - 支持安全事件处理流程

### 3.2 VIP用户管理

#### 阶段一：VIP等级与权益（预计5天）

1. **VIP等级设置界面**
   - 创建等级管理界面
   - 实现等级添加/编辑/删除
   - 添加等级徽章和显示效果
   - 支持等级升级条件设置

2. **配额设置**
   - 开发配额管理界面
   - 实现资源类型配额分配
   - 添加配额使用限制设置
   - 支持配额超额处理策略

3. **特权功能配置**
   - 创建特权功能管理组件
   - 实现功能开关与参数设置
   - 添加特权有效期控制
   - 支持特权功能测试与预览

#### 阶段二：VIP用户统计分析（预计4天）

1. **升级转化率**
   - 开发转化漏斗图表
   - 实现不同阶段转化率分析
   - 添加用户转化路径跟踪
   - 支持转化优化建议生成

2. **使用情况分析**
   - 创建VIP功能使用频率图表
   - 实现配额消耗趋势分析
   - 添加用户活跃度分析
   - 支持用户行为模式识别

3. **收入统计**
   - 开发收入仪表盘
   - 实现时间/地区/等级维度分析
   - 添加收入预测模型
   - 支持财务报表导出

### 3.3 认证授权管理

#### 阶段一：API密钥管理（预计5天）

1. **密钥生成界面**
   - 创建密钥生成表单
   - 实现密钥强度配置
   - 添加密钥安全展示与复制
   - 支持二次确认与安全提示

2. **密钥权限配置**
   - 开发权限矩阵编辑器
   - 实现细粒度API权限控制
   - 添加权限模板管理
   - 支持临时权限授予

3. **密钥使用统计**
   - 创建使用频率图表
   - 实现异常使用检测
   - 添加使用限制设置
   - 支持使用详情查询

#### 阶段二：OAuth应用管理（预计5天）

1. **应用注册界面**
   - 开发OAuth客户端注册表单
   - 实现应用信息与图标管理
   - 添加应用审核流程
   - 支持应用测试功能

2. **回调URL配置**
   - 创建回调URL管理界面
   - 实现URL验证与测试
   - 添加安全域名白名单
   - 支持动态回调URL处理

3. **权限范围设置**
   - 开发OAuth作用域编辑器
   - 实现自定义作用域创建
   - 添加用户授权页面定制
   - 支持令牌策略配置

## 4. 依赖关系

- VIP用户管理依赖于基础用户管理功能
- API密钥管理依赖于用户认证系统
- OAuth应用管理依赖于权限控制系统

## 5. API接口需求

基于后端控制器，需要对接以下API：

```
# 用户管理
GET /api/v1/users                  # 获取用户列表
POST /api/v1/users                 # 创建用户
GET /api/v1/users/{id}             # 获取单个用户详情
PUT /api/v1/users/{id}             # 更新用户信息
DELETE /api/v1/users/{id}          # 删除用户
POST /api/v1/users/{id}/reset-password  # 重置密码
PUT /api/v1/users/{id}/status      # 更新用户状态

# 用户活动
GET /api/v1/users/{id}/login-history    # 获取登录历史
GET /api/v1/users/{id}/operations       # 获取操作记录
GET /api/v1/users/{id}/security-logs    # 获取安全日志

# VIP用户管理
GET /api/v1/vip/levels                  # 获取VIP等级列表
POST /api/v1/vip/levels                 # 创建VIP等级
PUT /api/v1/vip/levels/{id}             # 更新VIP等级
DELETE /api/v1/vip/levels/{id}          # 删除VIP等级

GET /api/v1/vip/users                   # 获取VIP用户列表
PUT /api/v1/vip/users/{id}/level        # 更新用户VIP等级
GET /api/v1/vip/users/{id}/quotas       # 获取用户配额
PUT /api/v1/vip/users/{id}/quotas       # 更新用户配额

GET /api/v1/vip/stats                   # 获取VIP统计数据

# API密钥管理
GET /api/v1/auth/api-keys               # 获取API密钥列表
POST /api/v1/auth/api-keys              # 创建API密钥
PUT /api/v1/auth/api-keys/{id}          # 更新API密钥
DELETE /api/v1/auth/api-keys/{id}       # 删除API密钥
GET /api/v1/auth/api-keys/{id}/stats    # 获取API密钥使用统计

# OAuth应用管理
GET /api/v1/auth/oauth/clients          # 获取OAuth客户端列表
POST /api/v1/auth/oauth/clients         # 创建OAuth客户端
PUT /api/v1/auth/oauth/clients/{id}     # 更新OAuth客户端
DELETE /api/v1/auth/oauth/clients/{id}  # 删除OAuth客户端
GET /api/v1/auth/oauth/scopes           # 获取OAuth作用域列表
```

## 6. 组件设计

### 核心组件

1. **UserActivityLog组件**
   - 属性：用户ID、日志类型、时间范围、过滤条件
   - 职责：展示用户活动记录，提供筛选和详情查看

2. **VipLevelManager组件**
   - 属性：等级数据、操作回调
   - 职责：管理VIP等级，处理等级CRUD操作

3. **QuotaEditor组件**
   - 属性：配额数据、资源类型、操作回调
   - 职责：编辑和管理用户或等级的配额设置

4. **ApiKeyManager组件**
   - 属性：密钥数据、权限选项、操作回调
   - 职责：管理API密钥，处理生成和权限配置

5. **OAuthClientManager组件**
   - 属性：客户端数据、作用域选项、操作回调
   - 职责：管理OAuth客户端，处理应用注册和配置

6. **PermissionMatrix组件**
   - 属性：权限数据、资源列表、操作回调
   - 职责：提供细粒度权限配置界面

### 状态管理

使用Zustand创建以下store：

```typescript
// 用户与认证store
interface UserAuthStore {
  users: User[];                     // 用户列表
  currentUser: User | null;          // 当前登录用户
  vipLevels: VipLevel[];             // VIP等级列表
  apiKeys: ApiKey[];                 // API密钥列表
  oauthClients: OAuthClient[];       // OAuth客户端列表
  
  // 用户相关操作
  fetchUsers: (filter?: UserFilter) => Promise<void>;
  createUser: (userData: UserCreate) => Promise<string>;
  updateUser: (id: string, userData: UserUpdate) => Promise<void>;
  deleteUser: (id: string) => Promise<void>;
  
  // 活动日志相关操作
  fetchUserActivity: (userId: string, type: ActivityType, params?: ActivityParams) => Promise<void>;
  
  // VIP相关操作
  fetchVipLevels: () => Promise<void>;
  updateUserVipLevel: (userId: string, levelId: string) => Promise<void>;
  
  // 认证相关操作
  fetchApiKeys: (filter?: ApiKeyFilter) => Promise<void>;
  createApiKey: (data: ApiKeyCreate) => Promise<ApiKey>;
  
  // OAuth相关操作
  fetchOAuthClients: () => Promise<void>;
  // ...其他方法
}
```

## 7. 测试策略

### 单元测试

- 测试权限控制逻辑和规则验证
- 测试VIP等级和配额计算
- 测试密钥生成和验证功能

### 集成测试

- 测试用户创建和角色分配流程
- 测试VIP等级变更和权益应用
- 测试API密钥和OAuth授权流程

### 端到端测试

- 测试完整的用户管理生命周期
- 测试VIP用户特权功能访问
- 测试API认证和OAuth登录流程

## 8. 开发里程碑

1. **第一阶段（1周）**
   - 完成用户活动日志功能
   - 实现VIP等级和权益基础设置
   - 开发API密钥基础管理功能

2. **第二阶段（1周）**
   - 完成VIP统计分析功能
   - 实现API密钥高级功能
   - 开发OAuth应用基础功能

3. **第三阶段（1周）**
   - 完成OAuth应用高级功能
   - 实现跨模块权限集成
   - 优化整体用户体验和安全性

## 9. 风险评估与缓解措施

1. **安全风险**
   - 风险：认证token泄露、权限控制缺陷
   - 缓解：实现严格的令牌管理、多因素认证、权限最小化原则

2. **用户数据隐私**
   - 风险：个人信息不当处理或展示
   - 缓解：实现数据脱敏、访问审计和必要的加密措施

3. **复杂权限结构**
   - 风险：权限体系过于复杂导致维护困难
   - 缓解：设计清晰的权限层次，提供权限可视化工具，实现权限模板 