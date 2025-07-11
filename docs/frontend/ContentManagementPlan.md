# 内容管理系统开发规划

本文档详细规划内容管理系统的实现步骤、功能依赖关系和开发策略。

## 1. 功能概述

内容管理系统用于创建、编辑、发布和管理各类内容，主要包含两大子模块：
- 内容管理
- 随机内容管理

## 2. 技术栈选择

- 富文本编辑器：Slate.js + 自定义插件
- Markdown支持：react-markdown
- 代码高亮：highlight.js / prism.js
- 版本比较：react-diff-viewer
- 内容预览：自定义预览组件
- 状态管理：Zustand
- 表单处理：React Hook Form
- 数据可视化：ECharts（随机策略图表）

## 3. 详细实现计划

### 3.1 内容管理

#### 阶段一：富文本内容编辑器（预计7天）

1. **基础编辑器实现**
   - 集成Slate.js框架
   - 实现基本文本格式化（粗体、斜体、下划线等）
   - 添加段落、标题等块级元素
   - 实现列表（有序、无序）和引用块

2. **Markdown支持**
   - 实现Markdown语法高亮
   - 添加Markdown快捷键支持
   - 开发预览/编辑双栏模式
   - 实现Markdown与HTML互转

3. **媒体文件嵌入**
   - 开发媒体选择器组件
   - 实现图片插入与调整
   - 添加视频、音频嵌入功能
   - 支持从URL或媒体库选择

4. **代码块支持**
   - 集成代码高亮库
   - 实现多语言代码块
   - 添加代码编辑功能
   - 支持代码行号和复制功能

5. **表格编辑功能**
   - 开发表格创建界面
   - 实现单元格合并与分割
   - 添加表格样式调整
   - 支持表格行列的添加删除

#### 阶段二：内容版本管理（预计4天）

1. **历史版本列表**
   - 实现版本历史记录界面
   - 添加版本元数据展示（作者、时间、说明）
   - 支持版本筛选和搜索
   - 实现版本锁定功能

2. **版本比较工具**
   - 集成差异比较库
   - 实现文本差异高亮
   - 添加并排/内联比较模式
   - 支持特定类型内容的结构化比较

3. **版本回滚功能**
   - 开发回滚确认界面
   - 实现部分内容回滚
   - 添加回滚操作记录
   - 支持回滚后的再次编辑

#### 阶段三：内容审核工作流（预计4天）

1. **提交审核界面**
   - 创建审核表单
   - 实现更改说明编辑器
   - 添加相关附件上传
   - 支持审核优先级设置

2. **审核状态显示**
   - 开发审核流程可视化
   - 实现状态变更通知
   - 添加审核预计时间
   - 支持审核记录查询

3. **审核意见反馈**
   - 创建审核评论系统
   - 实现修改建议标记
   - 添加修改后再审功能
   - 支持批准/拒绝操作

### 3.2 随机内容管理

#### 阶段一：随机规则配置界面（预计5天）

1. **内容池管理**
   - 开发内容来源配置界面
   - 实现内容池分组管理
   - 添加内容池统计信息
   - 支持手动添加/移除内容

2. **权重设置编辑器**
   - 创建权重分配界面
   - 实现拖拽调整权重
   - 添加百分比和数值双模式
   - 支持权重预设模板

3. **排除规则管理**
   - 开发排除条件编辑器
   - 实现多条件组合规则
   - 添加时间相关排除规则
   - 支持规则测试验证

#### 阶段二：随机效果分析与预览（预计4天）

1. **随机结果预览工具**
   - 创建模拟抽取界面
   - 实现多次结果记录
   - 添加批量测试功能
   - 支持测试结果导出

2. **内容分布统计**
   - 集成数据可视化图表
   - 实现内容类别分布饼图
   - 添加时间趋势分析
   - 支持多维度统计视图

3. **抽取概率验证**
   - 开发概率验证工具
   - 实现理论与实际对比
   - 添加偏差分析功能
   - 支持调整建议生成

## 4. 依赖关系

- 富文本编辑器的媒体嵌入功能依赖于媒体管理系统
- 内容审核工作流依赖于用户认证系统
- 随机内容管理依赖于基础内容管理功能

## 5. API接口需求

基于后端控制器，需要对接以下API：

```
# 内容管理
GET /api/v1/contents              # 获取内容列表
POST /api/v1/contents             # 创建内容
GET /api/v1/contents/{id}         # 获取单个内容详情
PUT /api/v1/contents/{id}         # 更新内容
DELETE /api/v1/contents/{id}      # 删除内容
POST /api/v1/contents/batch       # 批量操作内容

# 内容版本
GET /api/v1/contents/{id}/versions        # 获取内容版本历史
GET /api/v1/contents/{id}/versions/{ver}  # 获取特定版本
POST /api/v1/contents/{id}/rollback       # 回滚到特定版本
GET /api/v1/contents/{id}/diff            # 获取版本差异

# 内容审核
POST /api/v1/contents/{id}/review-requests    # 提交审核请求
GET /api/v1/contents/review-requests          # 获取审核请求列表
PUT /api/v1/contents/review-requests/{id}     # 更新审核状态
POST /api/v1/contents/review-requests/{id}/comments  # 添加审核评论

# 随机内容管理
GET /api/v1/random-contents/pools             # 获取内容池列表
POST /api/v1/random-contents/pools            # 创建内容池
PUT /api/v1/random-contents/pools/{id}        # 更新内容池
DELETE /api/v1/random-contents/pools/{id}     # 删除内容池

GET /api/v1/random-contents/rules             # 获取随机规则列表
POST /api/v1/random-contents/rules            # 创建随机规则
PUT /api/v1/random-contents/rules/{id}        # 更新随机规则
DELETE /api/v1/random-contents/rules/{id}     # 删除随机规则

POST /api/v1/random-contents/test             # 测试随机内容
GET /api/v1/random-contents/stats             # 获取随机内容统计
```

## 6. 组件设计

### 核心组件

1. **ContentEditor组件**
   - 属性：初始内容、编辑模式、工具栏配置、保存回调
   - 职责：提供富文本/Markdown编辑功能，处理内容格式和媒体

2. **ContentPreview组件**
   - 属性：内容数据、预览模式、渲染选项
   - 职责：以不同模式预览内容，支持响应式查看

3. **VersionHistory组件**
   - 属性：版本数据、比较回调、回滚回调
   - 职责：显示版本历史，提供版本操作功能

4. **ReviewWorkflow组件**
   - 属性：审核数据、操作回调
   - 职责：管理审核流程，提供审核操作界面

5. **RandomConfigEditor组件**
   - 属性：随机配置数据、保存回调
   - 职责：配置随机内容规则，设置权重和条件

6. **RandomTestTool组件**
   - 属性：随机配置、测试次数、结果回调
   - 职责：测试随机内容结果，提供分析工具

### 状态管理

使用Zustand创建以下store：

```typescript
// 内容管理store
interface ContentStore {
  contents: Content[];           // 内容列表
  currentContent: Content | null; // 当前编辑的内容
  versions: ContentVersion[];    // 版本历史
  reviewRequests: ReviewRequest[]; // 审核请求
  
  // 内容相关操作
  fetchContents: (filter?: ContentFilter) => Promise<void>;
  createContent: (content: ContentCreate) => Promise<string>;
  updateContent: (id: string, content: ContentUpdate) => Promise<void>;
  deleteContent: (id: string) => Promise<void>;
  
  // 版本相关操作
  fetchVersions: (contentId: string) => Promise<void>;
  compareVersions: (v1: string, v2: string) => Promise<DiffResult>;
  rollbackVersion: (contentId: string, versionId: string) => Promise<void>;
  
  // 审核相关操作
  submitForReview: (contentId: string, request: ReviewSubmit) => Promise<void>;
  // ...其他方法
  
  // 随机内容相关操作
  fetchRandomPools: () => Promise<void>;
  fetchRandomRules: () => Promise<void>;
  testRandomContent: (config: RandomConfig, count: number) => Promise<RandomResult[]>;
  // ...其他方法
}
```

## 7. 测试策略

### 单元测试

- 测试富文本编辑器的核心功能和插件
- 测试版本比较和差异显示功能
- 测试随机内容配置和生成逻辑

### 集成测试

- 测试内容创建、编辑和发布流程
- 测试审核工作流的状态转换
- 测试随机内容配置与结果的一致性

### 端到端测试

- 测试完整的内容管理生命周期
- 测试版本控制和回滚功能
- 测试随机内容在不同配置下的行为

## 8. 开发里程碑

1. **第一阶段（1.5周）**
   - 完成富文本编辑器基础功能
   - 实现Markdown支持和媒体嵌入
   - 开发内容池和权重设置基础界面

2. **第二阶段（1周）**
   - 完成代码块和表格编辑功能
   - 实现版本管理基础功能
   - 开发排除规则管理和随机结果预览

3. **第三阶段（1周）**
   - 完成内容审核工作流
   - 实现随机效果分析工具
   - 整合所有功能并优化用户体验

## 9. 风险评估与缓解措施

1. **富文本编辑器复杂性**
   - 风险：自定义富文本编辑器开发难度大、bug多
   - 缓解：采用成熟的Slate.js框架，逐步迭代功能，做好单元测试

2. **版本管理数据量**
   - 风险：大量版本历史可能导致性能问题
   - 缓解：实现分页加载、懒加载和增量比较

3. **随机算法准确性**
   - 风险：随机生成可能不符合预期概率分布
   - 缓解：实现准确的权重计算，提供验证工具，添加修正机制 