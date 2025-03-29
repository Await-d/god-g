<!--
 * @Author: Await
 * @Date: 2025-03-29 18:25:00
 * @LastEditors: Await
 * @LastEditTime: 2025-03-30 12:15:20
 * @Description: 媒体内容分类系统文档
-->

# 媒体内容分类系统

## 概述

媒体内容分类系统是GodApi的核心功能之一，用于对媒体内容（图片、视频、音频、文档等）进行分类管理。该系统支持多级分类结构，灵活的内容分类规则，以及强大的内容检索能力。

## 系统架构

媒体内容分类系统采用了领域驱动设计（DDD）的架构思想，按照四层架构进行设计：

1. **领域层**：定义核心业务模型和业务规则
   - `MediaCategory`：媒体分类实体
   - `MediaItem`：媒体项实体
   - `MediaCategoryItem`：媒体项与分类的关联实体
   - `IMediaCategoryRepository`：媒体分类仓储接口

2. **应用层**：实现业务用例，协调领域对象
   - `IMediaCategoryService`：媒体分类服务接口
   - `MediaCategoryService`：媒体分类服务实现
   - `MediaCategoryDto`：媒体分类数据传输对象
   - `MediaItemDto`：媒体项数据传输对象

3. **基础设施层**：提供技术支持，实现持久化
   - `MediaCategoryRepository`：媒体分类仓储实现
   - 数据库映射和查询实现

4. **API层**：提供外部接口
   - `MediaCategoryController`：媒体分类API控制器
   - `MediaFileController`：媒体文件API控制器

## 核心功能

### 1. 分类管理

- **创建分类**：支持创建顶级分类和子分类
- **更新分类**：修改分类名称、描述和排序序号
- **移动分类**：将分类移动到新的父分类下或移动到根级别
- **删除分类**：删除不包含子分类的分类
- **激活/停用分类**：控制分类的可用状态

### 2. 媒体项管理

- **媒体项与分类关联**：一个媒体项可以属于多个分类
- **按分类检索媒体项**：获取指定分类下的所有媒体项
- **包含子分类内容检索**：递归获取分类及其所有子分类下的媒体项

### 3. 树形分类结构

- **无限层级**：支持无限层级的分类结构
- **路径表示**：使用路径字符串表示分类的完整层级（如 `/根分类/子分类/当前分类`）
- **层级深度**：记录每个分类的层级深度，便于展示和检索

## 数据模型

### MediaCategory（媒体分类）

```csharp
public class MediaCategory : Entity
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public int SortOrder { get; private set; }
    public Guid? ParentId { get; private set; }
    public MediaCategory Parent { get; private set; }
    public List<MediaCategory> Children { get; private set; }
    public string Path { get; private set; }
    public int Level { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }
    public List<MediaCategoryItem> MediaItems { get; private set; }
    
    // ... 方法和业务逻辑
}
```

### MediaItem（媒体项）

```csharp
public class MediaItem
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public MediaType Type { get; private set; }
    public string ContentPath { get; private set; }
    public string MimeType { get; private set; }
    public long FileSize { get; private set; }
    public string Checksum { get; private set; }
    public bool IsActive { get; private set; }
    public DataSourceType SourceType { get; private set; }
    public string SourceId { get; private set; }
    public List<MediaTag> Tags { get; private set; }
    public List<MediaCategoryItem> Categories { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    
    // ... 方法和业务逻辑
}
```

### MediaCategoryItem（分类与媒体项的关联）

```csharp
public class MediaCategoryItem : Entity
{
    public Guid Id { get; private set; }
    public Guid MediaItemId { get; private set; }
    public Guid CategoryId { get; private set; }
    public MediaItem MediaItem { get; private set; }
    public MediaCategory Category { get; private set; }
    public int SortOrder { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    // ... 方法和业务逻辑
}
```

## API接口

### 分类管理API

| 方法 | 路径 | 描述 |
|-----|------|------|
| GET | `/api/mediacategory/tree` | 获取分类树 |
| GET | `/api/mediacategory/root` | 获取根分类 |
| GET | `/api/mediacategory/children/{parentId}` | 获取子分类 |
| GET | `/api/mediacategory/{id}` | 获取指定分类 |
| POST | `/api/mediacategory` | 创建分类 |
| PUT | `/api/mediacategory/{id}` | 更新分类 |
| PUT | `/api/mediacategory/{id}/move` | 移动分类 |
| DELETE | `/api/mediacategory/{id}` | 删除分类 |
| PUT | `/api/mediacategory/{id}/activate` | 激活分类 |
| PUT | `/api/mediacategory/{id}/deactivate` | 停用分类 |

### 媒体项与分类关联API

| 方法 | 路径 | 描述 |
|-----|------|------|
| GET | `/api/mediacategory/bymediaitem/{mediaItemId}` | 获取媒体项所属的分类 |
| GET | `/api/mediacategory/{categoryId}/mediaitems` | 获取分类下的媒体项 |
| POST | `/api/mediacategory/addmediaitem` | 将媒体项添加到分类 |
| POST | `/api/mediacategory/removemediaitem` | 从分类中移除媒体项 |

## 使用示例

### 1. 创建分类

```http
POST /api/mediacategory
Content-Type: application/json

{
  "name": "图片素材",
  "description": "各类图片素材",
  "parentId": null,
  "sortOrder": 0
}
```

### 2. 创建子分类

```http
POST /api/mediacategory
Content-Type: application/json

{
  "name": "风景照片",
  "description": "自然风景照片",
  "parentId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "sortOrder": 0
}
```

### 3. 将媒体项添加到分类

```http
POST /api/mediacategory/addmediaitem
Content-Type: application/json

{
  "mediaItemId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "categoryId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "sortOrder": 0
}
```

### 4. 获取分类下的媒体项

```http
GET /api/mediacategory/3fa85f64-5717-4562-b3fc-2c963f66afa6/mediaitems?includeSubcategories=true
```

## 最佳实践

1. **分类层级**：建议控制分类层级不超过3-4级，以保持用户体验
2. **命名规范**：分类名称应简洁明了，避免使用特殊字符
3. **性能考虑**：当媒体项数量较大时，建议使用分页获取媒体项
4. **排序使用**：合理使用排序序号，可以按照重要性或字母顺序排列分类和媒体项

## 安全考虑

1. **授权**：所有分类API都需要用户认证和授权
2. **权限控制**：基于用户角色的权限控制，如普通用户只能查看分类，不能创建或修改
3. **数据验证**：对所有输入数据进行验证，防止恶意输入

## 实现注意事项

1. **命名空间管理**：MediaCategoryRepository 类存在于 `GodApi.Infrastructure.Data.Repositories` 命名空间下，在注册服务时需要使用完整命名空间以避免与可能存在的同名类冲突
2. **异常处理**：使用 `ResourceNotFoundException` 而非通用的 `NotFoundException` 来处理资源未找到的情况
3. **服务注册**：在 `ServiceCollectionExtensions.cs` 中使用以下方式注册仓储：
   ```csharp
   services.AddScoped<IMediaCategoryRepository, GodApi.Infrastructure.Data.Repositories.MediaCategoryRepository>();
   ```
4. **层次依赖**：确保应用层不直接依赖基础设施层，通过领域层定义的接口进行通信

## 未来扩展

1. **批量操作**：支持批量添加和移除媒体项
2. **排序功能**：支持分类和媒体项的排序功能
3. **自动分类**：基于媒体项的内容或标签自动分类
4. **分类模板**：预定义分类模板，便于快速创建分类结构
5. **导入导出**：支持分类结构的导入和导出 