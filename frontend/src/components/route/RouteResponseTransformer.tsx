import React, { useState, useEffect, useRef } from 'react';
import {
    Card,
    Tabs,
    Form,
    Input,
    Button,
    Select,
    Switch,
    Space,
    Typography,
    Tooltip,
    Radio,
    Divider,
    Alert
} from 'antd';
import { QuestionCircleOutlined, PlusOutlined } from '@ant-design/icons';
import MonacoEditor from '@uiw/react-monacoeditor';

const { TabPane } = Tabs;
const { Option } = Select;
const { Title, Text, Paragraph } = Typography;
const { TextArea } = Input;

export interface ResponseTransformRule {
    enabled: boolean;
    type: 'template' | 'script' | 'schema';
    template?: string;
    script?: string;
    schema?: any;
    contentType?: string;
    statusCode?: number;
    description?: string;
}

export interface RouteResponseTransformerProps {
    value?: ResponseTransformRule;
    onChange?: (value: ResponseTransformRule) => void;
    readOnly?: boolean;
}

const defaultRule: ResponseTransformRule = {
    enabled: true,
    type: 'template',
    template: '{\n  "code": 0,\n  "message": "success",\n  "data": {{response}}\n}',
    script: 'function transform(response) {\n  return {\n    code: 0,\n    message: "success",\n    data: response\n  };\n}',
    schema: {
        type: 'object',
        properties: {
            code: { type: 'number' },
            message: { type: 'string' },
            data: { type: 'object' }
        },
        required: ['code', 'message', 'data']
    },
    contentType: 'application/json',
    statusCode: 200,
    description: ''
};

const contentTypeOptions = [
    { label: 'JSON', value: 'application/json' },
    { label: 'XML', value: 'application/xml' },
    { label: 'Text', value: 'text/plain' },
    { label: 'HTML', value: 'text/html' },
    { label: 'CSV', value: 'text/csv' },
];

const statusCodeOptions = [
    { label: '200 OK', value: 200 },
    { label: '201 Created', value: 201 },
    { label: '204 No Content', value: 204 },
    { label: '400 Bad Request', value: 400 },
    { label: '401 Unauthorized', value: 401 },
    { label: '403 Forbidden', value: 403 },
    { label: '404 Not Found', value: 404 },
    { label: '500 Server Error', value: 500 },
];

const RouteResponseTransformer: React.FC<RouteResponseTransformerProps> = ({
    value,
    onChange,
    readOnly = false
}) => {
    const [rule, setRule] = useState<ResponseTransformRule>(value || defaultRule);
    const [activeTab, setActiveTab] = useState<string>(value?.type || 'template');
    const prevValueRef = useRef<ResponseTransformRule | undefined>();

    useEffect(() => {
        // 通过深度比较避免不必要的状态更新
        if (value && JSON.stringify(value) !== JSON.stringify(prevValueRef.current)) {
            setRule(value);
            setActiveTab(value.type);
            prevValueRef.current = value;
        }
    }, [value]);

    const handleValueChange = (key: keyof ResponseTransformRule, newValue: any) => {
        const newRule = { ...rule, [key]: newValue };
        setRule(newRule);

        // 避免因为小的状态变化而导致无限循环
        if (JSON.stringify(newRule) !== JSON.stringify(value)) {
            onChange?.(newRule);
        }
    };

    const handleEditorChange = (value: string, type: 'template' | 'script') => {
        const newRule = { ...rule };
        if (type === 'template') {
            newRule.template = value;
        } else if (type === 'script') {
            newRule.script = value;
        }
        setRule(newRule);
        onChange?.(newRule);
    };

    const handleTypeChange = (e: any) => {
        const newType = e.target.value;
        setActiveTab(newType);
        handleValueChange('type', newType);
    };

    return (
        <Card variant="outlined">
            <Title level={5}>
                响应数据转换
                <Tooltip title="配置API响应的数据格式转换规则，支持模板、脚本和JSON Schema">
                    <QuestionCircleOutlined style={{ marginLeft: 8, color: '#1890ff' }} />
                </Tooltip>
            </Title>

            <div className="response-transformer-form">
                <Form.Item
                    label="启用转换"
                    style={{ marginBottom: 8 }}
                >
                    <Switch
                        checkedChildren="启用"
                        unCheckedChildren="关闭"
                        checked={rule.enabled}
                        onChange={(checked) => handleValueChange('enabled', checked)}
                        disabled={readOnly}
                    />
                </Form.Item>

                <Form.Item
                    label="转换方式"
                    style={{ marginBottom: 16 }}
                >
                    <Radio.Group
                        value={rule.type}
                        onChange={handleTypeChange}
                        disabled={readOnly}
                    >
                        <Radio.Button value="template">模板</Radio.Button>
                        <Radio.Button value="script">脚本</Radio.Button>
                        <Radio.Button value="schema">Schema</Radio.Button>
                    </Radio.Group>
                </Form.Item>

                <Space direction="vertical" style={{ width: '100%' }}>
                    {activeTab === 'template' && (
                        <>
                            <Alert
                                message="模板语法说明"
                                description="使用双花括号 {{response}} 引用原始响应内容，支持模板语法"
                                type="info"
                                showIcon
                                style={{ marginBottom: 16 }}
                            />
                            <Form.Item>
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
                            </Form.Item>
                        </>
                    )}

                    {activeTab === 'script' && (
                        <>
                            <Alert
                                message="转换脚本说明"
                                description="编写JavaScript函数，接收原始响应作为参数，返回转换后的结果"
                                type="info"
                                showIcon
                                style={{ marginBottom: 16 }}
                            />
                            <Form.Item>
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
                            </Form.Item>
                        </>
                    )}

                    {activeTab === 'schema' && (
                        <>
                            <Alert
                                message="Schema定义说明"
                                description="定义JSON Schema，用于验证API响应格式"
                                type="info"
                                showIcon
                                style={{ marginBottom: 16 }}
                            />
                            <Form.Item>
                                <MonacoEditor
                                    value={rule.schema ? JSON.stringify(rule.schema, null, 2) : ''}
                                    onChange={(value) => {
                                        try {
                                            const newSchema = JSON.parse(value);
                                            handleValueChange('schema', newSchema);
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
                            </Form.Item>
                        </>
                    )}
                </Space>

                <Divider style={{ margin: '16px 0' }} />

                <Space direction="horizontal" size="large" wrap style={{ width: '100%' }}>
                    <Form.Item
                        label="响应类型"
                        style={{ width: 200, marginBottom: 8 }}
                    >
                        <Select
                            value={rule.contentType}
                            onChange={(value) => handleValueChange('contentType', value)}
                            disabled={readOnly}
                        >
                            {contentTypeOptions.map(option => (
                                <Option key={option.value} value={option.value}>
                                    {option.label}
                                </Option>
                            ))}
                        </Select>
                    </Form.Item>

                    <Form.Item
                        label="状态码"
                        style={{ width: 200, marginBottom: 8 }}
                    >
                        <Select
                            value={rule.statusCode}
                            onChange={(value) => handleValueChange('statusCode', value)}
                            disabled={readOnly}
                        >
                            {statusCodeOptions.map(option => (
                                <Option key={option.value} value={option.value}>
                                    {option.label}
                                </Option>
                            ))}
                        </Select>
                    </Form.Item>
                </Space>

                <Form.Item
                    label="描述"
                >
                    <Input.TextArea
                        rows={2}
                        placeholder="转换规则描述（可选）"
                        value={rule.description}
                        onChange={(e) => handleValueChange('description', e.target.value)}
                        disabled={readOnly}
                    />
                </Form.Item>
            </div>

            <Space style={{ marginTop: 8 }}>
                <Text type="secondary">
                    提示：响应转换可以统一API返回格式，方便前端处理
                </Text>
            </Space>
        </Card>
    );
};

export default RouteResponseTransformer; 