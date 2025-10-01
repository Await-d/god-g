import React, { useState, useEffect } from 'react';
import {
    Card,
    Table,
    Button,
    Space,
    Input,
    Select,
    Form,
    Modal,
    message,
    Popconfirm,
    Tag,
    Typography,
    Row,
    Col,
    Alert,
    Tooltip,
    Empty,
    Divider
} from 'antd';
import type { ColumnsType } from 'antd/es/table';
import {
    PlusOutlined,
    DeleteOutlined,
    SecurityScanOutlined,
    GlobalOutlined,
    CheckCircleOutlined,
    StopOutlined,
    InfoCircleOutlined,
    ExclamationCircleOutlined,
    ReloadOutlined
} from '@ant-design/icons';
import dayjs from 'dayjs';
import freeRouteService, { 
    IpAccessControl, 
    IpAccessControlRequest, 
    RemoveIpAccessControlRequest,
    FreeRouteQuota 
} from '../../services/freeRouteService';

const { Title, Text, Paragraph } = Typography;
const { Option } = Select;

interface FreeRouteIpControlProps {
    routeId?: string;
    freeRoutes?: FreeRouteQuota[];
    onRouteChange?: (routeId: string) => void;
    hideRouteSelector?: boolean;
}

const FreeRouteIpControl: React.FC<FreeRouteIpControlProps> = ({
    routeId: initialRouteId,
    freeRoutes = [],
    onRouteChange,
    hideRouteSelector = false
}) => {
    const [selectedRouteId, setSelectedRouteId] = useState<string>(initialRouteId || '');
    const [ipControlList, setIpControlList] = useState<IpAccessControl[]>([]);
    const [loading, setLoading] = useState(false);
    const [visible, setVisible] = useState(false);
    const [form] = Form.useForm();
    const [testIpVisible, setTestIpVisible] = useState(false);
    const [testForm] = Form.useForm();
    const [testResult, setTestResult] = useState<any>(null);
    const [testLoading, setTestLoading] = useState(false);

    // 加载IP访问控制列表
    const loadIpControlList = async () => {
        if (!selectedRouteId) return;

        setLoading(true);
        try {
            const data = await freeRouteService.getIpAccessControlList(selectedRouteId);
            setIpControlList(data || []);
        } catch (error) {
            console.error('加载IP控制列表失败', error);
            message.error('加载IP控制列表失败');
        } finally {
            setLoading(false);
        }
    };

    // 路由变化处理
    const handleRouteChange = (routeId: string) => {
        setSelectedRouteId(routeId);
        onRouteChange?.(routeId);
    };

    // 初始加载
    useEffect(() => {
        if (selectedRouteId) {
            loadIpControlList();
        }
    }, [selectedRouteId]);

    // 如果没有提供路由且有路由数据，自动选择第一个
    useEffect(() => {
        if (!selectedRouteId && freeRoutes.length > 0) {
            setSelectedRouteId(freeRoutes[0].routeId);
        }
    }, [freeRoutes, selectedRouteId]);

    // IP地址格式验证
    const validateIP = (ip: string): boolean => {
        // 支持单个IP、IP范围和CIDR格式
        const ipRegex = /^(?:(?:25[0-5]|2[0-4]\d|[01]?\d\d?)\.){3}(?:25[0-5]|2[0-4]\d|[01]?\d\d?)(?:\/(?:3[0-2]|[12]?\d))?$/;
        const ipRangeRegex = /^(?:(?:25[0-5]|2[0-4]\d|[01]?\d\d?)\.){3}(?:25[0-5]|2[0-4]\d|[01]?\d\d?)-(?:(?:25[0-5]|2[0-4]\d|[01]?\d\d?)\.){3}(?:25[0-5]|2[0-4]\d|[01]?\d\d?)$/;
        
        return ipRegex.test(ip) || ipRangeRegex.test(ip);
    };

    // 表格列定义
    const columns: ColumnsType<IpAccessControl> = [
        {
            title: 'IP地址/范围',
            dataIndex: 'ipAddress',
            key: 'ipAddress',
            render: (ip: string, record: IpAccessControl) => (
                <Space direction="vertical" size={0}>
                    <Text code strong>{ip}</Text>
                    {record.isCidrRange && (
                        <Tag size="small" color="blue">CIDR范围</Tag>
                    )}
                </Space>
            ),
            width: 200,
        },
        {
            title: '控制类型',
            dataIndex: 'listType',
            key: 'listType',
            render: (type: string, record: IpAccessControl) => {
                const isWhitelist = type === 'Whitelist';
                return (
                    <Tag 
                        icon={isWhitelist ? <CheckCircleOutlined /> : <StopOutlined />}
                        color={isWhitelist ? 'success' : 'error'}
                    >
                        {record.listTypeName || (isWhitelist ? '白名单' : '黑名单')}
                    </Tag>
                );
            },
            width: 120,
        },
        {
            title: '描述',
            dataIndex: 'description',
            key: 'description',
            render: (desc: string) => desc || '-',
            ellipsis: true,
            width: 200,
        },
        {
            title: '匹配次数',
            dataIndex: 'matchCount',
            key: 'matchCount',
            render: (count: number) => (
                <Text type={count > 0 ? 'success' : 'secondary'}>
                    {count.toLocaleString()}
                </Text>
            ),
            sorter: (a, b) => a.matchCount - b.matchCount,
            width: 100,
        },
        {
            title: '最后匹配',
            dataIndex: 'lastMatchedAt',
            key: 'lastMatchedAt',
            render: (time: string) => 
                time ? dayjs(time).format('MM-DD HH:mm') : '从未匹配',
            width: 120,
        },
        {
            title: '创建时间',
            dataIndex: 'createdAt',
            key: 'createdAt',
            render: (time: string) => dayjs(time).format('MM-DD HH:mm'),
            width: 120,
        },
        {
            title: '操作',
            key: 'action',
            render: (_, record: IpAccessControl) => (
                <Popconfirm
                    title={`确定要移除此${record.listType === 'Whitelist' ? '白名单' : '黑名单'}规则吗？`}
                    onConfirm={() => handleRemove(record)}
                    okText="确定"
                    cancelText="取消"
                    icon={<ExclamationCircleOutlined style={{ color: 'red' }} />}
                >
                    <Button
                        type="text"
                        danger
                        icon={<DeleteOutlined />}
                        size="small"
                    >
                        移除
                    </Button>
                </Popconfirm>
            ),
            width: 80,
            fixed: 'right',
        }
    ];

    // 添加IP控制规则
    const handleAdd = async () => {
        try {
            const values = await form.validateFields();
            const request: IpAccessControlRequest = {
                routeId: selectedRouteId,
                ipAddress: values.ipAddress.trim(),
                listType: values.listType,
                description: values.description?.trim() || undefined,
            };

            await freeRouteService.addIpToAccessList(request);
            message.success(`${values.listType === 'Whitelist' ? '白名单' : '黑名单'}规则添加成功`);
            setVisible(false);
            form.resetFields();
            loadIpControlList();
        } catch (error) {
            console.error('添加IP控制规则失败', error);
            message.error('添加IP控制规则失败');
        }
    };

    // 移除IP控制规则
    const handleRemove = async (record: IpAccessControl) => {
        try {
            const request: RemoveIpAccessControlRequest = {
                routeId: record.routeId,
                ipAddress: record.ipAddress,
                listType: record.listType,
            };

            await freeRouteService.removeIpFromAccessList(request);
            message.success(`${record.listType === 'Whitelist' ? '白名单' : '黑名单'}规则已移除`);
            loadIpControlList();
        } catch (error) {
            console.error('移除IP控制规则失败', error);
            message.error('移除IP控制规则失败');
        }
    };

    // 测试IP访问
    const handleTestIpAccess = async () => {
        try {
            const values = await testForm.validateFields();
            setTestLoading(true);

            const result = await freeRouteService.checkIpAccess(
                selectedRouteId, 
                values.testIpAddress.trim()
            );
            setTestResult(result);
        } catch (error) {
            console.error('测试IP访问失败', error);
            message.error('测试IP访问失败');
            setTestResult(null);
        } finally {
            setTestLoading(false);
        }
    };

    // 获取选中路由信息
    const selectedRoute = freeRoutes.find(route => route.routeId === selectedRouteId);

    // 统计信息
    const whitelistCount = ipControlList.filter(item => item.listType === 'Whitelist').length;
    const blacklistCount = ipControlList.filter(item => item.listType === 'Blacklist').length;
    const totalMatches = ipControlList.reduce((sum, item) => sum + item.matchCount, 0);

    return (
        <div>
            {/* 路由选择器 */}
            {!hideRouteSelector && (
                <Card size="small" style={{ marginBottom: 16 }}>
                    <Row gutter={16} align="middle">
                        <Col span={12}>
                            <Space>
                                <Text strong>选择路由:</Text>
                                <Select
                                    style={{ width: 300 }}
                                    value={selectedRouteId}
                                    onChange={handleRouteChange}
                                    placeholder="选择要配置的路由"
                                >
                                    {freeRoutes.map(route => (
                                        <Option key={route.routeId} value={route.routeId}>
                                            <Space>
                                                <Text code>{route.routePath}</Text>
                                                <Text type="secondary">{route.routeName}</Text>
                                            </Space>
                                        </Option>
                                    ))}
                                </Select>
                            </Space>
                        </Col>
                        <Col span={12} style={{ textAlign: 'right' }}>
                            <Space>
                                <Button
                                    icon={<ReloadOutlined />}
                                    onClick={loadIpControlList}
                                    loading={loading}
                                >
                                    刷新
                                </Button>
                                <Button
                                    type="default"
                                    icon={<SecurityScanOutlined />}
                                    onClick={() => setTestIpVisible(true)}
                                    disabled={!selectedRouteId}
                                >
                                    测试IP访问
                                </Button>
                                <Button
                                    type="primary"
                                    icon={<PlusOutlined />}
                                    onClick={() => setVisible(true)}
                                    disabled={!selectedRouteId}
                                >
                                    添加规则
                                </Button>
                            </Space>
                        </Col>
                    </Row>
                </Card>
            )}

            {!selectedRouteId ? (
                <Card>
                    <Empty
                        description="请选择一个免费路由进行IP访问控制配置"
                        image={Empty.PRESENTED_IMAGE_SIMPLE}
                    />
                </Card>
            ) : (
                <>
                    {/* 路由信息和统计 */}
                    {selectedRoute && (
                        <Card size="small" style={{ marginBottom: 16 }}>
                            <Row gutter={16}>
                                <Col span={8}>
                                    <Space direction="vertical" size={0}>
                                        <Text type="secondary">当前路由</Text>
                                        <Space>
                                            <Text code strong>{selectedRoute.routePath}</Text>
                                            <Tag color={selectedRoute.isActive ? 'success' : 'error'}>
                                                {selectedRoute.isActive ? '启用' : '禁用'}
                                            </Tag>
                                        </Space>
                                    </Space>
                                </Col>
                                <Col span={16}>
                                    <Row gutter={16}>
                                        <Col span={6}>
                                            <Space direction="vertical" size={0}>
                                                <Text type="secondary">白名单规则</Text>
                                                <Text strong style={{ color: '#52c41a' }}>
                                                    {whitelistCount}
                                                </Text>
                                            </Space>
                                        </Col>
                                        <Col span={6}>
                                            <Space direction="vertical" size={0}>
                                                <Text type="secondary">黑名单规则</Text>
                                                <Text strong style={{ color: '#ff4d4f' }}>
                                                    {blacklistCount}
                                                </Text>
                                            </Space>
                                        </Col>
                                        <Col span={6}>
                                            <Space direction="vertical" size={0}>
                                                <Text type="secondary">总规则数</Text>
                                                <Text strong>{ipControlList.length}</Text>
                                            </Space>
                                        </Col>
                                        <Col span={6}>
                                            <Space direction="vertical" size={0}>
                                                <Text type="secondary">总匹配次数</Text>
                                                <Text strong>{totalMatches.toLocaleString()}</Text>
                                            </Space>
                                        </Col>
                                    </Row>
                                </Col>
                            </Row>
                        </Card>
                    )}

                    {/* 使用说明 */}
                    <Alert
                        type="info"
                        message="IP访问控制说明"
                        description={
                            <div>
                                <Paragraph style={{ marginBottom: 4 }}>
                                    • <strong>白名单模式</strong>：只允许列表中的IP访问，其他IP将被拒绝
                                </Paragraph>
                                <Paragraph style={{ marginBottom: 4 }}>
                                    • <strong>黑名单模式</strong>：拒绝列表中的IP访问，其他IP正常通过
                                </Paragraph>
                                <Paragraph style={{ marginBottom: 0 }}>
                                    • 支持单个IP（192.168.1.1）、CIDR范围（192.168.1.0/24）和IP范围（192.168.1.1-192.168.1.100）
                                </Paragraph>
                            </div>
                        }
                        style={{ marginBottom: 16 }}
                        showIcon
                    />

                    {/* IP控制规则表格 */}
                    <Card
                        title={
                            <Space>
                                <GlobalOutlined />
                                IP访问控制规则
                            </Space>
                        }
                    >
                        <Table
                            columns={columns}
                            dataSource={ipControlList}
                            rowKey={(record) => `${record.routeId}-${record.ipAddress}-${record.listType}`}
                            loading={loading}
                            pagination={{
                                pageSize: 10,
                                showSizeChanger: true,
                                showQuickJumper: true,
                                showTotal: (total, range) => 
                                    `第 ${range[0]}-${range[1]} 条，共 ${total} 条规则`
                            }}
                            locale={{
                                emptyText: ipControlList.length === 0 && !loading ? (
                                    <Empty
                                        description="暂无IP访问控制规则"
                                        image={Empty.PRESENTED_IMAGE_SIMPLE}
                                    >
                                        <Button type="primary" onClick={() => setVisible(true)}>
                                            添加第一条规则
                                        </Button>
                                    </Empty>
                                ) : undefined
                            }}
                        />
                    </Card>
                </>
            )}

            {/* 添加规则弹窗 */}
            <Modal
                title="添加IP访问控制规则"
                open={visible}
                onOk={handleAdd}
                onCancel={() => {
                    setVisible(false);
                    form.resetFields();
                }}
                okText="添加"
                cancelText="取消"
                destroyOnClose
            >
                <Form
                    form={form}
                    layout="vertical"
                    initialValues={{ listType: 'Whitelist' }}
                >
                    <Form.Item
                        name="listType"
                        label="控制类型"
                        rules={[{ required: true, message: '请选择控制类型' }]}
                    >
                        <Select>
                            <Option value="Whitelist">
                                <Space>
                                    <CheckCircleOutlined style={{ color: '#52c41a' }} />
                                    白名单（仅允许）
                                </Space>
                            </Option>
                            <Option value="Blacklist">
                                <Space>
                                    <StopOutlined style={{ color: '#ff4d4f' }} />
                                    黑名单（禁止访问）
                                </Space>
                            </Option>
                        </Select>
                    </Form.Item>

                    <Form.Item
                        name="ipAddress"
                        label="IP地址/范围"
                        rules={[
                            { required: true, message: '请输入IP地址或范围' },
                            {
                                validator: (_, value) => {
                                    if (!value) return Promise.resolve();
                                    if (!validateIP(value.trim())) {
                                        return Promise.reject(new Error('请输入有效的IP地址格式'));
                                    }
                                    return Promise.resolve();
                                }
                            }
                        ]}
                        extra="支持单个IP（192.168.1.1）、CIDR（192.168.1.0/24）或范围（192.168.1.1-192.168.1.100）"
                    >
                        <Input placeholder="例如：192.168.1.1 或 192.168.1.0/24" />
                    </Form.Item>

                    <Form.Item
                        name="description"
                        label="描述（可选）"
                        rules={[{ max: 200, message: '描述不能超过200个字符' }]}
                    >
                        <Input.TextArea 
                            placeholder="添加描述信息，便于管理" 
                            rows={3}
                            maxLength={200}
                        />
                    </Form.Item>
                </Form>
            </Modal>

            {/* 测试IP访问弹窗 */}
            <Modal
                title="测试IP访问权限"
                open={testIpVisible}
                onOk={handleTestIpAccess}
                onCancel={() => {
                    setTestIpVisible(false);
                    testForm.resetFields();
                    setTestResult(null);
                }}
                okText="测试"
                cancelText="关闭"
                destroyOnClose
                confirmLoading={testLoading}
            >
                <Form form={testForm} layout="vertical">
                    <Form.Item
                        name="testIpAddress"
                        label="测试IP地址"
                        rules={[
                            { required: true, message: '请输入要测试的IP地址' },
                            {
                                pattern: /^(?:(?:25[0-5]|2[0-4]\d|[01]?\d\d?)\.){3}(?:25[0-5]|2[0-4]\d|[01]?\d\d?)$/,
                                message: '请输入有效的IP地址格式'
                            }
                        ]}
                    >
                        <Input placeholder="例如：192.168.1.100" />
                    </Form.Item>
                </Form>

                {testResult && (
                    <>
                        <Divider />
                        <Alert
                            type={testResult.isAllowed ? 'success' : 'error'}
                            message={`访问${testResult.isAllowed ? '允许' : '被拒绝'}`}
                            description={
                                <Space direction="vertical" size="small">
                                    <Text>
                                        <strong>IP地址:</strong> {testResult.ipAddress}
                                    </Text>
                                    <Text>
                                        <strong>访问状态:</strong> {testResult.accessStatusName}
                                    </Text>
                                    {testResult.rejectionReason && (
                                        <Text type="danger">
                                            <strong>拒绝原因:</strong> {testResult.rejectionReason}
                                        </Text>
                                    )}
                                    <Text type="secondary">
                                        检测时间: {dayjs(testResult.checkedAt).format('YYYY-MM-DD HH:mm:ss')}
                                    </Text>
                                </Space>
                            }
                            showIcon
                        />
                    </>
                )}
            </Modal>
        </div>
    );
};

export default FreeRouteIpControl;