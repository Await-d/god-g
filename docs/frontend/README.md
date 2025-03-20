# GodApi 前端项目说明

本文档介绍GodApi前端项目的架构、目录结构、开发规范和常用操作。

## 技术栈

- **核心框架**: React 19
- **开发语言**: TypeScript
- **UI组件库**: Ant Design 5.x
- **路由管理**: React Router 6.x
- **HTTP客户端**: Axios
- **状态管理**: Zustand
- **构建工具**: Vite 6
- **包管理工具**: pnpm
- **日期处理**: Day.js

## 项目结构

```
frontend/
├── src/                    # 源代码目录
│   ├── assets/             # 静态资源(图片、图标等)
│   ├── components/         # 共享组件
│   ├── hooks/              # 自定义钩子
│   ├── layouts/            # 布局组件
│   ├── pages/              # 页面组件
│   ├── services/           # API服务
│   ├── store/              # 状态管理
│   ├── types/              # TypeScript类型定义
│   ├── utils/              # 工具函数
│   ├── App.tsx             # 应用根组件
│   ├── main.tsx            # 应用入口
│   └── index.css           # 全局样式
├── public/                 # 静态资源目录
├── package.json            # 依赖配置
├── vite.config.ts          # Vite配置
├── tsconfig.json           # TypeScript配置
└── tsconfig.node.json      # Node环境TypeScript配置
```

## 主要功能模块

- **控制台（Dashboard）**: 系统概览和关键指标展示
- **路由管理（RouteManagement）**: 动态API路由的创建和管理
- **媒体管理（MediaManagement）**: 媒体资源的上传和管理
- **访问控制（AccessControl）**: API令牌和权限管理
- **数据分析（Analytics）**: 访问日志和数据可视化
- **系统设置（Settings）**: 系统配置和参数设置

## 开发规范

### 命名规范

- **文件命名**: 使用PascalCase命名组件文件，如`Button.tsx`
- **组件命名**: 使用PascalCase命名React组件，如`LoginForm`
- **函数命名**: 使用camelCase命名普通函数，如`formatDate`
- **变量命名**: 使用camelCase命名变量，如`userData`
- **常量命名**: 使用UPPER_SNAKE_CASE命名常量，如`API_BASE_URL`

### 代码风格

- 使用函数组件和Hooks
- 使用TypeScript强类型
- 组件Props定义使用接口
- 避免直接操作DOM
- 使用async/await处理异步操作

### 组件设计原则

- 单一职责原则
- 组件颗粒度适中
- 组件状态合理分配
- 尽量使用受控组件
- 共享逻辑使用自定义Hook

## 状态管理

项目使用Zustand进行状态管理，主要有以下Store:

- **useUserStore**: 用户状态管理，包括用户信息、认证状态和权限管理
- **useRouteStore**: 路由状态管理，包括路由配置、路由权限和路由缓存
- **useThemeStore**: 主题状态管理，包括主题色、暗黑模式和布局设置

### 状态管理示例

```typescript
import { useUserStore } from '@/store/useUserStore';

// 获取用户信息
const { user, isAuthenticated } = useUserStore();

// 更新用户信息
const { login, logout } = useUserStore();
login(userData, token);
```

### Store间依赖

在一个Store中引用另一个Store时，需要使用getState方法:

```typescript
// 在useRouteStore中使用useUserStore
import { useUserStore } from '@/store/useUserStore';

const hasPermission = (route) => {
  const { user } = useUserStore.getState();
  // ... 权限检查逻辑
};
```

## 服务接口

### API服务

前端通过`services`目录下的服务模块与后端API交互：

- **routeService**: 路由管理API
- **mediaService**: 媒体管理API
- **authService**: 访问控制API
- **analyticsService**: 数据分析API

### 接口调用示例

```typescript
import routeService from '@/services/routeService';

// 获取路由列表
const fetchRoutes = async () => {
  try {
    const response = await routeService.getRoutes({ page: 1, pageSize: 10 });
    setRoutes(response.data);
  } catch (error) {
    console.error('获取路由失败', error);
  }
};
```

## 常用操作

### 安装依赖

```bash
pnpm install
```

### 启动开发环境

```bash
pnpm dev
```

### 构建生产版本

```bash
pnpm build
```

### 运行测试

```bash
pnpm test
```

### 添加新页面

1. 在`src/pages`目录创建新的页面组件
2. 在路由配置中添加新页面路由

### 添加新组件

1. 在`src/components`目录创建新的共享组件
2. 编写组件逻辑和样式
3. 在需要的地方导入使用

## 更新日志

### v0.2.0 (2023-03-20)
- 升级到React 19
- 使用pnpm作为包管理器
- 升级到Vite 6构建工具
- 引入Zustand状态管理
- 更新项目结构和配置

### v0.1.0 (2023-03-19)
- 初始项目结构搭建
- 基本页面组件实现
- API服务封装
- 工具函数编写 