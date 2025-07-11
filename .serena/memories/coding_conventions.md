# 编码规范和约定

## C# 后端规范

### 命名约定
- **类名**: PascalCase (如: `UserService`, `CustomRoute`)
- **方法名**: PascalCase (如: `GetUserById`, `CreateCustomRoute`)
- **属性名**: PascalCase (如: `UserId`, `RouteTemplate`)
- **字段名**: camelCase with underscore prefix for private (如: `_userRepository`)
- **接口名**: 以 'I' 开头 (如: `IUserService`, `ICustomRouteRepository`)

### 项目结构约定
- **Controller**: 以 `Controller` 结尾 (如: `UserController`)
- **Service**: 以 `Service` 结尾 (如: `UserApplicationService`)
- **Repository**: 以 `Repository` 结尾 (如: `UserRepository`)
- **DTO**: 以 `Dto` 结尾 (如: `UserDto`, `CreateUserDto`)
- **Request VO**: 以 `RequestVo` 结尾 (如: `LoginRequestVo`)
- **Response VO**: 以 `ResponseVo` 结尾 (如: `LoginResponseVo`)

### 代码组织
- 使用领域驱动设计 (DDD) 架构
- 启用 nullable 引用类型 (`<Nullable>enable</Nullable>`)
- 使用隐式 using (`<ImplicitUsings>enable</ImplicitUsings>`)
- 生成 XML 文档 (`<GenerateDocumentationFile>true</GenerateDocumentationFile>`)

## TypeScript 前端规范

### 命名约定
- **组件名**: PascalCase (如: `UserProfile`, `RouteList`)
- **函数名**: camelCase (如: `getUserById`, `handleSubmit`)
- **变量名**: camelCase (如: `userId`, `routeData`)
- **常量名**: UPPER_SNAKE_CASE (如: `API_BASE_URL`)
- **接口名**: PascalCase (如: `User`, `RouteData`)
- **类型名**: PascalCase (如: `UserStatus`, `RouteType`)

### 文件命名
- **组件文件**: PascalCase.tsx (如: `UserProfile.tsx`)
- **工具函数**: camelCase.ts (如: `formatUtils.ts`)
- **类型定义**: camelCase.ts (如: `userTypes.ts`)
- **样式文件**: kebab-case.css/less (如: `user-profile.css`)

### TypeScript配置
- 严格模式启用 (`"strict": true`)
- 未使用变量/参数检查启用
- 支持路径别名 (`@/*` 映射到 `src/*`)
- JSX使用 `react-jsx` 模式

### 代码规范
- 使用 ESLint 进行代码检查
- 函数组件优先于类组件
- 使用 Hooks 进行状态管理
- 统一的错误处理模式