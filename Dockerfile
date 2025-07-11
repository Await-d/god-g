FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-backend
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
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build-backend /app/out .
COPY --from=build-frontend /app/frontend/dist ./wwwroot

# 创建配置文件目录
RUN mkdir -p /app/config

# 创建软链接使配置文件可以从外部映射
RUN mv /app/appsettings.json /app/config/appsettings.json && \
    ln -s /app/config/appsettings.json /app/appsettings.json
    
RUN mkdir -p /app/wwwroot/config
RUN cp /app/wwwroot/config.js /app/config/config.js && \
    ln -s /app/config/config.js /app/wwwroot/config.js

EXPOSE 80
EXPOSE 443

ENTRYPOINT ["dotnet", "GodApi.Api.dll"] 