# GodApi 常用开发命令

## 后端开发命令

### 基础操作
```bash
# 构建整个解决方案
dotnet build

# 运行API服务（默认端口5101）
dotnet run --project src/GodApi.Api

# 运行所有测试
dotnet test

# 清理和重新构建
dotnet clean
dotnet restore
dotnet build
```

### 数据库操作
```bash
# 添加新迁移
dotnet ef migrations add <MigrationName> --project src/Infrastructure --startup-project src/GodApi.Api

# 更新数据库
dotnet ef database update --project src/Infrastructure --startup-project src/GodApi.Api

# 回滚到特定迁移
dotnet ef database update <MigrationName> --project src/Infrastructure --startup-project src/GodApi.Api

# 查看数据库状态
dotnet ef database list --project src/Infrastructure --startup-project src/GodApi.Api
```

## 前端开发命令

### 基础操作
```bash
cd frontend

# 安装依赖 (使用 legacy-peer-deps 处理 React 19 兼容性)
npm ci --legacy-peer-deps

# 开发服务器 (端口3000)
npm run dev

# 生产构建
npm run build

# 预览构建结果
npm run preview
```

### 代码质量
```bash
# 代码检查
npm run lint

# 自动修复代码问题
npm run lint:fix

# TypeScript 类型检查
npx tsc --noEmit

# 运行测试
npm run test

# 生成覆盖率报告
npm run coverage
```

### 文档检查
```bash
# 文档检查
npm run docs:check

# 外部链接检查
npm run docs:check:external

# Markdown格式检查
npm run docs:lint

# 自动修复Markdown问题
npm run docs:lint:fix

# 链接检查
npm run docs:links

# 文档结构验证
npm run docs:structure
```

## Docker 操作

### 构建和运行
```bash
# 构建应用镜像
docker build -t godapi:latest .

# 运行容器 (端口5101)
docker run -d --name godapi-container -p 5101:80 godapi:latest

# 查看容器日志
docker logs godapi-container

# 进入容器
docker exec -it godapi-container /bin/bash
```

### 维护操作
```bash
# 停止容器
docker stop godapi-container

# 删除容器
docker rm godapi-container

# 删除镜像
docker rmi godapi:latest

# 查看容器状态
docker ps -a
```

## Git 操作

### 常用命令
```bash
# 查看状态
git status

# 查看最近提交
git log --oneline -10

# 创建功能分支
git checkout -b feature/new-feature

# 提交代码
git add .
git commit -m "feat: 添加新功能"

# 推送到远程
git push origin feature/new-feature
```

## 调试和测试

### 后端调试
```bash
# 以调试模式运行API
dotnet run --project src/GodApi.Api --environment Development

# 查看详细日志
dotnet run --project src/GodApi.Api --verbosity detailed

# 检查配置
dotnet run --project src/GodApi.Api --show-config
```

### 前端调试
```bash
# 启动开发服务器并打开浏览器
npm run dev -- --open

# 构建并分析包大小
npm run build -- --analyze

# 清理缓存
rm -rf node_modules/.vite
npm run dev
```

## 部署相关

### 生产构建
```bash
# 后端发布
dotnet publish src/GodApi.Api -c Release -o ./publish

# 前端构建
cd frontend
npm run build
cd ..

# Docker构建生产镜像
docker build -t godapi:production .
```

### 环境配置
```bash
# 检查.NET版本
dotnet --version

# 检查Node版本
node --version
npm --version

# 检查Docker版本
docker --version
```

## 常用系统命令

### Linux工具
```bash
# 文件操作
ls -la                    # 列出文件详情
find . -name "*.cs"       # 查找C#文件
grep -r "pattern" src/    # 在源码中搜索

# 进程管理
ps aux | grep dotnet      # 查看.NET进程
kill -9 <pid>            # 强制终止进程

# 网络检查
netstat -tulpn | grep 5101  # 检查端口占用
curl http://localhost:5101/health  # 健康检查
```

## 性能分析

### 后端性能
```bash
# 运行性能测试
dotnet test --logger:trx --configuration Release

# 内存分析
dotnet-dump collect -p <process-id>

# CPU分析
dotnet-trace collect -p <process-id>
```

### 前端性能
```bash
# 包大小分析
npm run build -- --analyze

# 依赖检查
npm audit

# 更新依赖
npm update
```

## 故障排查

### 常见问题解决
```bash
# 清理全部缓存
dotnet clean
rm -rf frontend/node_modules
rm -rf frontend/.vite
npm ci --legacy-peer-deps

# 重置数据库
rm src/GodApi.Api/GodApi.db
dotnet ef database update --project src/Infrastructure --startup-project src/GodApi.Api

# 检查端口占用
lsof -i :5101
lsof -i :3000
```