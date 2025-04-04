import React, { useState, useEffect } from 'react';
import {
    Typography,
    Button,
    Table,
    Space,
    Tag,
    Modal,
    Form,
    Input,
    Select,
    DatePicker,
    InputNumber,
    Tabs,
    Badge,
    Tooltip,
    message,
    Spin
} from 'antd';
import {
    PlusOutlined,
    EditOutlined,
    DeleteOutlined,
    KeyOutlined,
    EyeOutlined,
    HistoryOutlined,
    StopOutlined
} from '@ant-design/icons';
import dayjs from 'dayjs';
import accessControlService, { ApiToken, CreateTokenData, TokenPermission, UpdateTokenData } from '../services/accessControlService';

const { Title } = Typography;
const { Option } = Select;
const { TabPane } = Tabs;
const { RangePicker } = DatePicker;

const AccessControl: React.FC = () => {
    const [visible, setVisible] = useState(false);
    const [form] = Form.useForm();
    const [activeTab, setActiveTab] = useState('tokens');
    const [loading, setLoading] = useState(false);
    const [tokens, setTokens] = useState<ApiToken[]>([]);
    const [currentToken, setCurrentToken] = useState<ApiToken | null>(null);
    const [permissionsVisible, setPermissionsVisible] = useState(false);
    const [permissions, setPermissions] = useState<TokenPermission[]>([]);
    const [availableRoutes, setAvailableRoutes] = useState<{ id: string, name: string, path: string, method: string }[]>([]);
    const [selectedRoutes, setSelectedRoutes] = useState<string[]>([]);
    const [usageVisible, setUsageVisible] = useState(false);
    const [tokenUsage, setTokenUsage] = useState<{ date: string, requests: number }[]>([]);
    const [usageLoading, setUsageLoading] = useState(false);
    const [editMode, setEditMode] = useState(false);

    // 加载令牌列表
    const loadTokens = async () => {
        setLoading(true);
        try {
            const response = await accessControlService.getTokens();
            if (response) {
                setTokens(response.items || []);
            } else {
                message.error('加载令牌数据失败');
            }
        } catch (error) {
            console.error('加载令牌数据失败', error);
            message.error('加载令牌数据失败');
        } finally {
            setLoading(false);
        }
    };

    // 加载路由列表（用于权限分配）
    const loadAvailableRoutes = async () => {
        try {
            const routes = await accessControlService.getAvailableRoutes();
            if (routes) {
                setAvailableRoutes(routes);
            } else {
                message.error('加载可用路由失败');
            }
        } catch (error) {
            console.error('加载可用路由失败', error);
            message.error('加载可用路由失败');
        }
    };

    // 加载指定令牌的权限列表
    const loadTokenPermissions = async (tokenId: string) => {
        try {
            const perms = await accessControlService.getTokenPermissions(tokenId);
            if (perms) {
                setPermissions(perms);
                setSelectedRoutes(perms.map(p => p.routeId));
            } else {
                message.error('加载令牌权限失败');
            }
        } catch (error) {
            console.error('加载令牌权限失败', error);
            message.error('加载令牌权限失败');
        }
    };

    // 加载令牌使用记录
    const loadTokenUsage = async (tokenId: string, startDate?: string, endDate?: string) => {
        setUsageLoading(true);
        try {
            const usage = await accessControlService.getTokenUsage(tokenId, startDate, endDate);
            if (usage) {
                setTokenUsage(usage);
            } else {
                message.error('加载令牌使用记录失败');
            }
        } catch (error) {
            console.error('加载令牌使用记录失败', error);
            message.error('加载令牌使用记录失败');
        } finally {
            setUsageLoading(false);
        }
    };

    // 初始加载
    useEffect(() => {
        loadTokens();
    }, []);

    const columns = [
        {
            title: '令牌名称',
            dataIndex: 'name',
            key: 'name',
        },
        {
            title: 'API令牌',
            dataIndex: 'token',
            key: 'token',
            render: (token: string) => (
                <Tooltip title={token}>
                    <span>{token.substring(0, 20)}...</span>
                </Tooltip>
            ),
        },
        {
            title: '过期时间',
            dataIndex: 'expiresAt',
            key: 'expiresAt',
            render: (date: string) => new Date(date).toLocaleDateString('zh-CN'),
        },
        {
            title: '使用情况',
            key: 'usage',
            render: (_, record: ApiToken) => (
                <span>{record.currentRequestsToday} / {record.maxRequestsPerDay}</span>
            ),
        },
        {
            title: '状态',
            dataIndex: 'isActive',
            key: 'isActive',
            render: (isActive: boolean, record: ApiToken) => {
                let status = 'success';
                let text = '激活';

                if (!isActive) {
                    status = 'warning';
                    text = '已暂停';
                } else if (new Date(record.expiresAt) < new Date()) {
                    status = 'error';
                    text = '已过期';
                }

                return <Badge status={status as any} text={text} />;
            },
        },
        {
            title: '最后访问',
            dataIndex: 'lastUsedAt',
            key: 'lastUsedAt',
            render: (date: string) => date ? new Date(date).toLocaleString('zh-CN') : '从未使用',
        },
        {
            title: '操作',
            key: 'action',
            render: (_: any, record: ApiToken) => (
                <Space size="middle">
                    <Button type="text" icon={<EditOutlined />} title="编辑" onClick={() => handleEdit(record)} />
                    <Button type="text" icon={<DeleteOutlined />} title="删除" onClick={() => handleDelete(record.id)} />
                    {record.isActive ? (
                        <Button type="text" icon={<StopOutlined />} title="暂停" onClick={() => handleToggleActive(record.id, false)} />
                    ) : (
                        <Button type="text" icon={<KeyOutlined />} title="激活" onClick={() => handleToggleActive(record.id, true)} />
                    )}
                    <Button type="text" icon={<EyeOutlined />} title="查看权限" onClick={() => handleViewPermissions(record)} />
                    <Button type="text" icon={<HistoryOutlined />} title="访问记录" onClick={() => handleViewUsage(record.id)} />
                </Space>
            ),
        },
    ];

    // 处理添加新令牌
    const handleAdd = () => {
        setEditMode(false);
        setCurrentToken(null);
        form.resetFields();
        setVisible(true);
    };

    // 处理编辑令牌
    const handleEdit = (token: ApiToken) => {
        setEditMode(true);
        setCurrentToken(token);
        form.setFieldsValue({
            name: token.name,
            description: token.description || '',
            expiresAt: dayjs(token.expiresAt),
            maxRequestsPerDay: token.maxRequestsPerDay,
        });
        setVisible(true);
    };

    // 处理删除令牌
    const handleDelete = async (id: string) => {
        Modal.confirm({
            title: '确认删除',
            content: '确定要删除该API令牌吗？此操作不可恢复。',
            okText: '删除',
            okType: 'danger',
            cancelText: '取消',
            onOk: async () => {
                try {
                    const success = await accessControlService.deleteToken(id);
                    if (success) {
                        message.success('令牌删除成功');
                        loadTokens();
                    } else {
                        message.error('令牌删除失败');
                    }
                } catch (error) {
                    console.error('令牌删除失败', error);
                    message.error('令牌删除失败');
                }
            },
        });
    };

    // 处理激活/禁用令牌
    const handleToggleActive = async (id: string, activate: boolean) => {
        try {
            const updated = activate
                ? await accessControlService.activateToken(id)
                : await accessControlService.deactivateToken(id);

            if (updated) {
                message.success(`令牌${activate ? '激活' : '禁用'}成功`);
                loadTokens();
            } else {
                message.error(`令牌${activate ? '激活' : '禁用'}失败`);
            }
        } catch (error) {
            console.error(`令牌${activate ? '激活' : '禁用'}失败`, error);
            message.error(`令牌${activate ? '激活' : '禁用'}失败`);
        }
    };

    // 处理查看权限
    const handleViewPermissions = async (token: ApiToken) => {
        setCurrentToken(token);
        await Promise.all([
            loadTokenPermissions(token.id),
            loadAvailableRoutes()
        ]);
        setPermissionsVisible(true);
    };

    // 处理保存权限
    const handleSavePermissions = async () => {
        if (!currentToken) return;

        try {
            const success = await accessControlService.updateTokenPermissions(currentToken.id, selectedRoutes);
            if (success) {
                message.success('权限更新成功');
                setPermissionsVisible(false);
            } else {
                message.error('权限更新失败');
            }
        } catch (error) {
            console.error('权限更新失败', error);
            message.error('权限更新失败');
        }
    };

    // 处理查看使用记录
    const handleViewUsage = async (id: string) => {
        setCurrentToken(tokens.find(t => t.id === id) || null);
        await loadTokenUsage(id);
        setUsageVisible(true);
    };

    // 处理日期范围变化
    const handleDateRangeChange = async (dates: any, dateStrings: [string, string]) => {
        if (!currentToken) return;
        await loadTokenUsage(currentToken.id, dateStrings[0], dateStrings[1]);
    };

    // 处理表单提交
    const handleSubmit = () => {
        form.validateFields()
            .then(async values => {
                const tokenData = {
                    name: values.name,
                    description: values.description,
                    expiresAt: values.expiresAt.format('YYYY-MM-DD'),
                    maxRequestsPerDay: values.maxRequestsPerDay,
                    routePermissions: values.routePermissions || []
                };

                try {
                    if (editMode && currentToken) {
                        // 更新令牌
                        const updateData: UpdateTokenData = {
                            name: tokenData.name,
                            description: tokenData.description,
                            expiresAt: tokenData.expiresAt,
                            maxRequestsPerDay: tokenData.maxRequestsPerDay
                        };

                        const updated = await accessControlService.updateToken(currentToken.id, updateData);
                        if (updated) {
                            message.success('令牌更新成功');
                            loadTokens();
                        } else {
                            message.error('令牌更新失败');
                        }
                    } else {
                        // 创建新令牌
                        const createData: CreateTokenData = tokenData as CreateTokenData;

                        const created = await accessControlService.createToken(createData);
                        if (created) {
                            message.success('令牌创建成功');
                            Modal.success({
                                title: '令牌创建成功',
                                content: (
                                    <div>
                                        <p>请妥善保管您的API令牌，它只会显示一次！</p>
                                        <Input.TextArea
                                            value={created.token}
                                            rows={4}
                                            readOnly
                                        />
                                    </div>
                                ),
                            });
                            loadTokens();
                        } else {
                            message.error('令牌创建失败');
                        }
                    }
                } catch (error) {
                    console.error(`令牌${editMode ? '更新' : '创建'}失败`, error);
                    message.error(`令牌${editMode ? '更新' : '创建'}失败`);
                }

                setVisible(false);
                form.resetFields();
            })
            .catch(error => {
                console.error('表单验证失败', error);
            });
    };

    // 取消表单
    const handleCancel = () => {
        setVisible(false);
        form.resetFields();
    };

    return (
        <div>
            <Title level={2}>访问控制</Title>

            <Tabs activeKey={activeTab} onChange={setActiveTab}>
                <TabPane tab="API令牌" key="tokens">
                    <div style={{ marginBottom: 16 }}>
                        <Button type="primary" icon={<PlusOutlined />} onClick={handleAdd}>
                            创建令牌
                        </Button>
                    </div>
                    <Spin spinning={loading}>
                        <Table columns={columns} dataSource={tokens} rowKey="id" />
                    </Spin>
                </TabPane>
                <TabPane tab="权限配置" key="permissions">
                    <p>权限配置管理</p>
                </TabPane>
                <TabPane tab="访问限制" key="limits">
                    <p>访问限制规则</p>
                </TabPane>
            </Tabs>

            {/* 创建/编辑令牌对话框 */}
            <Modal
                title={editMode ? "编辑API令牌" : "创建API令牌"}
                open={visible}
                onOk={handleSubmit}
                onCancel={handleCancel}
                width={600}
            >
                <Form
                    form={form}
                    layout="vertical"
                >
                    <Form.Item
                        name="name"
                        label="令牌名称"
                        rules={[{ required: true, message: '请输入令牌名称!' }]}
                    >
                        <Input placeholder="例如：移动端应用令牌" />
                    </Form.Item>

                    <Form.Item
                        name="description"
                        label="描述"
                    >
                        <Input.TextArea rows={2} placeholder="为令牌添加描述信息" />
                    </Form.Item>

                    <Form.Item
                        name="expiresAt"
                        label="过期时间"
                        rules={[{ required: true, message: '请选择过期时间!' }]}
                    >
                        <DatePicker
                            placeholder="选择过期时间"
                            style={{ width: '100%' }}
                            disabledDate={(current) => current && current < dayjs().endOf('day')}
                        />
                    </Form.Item>

                    <Form.Item
                        name="maxRequestsPerDay"
                        label="每日最大请求数"
                        rules={[{ required: true, message: '请输入每日最大请求数!' }]}
                    >
                        <InputNumber min={1} placeholder="例如：10000" style={{ width: '100%' }} />
                    </Form.Item>

                    {!editMode && (
                        <Form.Item
                            name="routePermissions"
                            label="路由权限"
                        >
                            <Select
                                mode="multiple"
                                placeholder="选择可访问的API路由"
                                style={{ width: '100%' }}
                                optionFilterProp="children"
                                loading={loading}
                                onFocus={loadAvailableRoutes}
                            >
                                {availableRoutes.map(route => (
                                    <Option key={route.id} value={route.id}>
                                        {route.name} - {route.method} {route.path}
                                    </Option>
                                ))}
                            </Select>
                        </Form.Item>
                    )}
                </Form>
            </Modal>

            {/* 权限管理对话框 */}
            <Modal
                title="令牌权限管理"
                open={permissionsVisible}
                onOk={handleSavePermissions}
                onCancel={() => setPermissionsVisible(false)}
                width={700}
            >
                <p>为 <strong>{currentToken?.name}</strong> 分配访问权限：</p>

                <Select
                    mode="multiple"
                    placeholder="选择可访问的API路由"
                    style={{ width: '100%' }}
                    value={selectedRoutes}
                    onChange={setSelectedRoutes}
                    optionFilterProp="children"
                >
                    {availableRoutes.map(route => (
                        <Option key={route.id} value={route.id}>
                            {route.name} - {route.method} {route.path}
                        </Option>
                    ))}
                </Select>

                <div style={{ marginTop: 16 }}>
                    <h4>当前权限：</h4>
                    <Table
                        size="small"
                        rowKey="id"
                        columns={[
                            { title: '路由名称', dataIndex: 'routeName', key: 'routeName' },
                            { title: '路径', dataIndex: 'routePath', key: 'routePath' },
                            { title: '方法', dataIndex: 'httpMethod', key: 'httpMethod' },
                        ]}
                        dataSource={permissions}
                        pagination={false}
                    />
                </div>
            </Modal>

            {/* 使用记录对话框 */}
            <Modal
                title="令牌使用记录"
                open={usageVisible}
                onCancel={() => setUsageVisible(false)}
                footer={[
                    <Button key="close" onClick={() => setUsageVisible(false)}>
                        关闭
                    </Button>
                ]}
                width={700}
            >
                <div style={{ marginBottom: 16 }}>
                    <p>查看 <strong>{currentToken?.name}</strong> 的使用记录：</p>
                    <RangePicker onChange={handleDateRangeChange} style={{ width: '100%' }} />
                </div>

                <Spin spinning={usageLoading}>
                    <Table
                        size="small"
                        rowKey="date"
                        columns={[
                            { title: '日期', dataIndex: 'date', key: 'date' },
                            { title: '请求次数', dataIndex: 'requests', key: 'requests' },
                        ]}
                        dataSource={tokenUsage}
                        pagination={{ pageSize: 10 }}
                    />
                </Spin>

                <div style={{ marginTop: 16, textAlign: 'center' }}>
                    <p>图表分析（将在后续版本中添加）</p>
                </div>
            </Modal>
        </div>
    );
};

export default AccessControl; 