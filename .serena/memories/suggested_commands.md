# 建议的开发命令

## 后端开发命令

### 项目管理
```bash
# 恢复NuGet包依赖
dotnet restore

# 构建项目
dotnet build

# 运行API项目
dotnet run --project src/GodApi.Api

# 发布项目
dotnet publish src/GodApi.Api/GodApi.Api.csproj -c Release -o out
```

### 数据库相关
```bash
# 添加数据库迁移
dotnet ef migrations add <MigrationName> --project src/Infrastructure --startup-project src/GodApi.Api

# 更新数据库
dotnet ef database update --project src/Infrastructure --startup-project src/GodApi.Api
```

## 前端开发命令

### 包管理和开发
```bash
# 进入前端目录
cd frontend

# 安装依赖
pnpm install

# 启动开发服务器
pnpm dev

# 构建生产版本
pnpm build

# 预览构建结果
pnpm preview
```

### 代码质量
```bash
# ESLint检查
pnpm lint

# 运行测试
pnpm test

# 测试覆盖率
pnpm coverage
```

## Docker相关
```bash
# 构建Docker镜像
docker build -t godapi .

# 运行容器
docker run -p 80:80 godapi
```

## 系统工具命令
- `git` - 版本控制
- `ls` - 列出文件
- `cd` - 切换目录
- `grep` - 文本搜索
- `find` - 文件查找
- `rg` (ripgrep) - 快速文本搜索