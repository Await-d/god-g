import React, { useState, useEffect } from 'react';
import {
    Form, Input, InputNumber, Switch, Select, Button, Card, message,
    Typography, Row, Col, Space, Tooltip, Tag, Divider, Tabs
} from 'antd';
import {
    SaveOutlined, ReloadOutlined, QuestionCircleOutlined,
    ThunderboltOutlined, SafetyOutlined, ApiOutlined
} from '@ant-design/icons';

const { Title, Text } = Typography;
const { Option } = Select;
const { TabPane } = Tabs;

// API 设置接口
interface ApiSettings {
    globalTimeout: number;              // 全局请求超时时间 (ms)
    defaultRateLimit: number;           // 默认请求速率限制 (请求/分钟)
    enableCors: boolean;                // 是否启用CORS
    allowedOrigins: string[];           // 允许的CORS来源
    allowCredentials?: boolean;         // CORS是否允许携带凭证
    enableApiKeyAuth: boolean;          // 是否启用API Key认证
    apiKeyHeaderName: string;           // API Key请求头名称
    enableIpWhitelist: boolean;         // 是否启用IP白名单
    ipWhitelist: string[];              // IP白名单列表
    enableRequestLogging: boolean;      // 是否启用请求日志记录
    logLevel: 'debug' | 'info' | 'warn' | 'error'; // 日志级别
}

// 模拟API服务
const mockApiService = {
    getApiSettings: (): Promise<ApiSettings> => {
        return Promise.resolve({
            globalTimeout: 5000,
            defaultRateLimit: 100,
            enableCors: true,
            allowedOrigins: ['*'], // 默认允许所有来源
            allowCredentials: true,
            enableApiKeyAuth: true,
            apiKeyHeaderName: 'X-Api-Key',
            enableIpWhitelist: false,
            ipWhitelist: [],
            enableRequestLogging: true,
            logLevel: 'info'
        });
    },
    saveApiSettings: (settings: ApiSettings): Promise<ApiSettings> => {
        console.log('Saving API Settings:', settings);
        return Promise.resolve(settings);
    }
};

// API 设置页面组件
const ApiSettingsPage: React.FC = () => {
    const [settings, setSettings] = useState<ApiSettings | null>(null);
    const [loading, setLoading] = useState(false);
    const [saving, setSaving] = useState(false);
    const [form] = Form.useForm();

    // 加载设置数据
    const loadSettings = async () => {
        setLoading(true);
        try {
            const data = await mockApiService.getApiSettings();
            setSettings(data);
            form.setFieldsValue({
                ...data,
                allowedOrigins: data.allowedOrigins.join('\n'), // 转换为换行分隔字符串
                ipWhitelist: data.ipWhitelist.join('\n')
            });
        } catch (error) {
            console.error('加载API设置失败:', error);
            message.error('加载API设置失败');
        } finally {
            setLoading(false);
        }
    };

    // 初始加载
    useEffect(() => {
        loadSettings();
    }, []);

    // 保存设置
    const handleSave = async () => {
        try {
            const values = await form.validateFields();
            const newSettings: ApiSettings = {
                ...values,
                allowedOrigins: values.allowedOrigins ? values.allowedOrigins.split(/\r?\n/).filter(Boolean) : [], // 转换回数组
                ipWhitelist: values.ipWhitelist ? values.ipWhitelist.split(/\r?\n/).filter(Boolean) : []
            };

            setSaving(true);
            await mockApiService.saveApiSettings(newSettings);
            setSettings(newSettings);
            message.success('API设置保存成功');
        } catch (error) {
            console.error('保存API设置失败:', error);
            message.error('保存API设置失败');
        } finally {
            setSaving(false);
        }
    };

    if (loading || !settings) {
        return <Card><Text>加载中...</Text></Card>;
    }

    return (
        <div className="api-settings-page">
            <div style={{ marginBottom: 16, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <Title level={4}>全局API设置</Title>
                <Space>
                    <Button
                        icon={<ReloadOutlined />}
                        onClick={loadSettings}
                        loading={loading}
                    >
                        刷新
                    </Button>
                    <Button
                        type="primary"
                        icon={<SaveOutlined />}
                        onClick={handleSave}
                        loading={saving}
                    >
                        保存设置
                    </Button>
                </Space>
            </div>

            <Card>
                <Form
                    form={form}
                    layout="vertical"
                    initialValues={{
                        ...settings,
                        allowedOrigins: settings.allowedOrigins.join('\n'),
                        ipWhitelist: settings.ipWhitelist.join('\n')
                    }}
                >
                    <Tabs defaultActiveKey="1">
                        <TabPane tab={<Space><ApiOutlined />通用设置</Space>} key="1">
                            <Row gutter={24}>
                                <Col xs={24} md={12}>
                                    <Form.Item
                                        name="globalTimeout"
                                        label="全局请求超时时间 (ms)"
                                        tooltip="API请求的最大等待时间，单位为毫秒"
                                        rules={[{ required: true, message: '请输入超时时间' }]}
                                    >
                                        <InputNumber min={100} style={{ width: '100%' }} />
                                    </Form.Item>
                                </Col>
                                <Col xs={24} md={12}>
                                    <Form.Item
                                        name="defaultRateLimit"
                                        label="默认请求速率限制 (请求/分钟)"
                                        tooltip="未单独设置速率限制的API的默认限制值"
                                        rules={[{ required: true, message: '请输入速率限制' }]}
                                    >
                                        <InputNumber min={1} style={{ width: '100%' }} />
                                    </Form.Item>
                                </Col>
                            </Row>
                        </TabPane>

                        <TabPane tab={<Space><SafetyOutlined />安全设置</Space>} key="2">
                            <Divider orientation="left">CORS (跨域资源共享)</Divider>
                            <Row gutter={24}>
                                <Col xs={24} md={8}>
                                    <Form.Item
                                        name="enableCors"
                                        label="启用CORS"
                                        valuePropName="checked"
                                    >
                                        <Switch />
                                    </Form.Item>
                                </Col>
                                <Col xs={24} md={8}>
                                    <Form.Item
                                        name="allowCredentials"
                                        label="允许携带凭证"
                                        valuePropName="checked"
                                        tooltip="允许跨域请求携带Cookies等凭证"
                                    >
                                        <Switch />
                                    </Form.Item>
                                </Col>
                            </Row>
                            <Form.Item
                                name="allowedOrigins"
                                label="允许的来源"
                                tooltip="允许访问API的域名列表，每行一个。使用 * 表示允许所有来源。"
                            >
                                <Input.TextArea rows={4} placeholder="例如：\nhttps://example.com\nhttps://another.com" />
                            </Form.Item>

                            <Divider orientation="left">API Key认证</Divider>
                            <Row gutter={24}>
                                <Col xs={24} md={12}>
                                    <Form.Item
                                        name="enableApiKeyAuth"
                                        label="启用API Key认证"
                                        valuePropName="checked"
                                    >
                                        <Switch />
                                    </Form.Item>
                                </Col>
                                <Col xs={24} md={12}>
                                    <Form.Item
                                        name="apiKeyHeaderName"
                                        label="API Key请求头名称"
                                        rules={[{ required: settings?.enableApiKeyAuth, message: '请输入API Key请求头名称' }]}
                                    >
                                        <Input placeholder="例如：X-Api-Key" />
                                    </Form.Item>
                                </Col>
                            </Row>

                            <Divider orientation="left">IP白名单</Divider>
                            <Row gutter={24}>
                                <Col xs={24} md={12}>
                                    <Form.Item
                                        name="enableIpWhitelist"
                                        label="启用IP白名单"
                                        valuePropName="checked"
                                        tooltip="仅允许列表中的IP地址访问API"
                                    >
                                        <Switch />
                                    </Form.Item>
                                </Col>
                            </Row>
                            <Form.Item
                                name="ipWhitelist"
                                label="IP白名单列表"
                                tooltip="允许访问API的IP地址列表，每行一个。支持CIDR格式，例如：192.168.1.0/24"
                            >
                                <Input.TextArea rows={4} placeholder="例如：\n192.168.1.100\n10.0.0.0/8" />
                            </Form.Item>
                        </TabPane>

                        <TabPane tab={<Space><ThunderboltOutlined />日志与监控</Space>} key="3">
                            <Row gutter={24}>
                                <Col xs={24} md={12}>
                                    <Form.Item
                                        name="enableRequestLogging"
                                        label="启用请求日志记录"
                                        valuePropName="checked"
                                        tooltip="记录传入的API请求信息"
                                    >
                                        <Switch />
                                    </Form.Item>
                                </Col>
                                <Col xs={24} md={12}>
                                    <Form.Item
                                        name="logLevel"
                                        label="日志级别"
                                        rules={[{ required: settings?.enableRequestLogging, message: '请选择日志级别' }]}
                                    >
                                        <Select placeholder="选择日志级别">
                                            <Option value="debug">Debug</Option>
                                            <Option value="info">Info</Option>
                                            <Option value="warn">Warn</Option>
                                            <Option value="error">Error</Option>
                                        </Select>
                                    </Form.Item>
                                </Col>
                            </Row>
                        </TabPane>
                    </Tabs>
                </Form>
            </Card>
        </div>
    );
};

export default ApiSettingsPage; 