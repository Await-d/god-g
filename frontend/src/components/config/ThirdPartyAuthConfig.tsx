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
    Col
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
    SettingOutlined
} from '@ant-design/icons';

const { Option } = Select;
const { Title, Text, Paragraph } = Typography;
const { TabPane } = Tabs;
const { Panel } = Collapse;

export interface AuthProvider {
    id: string;
    type: string;
    name: string;
    enabled: boolean;
    clientId: string;
    clientSecret: string;
    redirectUri: string;
    scope: string[];
    iconUrl?: string;
    color?: string;
    order: number;
    autoRegister: boolean;
    defaultRole: string;
    config: Record<string, any>;
}

export interface ThirdPartyAuthConfigProps {
    value?: AuthProvider[];
    onChange?: (providers: AuthProvider[]) => void;
    readOnly?: boolean;
}

const defaultProviders: AuthProvider[] = [
    {
        id: 'github',
        type: 'github',
        name: 'GitHub',
        enabled: false,
        clientId: '',
        clientSecret: '',
        redirectUri: '',
        scope: ['user:email', 'read:user'],
        order: 0,
        autoRegister: true,
        defaultRole: 'user',
        config: {}
    },
    {
        id: 'google',
        type: 'google',
        name: 'Google',
        enabled: false,
        clientId: '',
        clientSecret: '',
        redirectUri: '',
        scope: ['email', 'profile'],
        order: 1,
        autoRegister: true,
        defaultRole: 'user',
        config: {}
    },
    {
        id: 'wechat',
        type: 'wechat',
        name: '微信',
        enabled: false,
        clientId: '',
        clientSecret: '',
        redirectUri: '',
        scope: ['snsapi_login'],
        order: 2,
        autoRegister: true,
        defaultRole: 'user',
        config: {}
    },
    {
        id: 'qq',
        type: 'qq',
        name: 'QQ',
        enabled: false,
        clientId: '',
        clientSecret: '',
        redirectUri: '',
        scope: ['get_user_info'],
        order: 3,
        autoRegister: true,
        defaultRole: 'user',
        config: {}
    }
];

const providerIcons: Record<string, React.ReactNode> = {
    github: <GithubOutlined />,
    google: <GoogleOutlined />,
    wechat: <WechatOutlined />,
    qq: <QqOutlined />,
    facebook: <FacebookOutlined />,
    twitter: <TwitterOutlined />,
    linkedin: <LinkedinOutlined />
};

const providerColors: Record<string, string> = {
    github: '#24292e',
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
    const [providers, setProviders] = useState<AuthProvider[]>(value || defaultProviders);
    const [activeKey, setActiveKey] = useState<string | null>(null);
    const [editForm] = Form.useForm();
    const prevValueRef = useRef<AuthProvider[] | undefined>();

    useEffect(() => {
        // 通过深度比较避免不必要的状态更新
        if (value && JSON.stringify(value) !== JSON.stringify(prevValueRef.current)) {
            setProviders(value);
            prevValueRef.current = value;
        }
    }, [value]);

    const handleProviderChange = (provider: AuthProvider) => {
        const newProviders = providers.map(p =>
            p.id === provider.id ? provider : p
        );
        setProviders(newProviders);

        // 避免因为小的状态变化而导致无限循环
        if (JSON.stringify(newProviders) !== JSON.stringify(value)) {
            onChange?.(newProviders);
        }
    };

    const handleToggleProvider = (id: string, enabled: boolean) => {
        const newProviders = providers.map(provider =>
            provider.id === id ? { ...provider, enabled } : provider
        );
        setProviders(newProviders);
        onChange?.(newProviders);
    };

    const handleEditProvider = (id: string) => {
        const provider = providers.find(p => p.id === id);
        if (provider) {
            editForm.setFieldsValue(provider);
            setActiveKey(id);
        }
    };

    const handleCancelEdit = () => {
        setActiveKey(null);
        editForm.resetFields();
    };

    const handleSaveProvider = async () => {
        try {
            const values = await editForm.validateFields();
            const updatedProvider = { ...values };

            handleProviderChange(updatedProvider);
            setActiveKey(null);
            editForm.resetFields();
        } catch (error) {
            console.error('验证失败:', error);
        }
    };

    const renderProviderItem = (provider: AuthProvider) => {
        const icon = providerIcons[provider.type] || <SettingOutlined />;
        const color = providerColors[provider.type] || '#1890ff';

        return (
            <List.Item
                actions={readOnly ? [] : [
                    <Switch
                        checked={provider.enabled}
                        onChange={(checked) => handleToggleProvider(provider.id, checked)}
                        checkedChildren={<UnlockOutlined />}
                        unCheckedChildren={<LockOutlined />}
                    />,
                    <Button
                        type="text"
                        icon={<EditOutlined />}
                        onClick={() => handleEditProvider(provider.id)}
                    />
                ]}
            >
                <List.Item.Meta
                    avatar={
                        <Avatar
                            icon={icon}
                            style={{
                                backgroundColor: provider.enabled ? color : '#d9d9d9',
                                fontSize: 20
                            }}
                        />
                    }
                    title={
                        <Space>
                            <span>{provider.name}</span>
                            {provider.enabled ? (
                                <Tag color="success">已启用</Tag>
                            ) : (
                                <Tag color="default">未启用</Tag>
                            )}
                        </Space>
                    }
                    description={
                        <Space direction="vertical" style={{ width: '100%' }}>
                            {provider.clientId ? (
                                <Text type="secondary" ellipsis style={{ maxWidth: 400 }}>
                                    Client ID: {provider.clientId}
                                </Text>
                            ) : (
                                <Text type="secondary">未配置</Text>
                            )}
                            <Space>
                                {provider.scope.map(item => (
                                    <Tag key={item} color="blue">{item}</Tag>
                                ))}
                            </Space>
                        </Space>
                    }
                />
            </List.Item>
        );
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

            <List
                itemLayout="horizontal"
                dataSource={providers}
                renderItem={renderProviderItem}
            />

            <Collapse
                activeKey={activeKey || undefined}
                onChange={(key) => setActiveKey(Array.isArray(key) ? key[0] : key)}
                style={{ marginTop: 16 }}
            >
                {providers.map(provider => (
                    <Panel
                        key={provider.id}
                        header={`${provider.name} 详细配置`}
                        forceRender
                    >
                        <Form
                            form={editForm}
                            layout="vertical"
                            disabled={readOnly}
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
                                        <Input placeholder="如: GitHub, Google等" />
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
                            >
                                <Select mode="tags" placeholder="输入授权范围">
                                    {provider.type === 'github' && (
                                        <>
                                            <Option value="user:email">用户邮箱</Option>
                                            <Option value="read:user">用户信息</Option>
                                            <Option value="user">完整用户信息</Option>
                                        </>
                                    )}
                                    {provider.type === 'google' && (
                                        <>
                                            <Option value="email">电子邮件</Option>
                                            <Option value="profile">用户资料</Option>
                                            <Option value="openid">OpenID</Option>
                                        </>
                                    )}
                                    {/* 其他提供商的特定选项 */}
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
                                    <Button type="primary" onClick={handleSaveProvider}>
                                        保存配置
                                    </Button>
                                    <Button onClick={handleCancelEdit}>
                                        取消
                                    </Button>
                                </Space>
                            </Form.Item>
                        </Form>
                    </Panel>
                ))}
            </Collapse>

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