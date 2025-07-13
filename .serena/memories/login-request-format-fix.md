# 登录请求格式修复

## 问题描述
前端登录API请求返回400错误：
- "The input does not contain any JSON tokens"
- "The request field is required"

## 问题原因
前端发送的JSON属性名使用小写（如 `username`, `password`），但后端C#模型期望大写开头的属性名（如 `Username`, `Password`）。

## 解决方案
修改前端 `LoginRequest` 接口和相关代码，使属性名匹配后端C#约定：

### 修改的文件
1. **`frontend/src/types/auth.ts`** - 更新LoginRequest接口：
   ```typescript
   export interface LoginRequest {
       Username: string;        // username -> Username
       Password: string;        // password -> Password
       RememberMe?: boolean;    // rememberMe -> RememberMe
       CaptchaCode?: string;    // captchaCode -> CaptchaCode
       CaptchaId?: string;      // captchaId -> CaptchaId
   }
   ```

2. **`frontend/src/contexts/AuthContext.tsx`** - 更新登录数据构造：
   ```typescript
   const loginData: LoginRequest = {
       Username: username,      // 原: username
       Password: password,      // 原: password
       RememberMe: rememberMe,  // 原: rememberMe
       CaptchaCode: captchaCode,// 原: captchaCode
       CaptchaId: captchaId || '',// 原: captchaId
   };
   ```

3. **`frontend/src/types/index.ts`** - 删除重复的LoginRequest定义

## 对应的后端模型
后端C#模型 `LoginRequestVo` 中的属性：
- Username (string, Required)
- Password (string, Required) 
- RememberMe (bool)
- CaptchaCode (string?)
- CaptchaId (string?)

## 结果
- 前端构建成功
- JSON属性名现在匹配后端期望的格式
- 解决了400验证错误问题