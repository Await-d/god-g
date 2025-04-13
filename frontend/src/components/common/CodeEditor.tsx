import React, { useState, useEffect, useMemo, lazy, Suspense } from 'react';
import { Spin, Alert } from 'antd';
// 修改类型导入方式，使用@uiw/react-monacoeditor内置的类型
import type monaco from 'monaco-editor';

// 延迟加载Monaco编辑器，优化性能
const MonacoEditor = lazy(() => import('@uiw/react-monacoeditor'));

// 支持的编程语言
export type CodeLanguage = 'json' | 'javascript' | 'typescript' | 'html' | 'css' | 'sql' | 'xml' | 'yaml' | 'markdown';

// 支持的主题
export type EditorTheme = 'vs' | 'vs-dark' | 'hc-black';

// 组件属性接口
export interface CodeEditorProps {
    /** 编辑器内容 */
    value?: string;
    /** 内容变化回调 */
    onChange?: (value: string, event?: monaco.editor.IModelContentChangedEvent) => void;
    /** 编程语言 */
    language?: CodeLanguage;
    /** 编辑器主题 */
    theme?: EditorTheme;
    /** 编辑器高度 */
    height?: string | number;
    /** 编辑器宽度 */
    width?: string | number;
    /** 是否只读 */
    readOnly?: boolean;
    /** 是否显示缩略图 */
    minimap?: boolean;
    /** 字体大小 */
    fontSize?: number;
    /** Tab大小 */
    tabSize?: number;
    /** 是否自动格式化粘贴内容 */
    formatOnPaste?: boolean;
    /** 是否自动格式化输入内容 */
    formatOnType?: boolean;
    /** 是否启用自动布局 */
    automaticLayout?: boolean;
    /** 是否允许滚动超过最后一行 */
    scrollBeyondLastLine?: boolean;
    /** 额外的编辑器选项 */
    additionalOptions?: monaco.editor.IStandaloneEditorConstructionOptions;
    /** 是否为JSON编辑器模式(自动处理JSON解析错误) */
    jsonMode?: boolean;
    /** JSON解析错误回调 */
    onJsonError?: (error: Error) => void;
    /** 加载状态 */
    loading?: boolean;
    /** 类名 */
    className?: string;
    /** 样式 */
    style?: React.CSSProperties;
    /** 编辑器完成加载回调 */
    onEditorDidMount?: (editor: monaco.editor.IStandaloneCodeEditor, monaco: typeof monaco) => void;
}

/**
 * 通用代码编辑器组件，封装Monaco编辑器
 * 
 * 支持JSON模式、多种语言和主题、表单集成等功能
 */
const CodeEditor: React.FC<CodeEditorProps> = ({
    value = '',
    onChange,
    language = 'javascript',
    theme = 'vs',
    height = '300px',
    width = '100%',
    readOnly = false,
    minimap = false,
    fontSize = 14,
    tabSize = 2,
    formatOnPaste = true,
    formatOnType = true,
    automaticLayout = true,
    scrollBeyondLastLine = false,
    additionalOptions = {},
    jsonMode = false,
    onJsonError,
    loading = false,
    className,
    style,
    onEditorDidMount,
}) => {
    // 记录内部状态，用于JSON模式
    const [internalValue, setInternalValue] = useState<string>(value);

    // 当外部value变化时更新内部状态
    useEffect(() => {
        setInternalValue(value);
    }, [value]);

    // 处理编辑器内容变化
    const handleChange = (newValue: string, event?: monaco.editor.IModelContentChangedEvent) => {
        if (jsonMode) {
            // JSON模式下尝试解析JSON
            try {
                // 只有当输入的内容是有效的JSON时才更新
                if (newValue.trim()) {
                    JSON.parse(newValue);
                }
                setInternalValue(newValue);
                onChange?.(newValue, event);
            } catch (error) {
                // JSON解析错误，更新内部状态但不触发onChange
                setInternalValue(newValue);
                onJsonError?.(error as Error);
            }
        } else {
            // 非JSON模式直接更新
            onChange?.(newValue, event);
        }
    };

    // 合并编辑器选项
    const editorOptions = useMemo(() => ({
        readOnly,
        minimap: { enabled: minimap },
        fontSize,
        tabSize,
        formatOnPaste,
        formatOnType,
        automaticLayout,
        scrollBeyondLastLine,
        ...additionalOptions
    }), [
        readOnly, minimap, fontSize, tabSize,
        formatOnPaste, formatOnType, automaticLayout,
        scrollBeyondLastLine, additionalOptions
    ]);

    // 懒加载编辑器的加载状态展示
    const loadingContent = (
        <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height, width }}>
            <Spin size="large" />
            <div style={{ marginTop: 8 }}>加载编辑器中...</div>
        </div>
    );

    // 使用React.memo包装编辑器组件以避免不必要的重新渲染
    const MemoizedEditor = useMemo(() => React.memo((props: any) => (
        <MonacoEditor {...props} />
    )), []);

    return (
        <div className={className} style={style}>
            {loading ? (
                <Spin spinning>{loadingContent}</Spin>
            ) : (
                <Suspense fallback={loadingContent}>
                    <MemoizedEditor
                        value={jsonMode ? internalValue : value}
                        onChange={handleChange}
                        language={language}
                        theme={theme}
                        height={height}
                        width={width}
                        options={editorOptions}
                        editorDidMount={onEditorDidMount}
                    />
                </Suspense>
            )}
        </div>
    );
};

/**
 * JSON编辑器组件，用于编辑JSON内容
 * 自动处理JSON解析错误，提供更好的用户体验
 */
export const JsonEditor: React.FC<Omit<CodeEditorProps, 'language' | 'jsonMode'> & {
    /** 解析后的JSON对象 */
    onChangeJSON?: (json: any) => void;
    /** 是否显示错误提示 */
    showErrorTip?: boolean;
}> = ({
    onChangeJSON,
    showErrorTip = true,
    ...props
}) => {
        const [error, setError] = useState<string | null>(null);

        // 处理JSON解析错误
        const handleJsonError = (err: Error) => {
            setError(err.message);
            props.onJsonError?.(err);
        };

        // 处理JSON内容变化
        const handleChange = (value: string, event?: monaco.editor.IModelContentChangedEvent) => {
            try {
                if (value.trim()) {
                    const parsedJson = JSON.parse(value);
                    onChangeJSON?.(parsedJson);
                } else {
                    onChangeJSON?.(undefined);
                }
                setError(null);
            } catch (err) {
                // 解析错误时不更新JSON对象
            }
            props.onChange?.(value, event);
        };

        return (
            <div style={{ display: 'flex', flexDirection: 'column', width: '100%' }}>
                {showErrorTip && error && (
                    <Alert
                        message="JSON解析错误"
                        description={error}
                        type="error"
                        showIcon
                        style={{ marginBottom: 8 }}
                    />
                )}
                <CodeEditor
                    {...props}
                    language="json"
                    jsonMode={true}
                    onChange={handleChange}
                    onJsonError={handleJsonError}
                />
            </div>
        );
    };

export default CodeEditor; 