# GodApi 项目概览

## 项目目的
GodApi是一个基于.NET 9和React的现代化API管理系统，采用领域驱动设计(DDD)架构，提供：
- 灵活的动态路由管理
- 多媒体内容分发
- 访问控制
- 数据分析
- 用户管理和VIP服务
- OAuth第三方认证集成

## 技术栈
### 后端
- **.NET 9** - 主要开发框架
- **Entity Framework Core** - ORM
- **JWT** - 身份认证
- **AutoMapper** - 对象映射
- **FluentValidation** - 数据验证
- **Swagger** - API文档

### 前端
- **React 19** - UI框架
- **TypeScript** - 类型安全
- **Vite 5** - 构建工具
- **Ant Design 5** - UI组件库
- **Zustand** - 状态管理
- **React Router 6** - 路由管理
- **Axios** - HTTP客户端

## 项目结构
```
GodApi/
├── src/
│   ├── GodApi.Api/         # API层 - 控制器和中间件
│   ├── Application/        # 应用层 - 业务逻辑和DTOs
│   ├── Domain/             # 领域层 - 实体、聚合根、领域服务
│   └── Infrastructure/     # 基础设施层 - 数据访问、外部服务
├── frontend/               # React前端应用
├── docs/                   # 项目文档
└── Dockerfile             # 容器化部署
```

## 核心模块
1. **内容管理** - 自定义路由、媒体分类
2. **用户管理** - 认证、授权、VIP服务
3. **分析统计** - 访问日志、性能监控、仪表盘
4. **安全控制** - IP访问控制、限流
5. **第三方集成** - OAuth提供商集成