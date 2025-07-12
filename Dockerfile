FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build-backend
WORKDIR /app

# 复制后端解决方案文件
COPY *.sln ./
COPY src/. ./src/

# 恢复项目依赖并构建
RUN dotnet restore
RUN dotnet publish src/GodApi.Api/GodApi.Api.csproj -c Release -o out

# 前端构建
FROM node:18-alpine AS build-frontend
WORKDIR /app
COPY frontend/. ./frontend/
WORKDIR /app/frontend
RUN npm ci --legacy-peer-deps
RUN npm run build

# 最终镜像
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build-backend /app/out .
COPY --from=build-frontend /app/frontend/dist ./wwwroot

# 创建配置文件目录
RUN mkdir -p /app/config

# 直接复制配置文件到config目录，保留原文件
RUN cp /app/appsettings.json /app/config/appsettings.json
    
RUN mkdir -p /app/wwwroot/config
# 复制前端配置文件（如果存在）
RUN if [ -f /app/wwwroot/config.js ]; then \
        cp /app/wwwroot/config.js /app/config/config.js; \
    else \
        echo 'window.config = {};' > /app/config/config.js && \
        echo 'window.config = {};' > /app/wwwroot/config.js; \
    fi

EXPOSE 80
EXPOSE 443

# 配置文件可以通过以下方式挂载：
# docker run -v /host/config:/app/config godapi
# /app/config/appsettings.json - 后端配置
# /app/config/config.js - 前端配置

ENTRYPOINT ["dotnet", "GodApi.Api.dll"]