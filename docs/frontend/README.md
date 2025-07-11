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
- **内容管理（ContentManagement）**: 内容的创建、编辑、发布和撤回
- **用户管理（UserManagement）**: 用户账户的创建、编辑、启用/禁用和密码重置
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

## API配置与请求工具

项目使用`public/config.js`文件配置API请求参数，该文件在打包后可直接修改，无需重新构建应用。

### 全局配置项

```javascript
window.GODAPI_CONFIG = {
  // API基础路径
  baseURL: 'http://localhost:8080/api/v1',
  
  // 请求超时时间(毫秒)
  timeout: 10000,
  
  // 上传文件大小限制(MB)
  uploadLimit: 50,
  
  // 是否显示接口调试信息
  showApiDebug: false,
  
  // 是否启用请求加密
  enableEncryption: false,
  
  // 默认分页大小
  defaultPageSize: 10,
  
  // 最大缓存页数
  maxCachePage: 5,
  
  // 是否使用本地存储缓存接口数据
  enableAPICache: true,
  
  // 接口数据缓存过期时间(秒)
  apiCacheExpire: 300
};
```

### 统一响应类型

所有API请求返回统一的响应格式：

```typescript
interface ApiResponse<T> {
  code: number;    // 状态码，0表示成功
  message: string; // 状态信息
  data: T;         // 响应数据
  timestamp?: string; // 时间戳
  path?: string;      // 请求路径
}

// 分页数据接口
interface PaginatedData<T> {
  items: T[];       // 数据列表
  total: number;    // 总记录数
  page: number;     // 当前页码
  pageSize: number; // 每页大小
  totalPages: number; // 总页数
}
```

### 请求工具使用

项目封装了基于Axios的请求工具，支持请求拦截、响应拦截、错误处理和本地缓存等功能。

#### 基础请求方法

```typescript
import { get, post, put, del } from '@/services/api';

// GET请求，返回类型为 ApiResponse<RouteData>
const getData = async () => {
  const response = await get<RouteData>('/routes', { page: 1, pageSize: 10 });
  return response;
};

// POST请求，返回类型为 ApiResponse<{ id: number }>
const createData = async (data: RouteForm) => {
  return await post<{ id: number }>('/routes', data);
};
```

#### 带缓存的请求方法

```typescript
import { getWithCache, clearRequestCache } from '@/services/api';

// 带缓存的GET请求
const getDataWithCache = async () => {
  // 参数说明: URL, 参数, 是否使用缓存, 是否强制刷新
  const response = await getWithCache<RouteData>('/routes', { page: 1 }, true, false);
  return response;
};

// 清除特定URL的缓存
clearRequestCache('/routes', { page: 1 });
```

#### 自动清除缓存的修改请求

```typescript
import { postWithCacheManager } from '@/services/api';

// 发送POST请求并自动清除关联的GET请求缓存
const createAndClearCache = async (data: RouteForm) => {
  return await postWithCacheManager<{ id: number }>('/routes', data, '/routes');
};
```

## 服务接口

### API服务

前端通过`services`目录下的服务模块与后端API交互：

- **routeService**: 路由管理API
- **mediaService**: 媒体管理API
- **contentService**: 内容管理API
- **userService**: 用户管理API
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

## 页面组件

### 内容管理页面

内容管理页面(`ContentManagement.tsx`)提供了以下功能：

- 内容列表展示：显示所有内容项，包括标题、状态、标签等信息
- 内容搜索与筛选：支持按关键词搜索和按发布状态筛选
- 内容创建：创建新的内容项，包括标题、内容、标签等
- 内容编辑：修改现有内容的标题、内容、标签等
- 内容预览：查看内容详情
- 内容发布/撤回：控制内容的发布状态
- 内容删除：删除不需要的内容项

### 用户管理页面

用户管理页面(`UserManagement.tsx`)提供了以下功能：

- 用户列表展示：显示所有用户，包括用户名、邮箱、角色、状态等信息
- 用户搜索与筛选：支持按用户名/邮箱搜索，及按角色和状态筛选
- 用户创建：创建新用户，设置用户名、邮箱、密码、角色等
- 用户编辑：修改现有用户的用户名、邮箱、角色和状态等
- 密码重置：为用户重置密码，并安全地展示新密码
- 用户启用/禁用：控制用户的活动状态
- 用户删除：删除不需要的用户账户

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

### v0.3.0 (2023-03-29)
- 添加用户管理模块
- 添加内容管理模块
- 修复React Router v7的TypeScript类型问题
- 优化组件样式和交互效果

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