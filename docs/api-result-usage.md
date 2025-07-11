# API结果包装类使用指南

## 概述

在GodApi项目中，我们使用`ApiResult`和`ApiResult<T>`类来统一API返回结果的格式，确保所有API接口返回一致的数据结构。本文档将介绍如何在控制器中正确使用这些包装类。

## 数据结构

### ApiResult基础类

```csharp
public class ApiResult
{
    // 操作是否成功
    public bool Success { get; set; }
    
    // 消息提示
    public string Message { get; set; }
    
    // 错误详情（仅失败时有值）
    public ErrorDetails Error { get; set; }
}
```

### ApiResult<T>泛型类

```csharp
public class ApiResult<T> : ApiResult
{
    // 返回的数据
    public T Data { get; set; }
}
```

### ErrorDetails错误详情类

```csharp
public class ErrorDetails
{
    // 错误代码
    public string Code { get; set; }
    
    // 错误消息
    public string Message { get; set; }
    
    // 错误详情
    public object Details { get; set; }
}
```

## 使用方法

### 1. 返回成功结果（无数据）

```csharp
[HttpDelete("{id}")]
public async Task<ApiResult> Delete(Guid id)
{
    var success = await _service.DeleteAsync(id);
    if (success)
    {
        return ApiResult.CreateSuccess("删除成功");
    }
    else
    {
        return ApiResult.CreateFail("未找到指定记录");
    }
}
```

### 2. 返回成功结果（含数据）

```csharp
[HttpGet("{id}")]
public async Task<ApiResult<UserDto>> GetById(Guid id)
{
    var user = await _service.GetByIdAsync(id);
    if (user == null)
    {
        return ApiResult<UserDto>.CreateFail("未找到用户");
    }
    
    return ApiResult<UserDto>.CreateSuccess(user);
}
```

### 3. 返回列表数据

```csharp
[HttpGet]
public async Task<ApiResult<List<UserDto>>> GetAll()
{
    var users = await _service.GetAllAsync();
    return ApiResult<List<UserDto>>.CreateSuccess(users);
}
```

### 4. 处理异常

```csharp
[HttpPost]
public async Task<ApiResult<Guid>> Create([FromBody] CreateUserRequest request)
{
    try
    {
        var id = await _service.CreateAsync(request.Name, request.Email);
        return ApiResult<Guid>.CreateSuccess(id, "创建用户成功");
    }
    catch (ValidationException ex)
    {
        return ApiResult<Guid>.CreateFail(ex.Message, "VALIDATION_ERROR");
    }
    catch (Exception ex)
    {
        return ApiResult<Guid>.CreateFail($"创建用户失败: {ex.Message}");
    }
}
```

## 前端处理

前端接收到的JSON数据格式如下：

### 成功案例

```json
{
  "success": true,
  "message": "操作成功",
  "data": {
    "id": "f8b7c3a5-9d2e-4b1a-8f7c-4d5e6f7a8b9c",
    "name": "张三",
    "email": "zhangsan@example.com"
  }
}
```

### 失败案例

```json
{
  "success": false,
  "message": "用户名已存在",
  "error": {
    "code": "DUPLICATE_USERNAME",
    "message": "用户名已存在"
  }
}
```

## 最佳实践

1. **始终使用ApiResult包装所有API响应**：确保API接口的一致性。
2. **明确区分业务错误和系统异常**：对于业务逻辑错误，返回合适的错误信息和错误代码；对于意外异常，返回友好的错误提示。
3. **提供有意义的提示信息**：无论成功还是失败，都应提供清晰的消息说明。
4. **使用适当的HTTP状态码**：虽然我们统一使用ApiResult包装响应，但仍应使用合适的HTTP状态码（如200、400、404等）。
5. **在控制器层处理业务异常**：捕获应用层抛出的异常，并转换为适当的ApiResult响应。

## 常见问题

### 1. 为什么需要统一的响应格式？

统一的响应格式有助于：
- 前端处理逻辑的一致性
- 更清晰的错误处理机制
- API文档的标准化
- 便于第三方集成

### 2. ApiResult和HTTP状态码的关系？

ApiResult主要处理业务层面的成功/失败，而HTTP状态码反映的是HTTP协议层面的状态。建议：
- 成功的业务操作返回200状态码和`success=true`的ApiResult
- 客户端错误（如参数错误）返回400状态码和`success=false`的ApiResult
- 资源不存在返回404状态码和`success=false`的ApiResult
- 服务器错误返回500状态码和`success=false`的ApiResult 