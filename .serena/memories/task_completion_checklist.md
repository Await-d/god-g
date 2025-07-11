# 任务完成检查清单

## 后端任务完成后需要执行的命令

### 代码质量检查
```bash
# 构建项目以检查编译错误
dotnet build

# 如果有测试，运行单元测试
dotnet test
```

### 数据库相关
```bash
# 如果修改了实体模型，需要添加和应用迁移
dotnet ef migrations add <DescriptiveName> --project src/Infrastructure --startup-project src/GodApi.Api
dotnet ef database update --project src/Infrastructure --startup-project src/GodApi.Api
```

## 前端任务完成后需要执行的命令

### 代码质量检查
```bash
cd frontend

# TypeScript 类型检查
pnpm build  # 这会运行 tsc 检查

# ESLint 代码规范检查
pnpm lint

# 运行测试（如果有）
pnpm test
```

## 通用检查项

### Git提交前检查
1. 确保所有文件都已保存
2. 检查是否有意外的调试代码或console.log
3. 验证配置文件不包含敏感信息
4. 检查是否遵循了命名约定

### 部署前检查
1. 后端能够正常启动
2. 前端能够正常构建
3. 数据库迁移已应用
4. API文档已更新（Swagger）
5. 环境变量配置正确

### 代码审查要点
1. 是否遵循DDD架构原则
2. 是否正确处理了异常
3. 是否有适当的日志记录
4. 是否通过了安全检查
5. 性能是否符合要求