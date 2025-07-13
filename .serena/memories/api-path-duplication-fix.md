# API路径重复问题修复

## 问题描述
前端请求出现405错误，原因是URL路径重复：
- 错误URL: `http://14.103.238.12:10201/api/api/auth/login`
- 正确URL: `http://14.103.238.12:10201/api/auth/login`

## 问题原因
1. 配置文件中 `baseURL` 设置为 `window.location.origin + '/api'`
2. 所有服务文件中的API调用都使用 `/api/` 前缀
3. 导致最终请求URL中 `/api` 路径重复

## 解决方案
修改所有服务文件，移除API路径中的 `/api/` 前缀：

### 修改的文件
- `src/services/authService.ts` - 移除所有 `/api/` 前缀
- `src/services/settingsService.ts` - 移除所有 `/api/` 前缀  
- `src/services/accessControlService.ts` - 移除所有 `/api/` 前缀
- `src/services/analyticsService.ts` - 移除所有 `/api/` 前缀
- `src/services/contentService.ts` - 移除所有 `/api/` 前缀
- `src/services/dashboardService.ts` - 移除所有 `/api/` 前缀
- `src/services/mediaCategoryService.ts` - 移除所有 `/api/` 前缀
- `src/services/mediaService.ts` - 移除所有 `/api/` 前缀
- `src/services/monitorService.ts` - 移除所有 `/api/` 前缀
- `src/services/routeService.ts` - 移除所有 `/api/` 前缀
- `src/services/userService.ts` - 移除所有 `/api/` 前缀

### 修改示例
**修改前:**
```typescript
login: async (loginRequest: LoginRequest): Promise<LoginResult> => {
    return post<LoginResult>('/api/auth/login', loginRequest);
}
```

**修改后:**
```typescript
login: async (loginRequest: LoginRequest): Promise<LoginResult> => {
    return post<LoginResult>('/auth/login', loginRequest);
}
```

## 结果
- 前端构建成功
- API请求路径修复为正确格式
- 解决了405错误问题