# Monaco编辑器使用指南

本文档提供GodApi项目中Monaco编辑器的集成与使用指南，帮助开发人员在项目中规范使用Monaco编辑器组件。

## 1. 概述

Monaco编辑器是VS Code的代码编辑器核心，提供了代码高亮、自动补全、错误检测等功能。在GodApi项目中，我们使用`@uiw/react-monacoeditor`这个React封装库来集成Monaco编辑器。

### 主要应用场景

- 路由响应转换器（模板、脚本、Schema编辑）
- 路由测试工具（请求体编辑和响应查看）
- JSON配置编辑器
- 其他需要代码编辑功能的场景

## 2. 安装和配置

### 安装依赖

```bash
npm install @uiw/react-monacoeditor --save
```

### 基本导入

```typescript
import MonacoEditor from '@uiw/react-monacoeditor';
```

## 3. 基本用法

### 简单示例

```tsx
<MonacoEditor
  value={codeString}
  onChange={(value) => handleChange(value)}
  language="javascript"
  height="300px"
  width="100%"
/>
```

### 支持的编程语言

Monaco编辑器支持多种编程语言，在项目中常用的有：

- `json`: JSON数据
- `javascript`: JavaScript代码
- `typescript`: TypeScript代码
- `html`: HTML代码
- `css`: CSS样式

## 4. 常用配置选项

Monaco编辑器提供了丰富的配置选项，以下是项目中常用的配置：

```tsx
<MonacoEditor
  // 基本配置
  language="json"        // 编程语言
  theme="vs-dark"        // 主题: vs(浅色), vs-dark(深色)
  height="300px"         // 编辑器高度
  width="100%"           // 编辑器宽度
  
  // 编辑器选项
  options={{
    readOnly: false,            // 是否只读
    minimap: { enabled: false }, // 是否显示代码缩略图
    scrollBeyondLastLine: false, // 是否允许滚动超过最后一行
    fontSize: 14,               // 字体大小
    tabSize: 2,                 // Tab大小
    automaticLayout: true,      // 自动调整布局
    formatOnPaste: true,        // 粘贴时自动格式化
    formatOnType: true,         // 输入时自动格式化
  }}
/>
```

## 5. 与表单集成

### 在Ant Design表单中使用

以下是在Ant Design表单中集成Monaco编辑器的示例：

```tsx
// 受控组件模式
<Form.Item name="code">
  <MonacoEditor
    height="200px"
    language="json"
    options={{
      scrollBeyondLastLine: false,
      minimap: { enabled: false }
    }}
    value={form.getFieldValue('code') || ''}
    onChange={(value) => form.setFieldsValue({ code: value })}
  />
</Form.Item>

// 非受控组件模式
<Form.Item>
  <MonacoEditor
    value={code}
    onChange={(value) => {
      setCode(value);
      onChange(value);
    }}
    language="javascript"
    options={{
      minimap: { enabled: false },
      scrollBeyondLastLine: false
    }}
    height="300px"
    width="100%"
  />
</Form.Item>
```

### 处理JSON编辑

对于JSON编辑器，通常需要处理JSON解析错误：

```tsx
<MonacoEditor
  value={JSON.stringify(jsonData, null, 2)}
  onChange={(value) => {
    try {
      const newData = JSON.parse(value);
      setJsonData(newData);
      onChange(newData);
    } catch (error) {
      // JSON解析错误时不更新状态
      console.error('JSON解析错误:', error);
    }
  }}
  language="json"
  options={{ /* ... */ }}
/>
```

## 6. 性能优化

### 延迟加载

对于不是立即可见的编辑器，可以使用延迟加载：

```tsx
import { lazy, Suspense } from 'react';

const LazyMonacoEditor = lazy(() => import('@uiw/react-monacoeditor'));

// 在组件中使用
<Suspense fallback={<div>加载编辑器中...</div>}>
  {isVisible && (
    <LazyMonacoEditor
      /* 配置项 */
    />
  )}
</Suspense>
```

### 避免不必要的重新渲染

使用React.memo或useMemo包裹编辑器组件，减少不必要的重新渲染：

```tsx
const MemoizedEditor = React.memo(({ value, onChange, language }) => (
  <MonacoEditor
    value={value}
    onChange={onChange}
    language={language}
    /* 其他配置 */
  />
));
```

## 7. 实际案例分析

### 案例1: 路由响应转换器

路由响应转换器中使用Monaco编辑器实现了三种不同类型的编辑功能：

```tsx
// 模板编辑
<MonacoEditor
  value={rule.template}
  onChange={(value) => handleEditorChange(value, 'template')}
  language="json"
  options={{
    minimap: { enabled: false },
    scrollBeyondLastLine: false,
    readOnly: readOnly
  }}
  height="300px"
  width="100%"
/>

// 脚本编辑
<MonacoEditor
  value={rule.script}
  onChange={(value) => handleEditorChange(value, 'script')}
  language="javascript"
  options={{
    minimap: { enabled: false },
    scrollBeyondLastLine: false,
    readOnly: readOnly
  }}
  height="300px"
  width="100%"
/>

// Schema编辑
<MonacoEditor
  value={rule.schema ? JSON.stringify(rule.schema, null, 2) : ''}
  onChange={(value) => {
    try {
      const newSchema = JSON.parse(value);
      const newRule = { ...rule, schema: newSchema };
      setRule(newRule);
      onChange?.(newRule);
    } catch (error) {
      // 解析错误时不更新状态
      console.error('JSON解析错误:', error);
    }
  }}
  language="json"
  options={{
    minimap: { enabled: false },
    scrollBeyondLastLine: false,
    readOnly: readOnly
  }}
  height="300px"
  width="100%"
/>
```

### 案例2: 路由测试工具

路由测试工具中使用Monaco编辑器实现了请求体编辑和响应查看：

```tsx
// 请求体编辑
<MonacoEditor
  height="200px"
  language="json"
  options={{
    scrollBeyondLastLine: false,
    minimap: { enabled: false }
  }}
  value={form.getFieldValue('body') || ''}
  onChange={(value) => form.setFieldsValue({ body: value })}
/>

// 响应体查看
<MonacoEditor
  height="300px"
  language="json"
  theme="vs-dark"
  value={response.body}
  options={{
    readOnly: true,
    scrollBeyondLastLine: false,
    minimap: { enabled: false }
  }}
/>
```

## 8. 最佳实践

1. **统一配置**: 对于相同功能的编辑器，保持配置一致性
2. **响应式设计**: 使用相对高度和宽度，适应不同屏幕大小
3. **错误处理**: 对于JSON编辑器，始终添加错误处理逻辑
4. **性能考虑**: 对于大型编辑器，使用懒加载和性能优化技术
5. **可访问性**: 添加适当的标签和描述，增强可访问性
6. **适应场景**: 根据不同场景调整编辑器配置，如只读模式、主题等

## 9. 常见问题解决

### 编辑器加载失败

如果编辑器加载失败，检查以下几点：
- 确保已安装正确版本的依赖
- 检查浏览器控制台是否有错误信息
- 尝试清除浏览器缓存

### 编辑器性能问题

如果编辑器性能较差：
- 减少编辑器实例数量
- 禁用不必要的功能，如缩略图
- 优化编辑器高度，避免过高导致渲染压力大

### 与表单集成问题

如果与表单集成出现问题：
- 确保正确处理value和onChange
- 检查表单验证逻辑是否与编辑器冲突
- 考虑使用自定义表单控件封装编辑器

## 10. 使用封装的CodeEditor组件

为了统一项目中的Monaco编辑器使用方式，我们提供了封装好的CodeEditor和JsonEditor组件。这些组件在`frontend/src/components/common`目录下，建议优先使用这些组件。

### 导入方式

```tsx
import { CodeEditor, JsonEditor } from 'src/components/common';
import type { CodeEditorProps, CodeLanguage, EditorTheme } from 'src/components/common';
```

### CodeEditor基本用法

CodeEditor组件是对Monaco编辑器的通用封装，支持所有常用配置选项，优化了性能和加载体验：

```tsx
import { CodeEditor } from 'src/components/common';

// 基本用法
<CodeEditor
  value={code}
  onChange={handleChange}
  language="javascript"
  height="300px"
  width="100%"
/>

// 配置主题
<CodeEditor
  value={code}
  onChange={handleChange}
  language="typescript"
  theme="vs-dark"
  height="300px"
/>

// 只读模式
<CodeEditor
  value={code}
  language="javascript"
  readOnly={true}
  theme="vs-dark"
/>

// 自定义配置
<CodeEditor
  value={code}
  onChange={handleChange}
  language="javascript"
  fontSize={16}
  tabSize={4}
  minimap={true}
  formatOnPaste={true}
  formatOnType={true}
/>
```

### JsonEditor特别功能

JsonEditor组件是CodeEditor的特殊版本，专门用于编辑JSON内容，自动处理JSON解析错误：

```tsx
import { JsonEditor } from 'src/components/common';

// 基本用法
<JsonEditor
  value={jsonString}
  onChange={handleStringChange}
  onChangeJSON={handleJsonChange}
  height="300px"
/>

// 在表单中使用
<Form.Item name="config" label="配置">
  <JsonEditor
    value={form.getFieldValue('config')}
    onChange={(value) => form.setFieldsValue({ config: value })}
    onChangeJSON={(json) => {
      // 使用解析后的JSON对象
      console.log('有效的JSON对象:', json);
    }}
    showErrorTip={true}
  />
</Form.Item>

// 自定义错误处理
<JsonEditor
  value={jsonString}
  onChange={handleChange}
  onJsonError={(error) => {
    message.error(`JSON错误: ${error.message}`);
  }}
/>
```

### 延迟加载和性能优化

CodeEditor和JsonEditor组件内部已实现延迟加载和性能优化：

- 使用React.lazy和Suspense实现延迟加载
- 使用React.memo减少不必要的重新渲染
- 提供加载状态展示
- 优化JSON编辑体验，提供错误提示

### 与现有代码集成

使用CodeEditor/JsonEditor替换现有Monaco编辑器的示例：

**替换前:**

```tsx
import MonacoEditor from '@uiw/react-monacoeditor';

<MonacoEditor
  value={code}
  onChange={handleChange}
  language="javascript"
  options={{
    minimap: { enabled: false },
    scrollBeyondLastLine: false
  }}
  height="300px"
  width="100%"
/>
```

**替换后:**

```tsx
import { CodeEditor } from 'src/components/common';

<CodeEditor
  value={code}
  onChange={handleChange}
  language="javascript"
  minimap={false}
  scrollBeyondLastLine={false}
  height="300px"
  width="100%"
/>
```

### 使用建议

1. 对于新组件开发，优先使用封装的CodeEditor和JsonEditor组件
2. 对于JSON编辑场景，始终使用JsonEditor以获得更好的错误处理
3. 利用封装组件提供的主题和语言支持，保持UI一致性
4. 根据具体需求配置编辑器选项，不要使用不必要的功能 