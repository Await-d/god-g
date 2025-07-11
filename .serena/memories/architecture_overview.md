# 架构概览

## 后端架构 (DDD - 领域驱动设计)

### 分层架构
1. **API层** (`src/GodApi.Api/`)
   - 控制器 (Controllers)
   - 中间件 (Middleware)
   - 过滤器 (Filters)
   - 请求/响应模型 (Models)

2. **应用层** (`src/Application/`)
   - 应用服务 (Application Services)
   - 数据传输对象 (DTOs)
   - 命令/查询处理 (CQRS)
   - 映射配置 (Mapping)

3. **领域层** (`src/Domain/`)
   - 实体 (Entities)
   - 聚合根 (Aggregate Roots)
   - 领域服务 (Domain Services)
   - 仓储接口 (Repository Interfaces)
   - 领域事件 (Domain Events)

4. **基础设施层** (`src/Infrastructure/`)
   - 数据访问 (Data Access)
   - 外部服务集成 (External Services)
   - 缓存实现 (Caching)
   - 文件存储 (File Storage)

### 核心领域模块
- **Access** - 用户管理、权限控制、VIP服务
- **Content** - 自定义路由、媒体分类
- **Analytics** - 访问统计、性能监控
- **Auth** - 认证、OAuth集成
- **Security** - IP访问控制、限流

## 前端架构

### 组件组织
```
frontend/src/
├── components/          # 可复用组件
│   ├── common/         # 通用组件
│   ├── layout/         # 布局组件
│   └── ui/             # UI基础组件
├── pages/              # 页面组件
├── services/           # API服务
├── store/              # 状态管理 (Zustand)
├── types/              # TypeScript类型定义
├── utils/              # 工具函数
└── styles/             # 样式文件
```

### 关键技术模式
- **状态管理**: Zustand stores
- **路由管理**: React Router 6
- **API通信**: Axios + 统一错误处理
- **UI组件**: Ant Design 5
- **样式管理**: Less + CSS Modules

### 数据流
1. 用户交互 → 组件事件处理
2. 调用服务层API
3. 更新Zustand状态
4. 组件重新渲染