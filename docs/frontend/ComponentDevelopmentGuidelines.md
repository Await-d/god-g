# GodApi 前端组件开发规范

本文档提供GodApi前端项目中React组件开发的规范和最佳实践，确保组件质量、可维护性和一致性。

## 1. 组件设计原则

### 1.1 单一职责

- 每个组件应专注于解决一个特定问题
- 避免创建超过300行的大型组件
- 将复杂组件拆分为多个子组件

### 1.2 组件分类

- **页面组件**: 对应路由，包含业务逻辑和数据获取
- **容器组件**: 管理数据状态和业务逻辑
- **展示组件**: 专注于UI渲染，通过props接收数据
- **通用组件**: 可复用的基础组件，与业务逻辑无关

### 1.3 组件接口设计

- 设计直观、一致的props接口
- 使用TypeScript定义明确的props类型
- 为非必需props提供合理的默认值
- 避免过度使用props，控制在10个以内

### 1.4 组件状态管理

- 使用Hooks管理组件内部状态
- 将共享状态提升到合适的父组件
- 复杂状态使用Zustand或Context API管理
- 避免过度使用全局状态

## 2. 文件组织

### 2.1 目录结构

```
components/
├── common/            # 通用组件
│   ├── Button/
│   │   ├── index.tsx  # 主文件
│   │   ├── Button.tsx # 组件实现
│   │   ├── Button.module.css # 组件样式
│   │   └── __tests__/ # 测试文件
│   └── ...
├── layout/            # 布局组件
├── form/              # 表单相关组件
└── business/          # 业务相关组件
```

### 2.2 命名规范

- 组件文件使用PascalCase: `Button.tsx`
- 组件导出文件使用`index.tsx`
- CSS模块文件使用`[ComponentName].module.css`
- 测试文件使用`[ComponentName].test.tsx`
- Hook文件使用`use[HookName].ts`

### 2.3 文件内容

- 每个文件应只包含一个主要组件
- 小型辅助组件可与主组件放在同一文件中
- 在index.tsx中导出组件，处理默认导出和命名导出

## 3. 代码规范

### 3.1 TypeScript使用

- 为所有组件定义明确的接口/类型
- 使用具体类型代替`any`
- 使用类型推断减少冗余代码
- 使用联合类型表达可选值

```typescript
interface ButtonProps {
  text: string;
  type?: 'primary' | 'secondary' | 'danger';
  onClick?: () => void;
  disabled?: boolean;
}
```

### 3.2 组件声明

- 使用函数组件和箭头函数
- 显式声明返回类型
- 使用解构获取props

```typescript
const Button: React.FC<ButtonProps> = ({ 
  text, 
  type = 'primary',
  onClick,
  disabled = false 
}) => {
  // 组件实现
  return (
    <button 
      className={styles[type]} 
      onClick={onClick}
      disabled={disabled}
    >
      {text}
    </button>
  );
};
```

### 3.3 Hooks使用

- 遵循Hooks使用规则
- 自定义Hook名以"use"开头
- 将相关逻辑抽取为自定义Hook
- 使用`useCallback`和`useMemo`优化性能

### 3.4 条件渲染

- 使用三元运算符处理简单条件
- 使用逻辑运算符处理条件显示
- 复杂条件逻辑提取为函数

```typescript
// 简单条件
{isLoading ? <Spinner /> : <Content />}

// 条件显示
{hasError && <ErrorMessage error={error} />}

// 复杂条件
{renderContent()}
```

## 4. 样式管理

### 4.1 CSS Modules

- 使用CSS Modules避免样式冲突
- 类名使用camelCase
- 避免深层嵌套，保持扁平结构
- 使用组合继承样式

```css
.button {
  /* 基础样式 */
}

.primary {
  composes: button;
  /* 主要按钮样式 */
}
```

### 4.2 Ant Design主题配置

- 使用Ant Design提供的样式变量
- 避免直接覆盖Ant Design组件样式
- 使用ConfigProvider定制主题

### 4.3 响应式设计

- 使用相对单位(rem, %)
- 使用flexbox和grid布局
- 使用媒体查询适配不同屏幕尺寸
- 测试不同设备上的效果

## 5. 性能优化

### 5.1 渲染优化

- 使用`React.memo`避免不必要的重新渲染
- 使用`useCallback`缓存回调函数
- 使用`useMemo`缓存计算结果
- 避免在渲染中创建新对象和函数

```typescript
// 缓存回调函数
const handleClick = useCallback(() => {
  // 处理点击事件
}, [dependency]);

// 缓存计算结果
const filteredItems = useMemo(() => {
  return items.filter(item => item.name.includes(searchTerm));
}, [items, searchTerm]);
```

### 5.2 列表渲染

- 为列表项提供唯一且稳定的key
- 使用虚拟滚动优化长列表
- 考虑分页或无限滚动加载
- 避免在渲染中使用索引作为key

### 5.3 资源加载

- 使用懒加载和代码分割
- 优化图片和资源大小
- 按需加载组件和第三方库

```typescript
// 懒加载组件
const LazyComponent = React.lazy(() => import('./LazyComponent'));

// 使用Suspense包裹
<Suspense fallback={<Spinner />}>
  <LazyComponent />
</Suspense>
```

## 6. 可访问性

### 6.1 基本原则

- 使用语义化HTML元素
- 添加适当的aria属性
- 确保键盘可访问性
- 提供足够的色彩对比度

### 6.2 表单可访问性

- 使用label关联表单控件
- 提供清晰的错误提示
- 添加适当的placeholder和帮助文本
- 确保表单可以用键盘完成

```tsx
<div>
  <label htmlFor="username">用户名</label>
  <input
    id="username"
    aria-required="true"
    aria-invalid={hasError}
    aria-describedby="username-error"
  />
  {hasError && (
    <div id="username-error" role="alert">
      请输入有效的用户名
    </div>
  )}
</div>
```

## 7. 测试

### 7.1 单元测试

- 测试组件渲染是否正确
- 测试交互行为和事件处理
- 测试边界条件和错误处理
- 使用测试库模拟用户行为

```tsx
// 渲染测试
test('renders button with text', () => {
  render(<Button text="Click me" />);
  expect(screen.getByText('Click me')).toBeInTheDocument();
});

// 交互测试
test('calls onClick when clicked', () => {
  const handleClick = jest.fn();
  render(<Button text="Click me" onClick={handleClick} />);
  fireEvent.click(screen.getByText('Click me'));
  expect(handleClick).toHaveBeenCalledTimes(1);
});
```

### 7.2 快照测试

- 捕获UI组件的渲染输出
- 检测UI变化
- 避免测试实现细节
- 定期更新快照

### 7.3 端到端测试

- 测试关键用户流程
- 验证组件在实际环境中的行为
- 模拟真实用户操作
- 测试边界情况和错误处理

## 8. 文档化

### 8.1 组件文档

- 为每个组件提供清晰的文档
- 说明组件的用途和使用场景
- 列出所有props及其类型和默认值
- 提供使用示例

### 8.2 代码注释

- 为复杂逻辑添加注释
- 使用JSDoc格式注释函数和组件
- 解释非直观的代码和解决方案
- 标记TODO和FIXME项

```typescript
/**
 * 按钮组件
 * 用于表单提交和页面交互
 * 
 * @param {ButtonProps} props - 组件属性
 * @returns {React.ReactElement} 按钮组件
 */
const Button: React.FC<ButtonProps> = ({ 
  // props
}) => {
  // 实现
};
```

## 9. 版本控制和发布

### 9.1 组件版本控制

- 遵循语义化版本控制
- 记录组件变更日志
- 向后兼容的方式更新组件
- 提供升级指南

### 9.2 组件发布流程

- 新组件进行代码审查
- 通过测试和lint检查
- 更新文档和示例
- 更新版本号和变更日志

## 10. 组件评审清单

在提交组件代码前，检查以下项目：

- [ ] 组件设计符合单一职责原则
- [ ] TypeScript类型定义完善
- [ ] Props接口设计合理
- [ ] 样式使用CSS Modules
- [ ] 响应式设计适配不同屏幕
- [ ] 实现了必要的性能优化
- [ ] 考虑了可访问性需求
- [ ] 编写了单元测试
- [ ] 添加了适当的文档和注释
- [ ] 代码遵循项目规范 