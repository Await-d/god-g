import React, { useEffect, useState } from 'react';
import {
    Card,
    Table,
    Button,
    Space,
    Modal,
    Form,
    Input,
    Select,
    Switch,
    message,
    Popconfirm,
    Tag,
    Tooltip,
    Row,
    Col,
    Statistic,
    Badge,
    Divider
} from 'antd';
import {
    PlusOutlined,
    EditOutlined,
    DeleteOutlined,
    PlayCircleOutlined,
    EyeOutlined,
    ReloadOutlined
} from '@ant-design/icons';
import { ColumnsType } from 'antd/es/table';
import securityService, {
    RateLimitRule,
    CreateRateLimitRuleRequest,
    UpdateRateLimitRuleRequest,
    RateLimitViolation,
    PaginatedResponse
} from '@/services/securityService';

const { Option } = Select;

interface RateLimitManagementProps {}

const RateLimitManagement: React.FC<RateLimitManagementProps> = () => {
    const [rules, setRules] = useState<RateLimitRule[]>([]);
    const [violations, setViolations] = useState<RateLimitViolation[]>([]);
    const [loading, setLoading] = useState<boolean>(false);
    const [modalVisible, setModalVisible] = useState<boolean>(false);
    const [violationsModalVisible, setViolationsModalVisible] = useState<boolean>(false);
    const [testModalVisible, setTestModalVisible] = useState<boolean>(false);
    const [editingRule, setEditingRule] = useState<RateLimitRule | null>(null);
    const [form] = Form.useForm();
    const [testForm] = Form.useForm();
    const [pagination, setPagination] = useState({ current: 1, pageSize: 10, total: 0 });
    const [violationsPagination, setViolationsPagination] = useState({ current: 1, pageSize: 10, total: 0 });

    const httpMethods = ['GET', 'POST', 'PUT', 'DELETE', 'PATCH', 'HEAD', 'OPTIONS', '*'];

    const fetchRules = async (page = 1, size = 10) => {
        setLoading(true);
        try {
            const response = await securityService.getRateLimitRules({
                pageIndex: page - 1,
                pageSize: size
            });
            if (response) {
                setRules(response.items);
                setPagination({
                    current: page,
                    pageSize: size,
                    total: response.totalCount
                });
            }
        } catch (error) {
            message.error('获取频率限制规则失败');
        } finally {
            setLoading(false);
        }
    };

    const fetchViolations = async (page = 1, size = 10) => {
        try {
            const response = await securityService.getRateLimitViolations({
                pageIndex: page - 1,
                pageSize: size
            });
            if (response) {
                setViolations(response.items);
                setViolationsPagination({
                    current: page,
                    pageSize: size,
                    total: response.totalCount
                });
            }
        } catch (error) {
            message.error('获取违规记录失败');
        }
    };

    useEffect(() => {
        fetchRules();
        fetchViolations();
    }, []);

    const handleCreate = () => {
        setEditingRule(null);
        form.resetFields();
        setModalVisible(true);
    };

    const handleEdit = (rule: RateLimitRule) => {
        setEditingRule(rule);
        form.setFieldsValue({
            endpoint: rule.endpoint,
            method: rule.method,
            limit: rule.limit,
            windowSizeInSeconds: rule.windowSizeInSeconds,
            enabled: rule.enabled
        });
        setModalVisible(true);
    };

    const handleSave = async () => {
        try {
            const values = await form.validateFields();
            
            if (editingRule) {
                await securityService.updateRateLimitRule(editingRule.id, values as UpdateRateLimitRuleRequest);
                message.success('更新规则成功');
            } else {
                await securityService.createRateLimitRule(values as CreateRateLimitRuleRequest);
                message.success('创建规则成功');
            }
            
            setModalVisible(false);
            fetchRules(pagination.current, pagination.pageSize);
        } catch (error: any) {
            if (error.name === 'ValidationError') {
                return;
            }
            message.error(editingRule ? '更新规则失败' : '创建规则失败');
        }
    };

    const handleDelete = async (id: string) => {
        try {
            await securityService.deleteRateLimitRule(id);
            message.success('删除规则成功');
            fetchRules(pagination.current, pagination.pageSize);
        } catch (error) {
            message.error('删除规则失败');
        }
    };

    const handleTest = async () => {
        try {
            const values = await testForm.validateFields();
            const result = await securityService.testRateLimitRule(values, values.testRequests);
            
            Modal.info({
                title: '测试结果',
                content: (
                    <div>
                        <p><strong>通过:</strong> {result.passed ? '是' : '否'}</p>
                        <p><strong>被阻止:</strong> {result.blocked ? '是' : '否'}</p>
                        <p><strong>剩余请求:</strong> {result.remainingRequests}</p>
                        <p><strong>重置时间:</strong> {new Date(result.resetTime).toLocaleString()}</p>
                    </div>
                ),
            });
        } catch (error) {
            message.error('测试失败');
        }
    };

    const columns: ColumnsType<RateLimitRule> = [
        {
            title: '端点',
            dataIndex: 'endpoint',
            key: 'endpoint',
            ellipsis: true,
            render: (text) => (
                <Tooltip title={text}>
                    <code style={{ fontSize: '12px' }}>{text}</code>
                </Tooltip>
            )
        },
        {
            title: '方法',
            dataIndex: 'method',
            key: 'method',
            width: 100,
            render: (method) => (
                <Tag color={method === '*' ? 'purple' : 'blue'}>{method}</Tag>
            )
        },
        {
            title: '限制',
            dataIndex: 'limit',
            key: 'limit',
            width: 80,
            render: (limit) => <span style={{ fontWeight: 'bold' }}>{limit}</span>
        },
        {
            title: '时间窗口',
            dataIndex: 'windowSizeInSeconds',
            key: 'windowSizeInSeconds',
            width: 100,
            render: (seconds) => `${seconds}秒`
        },
        {
            title: '状态',
            dataIndex: 'enabled',
            key: 'enabled',
            width: 80,
            render: (enabled) => (
                <Badge status={enabled ? 'success' : 'error'} text={enabled ? '启用' : '禁用'} />
            )
        },
        {
            title: '创建时间',
            dataIndex: 'createdAt',
            key: 'createdAt',
            width: 160,
            render: (date) => new Date(date).toLocaleString()
        },
        {
            title: '操作',
            key: 'actions',
            width: 200,
            render: (_, record) => (
                <Space size="small">
                    <Tooltip title="编辑">
                        <Button
                            type="text"
                            size="small"
                            icon={<EditOutlined />}
                            onClick={() => handleEdit(record)}
                        />
                    </Tooltip>
                    <Tooltip title="删除">
                        <Popconfirm
                            title="确定删除这条规则吗？"
                            onConfirm={() => handleDelete(record.id)}
                            okText="确定"
                            cancelText="取消"
                        >
                            <Button
                                type="text"
                                size="small"
                                icon={<DeleteOutlined />}
                                danger
                            />
                        </Popconfirm>
                    </Tooltip>
                    <Tooltip title="测试规则">
                        <Button
                            type="text"
                            size="small"
                            icon={<PlayCircleOutlined />}
                            onClick={() => {
                                testForm.setFieldsValue({
                                    endpoint: record.endpoint,
                                    method: record.method,
                                    limit: record.limit,
                                    windowSizeInSeconds: record.windowSizeInSeconds,
                                    testRequests: record.limit + 1
                                });
                                setTestModalVisible(true);
                            }}
                        />
                    </Tooltip>
                </Space>
            )
        }
    ];

    const violationColumns: ColumnsType<RateLimitViolation> = [
        {
            title: '端点',
            dataIndex: 'endpoint',
            key: 'endpoint',
            ellipsis: true
        },
        {
            title: '方法',
            dataIndex: 'method',
            key: 'method',
            width: 100,
            render: (method) => <Tag color="blue">{method}</Tag>
        },
        {
            title: 'IP地址',
            dataIndex: 'ipAddress',
            key: 'ipAddress',
            width: 140
        },
        {
            title: '请求次数',
            dataIndex: 'requestCount',
            key: 'requestCount',
            width: 100,
            render: (count) => <span style={{ color: '#ff4d4f', fontWeight: 'bold' }}>{count}</span>
        },
        {
            title: '违规时间',
            dataIndex: 'violationTime',
            key: 'violationTime',
            width: 160,
            render: (date) => new Date(date).toLocaleString()
        }
    ];

    return (
        <div>
            <Row gutter={[16, 16]} style={{ marginBottom: '16px' }}>
                <Col xs={24} sm={12} md={6}>
                    <Card size="small">
                        <Statistic 
                            title="总规则数" 
                            value={pagination.total} 
                            prefix={<PlayCircleOutlined />} 
                        />
                    </Card>
                </Col>
                <Col xs={24} sm={12} md={6}>
                    <Card size="small">
                        <Statistic 
                            title="启用规则" 
                            value={rules.filter(r => r.enabled).length} 
                            prefix={<Badge status="success" />} 
                        />
                    </Card>
                </Col>
                <Col xs={24} sm={12} md={6}>
                    <Card size="small">
                        <Statistic 
                            title="今日违规" 
                            value={violationsPagination.total} 
                            prefix={<Badge status="error" />} 
                        />
                    </Card>
                </Col>
            </Row>

            <Card
                title="频率限制规则"
                extra={
                    <Space>
                        <Button
                            icon={<EyeOutlined />}
                            onClick={() => setViolationsModalVisible(true)}
                        >
                            查看违规记录
                        </Button>
                        <Button
                            icon={<ReloadOutlined />}
                            onClick={() => fetchRules(pagination.current, pagination.pageSize)}
                        />
                        <Button
                            type="primary"
                            icon={<PlusOutlined />}
                            onClick={handleCreate}
                        >
                            新增规则
                        </Button>
                    </Space>
                }
            >
                <Table
                    columns={columns}
                    dataSource={rules}
                    loading={loading}
                    rowKey="id"
                    pagination={{
                        current: pagination.current,
                        pageSize: pagination.pageSize,
                        total: pagination.total,
                        showSizeChanger: true,
                        showQuickJumper: true,
                        showTotal: (total) => `共 ${total} 条`,
                        onChange: (page, size) => fetchRules(page, size || 10)
                    }}
                />
            </Card>

            {/* 创建/编辑规则模态框 */}
            <Modal
                title={editingRule ? '编辑频率限制规则' : '新增频率限制规则'}
                open={modalVisible}
                onOk={handleSave}
                onCancel={() => setModalVisible(false)}
                width={600}
            >
                <Form form={form} layout="vertical">
                    <Form.Item
                        name="endpoint"
                        label="API端点"
                        rules={[
                            { required: true, message: '请输入API端点' },
                            { pattern: /^\/.*/, message: '端点必须以 / 开头' }
                        ]}
                    >
                        <Input 
                            placeholder="例如: /api/users 或 /api/* (支持通配符)" 
                            prefix="/"
                        />
                    </Form.Item>

                    <Form.Item
                        name="method"
                        label="HTTP方法"
                        rules={[{ required: true, message: '请选择HTTP方法' }]}
                    >
                        <Select placeholder="选择HTTP方法">
                            {httpMethods.map(method => (
                                <Option key={method} value={method}>
                                    {method === '*' ? '所有方法 (*)' : method}
                                </Option>
                            ))}
                        </Select>
                    </Form.Item>

                    <Row gutter={16}>
                        <Col span={12}>
                            <Form.Item
                                name="limit"
                                label="请求限制"
                                rules={[
                                    { required: true, message: '请输入请求限制' },
                                    { type: 'number', min: 1, message: '限制数量必须大于0' }
                                ]}
                            >
                                <Input
                                    type="number"
                                    min={1}
                                    placeholder="请求次数"
                                    suffix="次"
                                />
                            </Form.Item>
                        </Col>
                        <Col span={12}>
                            <Form.Item
                                name="windowSizeInSeconds"
                                label="时间窗口"
                                rules={[
                                    { required: true, message: '请输入时间窗口' },
                                    { type: 'number', min: 1, message: '时间窗口必须大于0秒' }
                                ]}
                            >
                                <Input
                                    type="number"
                                    min={1}
                                    placeholder="时间窗口"
                                    suffix="秒"
                                />
                            </Form.Item>
                        </Col>
                    </Row>

                    <Form.Item name="enabled" label="启用状态" valuePropName="checked">
                        <Switch checkedChildren="启用" unCheckedChildren="禁用" defaultChecked />
                    </Form.Item>
                </Form>
            </Modal>

            {/* 违规记录模态框 */}
            <Modal
                title="频率限制违规记录"
                open={violationsModalVisible}
                onCancel={() => setViolationsModalVisible(false)}
                width={800}
                footer={[
                    <Button key="close" onClick={() => setViolationsModalVisible(false)}>
                        关闭
                    </Button>
                ]}
            >
                <Table
                    columns={violationColumns}
                    dataSource={violations}
                    rowKey="id"
                    size="small"
                    pagination={{
                        current: violationsPagination.current,
                        pageSize: violationsPagination.pageSize,
                        total: violationsPagination.total,
                        showSizeChanger: true,
                        showTotal: (total) => `共 ${total} 条违规记录`,
                        onChange: (page, size) => fetchViolations(page, size || 10)
                    }}
                />
            </Modal>

            {/* 规则测试模态框 */}
            <Modal
                title="测试频率限制规则"
                open={testModalVisible}
                onOk={handleTest}
                onCancel={() => setTestModalVisible(false)}
                width={500}
            >
                <Form form={testForm} layout="vertical">
                    <Form.Item name="endpoint" label="端点">
                        <Input disabled />
                    </Form.Item>
                    <Form.Item name="method" label="方法">
                        <Input disabled />
                    </Form.Item>
                    <Row gutter={16}>
                        <Col span={12}>
                            <Form.Item name="limit" label="限制">
                                <Input disabled suffix="次" />
                            </Form.Item>
                        </Col>
                        <Col span={12}>
                            <Form.Item name="windowSizeInSeconds" label="时间窗口">
                                <Input disabled suffix="秒" />
                            </Form.Item>
                        </Col>
                    </Row>
                    <Divider />
                    <Form.Item
                        name="testRequests"
                        label="测试请求数"
                        rules={[
                            { required: true, message: '请输入测试请求数' },
                            { type: 'number', min: 1, message: '请求数必须大于0' }
                        ]}
                    >
                        <Input type="number" min={1} suffix="次" />
                    </Form.Item>
                </Form>
            </Modal>
        </div>
    );
};

export default RateLimitManagement;