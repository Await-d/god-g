# GodApi

GodApi是一个基于.NET 9和React的现代化API管理系统，采用领域驱动设计(DDD)架构，提供灵活的动态路由管理、多媒体内容分发、访问控制、数据分析等功能。

## 技术栈

### 后端
- **框架**: .NET 9
- **架构**: 领域驱动设计(DDD)
- **ORM**: Entity Framework Core
- **数据库**: 支持多数据库
- **缓存**: 分布式缓存
- **认证**: JWT
- **API文档**: Swagger

### 前端
- **框架**: React 19
- **构建工具**: Vite 6
- **包管理**: pnpm
- **UI组件**: Ant Design 5
- **状态管理**: Zustand
- **路由**: React Router 6
- **HTTP客户端**: Axios

## 核心功能

### 动态路由管理
- 用户自定义API路由创建
- RESTful设计支持
- 路由规则引擎
- 版本控制
- 历史记录追踪

### 多媒体内容分发
- 智能内容轮换
- 多类型媒体支持
- 内容分类标签
- 内容预览

### 数据源集成
- 本地上传管理
- 第三方存储集成
- 远程资源缓存
- 健康监测

### 访问控制
- JWT令牌管理
- 使用限制
- 细粒度权限
- 防滥用机制

### 数据分析
- 访问日志记录
- 用户画像分析
- 实时监控
- 自定义报表

### 创意增强
- 内容推荐
- A/B测试
- 时间调度
- 地理位置支持

### 技术优化
- 分布式缓存
- 自动伸缩
- CI/CD
- 监控告警

## 项目结构

```
GodApi/
├── src/
│   ├── GodApi.Api/         # API层
│   ├── Application/        # 应用层
│   ├── Domain/             # 领域层
│   │   └── Models/         # 领域模型
│   └── Infrastructure/     # 基础设施层
├── tests/                  # 测试项目
├── docs/                   # 文档
└── frontend/               # 前端项目
```

## 开发指南

### 环境要求
- .NET 9 SDK
- Node.js 18+
- pnpm 8+
- Docker (可选)

### 本地开发
1. 克隆仓库
```bash
git clone https://github.com/yourusername/GodApi.git
```

2. 还原依赖
```bash
dotnet restore
cd frontend
pnpm install
```

3. 运行项目
```bash
# 后端
dotnet run --project src/Api

# 前端
cd frontend
pnpm dev
```

### 构建部署
```bash
# 后端
dotnet publish -c Release

# 前端
cd frontend
pnpm build
```

### 运行测试
```bash
# 后端
dotnet test

# 前端
cd frontend
pnpm test
```

## 贡献指南

1. Fork 项目
2. 创建特性分支
3. 提交更改
4. 推送到分支
5. 创建 Pull Request

## 许可证

MIT License 