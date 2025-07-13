# 前端API配置修复

## 问题描述
部署后前端请求地址有问题，请求地址应该与访问地址保持一致。

## 解决方案
修改前端配置文件，使用动态获取当前域名和端口的方式：

### 修改的文件
1. `frontend/public/config.js`
2. `frontend/dist/config.js` 
3. `config/config.js` (Docker配置)

### 配置变更
**修改前:**
```javascript
baseURL: 'http://localhost:5101'  // 硬编码开发环境地址
```

**修改后:**
```javascript
baseURL: window.location.origin + '/api'  // 动态获取部署环境地址
```

### 配置机制
- `frontend/src/services/api.ts` 中有完善的配置加载机制
- 当 `window.GODAPI_CONFIG` 不存在时，会使用默认的相对路径 `'/api'`
- 支持等待配置加载的异步机制
- 配置文件可在部署后直接修改，无需重新构建

### 部署配置
- Docker构建时会将 `config/config.js` 复制到容器内
- 前端通过 `window.GODAPI_CONFIG` 全局变量获取配置
- 支持热更新配置，修改配置文件后刷新页面即可生效