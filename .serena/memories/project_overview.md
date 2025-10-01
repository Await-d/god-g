# GodApi 项目概述

## 项目简介
GodApi 是一个企业级全栈Web应用平台，采用领域驱动设计(DDD)四层架构模式构建，提供API管理、内容分发、用户权限控制等企业级功能。

## 技术栈
### 后端
- **.NET 9.0** - 核心框架
- **ASP.NET Core** - Web API框架
- **Entity Framework Core 9.0.3** - ORM数据访问
- **SQLite/SQL Server/PostgreSQL/MySQL** - 多数据库支持
- **JWT** - 身份认证
- **Docker** - 容器化部署

### 前端
- **React 19.1.0** - UI框架
- **TypeScript 5.8.2** - 类型安全
- **Vite 5.4.17** - 构建工具
- **Ant Design 5.24.6** - UI组件库
- **Zustand** - 状态管理
- **React Router** - 路由管理

## 核心架构
### DDD四层架构
```
src/
├── Domain/          # 领域层 - 核心业务逻辑和实体
├── Application/     # 应用层 - 用例和应用服务
├── Infrastructure/  # 基础设施层 - 数据访问和外部服务
└── GodApi.Api/     # API层 - 控制器和中间件
```

### 前端架构
```
frontend/src/
├── components/      # 可复用组件
├── pages/          # 页面组件
├── services/       # API服务层
├── types/          # TypeScript类型定义
├── store/          # 状态管理
└── router/         # 路由配置
```

## 核心功能模块

### 1. 激活码系统 (License)
- **功能**: 激活码生成、验证、加密存储
- **特性**: 支持多种激活码类型、设备绑定、使用限制、批量管理
- **位置**: `src/Application/License/`, `src/Domain/Models/License/`

### 2. 免费路由管理系统
- **功能**: 路由配额管理、使用监控、IP访问控制
- **特性**: 每日/每周/每月配额、IP级别限制、实时监控
- **位置**: `src/Application/Content/`, `src/GodApi.Api/Controllers/FreeRouteController.cs`

### 3. Git认证集成
- **功能**: GitHub/GitLab认证配置、凭据管理、测试连接
- **特性**: 多平台支持、加密存储、自动回退机制
- **位置**: `src/Application/Git/`, `src/Domain/Models/Git/`

### 4. VIP权益配置系统
- **功能**: 多维度VIP权益类型管理、动态权益模板
- **特性**: 10种权益类型、配置模板、细粒度控制
- **位置**: `src/Application/Vip/`, `frontend/src/components/admin/`

### 5. 安全中间件系统
- **IP访问控制**: 支持白名单/黑名单、CIDR网段
- **速率限制**: 基于用户和IP的多级限流
- **监控日志**: 完整的访问日志和违规记录
- **位置**: `src/GodApi.Api/Middleware/`

### 6. 分析和监控系统
- **系统指标**: CPU、内存、磁盘、网络监控
- **用户行为**: 访问统计、操作追踪
- **性能分析**: 响应时间、错误率分析
- **位置**: `src/Application/Analytics/`

## 项目状态分析

### 最近完成的功能
1. **VIP权益配置系统全栈实现** (最新提交)
2. **安全管理前端界面**
3. **默认管理员用户创建**
4. **前端API配置修复**
5. **登录系统优化**

### 新增的前端组件
- 激活码分析 (`ActivationAnalytics.tsx`)
- 免费路由分析 (`FreeRouteAnalytics.tsx`) 
- Git认证测试 (`GitAuthTest.tsx`)
- 安全管理界面 (多个组件)
- 管理员页面 (激活码、路由、Git凭据管理)

### 新增的后端服务
- 免费路由应用服务
- Git认证服务
- 激活码加密服务
- 安全缓存服务
- 分析服务

## 数据库架构
- **激活码**: License schema，支持复杂的激活逻辑
- **安全控制**: IP控制、速率限制、违规记录
- **Git集成**: 凭据管理、配置选项
- **免费路由**: 配额管理、使用统计
- **分析数据**: 访问日志、系统指标、用户活动

## 开发环境配置
- **后端端口**: 5101
- **前端端口**: 3000 (开发)
- **数据库**: SQLite (默认), 支持SQL Server/PostgreSQL/MySQL
- **认证**: JWT with 默认管理员 admin/Admin123!

## 项目特点
1. **企业级架构**: 严格遵循DDD和SOLID原则
2. **完整的安全体系**: 多层防护、细粒度控制
3. **高扩展性**: 模块化设计、支持插件化扩展
4. **生产就绪**: 完整的监控、日志、缓存机制
5. **前后端分离**: 独立部署、API优先设计