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
    Upload,
    Alert
} from 'antd';
import {
    PlusOutlined,
    EditOutlined,
    DeleteOutlined,
    EyeOutlined,
    ReloadOutlined,
    UploadOutlined,
    DownloadOutlined,
    CheckCircleOutlined,
    ExclamationCircleOutlined
} from '@ant-design/icons';
import { ColumnsType } from 'antd/es/table';
import securityService, {
    IpAccessControl,
    CreateIpAccessControlRequest,
    UpdateIpAccessControlRequest
} from '@/services/securityService';

const { Option } = Select;
const { TextArea } = Input;

interface IpAccessControlManagementProps {}

const IpAccessControlManagement: React.FC<IpAccessControlManagementProps> = () => {
    const [controls, setControls] = useState<IpAccessControl[]>([]);
    const [loading, setLoading] = useState<boolean>(false);
    const [modalVisible, setModalVisible] = useState<boolean>(false);
    const [previewModalVisible, setPreviewModalVisible] = useState<boolean>(false);
    const [batchModalVisible, setBatchModalVisible] = useState<boolean>(false);
    const [editingControl, setEditingControl] = useState<IpAccessControl | null>(null);
    const [form] = Form.useForm();
    const [previewForm] = Form.useForm();
    const [batchForm] = Form.useForm();
    const [pagination, setPagination] = useState({ current: 1, pageSize: 10, total: 0 });
    const [selectedRowKeys, setSelectedRowKeys] = useState<string[]>([]);
    const [filter, setFilter] = useState<{
        accessType?: 'allow' | 'deny';
        search?: string;
    }>({});

    const fetchControls = async (page = 1, size = 10, searchFilter = filter) => {
        setLoading(true);
        try {
            const response = await securityService.getIpAccessControls({
                pageIndex: page - 1,
                pageSize: size,
                search: searchFilter.search,
                ...searchFilter
            });
            if (response) {
                setControls(response.items);
                setPagination({
                    current: page,
                    pageSize: size,
                    total: response.totalCount
                });
            }
        } catch (error) {
            message.error('获取IP访问控制规则失败');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchControls();
    }, []);

    const handleCreate = () => {
        setEditingControl(null);
        form.resetFields();
        form.setFieldsValue({ accessType: 'deny', enabled: true });
        setModalVisible(true);
    };

    const handleEdit = (control: IpAccessControl) => {
        setEditingControl(control);
        form.setFieldsValue({
            ipAddress: control.ipAddress,
            accessType: control.accessType,
            description: control.description,
            enabled: control.enabled
        });
        setModalVisible(true);
    };

    const validateIpAddress = async (rule: any, value: string) => {
        if (!value) return Promise.resolve();
        
        try {
            const result = await securityService.validateIpAddress(value);
            if (!result.isValid) {
                return Promise.reject(new Error(result.message || 'IP地址格式无效'));
            }
        } catch (error) {
            return Promise.reject(new Error('IP地址验证失败'));
        }
    };

    const handleSave = async () => {
        try {
            const values = await form.validateFields();
            
            if (editingControl) {
                await securityService.updateIpAccessControl(editingControl.id, values as UpdateIpAccessControlRequest);
                message.success('更新规则成功');
            } else {
                await securityService.createIpAccessControl(values as CreateIpAccessControlRequest);
                message.success('创建规则成功');
            }
            
            setModalVisible(false);
            fetchControls(pagination.current, pagination.pageSize);
        } catch (error: any) {
            if (error.name === 'ValidationError') {
                return;
            }
            message.error(editingControl ? '更新规则失败' : '创建规则失败');
        }
    };

    const handleDelete = async (id: string) => {
        try {
            await securityService.deleteIpAccessControl(id);
            message.success('删除规则成功');
            fetchControls(pagination.current, pagination.pageSize);
        } catch (error) {
            message.error('删除规则失败');
        }
    };

    const handleBatchDelete = async () => {
        if (selectedRowKeys.length === 0) {
            message.warning('请选择要删除的规则');
            return;
        }

        try {
            const result = await securityService.bulkDeleteIpAccessControls(selectedRowKeys);
            message.success(`成功删除 ${result.deleted} 条规则${result.failed > 0 ? `，${result.failed} 条失败` : ''}`);
            setSelectedRowKeys([]);
            fetchControls(pagination.current, pagination.pageSize);
        } catch (error) {
            message.error('批量删除失败');
        }
    };

    const handlePreview = async () => {
        try {
            const values = await previewForm.validateFields();
            const result = await securityService.previewIpAccess(values.ipAddress);
            
            Modal.info({
                title: '访问预览结果',
                width: 500,
                content: (
                    <div>
                        <p>
                            <strong>访问状态:</strong>
                            <Tag color={result.allowed ? 'success' : 'error'} style={{ marginLeft: 8 }}>
                                {result.allowed ? '允许' : '拒绝'}
                            </Tag>
                        </p>
                        <p><strong>匹配原因:</strong> {result.reason}</p>
                        {result.matchedRule && (
                            <div>
                                <p><strong>匹配规则:</strong></p>
                                <ul style={{ marginLeft: 20 }}>
                                    <li>IP/CIDR: {result.matchedRule.ipAddress}</li>
                                    <li>类型: <Tag color={result.matchedRule.accessType === 'allow' ? 'green' : 'red'}>
                                        {result.matchedRule.accessType === 'allow' ? '允许' : '拒绝'}
                                    </Tag></li>
                                    {result.matchedRule.description && (
                                        <li>描述: {result.matchedRule.description}</li>
                                    )}
                                </ul>
                            </div>
                        )}
                    </div>
                ),
            });
        } catch (error) {
            message.error('预览失败');
        }
    };

    const handleBatchImport = async () => {
        try {
            const values = await batchForm.validateFields();
            const ipLines = values.ipList.split('\n').filter((line: string) => line.trim());
            const requests: CreateIpAccessControlRequest[] = ipLines.map((line: string) => {
                const parts = line.trim().split(/\s+/);
                return {
                    ipAddress: parts[0],
                    accessType: values.accessType,
                    description: parts.length > 1 ? parts.slice(1).join(' ') : values.description,
                    enabled: true
                };
            });

            const result = await securityService.bulkCreateIpAccessControls(requests);
            message.success(`成功导入 ${result.created} 条规则${result.failed > 0 ? `，${result.failed} 条失败` : ''}`);
            
            if (result.errors && result.errors.length > 0) {
                Modal.warning({
                    title: '导入警告',
                    content: (
                        <div>
                            <p>以下IP地址导入失败：</p>
                            <ul>
                                {result.errors.map((error, index) => (
                                    <li key={index}>{error}</li>
                                ))}
                            </ul>
                        </div>
                    ),
                    width: 600
                });
            }
            
            setBatchModalVisible(false);
            batchForm.resetFields();
            fetchControls(pagination.current, pagination.pageSize);
        } catch (error) {
            message.error('批量导入失败');
        }
    };

    const exportRules = () => {
        const csvContent = [
            'IP地址/CIDR,访问类型,描述,状态,创建时间',
            ...controls.map(control => [
                control.ipAddress,
                control.accessType === 'allow' ? '允许' : '拒绝',
                control.description || '',
                control.enabled ? '启用' : '禁用',
                new Date(control.createdAt).toLocaleString()
            ].join(','))
        ].join('\n');

        const blob = new Blob([csvContent], { type: 'text/csv;charset=utf-8;' });
        const link = document.createElement('a');
        if (link.download !== undefined) {
            const url = URL.createObjectURL(blob);
            link.setAttribute('href', url);
            link.setAttribute('download', `ip-access-control-${new Date().toISOString().split('T')[0]}.csv`);
            link.style.visibility = 'hidden';
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
        }
    };

    const columns: ColumnsType<IpAccessControl> = [
        {
            title: 'IP地址/CIDR',
            dataIndex: 'ipAddress',
            key: 'ipAddress',
            ellipsis: true,
            render: (text) => (
                <Tooltip title={text}>
                    <code style={{ fontSize: '12px' }}>{text}</code>
                </Tooltip>
            )
        },
        {
            title: '访问类型',
            dataIndex: 'accessType',
            key: 'accessType',
            width: 100,
            render: (type) => (
                <Tag color={type === 'allow' ? 'success' : 'error'}>
                    {type === 'allow' ? '允许' : '拒绝'}
                </Tag>
            )
        },
        {
            title: '描述',
            dataIndex: 'description',
            key: 'description',
            ellipsis: true,
            render: (text) => text || <span style={{ color: '#ccc' }}>无</span>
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
            width: 150,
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
                </Space>
            )
        }
    ];

    const rowSelection = {
        selectedRowKeys,
        onChange: (keys: React.Key[]) => setSelectedRowKeys(keys as string[]),
    };

    return (
        <div>
            <Row gutter={[16, 16]} style={{ marginBottom: '16px' }}>
                <Col xs={24} sm={12} md={6}>
                    <Card size="small">
                        <Statistic 
                            title="总规则数" 
                            value={pagination.total} 
                            prefix={<Badge status="default" />} 
                        />
                    </Card>
                </Col>
                <Col xs={24} sm={12} md={6}>
                    <Card size="small">
                        <Statistic 
                            title="允许规则" 
                            value={controls.filter(c => c.accessType === 'allow').length} 
                            prefix={<Badge status="success" />} 
                        />
                    </Card>
                </Col>
                <Col xs={24} sm={12} md={6}>
                    <Card size="small">
                        <Statistic 
                            title="拒绝规则" 
                            value={controls.filter(c => c.accessType === 'deny').length} 
                            prefix={<Badge status="error" />} 
                        />
                    </Card>
                </Col>
                <Col xs={24} sm={12} md={6}>
                    <Card size="small">
                        <Statistic 
                            title="启用规则" 
                            value={controls.filter(c => c.enabled).length} 
                            prefix={<CheckCircleOutlined style={{ color: '#52c41a' }} />} 
                        />
                    </Card>
                </Col>
            </Row>

            <Card
                title="IP访问控制规则"
                extra={
                    <Space wrap>
                        <Button
                            icon={<EyeOutlined />}
                            onClick={() => setPreviewModalVisible(true)}
                        >
                            访问预览
                        </Button>
                        <Button
                            icon={<UploadOutlined />}
                            onClick={() => setBatchModalVisible(true)}
                        >
                            批量导入
                        </Button>
                        <Button
                            icon={<DownloadOutlined />}
                            onClick={exportRules}
                        >
                            导出规则
                        </Button>
                        <Button
                            icon={<ReloadOutlined />}
                            onClick={() => fetchControls(pagination.current, pagination.pageSize)}
                        />
                        {selectedRowKeys.length > 0 && (
                            <Popconfirm
                                title={`确定删除选中的 ${selectedRowKeys.length} 条规则吗？`}
                                onConfirm={handleBatchDelete}
                                okText="确定"
                                cancelText="取消"
                            >
                                <Button danger>
                                    批量删除 ({selectedRowKeys.length})
                                </Button>
                            </Popconfirm>
                        )}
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
                <div style={{ marginBottom: '16px' }}>
                    <Space>
                        <Select
                            placeholder="筛选访问类型"
                            allowClear
                            style={{ width: 120 }}
                            value={filter.accessType}
                            onChange={(value) => {
                                const newFilter = { ...filter, accessType: value };
                                setFilter(newFilter);
                                fetchControls(1, pagination.pageSize, newFilter);
                            }}
                        >
                            <Option value="allow">允许</Option>
                            <Option value="deny">拒绝</Option>
                        </Select>
                        <Input.Search
                            placeholder="搜索IP地址或描述"
                            style={{ width: 200 }}
                            onSearch={(value) => {
                                const newFilter = { ...filter, search: value || undefined };
                                setFilter(newFilter);
                                fetchControls(1, pagination.pageSize, newFilter);
                            }}
                            allowClear
                        />
                    </Space>
                </div>

                <Table
                    columns={columns}
                    dataSource={controls}
                    loading={loading}
                    rowKey="id"
                    rowSelection={rowSelection}
                    pagination={{
                        current: pagination.current,
                        pageSize: pagination.pageSize,
                        total: pagination.total,
                        showSizeChanger: true,
                        showQuickJumper: true,
                        showTotal: (total, range) => `第 ${range?.[0]}-${range?.[1]} 条，共 ${total} 条`,
                        onChange: (page, size) => fetchControls(page, size || 10)
                    }}
                />
            </Card>

            {/* 创建/编辑规则模态框 */}
            <Modal
                title={editingControl ? '编辑IP访问控制规则' : '新增IP访问控制规则'}
                open={modalVisible}
                onOk={handleSave}
                onCancel={() => setModalVisible(false)}
                width={600}
            >
                <Form form={form} layout="vertical">
                    <Form.Item
                        name="ipAddress"
                        label="IP地址或CIDR网段"
                        rules={[
                            { required: true, message: '请输入IP地址或CIDR网段' },
                            { validator: validateIpAddress }
                        ]}
                    >
                        <Input placeholder="例如: 192.168.1.100 或 192.168.1.0/24" />
                    </Form.Item>

                    <Form.Item
                        name="accessType"
                        label="访问类型"
                        rules={[{ required: true, message: '请选择访问类型' }]}
                    >
                        <Select>
                            <Option value="allow">
                                <Space>
                                    <Badge status="success" />
                                    允许访问
                                </Space>
                            </Option>
                            <Option value="deny">
                                <Space>
                                    <Badge status="error" />
                                    拒绝访问
                                </Space>
                            </Option>
                        </Select>
                    </Form.Item>

                    <Form.Item
                        name="description"
                        label="描述"
                    >
                        <TextArea 
                            rows={3} 
                            placeholder="可选：添加规则描述，如IP来源、用途等" 
                            showCount
                            maxLength={200}
                        />
                    </Form.Item>

                    <Form.Item name="enabled" label="启用状态" valuePropName="checked">
                        <Switch checkedChildren="启用" unCheckedChildren="禁用" />
                    </Form.Item>
                </Form>
            </Modal>

            {/* IP访问预览模态框 */}
            <Modal
                title="IP访问预览"
                open={previewModalVisible}
                onOk={handlePreview}
                onCancel={() => setPreviewModalVisible(false)}
                okText="预览"
                width={500}
            >
                <Form form={previewForm} layout="vertical">
                    <Form.Item
                        name="ipAddress"
                        label="测试IP地址"
                        rules={[{ required: true, message: '请输入要测试的IP地址' }]}
                    >
                        <Input placeholder="输入IP地址进行访问测试" />
                    </Form.Item>
                </Form>
            </Modal>

            {/* 批量导入模态框 */}
            <Modal
                title="批量导入IP规则"
                open={batchModalVisible}
                onOk={handleBatchImport}
                onCancel={() => setBatchModalVisible(false)}
                width={700}
            >
                <Form form={batchForm} layout="vertical">
                    <Alert
                        message="导入格式说明"
                        description={
                            <div>
                                <p>每行一个IP地址或CIDR网段，支持以下格式：</p>
                                <ul>
                                    <li><code>192.168.1.100</code> - 单个IP地址</li>
                                    <li><code>192.168.1.0/24</code> - CIDR网段</li>
                                    <li><code>192.168.1.100 办公室IP</code> - IP地址 + 描述</li>
                                </ul>
                            </div>
                        }
                        type="info"
                        style={{ marginBottom: '16px' }}
                    />

                    <Form.Item
                        name="accessType"
                        label="访问类型"
                        rules={[{ required: true, message: '请选择访问类型' }]}
                    >
                        <Select placeholder="选择批量导入的访问类型">
                            <Option value="allow">允许访问</Option>
                            <Option value="deny">拒绝访问</Option>
                        </Select>
                    </Form.Item>

                    <Form.Item
                        name="description"
                        label="默认描述"
                    >
                        <Input placeholder="为没有描述的IP设置默认描述（可选）" />
                    </Form.Item>

                    <Form.Item
                        name="ipList"
                        label="IP地址列表"
                        rules={[{ required: true, message: '请输入IP地址列表' }]}
                    >
                        <TextArea
                            rows={8}
                            placeholder={`192.168.1.100
192.168.1.0/24
10.0.0.1 VPN服务器
172.16.0.0/16`}
                        />
                    </Form.Item>
                </Form>
            </Modal>
        </div>
    );
};

export default IpAccessControlManagement;