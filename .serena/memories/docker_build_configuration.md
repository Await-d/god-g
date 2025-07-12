# Docker构建和配置管理

## Dockerfile结构
- **多阶段构建**: backend → frontend → final
- **基础镜像**: .NET 9.0 SDK/Runtime + Node.js 18
- **构建目标**: Release配置

## 配置文件管理

### 当前方案（已修复）
```dockerfile
# 直接复制配置文件到config目录，保留原文件
RUN cp /app/appsettings.json /app/config/appsettings.json

# 复制前端配置文件（如果存在）
RUN if [ -f /app/wwwroot/config.js ]; then \
        cp /app/wwwroot/config.js /app/config/config.js; \
    else \
        echo 'window.config = {};' > /app/config/config.js && \
        echo 'window.config = {};' > /app/wwwroot/config.js; \
    fi
```

### Program.cs配置加载
```csharp
// 添加配置文件加载逻辑，支持Docker中的外部配置
builder.Configuration.AddJsonFile("/app/config/appsettings.json", optional: true, reloadOnChange: true);
```

## 容器配置文件结构
```
/app/
├── appsettings.json          # 默认配置（应用启动必需）
├── config/                   # 外部配置目录
│   ├── appsettings.json     # 外部后端配置（优先级高）
│   └── config.js            # 外部前端配置
└── wwwroot/
    └── config.js            # 默认前端配置
```

## 使用方式
```bash
# 启动容器并挂载配置目录
docker run -v /host/config:/app/config -p 80:80 godapi

# 配置文件加载优先级
1. /app/config/appsettings.json (外部挂载)
2. /app/appsettings.json (默认配置)
```

## 解决的问题
1. **软链接冲突**: 文件已存在导致ln命令失败
2. **配置文件读取**: FileNotFoundException问题
3. **路径引用**: 绝对路径vs相对路径问题

## 构建验证
- ✅ 后端编译通过
- ✅ 前端构建成功  
- ✅ Docker多阶段构建完成
- ✅ 配置文件正确挂载