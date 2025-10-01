# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 🚨 核心开发原则 - 必须严格遵守

在进行任何开发工作时，必须严格遵守以下三大原则：

### 🚫 原则一：不可使用模拟方案！！！
- **所有操作必须使用真实的数据**
  - 禁止使用模拟数据或假数据进行开发和测试
  - 所有API调用必须连接真实的后端服务
  - 数据库操作必须使用真实的数据库连接
- **所有监控数据必须来自真实的系统指标**
  - `SystemMetricsCollectorService` 必须收集真实的系统资源数据
  - 性能监控必须基于实际的应用运行状态
  - 分析报告必须基于真实的用户行为数据
- **所有终端操作必须是真实的容器exec会话**
  - Docker容器操作必须在真实的容器环境中执行
  - 数据库迁移必须在实际的数据库实例上运行
  - 文件系统操作必须在真实的文件系统中进行

### 🚫 原则二：不可使用简化方案！！！
- **实现完整的错误处理和边缘情况**
  - 所有API端点必须包含完整的异常处理机制
  - 前端组件必须处理所有可能的错误状态
  - 网络请求必须包含重试机制和超时处理
- **实现完整的性能优化和缓存机制**
  - 必须实现多层缓存策略（内存缓存、Redis缓存等）
  - 数据库查询必须优化，避免N+1问题
  - 前端必须实现代码分割和懒加载
- **实现完整的安全验证和权限控制**
  - 所有API端点必须实现适当的身份验证和授权
  - 输入验证必须在前端和后端都实现
  - 敏感数据必须加密存储和传输

### 🚫 原则三：不可使用临时方案！！！
- **所有实现必须是生产级质量**
  - 代码必须遵循SOLID原则和DDD架构模式
  - 必须包含完整的单元测试和集成测试
  - 性能必须满足生产环境要求
- **所有代码必须具备长期维护性**
  - 代码必须有完整的文档注释
  - 架构设计必须支持未来的功能扩展
  - 依赖关系必须清晰，避免循环依赖
- **所有架构必须支持未来扩展需求**
  - 数据库设计必须考虑数据增长和迁移
  - API设计必须支持版本控制
  - 微服务架构必须支持水平扩展

## 项目概述

GodApi 是一个企业级全栈Web应用平台，采用领域驱动设计(DDD)四层架构模式构建。项目基于 .NET 9.0 和 React 19.1.0，提供API管理、内容分发、用户权限控制等企业级功能。

**技术栈:**
- **后端:** .NET 9.0, ASP.NET Core, Entity Framework Core 9.0.3
- **前端:** React 19.1.0, TypeScript 5.8.2, Vite 5.4.17, Ant Design 5.24.6
- **数据库:** 多提供商支持 (SQLite 默认, SQL Server, PostgreSQL, MySQL)
- **架构:** 领域驱动设计 (DDD) 配合 CQRS 模式

## 常用开发命令

### 后端开发
```bash
# 构建整个解决方案
dotnet build

# 运行API服务（默认端口5101）
dotnet run --project src/GodApi.Api

# 运行所有测试
dotnet test

# 数据库迁移
dotnet ef migrations add <MigrationName> --project src/Infrastructure --startup-project src/GodApi.Api
dotnet ef database update --project src/Infrastructure --startup-project src/GodApi.Api

# 清理和重新构建
dotnet clean
dotnet restore
dotnet build
```

### 前端开发
```bash
cd frontend

# 安装依赖 (使用 legacy-peer-deps 处理 React 19 兼容性)
npm ci --legacy-peer-deps

# 开发服务器 (端口3000)
npm run dev

# 生产构建
npm run build

# 代码检查和格式化
npm run lint
npm run lint:fix

# 运行测试
npm run test
npm run coverage

# TypeScript 类型检查
npx tsc --noEmit

# 文档检查
npm run docs:check
npm run docs:lint
npm run docs:lint:fix
```

### Docker 操作
```bash
# 构建应用镜像
docker build -t godapi:latest .

# 运行容器 (端口5101)
docker run -d --name godapi-container -p 5101:80 godapi:latest

# 查看容器日志
docker logs godapi-container

# 停止和清理
docker stop godapi-container
docker rm godapi-container
```

## 项目架构

### DDD 四层架构
```
src/
├── Domain/                   # 领域层 - 核心业务逻辑和实体
│   ├── Models/              # 领域实体和值对象
│   ├── Repositories/        # 仓储接口
│   └── Services/            # 领域服务
├── Application/             # 应用层 - 用例和应用服务
│   ├── Analytics/           # 分析服务
│   ├── Content/             # 内容管理
│   ├── Git/                 # Git集成
│   ├── License/             # 许可证管理
│   └── Security/            # 安全服务
├── Infrastructure/          # 基础设施层 - 数据访问和外部服务
│   ├── Data/                # EF Core 数据访问
│   ├── Cache/               # 缓存实现
│   └── Services/            # 外部服务集成
└── GodApi.Api/             # API层 - 控制器和中间件
    ├── Controllers/         # REST API 控制器
    ├── Middleware/          # 自定义中间件
    └── Models/              # API 模型（请求/响应）
```

### 前端架构
```
frontend/src/
├── components/              # 可复用组件
│   ├── admin/              # 管理员组件
│   └── git/                # Git相关组件
├── pages/                   # 页面组件
│   ├── admin/              # 管理页面
│   ├── activation/         # 激活码管理
│   └── home/               # 主页
├── services/               # API 服务层
├── types/                  # TypeScript 类型定义
├── store/                  # Zustand 状态管理
└── router/                 # 路由配置
```

## 核心系统模块

### 1. VIP权益配置系统
- **位置:** `src/Application/Vip/`, `frontend/src/components/admin/`
- **功能:** 多维度VIP权益类型管理，动态权益模板，细粒度权益配置
- **支持的权益类型:** 自定义路由配额、媒体存储、API调用频率、并发连接、数据传输带宽等10种类型

### 2. 免费路由管理系统
- **位置:** `src/Application/Content/`, `src/GodApi.Api/Controllers/FreeRouteController.cs`
- **功能:** 路由配额管理、使用监控、IP访问控制

### 3. Git认证集成
- **位置:** `src/Application/Git/`, `src/Domain/Models/Git/`
- **功能:** GitHub/GitLab认证配置、凭据管理、测试连接

### 4. 激活码系统
- **位置:** `src/Application/License/`, `src/Infrastructure/Services/ActivationCodeCryptographyService.cs`
- **功能:** 激活码生成、验证、加密存储

### 5. 安全中间件
- **IP访问控制:** `src/GodApi.Api/Middleware/IpAccessControlMiddleware.cs`
- **速率限制:** 基于用户和IP的限流
- **免费路由配额:** `src/GodApi.Api/Middleware/FreeRouteQuotaMiddleware.cs`

## 数据库配置

### 支持的数据库
- **SQLite** (默认开发环境)
- **SQL Server** (生产推荐)
- **PostgreSQL**
- **MySQL**

### 连接字符串配置
在 `appsettings.json` 中配置:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=GodApi.db"
  },
  "DatabaseProvider": "SQLite"
}
```

### 迁移管理
```bash
# 添加新迁移
dotnet ef migrations add <MigrationName> --project src/Infrastructure --startup-project src/GodApi.Api

# 更新数据库
dotnet ef database update --project src/Infrastructure --startup-project src/GodApi.Api

# 回滚到特定迁移
dotnet ef database update <MigrationName> --project src/Infrastructure --startup-project src/GodApi.Api
```

## 认证和授权

### JWT配置
```json
{
  "Jwt": {
    "Secret": "your-secret-key",
    "Issuer": "GodApi",
    "Audience": "GodApi-Client",
    "ExpiryInDays": 7
  }
}
```

### 授权策略
- `RequireAdminRole` - 管理员权限
- `RequireUserRole` - 用户权限
- `GIT_*` - Git操作相关权限 (VIEW, CREATE, EDIT, DELETE, TEST)

### 默认管理员账户
- 用户名: `admin`
- 密码: `Admin123!`

## 缓存策略

项目实现了多层缓存:
- **内存缓存** - Microsoft.Extensions.Caching.Memory
- **权益配置缓存** - VIP权益查询优化
- **免费路由配额缓存** - 高频访问优化
- **安全缓存** - IP访问控制缓存

## API文档和测试

### Swagger文档
- **开发环境:** http://localhost:5101/swagger
- **生产环境:** 仅在开发模式启用

### API端点
- **后端API:** http://localhost:5101/api
- **前端应用:** http://localhost:3000 (开发) / http://localhost:5101 (生产)

## 性能监控

### 系统指标收集
- **服务:** `SystemMetricsCollectorService`
- **收集频率:** 可配置
- **监控内容:** CPU、内存、磁盘、网络使用率

### 分析功能
- 用户行为分析
- API访问统计
- 性能瓶颈识别

## 故障排查

### 常见问题
1. **前端依赖安装失败:** 使用 `npm ci --legacy-peer-deps`
2. **数据库连接问题:** 检查连接字符串和DatabaseProvider配置
3. **JWT认证失败:** 验证JWT配置中的Secret、Issuer、Audience
4. **CORS错误:** 确认CORS策略配置正确

### 日志位置
- **应用日志:** 控制台输出
- **数据库日志:** EF Core日志
- **中间件日志:** 自定义中间件输出

## 部署配置

### 生产环境配置
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=prod-server;Database=GodApi;..."
  },
  "DatabaseProvider": "SqlServer",
  "Jwt": {
    "Secret": "production-secret-key"
  }
}
```

### Docker部署
项目支持Docker容器化部署，包含完整的前后端应用。静态文件通过wwwroot目录提供服务，支持SPA路由fallback。

## 开发工作流

### 分支策略
- `master` - 主分支，生产就绪代码
- 功能分支 - 从master创建，完成后合并回master

### 代码质量
- 前端使用ESLint进行代码检查
- 后端遵循.NET编码规范
- 所有公共方法需要XML文档注释
- 推荐编写单元测试和集成测试

## 🛡️ 开发规范强化要求

### 真实数据操作规范
```bash
# ✅ 正确：使用真实数据库连接进行迁移
dotnet ef database update --project src/Infrastructure --startup-project src/GodApi.Api

# ❌ 错误：使用模拟或测试数据库
# dotnet ef database update --project src/Infrastructure --startup-project src/GodApi.Api --connection "fake-connection"

# ✅ 正确：在真实容器中执行命令
docker exec -it godapi-container /bin/bash

# ❌ 错误：使用模拟的容器环境
```

### 完整实现规范
```csharp
// ✅ 正确：完整的错误处理
[HttpPost]
public async Task<ActionResult<ApiResult<string>>> CreateUser([FromBody] CreateUserRequest request)
{
    try
    {
        // 输入验证
        if (!ModelState.IsValid)
            return BadRequest(ApiResult<string>.Fail("输入数据无效"));

        // 业务逻辑
        var result = await _userService.CreateUserAsync(request);

        // 缓存更新
        await _cacheService.InvalidateUserCacheAsync();

        return Ok(ApiResult<string>.Success(result));
    }
    catch (ValidationException ex)
    {
        _logger.LogWarning("用户创建验证失败: {Message}", ex.Message);
        return BadRequest(ApiResult<string>.Fail(ex.Message));
    }
    catch (DuplicateUserException ex)
    {
        _logger.LogWarning("用户已存在: {Message}", ex.Message);
        return Conflict(ApiResult<string>.Fail(ex.Message));
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "用户创建过程中发生未知错误");
        return StatusCode(500, ApiResult<string>.Fail("内部服务器错误"));
    }
}

// ❌ 错误：简化的实现
[HttpPost]
public async Task<string> CreateUser([FromBody] CreateUserRequest request)
{
    return await _userService.CreateUserAsync(request);
}
```

### 生产级质量规范
```typescript
// ✅ 正确：完整的前端错误处理和性能优化
const UserManagement: React.FC = () => {
  const [users, setUsers] = useState<User[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [retryCount, setRetryCount] = useState(0);

  const fetchUsers = useCallback(async () => {
    setLoading(true);
    setError(null);

    try {
      const response = await userService.getUsers({
        timeout: 10000,
        retries: 3
      });
      setUsers(response.data);
      setRetryCount(0);
    } catch (err) {
      const errorMessage = err instanceof Error ? err.message : '获取用户列表失败';
      setError(errorMessage);

      // 自动重试机制
      if (retryCount < 3) {
        setTimeout(() => {
          setRetryCount(prev => prev + 1);
          fetchUsers();
        }, Math.pow(2, retryCount) * 1000);
      }
    } finally {
      setLoading(false);
    }
  }, [retryCount]);

  // 使用 React.memo 优化性能
  return (
    <div>
      {error && <ErrorBoundary error={error} onRetry={fetchUsers} />}
      {loading && <LoadingSpinner />}
      <UserList users={users} />
    </div>
  );
};

// ❌ 错误：简化的实现
const UserManagement: React.FC = () => {
  const [users, setUsers] = useState<User[]>([]);

  useEffect(() => {
    userService.getUsers().then(setUsers);
  }, []);

  return <UserList users={users} />;
};
```

### 架构扩展规范
```csharp
// ✅ 正确：支持扩展的仓储模式
public interface IRepository<TEntity, TKey> where TEntity : class
{
    Task<TEntity?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);
    Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);
    Task<TEntity> AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(TKey id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(TKey id, CancellationToken cancellationToken = default);
    Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null, CancellationToken cancellationToken = default);
}

// 支持分页的扩展
public interface IPagedRepository<TEntity, TKey> : IRepository<TEntity, TKey> where TEntity : class
{
    Task<PagedResult<TEntity>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<PagedResult<TEntity>> GetPagedAsync(Expression<Func<TEntity, bool>> predicate, int page, int pageSize, CancellationToken cancellationToken = default);
}

// ❌ 错误：硬编码的实现
public class UserRepository
{
    public User GetUser(int id) => _context.Users.Find(id);
    public void AddUser(User user) => _context.Users.Add(user);
}
```

## 🔍 质量检查清单

在提交任何代码之前，必须确认以下检查项：

### 数据真实性检查
- [ ] 所有数据库连接使用真实的连接字符串
- [ ] 所有API调用指向真实的服务端点
- [ ] 所有监控数据来自实际的系统指标
- [ ] 所有文件操作在真实的文件系统中执行

### 完整性检查
- [ ] 异常处理覆盖所有可能的错误场景
- [ ] 性能优化包含缓存、分页、索引优化
- [ ] 安全验证包含身份验证、授权、输入验证
- [ ] 日志记录包含操作追踪和错误详情

### 生产级质量检查
- [ ] 代码遵循SOLID原则和DDD架构
- [ ] 包含完整的单元测试（覆盖率>80%）
- [ ] 包含集成测试验证端到端功能
- [ ] 性能测试验证并发和负载能力
- [ ] 文档注释完整且准确

### 扩展性检查
- [ ] API设计支持版本控制
- [ ] 数据库设计支持数据增长
- [ ] 架构设计支持水平扩展
- [ ] 配置管理支持多环境部署