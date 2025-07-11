<!--
 * @Author: Await
 * @Date: 2025-03-29 16:50:21
 * @LastEditors: Await
 * @LastEditTime: 2025-03-29 16:09:35
 * @Description: 随机内容选择算法文档
-->

# 随机内容选择算法文档

## 概述

随机内容选择算法是GodApi系统中的核心功能之一，用于从内容库中随机选择一个或多个符合条件的内容进行展示。该算法支持多种过滤条件和权重策略，可以满足不同场景下的内容推荐需求。

## 功能特点

- **基础随机功能**：从内容库中随机选择内容
- **加权随机系统**：根据不同策略为内容分配权重，实现更智能的随机选择
- **内容过滤机制**：通过多种条件筛选符合要求的内容
- **内容排除规则**：支持排除特定内容的功能
- **唯一性保证**：可选择是否确保随机结果不重复

## 实现原理

### 基础随机选择

基础随机选择使用.NET内置的`Random`类，通过生成随机索引来选择内容：

```csharp
var randomIndex = _random.Next(candidates.Count);
return candidates[randomIndex];
```

### 加权随机选择

加权随机选择使用轮盘赌选择法（Roulette Wheel Selection）：

1. 为每个内容计算权重
2. 计算总权重
3. 生成一个0到总权重之间的随机数
4. 按顺序累加权重，当累加值首次超过随机数时，选中对应内容

```csharp
var totalWeight = weightedContents.Sum(c => c.Weight);
var randomValue = _random.NextDouble() * totalWeight;
var cumulativeWeight = 0.0;
foreach (var (content, weight) in weightedContents)
{
    cumulativeWeight += weight;
    if (randomValue <= cumulativeWeight)
    {
        return content;
    }
}
```

### 权重策略

系统支持以下权重策略：

1. **Equal**：所有内容权重相等
2. **CreationTimeNewer**：新创建的内容权重更高
3. **CreationTimeOlder**：旧创建的内容权重更高
4. **ContentLengthLonger**：内容越长权重越高
5. **ContentLengthShorter**：内容越短权重越高
6. **TagMatches**：标签匹配数量越多权重越高
7. **CustomWeight**：自定义权重计算（结合时间、内容长度和标签数量的综合评分）

#### 自定义权重计算

自定义权重综合考虑三个因素：

1. **时间因子（50%权重）**：新内容获得更高权重
2. **长度因子（30%权重）**：适中长度（500-3000字）内容获得更高权重
3. **标签因子（20%权重）**：适当数量标签的内容获得更高权重

```csharp
// 计算时间因子（新内容权重高）
var timeFactor = 1.0 / (1.0 + Math.Max(0, (currentTime - c.CreatedAt).TotalDays) * 0.1);

// 计算长度因子（适中长度权重高：500-3000字）
double lengthFactor;
var length = c.Body.Length;
if (length < 500)
{
    // 内容太短，权重较低
    lengthFactor = length / 500.0;
}
else if (length <= 3000)
{
    // 内容长度适中，权重高
    lengthFactor = 1.0;
}
else
{
    // 内容太长，权重随长度增加而降低
    lengthFactor = 3000.0 / length;
}

// 考虑标签数量（标签数量适中的内容权重更高）
var tagCount = c.Tags.Count;
var tagFactor = tagCount > 0 ? Math.Min(1.0, tagCount / 5.0) : 0.1;

// 组合权重因子
var weight = timeFactor * 0.5 + lengthFactor * 0.3 + tagFactor * 0.2;
```

### 内容过滤机制

系统支持多种过滤条件：

- **PublishedOnly**：仅获取已发布内容
- **AuthorId**：按作者ID过滤
- **IncludeAnyTags**：包含任一指定标签
- **IncludeAllTags**：必须包含所有指定标签
- **ExcludeAnyTags**：排除包含任一指定标签
- **MinCreateDate/MaxCreateDate**：创建日期范围
- **Keyword**：标题或内容关键词
- **MinContentLength/MaxContentLength**：内容长度范围

## API使用方法

### 1. 基础随机获取

```http
POST /api/content/random
Content-Type: application/json

{
  "filter": {
    "publishedOnly": true,
    "includeAnyTags": ["标签1", "标签2"],
    "minContentLength": 100
  },
  "excludedIds": ["00000000-0000-0000-0000-000000000001"]
}
```

### 2. 加权随机获取

```http
POST /api/content/random/weighted
Content-Type: application/json

{
  "filter": {
    "publishedOnly": true,
    "includeAnyTags": ["标签1", "标签2"]
  },
  "weightStrategy": 6,
  "excludedIds": []
}
```

### 3. 多个随机内容

```http
POST /api/content/random/multiple
Content-Type: application/json

{
  "filter": {
    "publishedOnly": true
  },
  "count": 5,
  "ensureDistinct": true,
  "excludedIds": []
}
```

### 4. 多个加权随机内容

```http
POST /api/content/random/multiple/weighted
Content-Type: application/json

{
  "filter": {
    "publishedOnly": true
  },
  "count": 5,
  "weightStrategy": 1,
  "ensureDistinct": true,
  "excludedIds": []
}
```

## 权重策略对照表

| 策略值 | 名称 | 描述 |
|--------|------|------|
| 0 | Equal | 所有内容权重相等 |
| 1 | CreationTimeNewer | 新创建的内容权重更高 |
| 2 | CreationTimeOlder | 旧创建的内容权重更高 |
| 3 | ContentLengthLonger | 内容越长权重越高 |
| 4 | ContentLengthShorter | 内容越短权重越高 |
| 5 | TagMatches | 标签匹配数量越多权重越高 |
| 6 | CustomWeight | 自定义综合权重 |

## 性能考虑

- 获取候选内容使用数据库查询，确保高效过滤
- 内存中的二次过滤仅应用于必要的复杂条件
- 针对大量内容场景，建议使用合理的过滤条件限制候选集大小
- 对于频繁请求的场景，可以考虑在应用层添加缓存

## 使用建议

1. 对于一般随机推荐，使用基础随机功能即可
2. 对于内容推荐系统，建议使用自定义权重（CustomWeight）策略
3. 对于新内容展示，使用CreationTimeNewer权重策略
4. 对于标签相关内容推荐，使用TagMatches权重策略 