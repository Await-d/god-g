import React, { useState } from 'react';
import { Card, Form, Input, Select, Button, Space, Tabs, Divider, Table, Typography, Tag, Alert, Radio, Empty } from 'antd';
import { SendOutlined, CopyOutlined, SaveOutlined, DeleteOutlined, SyncOutlined } from '@ant-design/icons';
import MonacoEditor from '@uiw/react-monacoeditor';

const { Option } = Select;
const { TextArea } = Input;
const { TabPane } = Tabs;
const { Title, Text } = Typography;

interface RouteTestParams {
    method: string;
    url: string;
    headers: Record<string, string>;
    body?: string;
}

interface RouteTestResponse {
    status: number;
    statusText: string;
    headers: Record<string, string>;
    body: string;
    duration: number;
}

interface HistoryRecord {
    id: string;
    timestamp: number;
    request: RouteTestParams;
    response: RouteTestResponse;
}

const RouteTestTool: React.FC<{ routePath?: string; routeMethod?: string }> = ({
    routePath = '',
    routeMethod = 'GET'
}) => {
    const [form] = Form.useForm();
    const [loading, setLoading] = useState(false);
    const [response, setResponse] = useState<RouteTestResponse | null>(null);
    const [history, setHistory] = useState<HistoryRecord[]>([]);
    const [bodyFormat, setBodyFormat] = useState<'json' | 'text'>('json');
    const [headersVisible, setHeadersVisible] = useState(false);
    const [activeTab, setActiveTab] = useState('request');

    // 初始化表单
    React.useEffect(() => {
        form.setFieldsValue({
            method: routeMethod,
            url: routePath,
            headers: {},
            body: ''
        });
    }, [routePath, routeMethod, form]);

    // 执行请求测试
    const handleSubmit = async (values: any) => {
        setLoading(true);

        try {
            // 构建请求参数
            const requestParams: RouteTestParams = {
                method: values.method,
                url: values.url,
                headers: values.headers || {},
                body: values.body
            };

            // 记录开始时间
            const startTime = Date.now();

            // 模拟API调用
            await new Promise(resolve => setTimeout(resolve, 800));

            // 计算耗时
            const duration = Date.now() - startTime;

            // 模拟响应结果
            const mockResponse: RouteTestResponse = {
                status: 200,
                statusText: 'OK',
                headers: {
                    'content-type': 'application/json',
                    'date': new Date().toUTCString(),
                    'server': 'GodApi/1.0'
                },
                body: JSON.stringify({
                    success: true,
                    data: {
                        message: "这是一个测试响应",
                        timestamp: new Date().toISOString(),
                        request: {
                            method: values.method,
                            url: values.url
                        }
                    }
                }, null, 2),
                duration
            };

            // 更新响应状态
            setResponse(mockResponse);

            // 添加到历史记录
            const historyRecord: HistoryRecord = {
                id: Date.now().toString(),
                timestamp: Date.now(),
                request: requestParams,
                response: mockResponse
            };

            setHistory([historyRecord, ...history.slice(0, 9)]);

            // 切换到响应标签
            setActiveTab('response');
        } catch (error) {
            console.error('测试请求失败:', error);

            // 设置错误响应
            setResponse({
                status: 500,
                statusText: 'Internal Server Error',
                headers: {
                    'content-type': 'application/json',
                    'date': new Date().toUTCString()
                },
                body: JSON.stringify({
                    success: false,
                    error: {
                        message: "请求执行失败",
                        details: error instanceof Error ? error.message : "未知错误"
                    }
                }, null, 2),
                duration: 0
            });
        } finally {
            setLoading(false);
        }
    };

    // 从历史记录加载请求
    const loadFromHistory = (record: HistoryRecord) => {
        form.setFieldsValue({
            method: record.request.method,
            url: record.request.url,
            headers: record.request.headers,
            body: record.request.body
        });

        setResponse(record.response);
        setActiveTab('request');
    };

    // 清除响应和历史记录
    const clearHistory = () => {
        setHistory([]);
        setResponse(null);
    };

    // 复制响应内容
    const copyResponseToClipboard = () => {
        if (response) {
            navigator.clipboard.writeText(response.body);
        }
    };

    // 渲染请求表单
    const renderRequestForm = () => (
        <Form
            form={form}
            layout="vertical"
            onFinish={handleSubmit}
            initialValues={{
                method: routeMethod,
                url: routePath,
                headers: {},
                body: ''
            }}
        >
            <div style={{ display: 'flex', gap: '16px', marginBottom: '16px' }}>
                <Form.Item name="method" label="请求方法" style={{ width: '120px' }}>
                    <Select>
                        <Option value="GET">GET</Option>
                        <Option value="POST">POST</Option>
                        <Option value="PUT">PUT</Option>
                        <Option value="DELETE">DELETE</Option>
                        <Option value="PATCH">PATCH</Option>
                    </Select>
                </Form.Item>

                <Form.Item name="url" label="URL" style={{ flex: 1 }}>
                    <Input placeholder="输入请求URL" />
                </Form.Item>

                <Form.Item label=" " style={{ marginBottom: 0 }}>
                    <Button
                        type="primary"
                        htmlType="submit"
                        loading={loading}
                        icon={<SendOutlined />}
                    >
                        发送请求
                    </Button>
                </Form.Item>
            </div>

            <Divider orientation="left">
                <a onClick={() => setHeadersVisible(!headersVisible)}>
                    请求头 {headersVisible ? '▲' : '▼'}
                </a>
            </Divider>

            {headersVisible && (
                <Form.List name="headers">
                    {(fields, { add, remove }) => (
                        <>
                            {fields.map(({ key, name, ...restField }) => (
                                <div key={key} style={{ display: 'flex', gap: '8px', marginBottom: '8px' }}>
                                    <Form.Item
                                        {...restField}
                                        name={[name, 'key']}
                                        style={{ width: '40%' }}
                                    >
                                        <Input placeholder="Header 名称" />
                                    </Form.Item>
                                    <Form.Item
                                        {...restField}
                                        name={[name, 'value']}
                                        style={{ width: '60%' }}
                                    >
                                        <Input placeholder="Header 值" />
                                    </Form.Item>
                                    <Button
                                        type="text"
                                        danger
                                        icon={<DeleteOutlined />}
                                        onClick={() => remove(name)}
                                    />
                                </div>
                            ))}
                            <Form.Item>
                                <Button type="dashed" onClick={() => add()} block>
                                    添加请求头
                                </Button>
                            </Form.Item>
                        </>
                    )}
                </Form.List>
            )}

            <Divider orientation="left">请求体</Divider>

            <div style={{ marginBottom: '16px' }}>
                <Radio.Group value={bodyFormat} onChange={e => setBodyFormat(e.target.value)}>
                    <Radio.Button value="json">JSON</Radio.Button>
                    <Radio.Button value="text">文本</Radio.Button>
                </Radio.Group>
            </div>

            <Form.Item name="body">
                {bodyFormat === 'json' ? (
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
                ) : (
                    <TextArea rows={10} placeholder="请输入请求体" />
                )}
            </Form.Item>
        </Form>
    );

    // 渲染响应结果
    const renderResponse = () => {
        if (!response) {
            return (
                <Alert
                    message="尚未发送请求"
                    description="点击发送请求按钮测试API路由"
                    type="info"
                    showIcon
                />
            );
        }

        return (
            <div>
                <div style={{
                    display: 'flex',
                    justifyContent: 'space-between',
                    alignItems: 'center',
                    marginBottom: '16px'
                }}>
                    <div>
                        <Tag
                            color={response.status < 400 ? 'success' : 'error'}
                            style={{ fontSize: '14px', padding: '4px 8px' }}
                        >
                            {response.status} {response.statusText}
                        </Tag>
                        <Text type="secondary" style={{ marginLeft: '8px' }}>
                            耗时: {response.duration}ms
                        </Text>
                    </div>

                    <Button
                        type="text"
                        icon={<CopyOutlined />}
                        onClick={copyResponseToClipboard}
                    >
                        复制
                    </Button>
                </div>

                <Tabs defaultActiveKey="body">
                    <TabPane tab="响应体" key="body">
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
                    </TabPane>
                    <TabPane tab="响应头" key="headers">
                        <Table
                            dataSource={Object.entries(response.headers).map(([key, value]) => ({ key, value }))}
                            columns={[
                                { title: '名称', dataIndex: 'key', width: '40%' },
                                { title: '值', dataIndex: 'value', width: '60%' }
                            ]}
                            size="small"
                            pagination={false}
                        />
                    </TabPane>
                </Tabs>
            </div>
        );
    };

    // 渲染历史记录
    const renderHistory = () => (
        <div>
            <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '16px' }}>
                <Title level={5}>请求历史记录</Title>
                <Button
                    type="text"
                    danger
                    icon={<DeleteOutlined />}
                    onClick={clearHistory}
                    disabled={history.length === 0}
                >
                    清空历史
                </Button>
            </div>

            {history.length === 0 ? (
                <Empty description="暂无历史记录" />
            ) : (
                <Table
                    dataSource={history}
                    rowKey="id"
                    columns={[
                        {
                            title: '时间',
                            dataIndex: 'timestamp',
                            render: (timestamp) => new Date(timestamp).toLocaleString()
                        },
                        {
                            title: '请求',
                            render: (_, record) => (
                                <Space>
                                    <Tag color="blue">{record.request.method}</Tag>
                                    <Text ellipsis style={{ maxWidth: 200 }}>{record.request.url}</Text>
                                </Space>
                            )
                        },
                        {
                            title: '状态',
                            dataIndex: ['response', 'status'],
                            render: (status) => (
                                <Tag color={status < 400 ? 'success' : 'error'}>
                                    {status}
                                </Tag>
                            )
                        },
                        {
                            title: '耗时',
                            dataIndex: ['response', 'duration'],
                            render: (duration) => `${duration}ms`
                        },
                        {
                            title: '操作',
                            render: (_, record) => (
                                <Button
                                    type="link"
                                    onClick={() => loadFromHistory(record)}
                                >
                                    重用
                                </Button>
                            )
                        }
                    ]}
                    size="small"
                    pagination={false}
                />
            )}
        </div>
    );

    return (
        <Card title="路由测试工具" bordered={false}>
            <Tabs activeKey={activeTab} onChange={setActiveTab}>
                <TabPane tab="请求" key="request">
                    {renderRequestForm()}
                </TabPane>
                <TabPane tab="响应" key="response">
                    {renderResponse()}
                </TabPane>
                <TabPane tab="历史记录" key="history">
                    {renderHistory()}
                </TabPane>
            </Tabs>
        </Card>
    );
};

export default RouteTestTool; 