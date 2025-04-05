import React, { useState, useEffect } from 'react';
import {
    Form, Input, Switch, Select, Button, Card, message,
    Typography, Row, Col, Space, Tooltip, Divider, Upload,
    Alert, InputNumber
} from 'antd';
import {
    SaveOutlined, ReloadOutlined, SettingOutlined, GlobalOutlined,
    UploadOutlined, InfoCircleOutlined, MailOutlined
} from '@ant-design/icons';
import type { UploadProps } from 'antd';

const { Title, Text } = Typography;
const { Option } = Select;

// 系统设置接口
interface SystemSettings {
    siteName: string;               // 网站名称
    siteLogo: string;               // 网站Logo URL
    favicon: string;                // 网站Favicon URL
    defaultLanguage: string;        // 默认语言
    enablePublicRegistration: boolean; // 是否允许公开注册
    defaultUserRole: string;        // 新注册用户的默认角色
    requireEmailVerification: boolean; // 是否需要邮箱验证
    supportEmail: string;           // 技术支持邮箱
    smtpHost?: string;              // SMTP 服务器地址
    smtpPort?: number;              // SMTP 端口
    smtpUser?: string;              // SMTP 用户名
    smtpPassword?: string;          // SMTP 密码
    smtpUseTLS?: boolean;           // SMTP 是否使用TLS
}

// 模拟API服务
const mockSystemService = {
    getSystemSettings: (): Promise<SystemSettings> => {
        return Promise.resolve({
            siteName: 'API 网关管理系统',
            siteLogo: '/logo.png', // 假设有一个默认 logo
            favicon: '/favicon.ico',
            defaultLanguage: 'zh-CN',
            enablePublicRegistration: true,
            defaultUserRole: 'user',
            requireEmailVerification: false,
            supportEmail: 'support@example.com',
            smtpHost: 'smtp.example.com',
            smtpPort: 587,
            smtpUser: 'noreply@example.com',
            smtpPassword: 'your_smtp_password',
            smtpUseTLS: true
        });
    },
    saveSystemSettings: (settings: SystemSettings): Promise<SystemSettings> => {
        console.log('Saving System Settings:', settings);
        // 模拟文件上传处理，实际应该返回后端处理后的URL
        if (settings.siteLogo && settings.siteLogo.startsWith('data:')) {
            settings.siteLogo = '/uploaded_logo.png';
        }
        if (settings.favicon && settings.favicon.startsWith('data:')) {
            settings.favicon = '/uploaded_favicon.ico';
        }
        return Promise.resolve(settings);
    }
};

// 系统设置页面组件
const SystemSettingsPage: React.FC = () => {
    const [settings, setSettings] = useState<SystemSettings | null>(null);
    const [loading, setLoading] = useState(false);
    const [saving, setSaving] = useState(false);
    const [form] = Form.useForm();
    const [logoFileList, setLogoFileList] = useState<any[]>([]);
    const [faviconFileList, setFaviconFileList] = useState<any[]>([]);

    // 加载设置数据
    const loadSettings = async () => {
        setLoading(true);
        try {
            const data = await mockSystemService.getSystemSettings();
            setSettings(data);
            form.setFieldsValue(data);
            // 初始化文件列表，用于Upload组件显示
            if (data.siteLogo) {
                setLogoFileList([{
                    uid: '-1',
                    name: 'logo.png',
                    status: 'done',
                    url: data.siteLogo,
                }]);
            }
            if (data.favicon) {
                setFaviconFileList([{
                    uid: '-1',
                    name: 'favicon.ico',
                    status: 'done',
                    url: data.favicon,
                }]);
            }
        } catch (error) {
            console.error('加载系统设置失败:', error);
            message.error('加载系统设置失败');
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
            const newSettings: SystemSettings = {
                ...settings, // 保留旧设置，因为表单可能不包含所有字段
                ...values,
                // 处理文件上传结果，如果用户上传了新文件
                siteLogo: logoFileList.length > 0 && logoFileList[0].originFileObj
                    ? await getBase64(logoFileList[0].originFileObj) // 模拟上传，实际应发送文件并获取URL
                    : settings?.siteLogo || '',
                favicon: faviconFileList.length > 0 && faviconFileList[0].originFileObj
                    ? await getBase64(faviconFileList[0].originFileObj)
                    : settings?.favicon || ''
            };

            setSaving(true);
            const savedData = await mockSystemService.saveSystemSettings(newSettings);
            // 更新状态和表单，特别是可能已更改的 logo/favicon URL
            setSettings(savedData);
            form.setFieldsValue(savedData);
            if (savedData.siteLogo) {
                setLogoFileList([{
                    uid: '-1',
                    name: 'logo.png',
                    status: 'done',
                    url: savedData.siteLogo,
                }]);
            }
            if (savedData.favicon) {
                setFaviconFileList([{
                    uid: '-1',
                    name: 'favicon.ico',
                    status: 'done',
                    url: savedData.favicon,
                }]);
            }
            message.success('系统设置保存成功');
        } catch (error) {
            console.error('保存系统设置失败:', error);
            message.error('保存系统设置失败');
        } finally {
            setSaving(false);
        }
    };

    // 将文件转为 Base64，用于模拟上传和预览
    const getBase64 = (file: File): Promise<string> =>
        new Promise((resolve, reject) => {
            const reader = new FileReader();
            reader.readAsDataURL(file);
            reader.onload = () => resolve(reader.result as string);
            reader.onerror = error => reject(error);
        });

    // Logo 上传配置
    const logoUploadProps: UploadProps = {
        listType: "picture",
        maxCount: 1,
        fileList: logoFileList,
        beforeUpload: file => {
            const isImage = file.type.startsWith('image/');
            if (!isImage) {
                message.error('只能上传图片文件!');
            }
            const isLt2M = file.size / 1024 / 1024 < 2;
            if (!isLt2M) {
                message.error('图片大小不能超过 2MB!');
            }
            // 更新文件列表状态
            if (isImage && isLt2M) {
                setLogoFileList([file]);
            }
            return false; // 阻止自动上传，在保存时手动处理
        },
        onChange: ({ fileList }) => {
            // 如果用户删除了文件，则清空
            setLogoFileList(fileList.length > 0 ? [fileList[fileList.length - 1]] : []);
        },
        onRemove: () => {
            setLogoFileList([]);
            return true;
        }
    };

    // Favicon 上传配置
    const faviconUploadProps: UploadProps = {
        maxCount: 1,
        fileList: faviconFileList,
        accept: '.ico,.png,.jpg,.jpeg,.svg',
        beforeUpload: file => {
            const isIco = file.type === 'image/x-icon' || file.type.startsWith('image/');
            if (!isIco) {
                message.error('只能上传 .ico 或图片文件!');
            }
            const isLt1M = file.size / 1024 / 1024 < 1;
            if (!isLt1M) {
                message.error('文件大小不能超过 1MB!');
            }
            if (isIco && isLt1M) {
                setFaviconFileList([file]);
            }
            return false;
        },
        onChange: ({ fileList }) => {
            setFaviconFileList(fileList.length > 0 ? [fileList[fileList.length - 1]] : []);
        },
        onRemove: () => {
            setFaviconFileList([]);
            return true;
        }
    };

    if (loading || !settings) {
        return <Card><Text>加载中...</Text></Card>;
    }

    return (
        <div className="system-settings-page">
            <div style={{ marginBottom: 16, display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <Title level={4}>系统设置</Title>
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
                        <Space><SettingOutlined /> 站点信息</Space>
                    </Divider>
                    <Row gutter={24}>
                        <Col xs={24} md={12}>
                            <Form.Item
                                name="siteName"
                                label="网站名称"
                                rules={[{ required: true, message: '请输入网站名称' }]}
                            >
                                <Input />
                            </Form.Item>
                        </Col>
                        <Col xs={24} md={12}>
                            <Form.Item
                                name="supportEmail"
                                label="技术支持邮箱"
                                rules={[{ type: 'email', message: '请输入有效的邮箱地址' }]}
                            >
                                <Input prefix={<MailOutlined />} />
                            </Form.Item>
                        </Col>
                    </Row>
                    <Row gutter={24}>
                        <Col xs={24} md={12}>
                            <Form.Item
                                label="网站Logo"
                                tooltip="建议尺寸 200x50 px, 不超过 2MB"
                            >
                                <Upload {...logoUploadProps}>
                                    <Button icon={<UploadOutlined />}>点击上传</Button>
                                </Upload>
                            </Form.Item>
                        </Col>
                        <Col xs={24} md={12}>
                            <Form.Item
                                label="网站Favicon"
                                tooltip="浏览器标签页图标, .ico 格式最佳, 不超过 1MB"
                            >
                                <Upload {...faviconUploadProps}>
                                    <Button icon={<UploadOutlined />}>点击上传</Button>
                                </Upload>
                            </Form.Item>
                        </Col>
                    </Row>

                    <Divider orientation="left" plain>
                        <Space><GlobalOutlined /> 用户与注册</Space>
                    </Divider>
                    <Row gutter={24}>
                        <Col xs={24} sm={12} md={8}>
                            <Form.Item
                                name="enablePublicRegistration"
                                label="允许公开注册"
                                valuePropName="checked"
                            >
                                <Switch />
                            </Form.Item>
                        </Col>
                        <Col xs={24} sm={12} md={8}>
                            <Form.Item
                                name="requireEmailVerification"
                                label="新用户需要邮箱验证"
                                valuePropName="checked"
                                tooltip="注册后需点击邮件链接激活账户"
                            >
                                <Switch />
                            </Form.Item>
                        </Col>
                        <Col xs={24} md={8}>
                            <Form.Item
                                name="defaultUserRole"
                                label="新用户默认角色"
                                rules={[{ required: true, message: '请选择默认角色' }]}
                            >
                                <Select placeholder="选择角色">
                                    {/* 实际项目中应从 UserRole 枚举或后端获取 */}
                                    <Option value="user">普通用户</Option>
                                    <Option value="guest">访客</Option>
                                </Select>
                            </Form.Item>
                        </Col>
                    </Row>
                    <Form.Item
                        name="defaultLanguage"
                        label="默认语言"
                        rules={[{ required: true, message: '请选择默认语言' }]}
                    >
                        <Select style={{ maxWidth: 200 }}>
                            <Option value="zh-CN">简体中文</Option>
                            <Option value="en-US">English</Option>
                            {/* 可以添加更多语言选项 */}
                        </Select>
                    </Form.Item>

                    <Divider orientation="left" plain>
                        <Space><MailOutlined /> 邮件服务 (SMTP)</Space>
                    </Divider>
                    <Alert
                        message="配置邮件服务后，系统才能发送注册验证、密码重置等邮件。"
                        type="info"
                        showIcon
                        style={{ marginBottom: 16 }}
                    />
                    <Row gutter={24}>
                        <Col xs={24} md={12}>
                            <Form.Item
                                name="smtpHost"
                                label="SMTP 服务器地址"
                            >
                                <Input placeholder="例如：smtp.exmail.qq.com" />
                            </Form.Item>
                        </Col>
                        <Col xs={12} md={6}>
                            <Form.Item
                                name="smtpPort"
                                label="SMTP 端口"
                            >
                                <InputNumber style={{ width: '100%' }} placeholder="例如：465 或 587" />
                            </Form.Item>
                        </Col>
                        <Col xs={12} md={6}>
                            <Form.Item
                                name="smtpUseTLS"
                                label="使用 TLS/SSL"
                                valuePropName="checked"
                            >
                                <Switch checkedChildren="是" unCheckedChildren="否" />
                            </Form.Item>
                        </Col>
                    </Row>
                    <Row gutter={24}>
                        <Col xs={24} md={12}>
                            <Form.Item
                                name="smtpUser"
                                label="SMTP 用户名"
                                tooltip="通常是您的邮箱地址"
                            >
                                <Input placeholder="例如：service@yourdomain.com" />
                            </Form.Item>
                        </Col>
                        <Col xs={24} md={12}>
                            <Form.Item
                                name="smtpPassword"
                                label="SMTP 密码/授权码"
                                tooltip="通常不是邮箱登录密码，而是邮箱服务商提供的授权码"
                            >
                                <Input.Password placeholder="请输入密码或授权码" />
                            </Form.Item>
                        </Col>
                    </Row>
                </Form>
            </Card>
        </div>
    );
};

export default SystemSettingsPage; 