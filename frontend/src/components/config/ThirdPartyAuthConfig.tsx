import React, { useState, useEffect, useRef } from 'react';
import {
    Card,
    Form,
    Input,
    Select,
    Switch,
    Button,
    Space,
    Typography,
    Tooltip,
    Divider,
    Alert,
    Tabs,
    List,
    Avatar,
    Tag,
    Collapse,
    Radio,
    Row,
    Col,
    message,
    Popconfirm
} from 'antd';
import {
    QuestionCircleOutlined,
    PlusOutlined,
    GithubOutlined,
    GoogleOutlined,
    WechatOutlined,
    QqOutlined,
    FacebookOutlined,
    TwitterOutlined,
    LinkedinOutlined,
    EditOutlined,
    DeleteOutlined,
    LockOutlined,
    UnlockOutlined,
    SettingOutlined,
    SaveOutlined,
    CloseOutlined,
    CheckOutlined,
    ReloadOutlined
} from '@ant-design/icons';
import authService from '@/services/authService';
import { AuthProvider } from '@/types/auth';

// Gitee图标组件
const GiteeIcon = () => (
    <svg viewBox="0 0 1024 1024" width="1em" height="1em" fill="currentColor">
        <path d="M512 12.672c-282.88 0-512 229.248-512 512 0 226.24 146.688 418.176 350.592 485.76 25.6 4.736 34.944-11.136 34.944-24.64 0-12.16-0.448-44.352-0.64-87.04-142.464 30.912-172.48-68.672-172.48-68.672-23.296-59.136-56.96-74.88-56.96-74.88-46.4-31.68 3.584-31.04 3.584-31.04 51.392 3.584 78.4 52.736 78.4 52.736 45.696 78.272 119.872 55.68 149.12 42.56 4.608-33.088 17.792-55.68 32.448-68.48-113.728-12.8-233.216-56.832-233.216-252.992 0-55.872 19.84-101.632 52.736-137.408-5.76-12.928-23.04-64.96 4.48-135.488 0 0 42.88-13.76 140.8 52.48 40.96-11.392 84.48-17.024 128-17.28 43.52 0.256 87.04 5.888 128 17.28 97.28-66.24 140.16-52.48 140.16-52.48 27.52 70.528 10.24 122.56 5.12 135.488 32.64 35.776 52.48 81.536 52.48 137.408 0 196.672-119.68 240-233.6 252.608 17.92 15.36 34.56 46.72 34.56 94.72 0 68.48-0.64 123.52-0.64 140.16 0 13.44 8.96 29.44 35.2 24.32C877.44 942.592 1024 750.784 1024 524.672c0-282.752-229.248-512-512-512" />
    </svg>
);

const { Option } = Select;
const { Title, Text, Paragraph } = Typography;
const { TabPane } = Tabs;
const { Panel } = Collapse;

export interface ThirdPartyAuthConfigProps {
    value?: AuthProvider[];
    onChange?: (providers: AuthProvider[]) => void;
    readOnly?: boolean;
}

const createDefaultProvider = (type: string, name: string): AuthProvider => ({
    id: type,
    type,
    name,
    enabled: false,
    clientId: '',
    clientSecret: '',
    redirectUri: `http://localhost:3000/auth/${type}/callback`,
    scope: [],
    order: 0,
    autoRegister: true,
    defaultRole: 'user',
    config: {}
});

const defaultProviders = [
    createDefaultProvider('github', 'GitHub'),
    createDefaultProvider('gitee', 'Gitee'),
    createDefaultProvider('google', 'Google'),
    createDefaultProvider('wechat', '微信'),
    createDefaultProvider('qq', 'QQ')
];

const providerIcons: Record<string, React.ReactNode> = {
    github: <GithubOutlined />,
    gitee: <GiteeIcon />,
    google: <GoogleOutlined />,
    wechat: <WechatOutlined />,
    qq: <QqOutlined />,
    facebook: <FacebookOutlined />,
    twitter: <TwitterOutlined />,
    linkedin: <LinkedinOutlined />
};

const providerColors: Record<string, string> = {
    github: '#24292e',
    gitee: '#C71D23',
    google: '#4285F4',
    wechat: '#07C160',
    qq: '#12B7F5',
    facebook: '#1877F2',
    twitter: '#1DA1F2',
    linkedin: '#0A66C2'
};

const ThirdPartyAuthConfig: React.FC<ThirdPartyAuthConfigProps> = ({
    value,
    onChange,
    readOnly = false
}) => {
    const [authProviders, setAuthProviders] = useState<AuthProvider[]>(value || defaultProviders);
    const [activeKey, setActiveKey] = useState<string | null>(null);
    const [editingProvider, setEditingProvider] = useState<string | null>(null);
    const [form] = Form.useForm();
    const prevValueRef = useRef<AuthProvider[] | undefined>();
    const [loading, setLoading] = useState<boolean>(true);
    const [saving, setSaving] = useState<boolean>(false);

    useEffect(() => {
        if (value && JSON.stringify(value) !== JSON.stringify(prevValueRef.current)) {
            setAuthProviders(value);
            prevValueRef.current = value;
        }
    }, [value]);

    // 组件挂载时自动加载数据
    useEffect(() => {
        loadAuthProviders();
    }, []);

    const loadAuthProviders = async () => {
        setLoading(true);
        try {
            const providers = await authService.getAuthProviders();
            setAuthProviders(providers);
            if (onChange) {
                onChange(providers);
            }
        } catch (error) {
            console.error('加载第三方认证配置失败:', error);
            message.error('加载第三方认证配置失败');
        } finally {
            setLoading(false);
        }
    };

    const handleSaveProviders = async () => {
        setSaving(true);
        try {
            const savedProviders = await authService.saveAuthProviders(authProviders);
            setAuthProviders(savedProviders);
            if (onChange) {
                onChange(savedProviders);
            }
            message.success('保存第三方认证配置成功');
        } catch (error) {
            console.error('保存第三方认证配置失败:', error);
            message.error('保存第三方认证配置失败');
        } finally {
            setSaving(false);
        }
    };

    const handleProviderChange = (provider: AuthProvider) => {
        const newProviders = authProviders.map(p =>
            p.id === provider.id ? provider : p
        );
        setAuthProviders(newProviders);

        if (JSON.stringify(newProviders) !== JSON.stringify(value)) {
            onChange?.(newProviders);
        }
    };

    const handleToggleProvider = async (id: string, enabled: boolean) => {
        try {
            let updatedProvider: AuthProvider | null;

            if (enabled) {
                updatedProvider = await authService.enableAuthProvider(id);
            } else {
                updatedProvider = await authService.disableAuthProvider(id);
            }

            if (updatedProvider) {
                const newProviders = authProviders.map(provider =>
                    provider.id === id ? updatedProvider! : provider
                );
                setAuthProviders(newProviders);
                onChange?.(newProviders);
            }
        } catch (error) {
            console.error(`${enabled ? '启用' : '禁用'}认证提供商失败:`, error);
            message.error(`${enabled ? '启用' : '禁用'}认证提供商失败`);
        }
    };

    const handleEditProvider = (id: string) => {
        const provider = authProviders.find(p => p.id === id);
        if (provider) {
            form.setFieldsValue(provider);
            setActiveKey(id);
            setEditingProvider(id);
        }
    };

    const handleCancelEdit = () => {
        setActiveKey(null);
        setEditingProvider(null);
        form.resetFields();
    };

    const handleSaveProvider = async () => {
        try {
            const values = await form.validateFields();
            const updatedProvider = { ...values };

            if (updatedProvider.id) {
                // 更新现有提供商
                const savedProvider = await authService.updateAuthProvider(updatedProvider.id, updatedProvider);
                if (savedProvider) {
                    handleProviderChange(savedProvider);
                    message.success('更新认证提供商成功');
                }
            } else {
                // 创建新提供商
                const savedProvider = await authService.createAuthProvider(updatedProvider);
                if (savedProvider) {
                    const newProviders = [...authProviders, savedProvider];
                    setAuthProviders(newProviders);
                    onChange?.(newProviders);
                    message.success('创建认证提供商成功');
                }
            }

            setActiveKey(null);
            setEditingProvider(null);
            form.resetFields();
        } catch (error) {
            console.error('保存认证提供商失败:', error);
            message.error('保存认证提供商失败，请检查输入');
        }
    };

    const handleAddProvider = () => {
        // 获取已存在的认证类型
        const existingTypes = new Set(authProviders.map(p => p.type));

        // 获取所有可用的认证类型
        const availableProviders = defaultProviders.filter(p => !existingTypes.has(p.type));

        if (availableProviders.length > 0) {
            // 添加一个新的认证提供商
            const newProvider = { ...availableProviders[0], id: '' };  // 清空ID以表示新提供商
            form.setFieldsValue(newProvider);
            setActiveKey('new');
            setEditingProvider('new');
        } else {
            message.info('已添加所有支持的认证提供商');
        }
    };

    const handleDeleteProvider = async (id: string) => {
        try {
            const success = await authService.deleteAuthProvider(id);
            if (success) {
                const newProviders = authProviders.filter(p => p.id !== id);
                setAuthProviders(newProviders);
                onChange?.(newProviders);
                message.success('删除认证提供商成功');
            }
        } catch (error) {
            console.error('删除认证提供商失败:', error);
            message.error('删除认证提供商失败');
        }
    };

    // 构建折叠面板数据
    const getCollapseItems = () => {
        return authProviders.map(provider => {
            const icon = providerIcons[provider.type] || <SettingOutlined />;
            const color = providerColors[provider.type] || '#1890ff';
            const isEditing = editingProvider === provider.id;

            const statusTag = provider.enabled ? (
                <Tag color="success">已启用</Tag>
            ) : (
                <Tag color="default">未启用</Tag>
            );

            const editForm = (
                <Form
                    form={form}
                    layout="vertical"
                    initialValues={provider}
                    onFinish={handleSaveProvider}
                >
                    <Form.Item name="id" hidden>
                        <Input />
                    </Form.Item>

                    <Form.Item name="type" hidden>
                        <Input />
                    </Form.Item>

                    <Row gutter={16}>
                        <Col span={12}>
                            <Form.Item
                                name="name"
                                label="提供商名称"
                                rules={[{ required: true, message: '请输入名称' }]}
                            >
                                <Input prefix={icon} placeholder="如: GitHub, Google等" />
                            </Form.Item>
                        </Col>
                        <Col span={12}>
                            <Form.Item
                                name="enabled"
                                label="启用状态"
                                valuePropName="checked"
                            >
                                <Switch
                                    checkedChildren="启用"
                                    unCheckedChildren="停用"
                                />
                            </Form.Item>
                        </Col>
                    </Row>

                    <Form.Item
                        name="clientId"
                        label="Client ID"
                        rules={[{ required: true, message: '请输入Client ID' }]}
                        tooltip="在第三方认证服务提供商处获取的应用ID"
                    >
                        <Input placeholder="输入应用的Client ID" />
                    </Form.Item>

                    <Form.Item
                        name="clientSecret"
                        label="Client Secret"
                        rules={[{ required: true, message: '请输入Client Secret' }]}
                        tooltip="在第三方认证服务提供商处获取的应用密钥"
                    >
                        <Input.Password placeholder="输入应用的Client Secret" />
                    </Form.Item>

                    <Form.Item
                        name="redirectUri"
                        label="回调地址"
                        rules={[{ required: true, message: '请输入回调地址' }]}
                        tooltip="认证完成后的回调地址，需要与第三方认证服务提供商配置的一致"
                    >
                        <Input placeholder="如: https://yourdomain.com/auth/callback" />
                    </Form.Item>

                    <Form.Item
                        name="scope"
                        label="授权范围"
                        rules={[{ required: true, message: '请选择授权范围' }]}
                        tooltip="向第三方认证服务请求的权限范围"
                        initialValue={[]}
                    >
                        <Select mode="tags" placeholder="输入授权范围">
                            {/* 移除预设选项 */}
                        </Select>
                    </Form.Item>

                    <Divider orientation="left">注册设置</Divider>

                    <Form.Item
                        name="autoRegister"
                        label="自动注册"
                        valuePropName="checked"
                        tooltip="是否允许第三方登录用户首次登录时自动创建账号"
                    >
                        <Switch
                            checkedChildren="允许"
                            unCheckedChildren="禁止"
                        />
                    </Form.Item>

                    <Form.Item
                        name="defaultRole"
                        label="默认角色"
                        tooltip="自动注册用户的默认角色"
                    >
                        <Radio.Group>
                            <Radio value="guest">访客</Radio>
                            <Radio value="user">普通用户</Radio>
                            <Radio value="member">会员</Radio>
                        </Radio.Group>
                    </Form.Item>

                    <Form.Item>
                        <Space>
                            <Button type="primary" htmlType="submit">
                                保存配置
                            </Button>
                            <Button onClick={handleCancelEdit}>
                                取消
                            </Button>
                        </Space>
                    </Form.Item>
                </Form>
            );

            const viewMode = (
                <div style={{ position: 'relative' }}>
                    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                        <Space align="center" size="middle">
                            <Switch
                                checked={provider.enabled}
                                onChange={(checked) => handleToggleProvider(provider.id, checked)}
                            />
                            <Avatar
                                size="small"
                                icon={icon}
                                style={{
                                    backgroundColor: color,
                                    display: 'flex',
                                    justifyContent: 'center',
                                    alignItems: 'center'
                                }}
                            />
                            <Space direction="vertical" size={0}>
                                <Text strong>{provider.name}</Text>
                                <Text type="secondary" style={{ fontSize: 12 }}>
                                    {provider.clientId ? provider.clientId : '未配置'}
                                </Text>
                            </Space>
                        </Space>
                        <Space>
                            <Button
                                icon={<EditOutlined />}
                                type="link"
                                onClick={(e) => {
                                    e.stopPropagation();
                                    handleEditProvider(provider.id);
                                }}
                            >
                                编辑
                            </Button>
                            <Popconfirm
                                title="确定要删除此认证提供商吗？"
                                description="删除后将无法还原，用户将无法使用此方式登录"
                                onConfirm={(e) => {
                                    e?.stopPropagation();
                                    handleDeleteProvider(provider.id);
                                }}
                                onCancel={(e) => e?.stopPropagation()}
                                okText="确定"
                                cancelText="取消"
                            >
                                <Button
                                    icon={<DeleteOutlined />}
                                    type="link"
                                    danger
                                    onClick={(e) => e.stopPropagation()}
                                >
                                    删除
                                </Button>
                            </Popconfirm>
                        </Space>
                    </div>
                    {provider.clientId && provider.enabled && (
                        <div style={{ marginTop: 8 }}>
                            <Text type="secondary">重定向URL: </Text>
                            <Text code copyable>{provider.redirectUri}</Text>
                        </div>
                    )}
                </div>
            );

            return {
                key: provider.id,
                label: (
                    <Space align="center">
                        {statusTag}
                        <Avatar
                            size="small"
                            icon={icon}
                            style={{
                                backgroundColor: color,
                                display: 'flex',
                                justifyContent: 'center',
                                alignItems: 'center'
                            }}
                        />
                        <span>{provider.name}</span>
                    </Space>
                ),
                children: isEditing ? editForm : viewMode,
                forceRender: true
            };
        });
    };

    return (
        <Card variant="outlined">
            <Title level={5}>
                第三方认证配置
                <Tooltip title="配置第三方登录认证服务，如GitHub、Google等">
                    <QuestionCircleOutlined style={{ marginLeft: 8, color: '#1890ff' }} />
                </Tooltip>
            </Title>

            <Alert
                message="安全提示"
                description="请安全保管第三方认证的密钥信息，避免泄露。建议定期更新密钥，并配置适当的回调地址。"
                type="info"
                showIcon
                style={{ marginBottom: 16 }}
            />

            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 16 }}>
                <Space>
                    <Button
                        icon={<ReloadOutlined />}
                        onClick={loadAuthProviders}
                        loading={loading}
                    >
                        刷新
                    </Button>
                    <Button
                        type="primary"
                        icon={<SaveOutlined />}
                        onClick={handleSaveProviders}
                        loading={saving}
                    >
                        保存全部配置
                    </Button>
                </Space>
                <Button
                    type="dashed"
                    icon={<PlusOutlined />}
                    onClick={handleAddProvider}
                >
                    添加认证提供商
                </Button>
            </div>

            {/* 添加新提供商的表单 */}
            {editingProvider === 'new' && (
                <Card
                    title="添加新认证提供商"
                    extra={<Button type="link" icon={<CloseOutlined />} onClick={handleCancelEdit} />}
                    style={{ marginBottom: 16 }}
                >
                    <Form
                        form={form}
                        layout="vertical"
                        onFinish={handleSaveProvider}
                    >
                        <Form.Item name="id" hidden initialValue="">
                            <Input />
                        </Form.Item>

                        <Row gutter={16}>
                            <Col span={12}>
                                <Form.Item
                                    name="type"
                                    label="认证类型"
                                    rules={[{ required: true, message: '请选择认证类型' }]}
                                >
                                    <Select placeholder="选择认证类型">
                                        {defaultProviders.map(p => (
                                            <Option key={p.type} value={p.type}>
                                                <Space>
                                                    {providerIcons[p.type]}
                                                    <span>{p.name}</span>
                                                </Space>
                                            </Option>
                                        ))}
                                    </Select>
                                </Form.Item>
                            </Col>
                            <Col span={12}>
                                <Form.Item
                                    name="name"
                                    label="提供商名称"
                                    rules={[{ required: true, message: '请输入名称' }]}
                                >
                                    <Input placeholder="如: GitHub, Google等" />
                                </Form.Item>
                            </Col>
                        </Row>

                        <Row gutter={16}>
                            <Col span={12}>
                                <Form.Item
                                    name="clientId"
                                    label="Client ID"
                                    rules={[{ required: true, message: '请输入Client ID' }]}
                                    tooltip="在第三方认证服务提供商处获取的应用ID"
                                >
                                    <Input placeholder="输入应用的Client ID" />
                                </Form.Item>
                            </Col>
                            <Col span={12}>
                                <Form.Item
                                    name="clientSecret"
                                    label="Client Secret"
                                    rules={[{ required: true, message: '请输入Client Secret' }]}
                                    tooltip="在第三方认证服务提供商处获取的应用密钥"
                                >
                                    <Input.Password placeholder="输入应用的Client Secret" />
                                </Form.Item>
                            </Col>
                        </Row>

                        <Form.Item
                            name="redirectUri"
                            label="回调地址"
                            rules={[{ required: true, message: '请输入回调地址' }]}
                            tooltip="认证完成后的回调地址，需要与第三方认证服务提供商配置的一致"
                        >
                            <Input placeholder="如: https://yourdomain.com/auth/callback" />
                        </Form.Item>

                        <Form.Item
                            name="scope"
                            label="授权范围"
                            rules={[{ required: true, message: '请选择授权范围' }]}
                            tooltip="向第三方认证服务请求的权限范围"
                            initialValue={[]}
                        >
                            <Select mode="tags" placeholder="输入授权范围">
                                {/* 移除预设选项 */}
                            </Select>
                        </Form.Item>

                        <Row gutter={16}>
                            <Col span={12}>
                                <Form.Item
                                    name="enabled"
                                    label="启用状态"
                                    valuePropName="checked"
                                    initialValue={false}
                                >
                                    <Switch
                                        checkedChildren="启用"
                                        unCheckedChildren="停用"
                                    />
                                </Form.Item>
                            </Col>
                            <Col span={12}>
                                <Form.Item
                                    name="autoRegister"
                                    label="自动注册"
                                    valuePropName="checked"
                                    tooltip="是否允许第三方登录用户首次登录时自动创建账号"
                                    initialValue={true}
                                >
                                    <Switch
                                        checkedChildren="允许"
                                        unCheckedChildren="禁止"
                                    />
                                </Form.Item>
                            </Col>
                        </Row>

                        <Form.Item
                            name="defaultRole"
                            label="默认角色"
                            tooltip="自动注册用户的默认角色"
                            initialValue="user"
                        >
                            <Radio.Group>
                                <Radio value="guest">访客</Radio>
                                <Radio value="user">普通用户</Radio>
                                <Radio value="member">会员</Radio>
                            </Radio.Group>
                        </Form.Item>

                        <Form.Item
                            name="order"
                            label="显示顺序"
                            tooltip="控制前端显示顺序，数字越小越靠前"
                            initialValue={0}
                        >
                            <Input type="number" min={0} />
                        </Form.Item>

                        <Form.Item
                            name="config"
                            hidden
                            initialValue={{}}
                        >
                            <Input />
                        </Form.Item>

                        <Form.Item>
                            <Space>
                                <Button type="primary" htmlType="submit">
                                    创建提供商
                                </Button>
                                <Button onClick={handleCancelEdit}>
                                    取消
                                </Button>
                            </Space>
                        </Form.Item>
                    </Form>
                </Card>
            )}

            <Collapse
                activeKey={activeKey || undefined}
                onChange={(key) => setActiveKey(Array.isArray(key) ? key[0] : key)}
                style={{ marginTop: 16 }}
                items={getCollapseItems()}
            />

            <div style={{ marginTop: 16 }}>
                <Paragraph>
                    <Text type="secondary">
                        提示：第三方登录可以简化用户注册流程，提高用户体验和转化率。
                    </Text>
                </Paragraph>
            </div>
        </Card>
    );
};

export default ThirdPartyAuthConfig; 