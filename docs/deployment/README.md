# GodApi 部署文档

本文档详细说明如何在不同环境中部署 GodApi 系统。

## 目录

- [环境要求](#环境要求)
- [部署方式概览](#部署方式概览)
- [Docker 部署](#docker-部署)
- [手动部署](#手动部署)
- [环境配置](#环境配置)
- [数据库初始化](#数据库初始化)
- [启动服务](#启动服务)
- [监控与日志管理](#监控与日志管理)
- [高可用部署](#高可用部署)
- [系统更新](#系统更新)
- [故障排除](#故障排除)
- [前端部署配置](#前端部署配置)

## 环境要求

### 服务器要求

- **操作系统**: Linux (推荐 Ubuntu 20.04 LTS/CentOS 8)
- **CPU**: 最低 2核，推荐 4核或更高
- **内存**: 最低 4GB，推荐 8GB或更高
- **存储**: 最低 20GB SSD，推荐 50GB或更高
- **网络**: 稳定的网络连接，公网IP

### 软件要求

- **Node.js**: v16.x 或更高
- **数据库**: MySQL 8.0 或 PostgreSQL 14
- **Docker**: 最新稳定版 (仅Docker部署需要)
- **Nginx**: 最新稳定版 (用作反向代理)
- **Redis**: 6.x 或更高 (用于缓存和速率限制)

## 部署方式概览

GodApi 支持两种主要部署方式:

1. **Docker 部署** - 使用 Docker 和 Docker Compose 快速部署
2. **手动部署** - 传统方式手动安装和配置

## Docker 部署

Docker 部署是推荐的方式，提供了最简单和一致的部署体验。

### 前提条件

- 已安装 Docker (v20.10+)
- 已安装 Docker Compose (v2.0+)
- Git

### 部署步骤

1. 克隆代码库:

```bash
git clone https://github.com/yourusername/godapi.git
cd godapi
```

2. 配置环境变量:

```bash
cp .env.example .env
```

编辑 `.env` 文件，设置必要的环境变量。

3. 构建并启动容器:

```bash
docker-compose up -d
```

4. 初始化数据库:

```bash
docker-compose exec api npm run db:migrate
```

5. 验证部署:

访问 `http://your-server-ip:3000/api/v1/health` 查看状态。

### Docker容器说明

Docker Compose 配置包含以下服务:

- **api**: GodApi 主应用
- **db**: MySQL/PostgreSQL 数据库
- **redis**: Redis 缓存服务
- **nginx**: Nginx 反向代理
- **frontend**: 前端应用 (可选)

## 手动部署

如果需要更多控制或不能使用 Docker，可以采用手动部署方式。

### 安装依赖

在 Ubuntu 系统上:

```bash
# 更新系统
apt update && apt upgrade -y

# 安装 Node.js
curl -fsSL https://deb.nodesource.com/setup_16.x | bash -
apt install -y nodejs

# 安装 MySQL
apt install -y mysql-server

# 安装 Redis
apt install -y redis-server

# 安装 Nginx
apt install -y nginx
```

### 部署 API 服务

1. 克隆代码库:

```bash
git clone https://github.com/yourusername/godapi.git
cd godapi
```

2. 安装依赖:

```bash
npm install
```

3. 配置环境变量:

```bash
cp .env.example .env
```

编辑 `.env` 文件并配置所有必需的环境变量。

4. 构建应用:

```bash
npm run build
```

5. 启动服务:

```bash
npm start
```

### 部署前端应用

1. 进入前端目录:

```bash
cd frontend
```

2. 安装依赖:

```bash
npm install
```

3. 构建前端:

```bash
npm run build
```

4. 配置 Nginx 以提供前端文件:

创建配置文件 `/etc/nginx/sites-available/godapi`:

```nginx
server {
    listen 80;
    server_name yourdomain.com;

    # 前端应用
    location / {
        root /path/to/godapi/frontend/build;
        try_files $uri $uri/ /index.html;
    }

    # API 代理
    location /api/ {
        proxy_pass http://localhost:3000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection 'upgrade';
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
    }
}
```

启用站点并重启Nginx:

```bash
ln -s /etc/nginx/sites-available/godapi /etc/nginx/sites-enabled/
nginx -t
systemctl restart nginx
```

## 环境配置

GodApi 使用环境变量进行配置。主要的环境变量包括:

| 变量名 | 描述 | 示例值 |
|--------|------|--------|
| `NODE_ENV` | 环境 (development/production/test) | production |
| `PORT` | API 服务端口 | 3000 |
| `DB_TYPE` | 数据库类型 | mysql |
| `DB_HOST` | 数据库主机 | localhost |
| `DB_PORT` | 数据库端口 | 3306 |
| `DB_NAME` | 数据库名称 | godapi |
| `DB_USER` | 数据库用户名 | godapi_user |
| `DB_PASSWORD` | 数据库密码 | your_secure_password |
| `REDIS_HOST` | Redis主机 | localhost |
| `REDIS_PORT` | Redis端口 | 6379 |
| `JWT_SECRET` | JWT 密钥 | your_jwt_secret_key |
| `STORAGE_TYPE` | 存储类型 (local/s3) | local |
| `STORAGE_PATH` | 本地存储路径 | ./uploads |
| `CORS_ORIGINS` | 允许的CORS域名 | https://admin.yourdomain.com |
| `RATE_LIMIT_WINDOW` | 速率限制窗口 (ms) | 60000 |
| `RATE_LIMIT_MAX` | 速率限制最大请求数 | 100 |

## 数据库初始化

初始化数据库模式:

```bash
# Docker 部署
docker-compose exec api npm run db:migrate

# 手动部署
npm run db:migrate
```

填充初始数据:

```bash
# Docker 部署
docker-compose exec api npm run db:seed

# 手动部署
npm run db:seed
```

## 启动服务

### 使用 PM2 (推荐生产环境)

```bash
# 安装 PM2
npm install -g pm2

# 启动服务
pm2 start ecosystem.config.js

# 设置开机自启
pm2 startup
pm2 save
```

### 使用 systemd

创建 systemd 服务文件 `/etc/systemd/system/godapi.service`:

```ini
[Unit]
Description=GodApi Service
After=network.target mysql.service redis.service

[Service]
Type=simple
User=www-data
WorkingDirectory=/path/to/godapi
ExecStart=/usr/bin/node /path/to/godapi/dist/index.js
Restart=on-failure
Environment=NODE_ENV=production
EnvironmentFile=/path/to/godapi/.env

[Install]
WantedBy=multi-user.target
```

启动服务:

```bash
systemctl enable godapi
systemctl start godapi
```

## 监控与日志管理

### 日志配置

日志文件存储在 `logs/` 目录下，包括:

- `access.log` - API 访问日志
- `error.log` - 错误日志
- `app.log` - 应用日志

### 监控

推荐使用以下工具进行监控:

1. **PM2** - 基本进程监控
   ```bash
   pm2 monit
   ```

2. **Prometheus + Grafana** - 高级监控
   - 系统已集成 Prometheus 指标端点: `/metrics`
   - 可导入预配置的 Grafana 仪表板

## 高可用部署

高可用部署架构:

1. **负载均衡器** - 使用 Nginx 或云服务提供商的负载均衡器
2. **多个 API 实例** - 水平扩展 API 服务
3. **数据库复制** - 主从复制或数据库集群
4. **Redis 集群** - 用于分布式缓存和会话存储

示例 Docker Compose 配置文件 (`docker-compose.ha.yml`):

```yaml
version: '3.8'

services:
  api1:
    image: godapi:latest
    restart: always
    env_file: .env
    environment:
      - NODE_ENV=production
      - INSTANCE_NAME=api1

  api2:
    image: godapi:latest
    restart: always
    env_file: .env
    environment:
      - NODE_ENV=production
      - INSTANCE_NAME=api2

  nginx:
    image: nginx:latest
    ports:
      - "80:80"
      - "443:443"
    volumes:
      - ./nginx/conf.d:/etc/nginx/conf.d
      - ./nginx/ssl:/etc/nginx/ssl
    depends_on:
      - api1
      - api2
```

## 系统更新

### Docker 部署更新

```bash
# 拉取最新代码
git pull

# 重建镜像
docker-compose build

# 更新容器
docker-compose up -d

# 运行数据库迁移
docker-compose exec api npm run db:migrate
```

### 手动部署更新

```bash
# 拉取最新代码
git pull

# 安装依赖
npm install

# 构建应用
npm run build

# 运行数据库迁移
npm run db:migrate

# 重启服务
pm2 restart ecosystem.config.js
```

## 故障排除

### 常见问题及解决方案

| 问题 | 可能原因 | 解决方案 |
|------|----------|----------|
| API 服务无法启动 | 端口冲突 | 检查并更改端口配置 |
| 数据库连接失败 | 凭据错误或数据库未运行 | 检查数据库设置和状态 |
| 高内存使用率 | 内存泄漏或配置不足 | 检查代码或增加内存分配 |
| 响应缓慢 | 数据库慢查询或资源不足 | 优化查询或增加资源 |
| 文件上传失败 | 存储配置错误或权限问题 | 检查存储设置和目录权限 |

### 诊断命令

```bash
# 检查 API 状态
curl http://localhost:3000/api/v1/health

# 检查日志
tail -f logs/error.log

# Docker 日志
docker-compose logs -f api

# 检查系统资源
htop

# 检查网络连接
netstat -tuln
```

### 联系支持

如需进一步帮助，请联系:

- 技术支持邮箱: support@example.com
- 提交 Issue: https://github.com/yourusername/godapi/issues 

## 前端部署配置

### 配置文件调整

前端项目使用`config.js`文件进行配置，该文件位于构建后的根目录，可以在部署后直接修改而无需重新构建应用。

1. 构建前端项目
```bash
cd frontend
pnpm build
```

2. 在生成的dist目录中找到config.js文件
```
frontend/dist/config.js
```

3. 根据部署环境修改配置项，特别是API地址
```javascript
window.GODAPI_CONFIG = {
  // 修改为实际的API地址
  baseURL: 'https://your-api-domain.com/api/v1',
  
  // 其他配置项...
};
```

### Nginx部署示例

```nginx
server {
    listen 80;
    server_name god.example.com;
    
    root /path/to/frontend/dist;
    index index.html;
    
    # 处理前端资源
    location / {
        try_files $uri $uri/ /index.html;
    }
    
    # API代理
    location /api/ {
        proxy_pass http://backend-api-server:8080;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

### 多环境部署

对于多环境部署(开发、测试、生产)，可以为每个环境准备不同的config.js文件:

1. 创建环境特定的配置文件
```
config.dev.js
config.test.js
config.prod.js
```

2. 部署时根据环境复制对应的配置文件
```bash
# 开发环境
cp config.dev.js dist/config.js

# 测试环境
cp config.test.js dist/config.js

# 生产环境
cp config.prod.js dist/config.js
``` 