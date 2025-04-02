# GodApi 部署指南

## 部署结构

本项目采用了 Drone CI/CD 和 Docker 进行自动化部署，整体部署架构如下：

- 前端和后端打包在同一个 Docker 镜像中
- 通过 Drone 自动构建和部署 Docker 容器
- 配置文件通过挂载卷映射到宿主机，方便修改

## 文件说明

- `Dockerfile`：定义了多阶段构建过程，将前后端打包到一个镜像中
- `.drone.yml`：Drone CI/CD 配置文件，定义了自动化部署流程
- 配置文件：
  - 后端：`/data/godapi/config/appsettings.json`
  - 前端：`/data/godapi/config/config.js`

## 部署前准备

1. 确保服务器已安装 Docker
2. 已配置 Drone CI/CD 服务器并与代码仓库关联
3. 创建配置文件目录：

```bash
mkdir -p /data/godapi/config
mkdir -p /data/godapi/uploads
```

## 配置文件准备

1. 后端配置文件：将项目中的 `src/GodApi.Api/appsettings.json` 复制到 `/data/godapi/config/appsettings.json`，并根据环境修改相关配置
2. 前端配置文件：将项目中的 `frontend/public/config.js` 复制到 `/data/godapi/config/config.js`，并根据环境修改相关配置

## 手动部署步骤（不使用 Drone）

如果需要手动部署，可以按照以下步骤：

```bash
# 1. 克隆代码仓库
git clone <repository_url>
cd <repository_directory>

# 2. 构建 Docker 镜像
docker build -t godapi:latest .

# 3. 运行 Docker 容器
docker run -d --name godapi-container \
  -p 5101:80 \
  -v /data/godapi/config:/app/config \
  -v /data/godapi/uploads:/app/wwwroot/uploads \
  --restart always \
  godapi:latest
```

## 访问应用

部署完成后，可以通过以下地址访问应用：

- API 地址：`http://<server_ip>:5101/api`
- 前端地址：`http://<server_ip>:5101`

## 修改配置

修改宿主机上的配置文件，无需重启容器即可生效：

- 修改后端配置：编辑 `/data/godapi/config/appsettings.json`
- 修改前端配置：编辑 `/data/godapi/config/config.js`

## 维护命令

```bash
# 查看容器日志
docker logs godapi-container

# 重启容器
docker restart godapi-container

# 停止容器
docker stop godapi-container

# 删除容器
docker rm godapi-container
```
