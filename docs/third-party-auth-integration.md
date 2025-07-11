# 第三方认证集成说明

## 概述

本文档详细介绍了如何将第三方认证服务（如GitHub、Google、微信等）集成到GodApi系统中。通过本集成，用户可以使用第三方账号快速登录系统，无需单独注册账号。

## 支持的第三方认证提供商

GodApi系统目前支持以下第三方认证提供商：

1. **GitHub**
   - 认证类型：`github`
   - 主要用途：适合开发者社区
   - 默认权限：`user:email`, `read:user`

2. **Gitee**
   - 认证类型：`gitee`
   - 主要用途：国内代码托管平台
   - 默认权限：`user_info`, `emails`

3. **Google**
   - 认证类型：`google`
   - 主要用途：通用认证
   - 默认权限：`email`, `profile`

4. **微信**
   - 认证类型：`wechat`
   - 主要用途：中国用户
   - 默认权限：`snsapi_login`

5. **QQ**
   - 认证类型：`qq`
   - 主要用途：中国用户
   - 默认权限：`get_user_info`

## 集成步骤

### 1. 创建第三方应用

每个第三方认证提供商都需要先创建应用，获取ClientID和ClientSecret：

#### GitHub
1. 访问 [GitHub Developer Settings](https://github.com/settings/developers)
2. 点击 "New OAuth App"
3. 填写应用信息
   - Application name: `GodApi`
   - Homepage URL: `https://yourdomain.com`
   - Authorization callback URL: `https://yourdomain.com/auth/github/callback`
4. 记录生成的ClientID和ClientSecret

#### Google
1. 访问 [Google Cloud Console](https://console.cloud.google.com/)
2. 创建项目并进入 "APIs & Services" > "Credentials"
3. 点击 "Create Credentials" > "OAuth client ID"
4. 填写应用信息
   - Application type: `Web application`
   - Name: `GodApi`
   - Authorized redirect URIs: `https://yourdomain.com/auth/google/callback`
5. 记录生成的ClientID和ClientSecret

### 2. 后端配置

1. 通过API添加认证提供商：
   ```http
   POST /api/auth-providers
   Content-Type: application/json
   
   {
     "type": "github",
     "name": "GitHub",
     "enabled": true,
     "clientId": "your-client-id",
     "clientSecret": "your-client-secret",
     "redirectUri": "https://yourdomain.com/auth/github/callback",
     "scope": ["user:email", "read:user"],
     "color": "#24292e",
     "order": 0,
     "autoRegister": true,
     "defaultRole": "user"
   }
   ```

2. 或通过管理界面添加：
   - 进入系统管理后台
   - 导航到 "系统设置" > "第三方认证配置"
   - 点击 "添加认证提供商" 按钮
   - 填写相关信息并保存

### 3. 前端集成

在前端登录页面添加第三方登录按钮：

```jsx
import React, { useEffect, useState } from 'react';
import axios from 'axios';
import { Button, Space } from 'antd';
import { GithubOutlined, GoogleOutlined } from '@ant-design/icons';

const ThirdPartyLogin = () => {
  const [providers, setProviders] = useState([]);

  useEffect(() => {
    // 获取已启用的认证提供商
    axios.get('/api/auth-providers/enabled')
      .then(response => {
        if (response.data.success) {
          setProviders(response.data.data);
        }
      })
      .catch(error => console.error('Failed to load auth providers', error));
  }, []);

  const handleLogin = (provider) => {
    // 重定向到第三方登录页面
    window.location.href = `/auth/${provider.type}`;
  };

  return (
    <Space direction="vertical" style={{ width: '100%' }}>
      {providers.map(provider => (
        <Button 
          key={provider.id}
          icon={getProviderIcon(provider.type)}
          style={{ 
            backgroundColor: provider.color,
            color: '#fff',
            width: '100%'
          }}
          onClick={() => handleLogin(provider)}
        >
          使用 {provider.name} 登录
        </Button>
      ))}
    </Space>
  );
};

// 获取提供商图标
const getProviderIcon = (type) => {
  switch (type) {
    case 'github':
      return <GithubOutlined />;
    case 'google':
      return <GoogleOutlined />;
    // 其他提供商图标...
    default:
      return null;
  }
};

export default ThirdPartyLogin;
```

## 认证流程

1. **用户点击第三方登录按钮**
   - 前端跳转到后端提供的认证URL: `/auth/{provider-type}`

2. **后端重定向到第三方认证页面**
   - 后端构建认证URL并重定向用户
   - URL包含ClientID、重定向URI和授权范围

3. **用户在第三方页面完成认证**
   - 用户登录第三方账号并授权应用访问

4. **第三方重定向回系统**
   - 重定向到提前配置的回调地址: `/auth/{provider-type}/callback`
   - 附带授权码(code)参数

5. **后端处理回调**
   - 使用授权码交换访问令牌
   - 使用访问令牌获取用户信息
   - 查找或创建用户账号
   - 生成系统JWT令牌

6. **完成登录流程**
   - 将JWT令牌存储在Cookie或localStorage
   - 重定向用户到系统首页或目标页面

## 自动注册设置

系统支持对第三方登录用户自动注册新账号，相关配置项：

- **autoRegister**: 是否自动注册新用户（true/false）
- **defaultRole**: 自动注册用户的默认角色（guest/user/member）

当用户首次通过第三方认证登录时：

1. 如果`autoRegister=true`：系统会自动创建新用户账号，用户无需额外注册
2. 如果`autoRegister=false`：系统会提示用户完成注册流程

## 安全建议

1. **定期更新密钥**
   - 建议每3-6个月更新一次ClientSecret
   - 更新后需要同步修改系统配置

2. **最小权限原则**
   - 仅请求必要的授权范围(scope)
   - 避免请求不必要的敏感权限

3. **验证来源**
   - 实现状态参数(state)验证，防止CSRF攻击
   - 验证回调请求的合法性

4. **保护密钥**
   - ClientSecret等敏感信息应妥善保管
   - 不要在前端代码或公开仓库中暴露密钥

## 常见问题排查

1. **认证失败**
   - 检查ClientID和ClientSecret是否正确
   - 确认重定向URI是否与第三方应用配置完全一致

2. **无法获取用户资料**
   - 检查授权范围(scope)是否包含必要权限
   - 确认访问令牌是否有效

3. **回调URL错误**
   - 确保回调URL与第三方应用配置的完全匹配
   - 注意协议(http/https)、域名和路径必须完全一致

4. **自动注册失败**
   - 检查数据库连接和用户表结构
   - 确认defaultRole对应的角色是否存在 