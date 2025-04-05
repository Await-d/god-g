import React, { useState, useEffect } from 'react';
import {
    Form, Switch, Select, Button, Card, message,
    Typography, Row, Col, Space, Divider, Checkbox, Input, List
} from 'antd';
import {
    SaveOutlined, ReloadOutlined, BellOutlined, MailOutlined,
    MessageOutlined, DesktopOutlined
} from '@ant-design/icons';

const { Title, Text } = Typography;
const { Option } = Select;

// 通知事件类型
export enum NotificationEvent {
    USER_REGISTERED = 'user.registered',          // 用户注册
    PASSWORD_RESET = 'user.password.reset',      // 密码重置请求
    PASSWORD_CHANGED = 'user.password.changed',    // 密码修改成功
    EMAIL_VERIFIED = 'user.email.verified',      // 邮箱验证成功
    API_KEY_CREATED = 'api.key.created',          // API Key 创建
    API_KEY_DELETED = 'api.key.deleted',          // API Key 删除
    RATE_LIMIT_EXCEEDED = 'api.ratelimit.exceeded', // API 速率限制超限
    SYSTEM_ERROR = 'system.error',              // 系统错误
    MAINTENANCE_START = 'system.maintenance.start', // 系统维护开始
    MAINTENANCE_END = 'system.maintenance.end',     // 系统维护结束
}

// 通知事件标签
const eventLabels: Record<NotificationEvent, string> = {
    [NotificationEvent.USER_REGISTERED]: '新用户注册',
    [NotificationEvent.PASSWORD_RESET]: '密码重置请求',
    [NotificationEvent.PASSWORD_CHANGED]: '密码修改成功',
    [NotificationEvent.EMAIL_VERIFIED]: '邮箱验证成功',
    [NotificationEvent.API_KEY_CREATED]: 'API Key 创建',
    [NotificationEvent.API_KEY_DELETED]: 'API Key 删除',
    [NotificationEvent.RATE_LIMIT_EXCEEDED]: 'API 速率超限',
    [NotificationEvent.SYSTEM_ERROR]: '系统错误报告',
    [NotificationEvent.MAINTENANCE_START]: '系统维护开始',
    [NotificationEvent.MAINTENANCE_END]: '系统维护结束',
};

// 通知渠道
export enum NotificationChannel {
    EMAIL = 'email',         // 邮件
    SMS = 'sms',           // 短信
    SYSTEM = 'system',       // 系统消息 (站内信)
    WEBHOOK = 'webhook'      // Webhook
}

// 通知渠道标签和图标
const channelMeta = {
    [NotificationChannel.EMAIL]: { label: '邮件', icon: <MailOutlined /> },
    [NotificationChannel.SMS]: { label: '短信', icon: <MessageOutlined /> },
    [NotificationChannel.SYSTEM]: { label: '系统消息', icon: <DesktopOutlined /> },
    [NotificationChannel.WEBHOOK]: { label: 'Webhook', icon: <BellOutlined /> },
};

// 通知设置接口
interface NotificationSettings {
    // 各事件启用的通知渠道
    eventChannels: Record<NotificationEvent, NotificationChannel[]>;
    // Webhook URL (如果启用 webhook 渠道)
    webhookUrl?: string;
    // 短信服务配置 (如果启用 sms 渠道) - 示例
    smsProvider?: 'aliyun' | 'tencent';
    smsApiKey?: string;
    smsApiSecret?: string;
    smsSignName?: string;
    // 邮件发件人名称
    emailFromName?: string;
}

// 模拟API服务
const mockNotificationService = {
    getNotificationSettings: (): Promise<NotificationSettings> => {
        // 默认设置，例如，用户注册成功发送邮件和系统消息
        const defaultSettings: NotificationSettings = {
            eventChannels: {
                [NotificationEvent.USER_REGISTERED]: [NotificationChannel.EMAIL, NotificationChannel.SYSTEM],
                [NotificationEvent.PASSWORD_RESET]: [NotificationChannel.EMAIL],
                [NotificationEvent.PASSWORD_CHANGED]: [NotificationChannel.EMAIL, NotificationChannel.SYSTEM],
                [NotificationEvent.EMAIL_VERIFIED]: [NotificationChannel.SYSTEM],
                [NotificationEvent.API_KEY_CREATED]: [NotificationChannel.SYSTEM],
                [NotificationEvent.API_KEY_DELETED]: [NotificationChannel.SYSTEM],
                [NotificationEvent.RATE_LIMIT_EXCEEDED]: [NotificationChannel.SYSTEM],
                [NotificationEvent.SYSTEM_ERROR]: [NotificationChannel.EMAIL],
                [NotificationEvent.MAINTENANCE_START]: [NotificationChannel.SYSTEM, NotificationChannel.EMAIL],
                [NotificationEvent.MAINTENANCE_END]: [NotificationChannel.SYSTEM, NotificationChannel.EMAIL],
            },
            webhookUrl: '',
            smsProvider: undefined,
            emailFromName: 'API 网关系统'
        };
        return Promise.resolve(defaultSettings);
    },
    saveNotificationSettings: (settings: NotificationSettings): Promise<NotificationSettings> => {
        console.log('Saving Notification Settings:', settings);
        return Promise.resolve(settings);
    }
};

// 通知设置页面组件
const NotificationSettingsPage: React.FC = () => {
    const [settings, setSettings] = useState<NotificationSettings | null>(null);
    const [loading, setLoading] = useState(false);
    const [saving, setSaving] = useState(false);
    const [form] = Form.useForm();

    // 加载设置数据
    const loadSettings = async () => {
        setLoading(true);
        try {
            const data = await mockNotificationService.getNotificationSettings();
            setSettings(data);
            // 将设置应用到表单
            const formValues: any = {};
            for (const event in data.eventChannels) {
                formValues[event] = data.eventChannels[event as NotificationEvent];
            }
            formValues.webhookUrl = data.webhookUrl;
            formValues.emailFromName = data.emailFromName;
            form.setFieldsValue(formValues);
        } catch (error) {
            console.error('加载通知设置失败:', error);
            message.error('加载通知设置失败');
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
            const newEventChannels: Record<NotificationEvent, NotificationChannel[]> = {} as any;
            for (const event in eventLabels) {
                newEventChannels[event as NotificationEvent] = values[event] || [];
            }
            const newSettings: NotificationSettings = {
                eventChannels: newEventChannels,
                webhookUrl: values.webhookUrl,
                emailFromName: values.emailFromName
                // 其他渠道配置也应在此处添加
            };

            setSaving(true);
            await mockNotificationService.saveNotificationSettings(newSettings);
            setSettings(newSettings);
            message.success('通知设置保存成功');
        } catch (error) {
            console.error('保存通知设置失败:', error);
            message.error('保存通知设置失败');
        } finally {
            setSaving(false);
        }
    };

    if (loading || !settings) {
        return <Card><Text>加载中...</Text></Card>;
    }

    // 所有可用的渠道选项
    const allChannels = Object.values(NotificationChannel);

    return (
        <div className="notification-settings-page">
            <div style={{ marginBottom: 16, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <Title level={4}>通知设置</Title>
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
                >
                    <Divider orientation="left" plain>
                        <Space><BellOutlined /> 事件通知渠道</Space>
                    </Divider>
                    <Text type="secondary" style={{ display: 'block', marginBottom: 16 }}>
                        选择在特定事件发生时，通过哪些渠道发送通知。
                    </Text>

                    <List
                        itemLayout="horizontal"
                        dataSource={Object.entries(eventLabels)} // 使用事件标签作为数据源
                        renderItem={([event, label]) => (
                            <List.Item>
                                <Row align="middle" style={{ width: '100%' }}>
                                    <Col xs={24} sm={8} md={6}>
                                        <Text strong>{label}</Text>
                                    </Col>
                                    <Col xs={24} sm={16} md={18}>
                                        <Form.Item
                                            name={event}
                                            noStyle
                                        // initialValue={settings.eventChannels[event as NotificationEvent] || []} 
                                        >
                                            <Checkbox.Group>
                                                <Row gutter={[16, 8]}>
                                                    {allChannels.map(channel => (
                                                        <Col key={channel}>
                                                            <Checkbox value={channel}>
                                                                <Space>
                                                                    {channelMeta[channel].icon}
                                                                    {channelMeta[channel].label}
                                                                </Space>
                                                            </Checkbox>
                                                        </Col>
                                                    ))}
                                                </Row>
                                            </Checkbox.Group>
                                        </Form.Item>
                                    </Col>
                                </Row>
                            </List.Item>
                        )}
                    />

                    <Divider orientation="left" plain>
                        <Space><MailOutlined /> 邮件配置</Space>
                    </Divider>
                    <Form.Item
                        name="emailFromName"
                        label="邮件发件人名称"
                        tooltip="发送通知邮件时显示的发件人名称"
                    >
                        <Input placeholder="例如：API 网关通知" style={{ maxWidth: 300 }} />
                    </Form.Item>
                    <Text type="secondary">
                        邮件服务器(SMTP)的详细配置请在 <a href="/config/system">系统设置</a> 中完成。
                    </Text>

                    <Divider orientation="left" plain>
                        <Space><BellOutlined /> Webhook 配置</Space>
                    </Divider>
                    <Form.Item
                        name="webhookUrl"
                        label="Webhook URL"
                        tooltip="当启用 Webhook 通知时，事件数据将 POST 到此 URL"
                    >
                        <Input placeholder="https://your-service.com/webhook-endpoint" />
                    </Form.Item>

                    {/* 短信配置等其他渠道配置可以类似地添加在这里 */}
                    {/* 例如：
                    <Divider orientation="left" plain>
                        <Space><MessageOutlined /> 短信配置</Space>
                    </Divider>
                    <Form.Item name="smsProvider" label="短信服务商">
                        <Select placeholder="选择服务商" style={{ maxWidth: 200 }}>
                            <Option value="aliyun">阿里云</Option>
                            <Option value="tencent">腾讯云</Option>
                        </Select>
                    </Form.Item>
                    ... 其他短信配置项
                    */}
                </Form>
            </Card>
        </div>
    );
};

export default NotificationSettingsPage; 