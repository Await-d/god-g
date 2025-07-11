# 开发工作流程

## 开发环境设置

### 后端开发
1. 确保安装了 .NET 9 SDK
2. 配置数据库连接字符串 (appsettings.json)
3. 运行数据库迁移
4. 启动API服务: `dotnet run --project src/GodApi.Api`

### 前端开发
1. 确保安装了 Node.js 18+
2. 安装pnpm: `npm install -g pnpm`
3. 安装依赖: `pnpm install`
4. 启动开发服务器: `pnpm dev`

## 新功能开发流程

### 1. 后端功能开发
1. **领域层**: 创建或修改实体、聚合根
2. **应用层**: 实现应用服务、DTOs
3. **基础设施层**: 实现仓储、外部服务集成
4. **API层**: 创建控制器、请求/响应模型

### 2. 前端功能开发
1. **类型定义**: 定义TypeScript接口
2. **API服务**: 创建API调用函数
3. **状态管理**: 设置Zustand store
4. **组件开发**: 实现UI组件
5. **路由配置**: 添加路由规则

### 3. 集成测试
1. 启动后端服务
2. 启动前端开发服务器
3. 验证完整功能流程

## 代码提交规范

### 提交消息格式
```
<type>(<scope>): <subject>

<body>

<footer>
```

### 提交类型
- `feat`: 新功能
- `fix`: 修复bug
- `docs`: 文档修改
- `style`: 代码格式修改
- `refactor`: 重构
- `test`: 测试相关
- `chore`: 构建工具或辅助工具修改

### 示例
```
feat(auth): 添加OAuth第三方登录支持

- 实现GitHub OAuth集成
- 添加用户OAuth账户绑定功能
- 更新前端登录界面

Closes #123
```

## 部署流程

### 开发环境部署
1. 后端: `dotnet run --project src/GodApi.Api`
2. 前端: `pnpm dev`

### 生产环境部署
1. 构建Docker镜像: `docker build -t godapi .`
2. 运行容器: `docker run -p 80:80 godapi`
3. 配置环境变量和数据库连接