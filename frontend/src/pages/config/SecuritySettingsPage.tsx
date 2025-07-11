import React, { useState, useEffect } from 'react';
import {
    Form, Input, Switch, Select, Button, Card, message,
    Typography, Row, Col, Space, Tooltip, Divider, List, InputNumber
} from 'antd';
import {
    SaveOutlined, ReloadOutlined, LockOutlined, SafetyOutlined,
    LoginOutlined, AuditOutlined, KeyOutlined, SecurityScanOutlined
} from '@ant-design/icons';

const { Title, Text } = Typography;
const { Option } = Select;

// 安全设置接口
interface SecuritySettings {
    // 密码策略
    passwordMinLength: number;           // 密码最小长度
    passwordRequireUppercase: boolean; // 是否要求包含大写字母
    passwordRequireLowercase: boolean; // 是否要求包含小写字母
    passwordRequireNumber: boolean;    // 是否要求包含数字
    passwordRequireSymbol: boolean;    // 是否要求包含特殊符号
    passwordExpirationDays: number;    // 密码有效期（天，0表示永不过期）
    passwordHistoryCount: number;      // 密码历史记录数量（防止重复使用旧密码）

    // 账户锁定策略
    accountLockoutThreshold: number;   // 登录失败次数阈值（0表示不锁定）
    accountLockoutDuration: number;    // 账户锁定时间（分钟）

    // 会话管理
    sessionTimeout: number;            // 会话超时时间（分钟，0表示浏览器关闭时失效）
    allowConcurrentSessions: boolean;  // 是否允许同一账户并发登录

    // 双因素认证 (2FA)
    enable2FA: boolean;                // 是否启用双因素认证
    allowed2FAMethods: ('email' | 'sms' | 'app')[]; // 允许的2FA方式

    // 访问控制
    strictReferrerPolicy: boolean;     // 是否启用严格的Referrer策略
    contentSecurityPolicy: string;     // Content Security Policy (CSP)
}

// 模拟API服务
const mockSecurityService = {
    getSecuritySettings: (): Promise<SecuritySettings> => {
        return Promise.resolve({
            passwordMinLength: 8,
            passwordRequireUppercase: true,
            passwordRequireLowercase: true,
            passwordRequireNumber: true,
            passwordRequireSymbol: false,
            passwordExpirationDays: 90,
            passwordHistoryCount: 3,
            accountLockoutThreshold: 5,
            accountLockoutDuration: 30,
            sessionTimeout: 60,
            allowConcurrentSessions: false,
            enable2FA: false,
            allowed2FAMethods: ['app'],
            strictReferrerPolicy: true,
            contentSecurityPolicy: "default-src 'self'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; img-src 'self' data:;"
        });
    },
    saveSecuritySettings: (settings: SecuritySettings): Promise<SecuritySettings> => {
        console.log('Saving Security Settings:', settings);
        return Promise.resolve(settings);
    }
};

// 安全设置页面组件
const SecuritySettingsPage: React.FC = () => {
    const [settings, setSettings] = useState<SecuritySettings | null>(null);
    const [loading, setLoading] = useState(false);
    const [saving, setSaving] = useState(false);
    const [form] = Form.useForm();

    // 加载设置数据
    const loadSettings = async () => {
        setLoading(true);
        try {
            const data = await mockSecurityService.getSecuritySettings();
            setSettings(data);
            form.setFieldsValue(data);
        } catch (error) {
            console.error('加载安全设置失败:', error);
            message.error('加载安全设置失败');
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
            setSaving(true);
            await mockSecurityService.saveSecuritySettings(values);
            setSettings(values);
            message.success('安全设置保存成功');
        } catch (error) {
            console.error('保存安全设置失败:', error);
            message.error('保存安全设置失败');
        } finally {
            setSaving(false);
        }
    };

    if (loading || !settings) {
        return <Card><Text>加载中...</Text></Card>;
    }

    return (
        <div className="security-settings-page">
            <div style={{ marginBottom: 16, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <Title level={4}>安全设置</Title>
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
                    initialValues={settings}
                >
                    <Divider orientation="left" plain>
                        <Space><LockOutlined /> 密码策略</Space>
                    </Divider>
                    <Row gutter={24}>
                        <Col xs={24} sm={12} md={8}>
                            <Form.Item
                                name="passwordMinLength"
                                label="最小密码长度"
                                rules={[{ required: true, message: '请输入最小长度' }]}
                            >
                                <InputNumber min={6} max={32} style={{ width: '100%' }} />
                            </Form.Item>
                        </Col>
                        <Col xs={24} sm={12} md={8}>
                            <Form.Item
                                name="passwordExpirationDays"
                                label="密码有效期 (天)"
                                tooltip="0 表示永不过期"
                                rules={[{ required: true, message: '请输入有效期' }]}
                            >
                                <InputNumber min={0} max={365} style={{ width: '100%' }} />
                            </Form.Item>
                        </Col>
                        <Col xs={24} sm={12} md={8}>
                            <Form.Item
                                name="passwordHistoryCount"
                                label="密码历史记录数"
                                tooltip="防止重复使用最近的 N 个密码"
                                rules={[{ required: true, message: '请输入历史记录数' }]}
                            >
                                <InputNumber min={0} max={10} style={{ width: '100%' }} />
                            </Form.Item>
                        </Col>
                    </Row>
                    <Form.Item label="密码复杂度要求">
                        <Row gutter={16}>
                            <Col xs={12} sm={6}>
                                <Form.Item name="passwordRequireUppercase" valuePropName="checked" noStyle>
                                    <Switch checkedChildren="大写字母" unCheckedChildren="大写字母" />
                                </Form.Item>
                            </Col>
                            <Col xs={12} sm={6}>
                                <Form.Item name="passwordRequireLowercase" valuePropName="checked" noStyle>
                                    <Switch checkedChildren="小写字母" unCheckedChildren="小写字母" />
                                </Form.Item>
                            </Col>
                            <Col xs={12} sm={6}>
                                <Form.Item name="passwordRequireNumber" valuePropName="checked" noStyle>
                                    <Switch checkedChildren="数字" unCheckedChildren="数字" />
                                </Form.Item>
                            </Col>
                            <Col xs={12} sm={6}>
                                <Form.Item name="passwordRequireSymbol" valuePropName="checked" noStyle>
                                    <Switch checkedChildren="特殊符号" unCheckedChildren="特殊符号" />
                                </Form.Item>
                            </Col>
                        </Row>
                    </Form.Item>

                    <Divider orientation="left" plain>
                        <Space><LoginOutlined /> 账户锁定策略</Space>
                    </Divider>
                    <Row gutter={24}>
                        <Col xs={24} md={12}>
                            <Form.Item
                                name="accountLockoutThreshold"
                                label="登录失败次数阈值"
                                tooltip="连续失败多少次后锁定账户，0 表示不锁定"
                                rules={[{ required: true, message: '请输入阈值' }]}
                            >
                                <InputNumber min={0} max={20} style={{ width: '100%' }} />
                            </Form.Item>
                        </Col>
                        <Col xs={24} md={12}>
                            <Form.Item
                                name="accountLockoutDuration"
                                label="账户锁定时间 (分钟)"
                                rules={[{ required: settings?.accountLockoutThreshold !== 0, message: '请输入锁定时间' }]}
                                dependencies={['accountLockoutThreshold']}
                            >
                                <InputNumber min={1} max={1440} style={{ width: '100%' }} />
                            </Form.Item>
                        </Col>
                    </Row>

                    <Divider orientation="left" plain>
                        <Space><AuditOutlined /> 会话管理</Space>
                    </Divider>
                    <Row gutter={24}>
                        <Col xs={24} md={12}>
                            <Form.Item
                                name="sessionTimeout"
                                label="会话超时时间 (分钟)"
                                tooltip="用户不活动多少分钟后自动登出，0 表示浏览器关闭时失效"
                                rules={[{ required: true, message: '请输入超时时间' }]}
                            >
                                <InputNumber min={0} max={1440} style={{ width: '100%' }} />
                            </Form.Item>
                        </Col>
                        <Col xs={24} md={12}>
                            <Form.Item
                                name="allowConcurrentSessions"
                                label="允许同一账户并发登录"
                                valuePropName="checked"
                                tooltip="是否允许多个设备或浏览器同时登录同一账户"
                            >
                                <Switch />
                            </Form.Item>
                        </Col>
                    </Row>

                    <Divider orientation="left" plain>
                        <Space><KeyOutlined /> 双因素认证 (2FA)</Space>
                    </Divider>
                    <Row gutter={24}>
                        <Col xs={24} md={12}>
                            <Form.Item
                                name="enable2FA"
                                label="启用双因素认证"
                                valuePropName="checked"
                                tooltip="登录时需要额外的验证步骤"
                            >
                                <Switch />
                            </Form.Item>
                        </Col>
                        <Col xs={24} md={12}>
                            <Form.Item
                                name="allowed2FAMethods"
                                label="允许的2FA方式"
                                rules={[{ required: settings?.enable2FA, message: '请选择至少一种方式' }]}
                                dependencies={['enable2FA']}
                            >
                                <Select mode="multiple" placeholder="选择2FA方式">
                                    <Option value="email">邮件验证码</Option>
                                    <Option value="sms">短信验证码</Option>
                                    <Option value="app">认证器应用 (TOTP)</Option>
                                </Select>
                            </Form.Item>
                        </Col>
                    </Row>

                    <Divider orientation="left" plain>
                        <Space><SecurityScanOutlined /> Web 安全</Space>
                    </Divider>
                    <Form.Item
                        name="strictReferrerPolicy"
                        label="启用严格的Referrer策略"
                        valuePropName="checked"
                        tooltip="控制浏览器在请求中发送 Referer 头部信息，增强隐私和安全"
                    >
                        <Switch />
                    </Form.Item>
                    <Form.Item
                        name="contentSecurityPolicy"
                        label="Content Security Policy (CSP)"
                        tooltip="定义允许浏览器加载资源的策略，防止XSS等攻击。请谨慎修改。"
                    >
                        <Input.TextArea
                            rows={4}
                            placeholder="例如: default-src 'self'; ..."
                        />
                    </Form.Item>
                </Form>
            </Card>
        </div>
    );
};

export default SecuritySettingsPage; 