<!--
 * @Author: Await
 * @Date: 2025-03-29 12:40:42
 * @LastEditors: Await
 * @LastEditTime: 2025-03-29 12:41:38
 * @Description: 请填写简介
-->
# 模型命名规范

## 概述

在GodApi项目中，我们采用了以下命名规范来区分不同层级的数据模型：

- **DTO (Data Transfer Object)**: 用于返回给前端的数据模型
- **VO (Value Object)**: 用于接收前端请求的数据模型

## 命名规则

### DTO (Data Transfer Object)

- 命名格式：`EntityNameDto`
- 位置：`src/Application/*/DTOs/`或`src/Application/*/Queries/*/Models/`
- 作用：用于从后端返回数据给前端
- 示例：`ContentDto`, `RouteParameterDto`

### 请求VO (Request Value Object)

- 命名格式：`ActionEntityNameRequestVo`
- 位置：`src/GodApi.Api/Models/Requests/*/`
- 作用：接收从前端发送到API的请求数据
- 示例：`CreateContentRequestVo`, `UpdateCustomRouteRequestVo`

## 使用规范

1. **Controller层**
   - 接收请求：使用`*RequestVo`模型接收前端数据
   - 返回响应：使用`*Dto`模型返回数据给前端
   - 调用服务：将`RequestVo`转换为服务层所需的参数或命令

2. **Application层**
   - 内部数据传递：使用`*Dto`模型
   - 返回数据：返回`*Dto`模型给API层和前端
   - 接收命令/查询：使用命令/查询对象接收API层的请求

3. **Domain层**
   - 领域实体：使用领域实体类
   - 值对象：使用领域值对象类

## 转换流程

标准数据流转示例：

1. 前端请求 → API层接收`*RequestVo`
2. API层转换`RequestVo` → 应用层命令/查询/参数
3. 应用层处理 → 返回`*Dto`给API层
4. API层直接返回`*Dto`给前端

示例代码：

```csharp
// 在Controller中
[HttpPost]
public async Task<ActionResult<ContentDto>> CreateContent([FromBody] CreateContentRequestVo requestVo)
{
    // 转换VO为服务层所需参数
    var contentId = await _contentService.CreateContentAsync(
        requestVo.Title,
        requestVo.Content,
        requestVo.AuthorId,
        requestVo.Tags);
        
    // 获取创建的内容DTO并直接返回
    var contentDto = await _contentService.GetContentAsync(contentId);
    
    return Ok(contentDto);
}
```

## 注意事项

1. DTO用于返回数据给前端，VO用于接收前端请求数据，不要混用
2. 当需要验证时，在RequestVo中添加验证特性
3. DTO应该只包含前端需要的数据，必要时进行裁剪

## 错误示例

下面是一些常见的错误示例，应避免:

```csharp
// 错误：在Controller中使用ResponseVo返回数据
return Ok(new ContentResponseVo(contentDto)); // 应该是 return Ok(contentDto);

// 错误：使用不规范的命名
public class ContentResponseVo { } // 应该是 public class ContentDto { } 用于返回数据

// 错误：在应用层使用RequestVo
public Task<Guid> CreateContent(CreateContentRequestVo requestVo) // 应该接收基本类型或命令对象
``` 