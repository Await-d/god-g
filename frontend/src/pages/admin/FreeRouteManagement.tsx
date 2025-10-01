import React, { useState, useEffect, useCallback } from 'react';
import {
    Typography,
    Button,
    Table,
    Space,
    Tag,
    Modal,
    Form,
    Input,
    Switch,
    message,
    Spin,
    Card,
    Popconfirm,
    Tabs,
    Row,
    Col,
    Statistic,
    Progress,
    InputNumber,
    Select,
    DatePicker,
    Empty
} from 'antd';
import {
    PlusOutlined,
    EditOutlined,
    DeleteOutlined,
    SettingOutlined,
    BarChartOutlined,
    ReloadOutlined,
    InfoCircleOutlined,
    ExclamationCircleOutlined,
    ApiOutlined,
    SecurityScanOutlined
} from '@ant-design/icons';
import type { ColumnsType } from 'antd/es/table';
import dayjs from 'dayjs';
import freeRouteService, { 
    FreeRouteQuota, 
    ConfigureFreeRouteRequest, 
    UpdateFreeRouteQuotaRequest,
    FreeRouteUsageStats 
} from '../../services/freeRouteService';
import routeService from '../../services/routeService';
import FreeRouteAnalytics from '../../components/admin/FreeRouteAnalytics';
import FreeRouteIpControl from '../../components/admin/FreeRouteIpControl';

const { Title, Text } = Typography;
const { TabPane } = Tabs;
const { Option } = Select;

interface Route {
    id: string;
    path: string;
    targetUrl: string;
    isActive: boolean;
    name?: string;
}

const FreeRouteManagement: React.FC = () => {
    const [loading, setLoading] = useState(false);
    const [freeRoutes, setFreeRoutes] = useState<FreeRouteQuota[]>([]);
    const [routes, setRoutes] = useState<Route[]>([]);
    const [visible, setVisible] = useState(false);
    const [editMode, setEditMode] = useState(false);
    const [currentRoute, setCurrentRoute] = useState<FreeRouteQuota | null>(null);
    const [form] = Form.useForm();
    const [activeTab, setActiveTab] = useState('list');
    const [statsLoading, setStatsLoading] = useState(false);
    const [usageStats, setUsageStats] = useState<Record<string, FreeRouteUsageStats>>({});

    // 加载所有路由
    const loadRoutes = useCallback(async () => {
        try {
            const response = await routeService.getRoutes();
            if (response?.items) {
                setRoutes(response.items);
            }
        } catch (error) {
            console.error('加载路由数据失败', error);
        }
    }, []);

    // 加载免费路由配置
    const loadFreeRoutes = useCallback(async () => {
        setLoading(true);
        try {
            const data = await freeRouteService.getAllFreeRoutes();
            setFreeRoutes(data || []);
        } catch (error) {
            console.error('加载免费路由数据失败', error);
            message.error('加载免费路由数据失败');
        } finally {
            setLoading(false);
        }
    }, []);

    // 加载使用统计
    const loadUsageStats = useCallback(async (routeIds?: string[]) => {
        if (!routeIds || routeIds.length === 0) return;
        
        setStatsLoading(true);
        try {
            const statsPromises = routeIds.map(async (routeId) => {
                try {
                    const stats = await freeRouteService.getUsageStatistics(routeId);
                    return { routeId, stats };
                } catch (error) {
                    return { routeId, stats: null };
                }
            });
            
            const results = await Promise.all(statsPromises);
            const newStats: Record<string, FreeRouteUsageStats> = {};
            results.forEach(({ routeId, stats }) => {
                if (stats) {
                    newStats[routeId] = stats;
                }
            });
            setUsageStats(newStats);
        } catch (error) {
            console.error('加载使用统计失败', error);
        } finally {
            setStatsLoading(false);
        }
    }, []);

    // 初始加载
    useEffect(() => {
        loadRoutes();
        loadFreeRoutes();
    }, [loadRoutes, loadFreeRoutes]);

    // 当免费路由数据加载完成后加载统计信息
    useEffect(() => {
        if (freeRoutes.length > 0) {
            const routeIds = freeRoutes.map(route => route.routeId);
            loadUsageStats(routeIds);
        }
    }, [freeRoutes, loadUsageStats]);

    // 表格列定义
    const columns: ColumnsType<FreeRouteQuota> = [
        {
            title: '路由路径',
            dataIndex: 'routePath',
            key: 'routePath',
            render: (text: string) => (
                <span>
                    <ApiOutlined style={{ marginRight: 8, color: '#1890ff' }} />
                    <Text code>{text}</Text>
                </span>
            ),
            width: 200,
        },
        {
            title: '路由名称',
            dataIndex: 'routeName',
            key: 'routeName',
            render: (text: string) => text || '-',
            width: 150,
        },
        {
            title: '配额限制',
            key: 'quotaLimits',
            render: (_, record: FreeRouteQuota) => (
                <Space direction="vertical" size="small">
                    <Text type="secondary" style={{ fontSize: '12px' }}>
                        日: {record.dailyLimit} | 周: {record.weeklyLimit} | 月: {record.monthlyLimit}
                    </Text>
                    <Text type="secondary" style={{ fontSize: '12px' }}>
                        IP日限: {record.ipDailyLimit}
                    </Text>
                </Space>
            ),
            width: 180,
        },
        {
            title: '今日使用情况',
            key: 'todayUsage',
            render: (_, record: FreeRouteQuota) => {
                const stats = usageStats[record.routeId];
                if (!stats) {
                    return <Spin size="small" />;
                }
                const percentage = record.dailyLimit > 0 
                    ? Math.round((stats.todayUsageCount / record.dailyLimit) * 100) 
                    : 0;
                const status = percentage >= 90 ? 'exception' : percentage >= 70 ? 'active' : 'success';
                
                return (
                    <Space direction="vertical" size="small" style={{ minWidth: 120 }}>
                        <Progress 
                            percent={percentage} 
                            status={status}
                            size="small" 
                            format={() => `${stats.todayUsageCount}/${record.dailyLimit}`}
                        />
                        <Text type="secondary" style={{ fontSize: '12px' }}>
                            剩余: {stats.todayRemainingQuota}
                        </Text>
                    </Space>
                );
            },
            width: 160,
        },
        {
            title: '状态',
            dataIndex: 'isActive',
            key: 'isActive',
            render: (isActive: boolean, record: FreeRouteQuota) => {
                const requireAuth = record.requireAuth;
                return (
                    <Space direction="vertical" size="small">
                        <Tag color={isActive ? 'success' : 'error'}>
                            {isActive ? '启用' : '禁用'}
                        </Tag>
                        {requireAuth && (
                            <Tag color="blue" icon={<SecurityScanOutlined />}>
                                需认证
                            </Tag>
                        )}
                    </Space>
                );
            },
            width: 100,
        },
        {
            title: '最后更新',
            dataIndex: 'updatedAt',
            key: 'updatedAt',
            render: (text: string) => dayjs(text).format('MM-DD HH:mm'),
            width: 120,
        },
        {
            title: '操作',
            key: 'action',
            render: (_, record: FreeRouteQuota) => (
                <Space size="small">
                    <Button
                        type="text"
                        icon={<EditOutlined />}
                        onClick={() => showEditModal(record)}
                        size="small"
                    >
                        编辑
                    </Button>
                    <Button
                        type="text"
                        icon={<BarChartOutlined />}
                        onClick={() => viewAnalytics(record)}
                        size="small"
                    >
                        分析
                    </Button>
                    <Popconfirm
                        title="确定要移除此免费路由配置吗？"
                        onConfirm={() => handleRemove(record.routeId)}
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
                </Space>
            ),
            width: 150,
            fixed: 'right',
        }
    ];

    // 显示添加配置弹窗
    const showAddModal = () => {
        setEditMode(false);
        setCurrentRoute(null);
        form.resetFields();
        setVisible(true);
    };

    // 显示编辑配置弹窗
    const showEditModal = (route: FreeRouteQuota) => {
        setEditMode(true);
        setCurrentRoute(route);
        form.setFieldsValue({
            routeId: route.routeId,
            dailyLimit: route.dailyLimit,
            weeklyLimit: route.weeklyLimit,
            monthlyLimit: route.monthlyLimit,
            ipDailyLimit: route.ipDailyLimit,
            requireAuth: route.requireAuth,
            isActive: route.isActive,
        });
        setVisible(true);
    };

    // 查看分析
    const viewAnalytics = (route: FreeRouteQuota) => {
        setActiveTab('analytics');
        // 这里可以设置选中的路由用于分析
    };

    // 处理移除配置
    const handleRemove = async (routeId: string) => {
        try {
            await freeRouteService.removeFreeRouteConfiguration(routeId);
            message.success('免费路由配置已移除');
            loadFreeRoutes();
        } catch (error) {
            console.error('移除配置失败', error);
            message.error('移除配置失败');
        }
    };

    // 处理取消
    const handleCancel = () => {
        setVisible(false);
        form.resetFields();
    };

    // 处理表单提交
    const handleSubmit = async () => {
        try {
            const values = await form.validateFields();
            
            if (editMode && currentRoute) {
                // 更新配置
                const request: UpdateFreeRouteQuotaRequest = {
                    routeId: values.routeId,
                    dailyLimit: values.dailyLimit,
                    weeklyLimit: values.weeklyLimit,
                    monthlyLimit: values.monthlyLimit,
                    ipDailyLimit: values.ipDailyLimit,
                    requireAuth: values.requireAuth,
                    isActive: values.isActive,
                };
                await freeRouteService.updateFreeRouteQuota(request);
                message.success('配置更新成功');
            } else {
                // 创建新配置
                const request: ConfigureFreeRouteRequest = {
                    routeId: values.routeId,
                    dailyLimit: values.dailyLimit,
                    weeklyLimit: values.weeklyLimit,
                    monthlyLimit: values.monthlyLimit,
                    ipDailyLimit: values.ipDailyLimit,
                    requireAuth: values.requireAuth,
                };
                await freeRouteService.configureFreeRoute(request);
                message.success('免费路由配置成功');
            }

            setVisible(false);
            form.resetFields();
            loadFreeRoutes();
        } catch (error) {
            console.error('提交失败', error);
            message.error('操作失败');
        }
    };

    // 刷新数据
    const handleRefresh = () => {
        loadFreeRoutes();
        if (freeRoutes.length > 0) {
            const routeIds = freeRoutes.map(route => route.routeId);
            loadUsageStats(routeIds);
        }
    };

    // 获取可配置的路由选项
    const getAvailableRoutes = () => {
        const configuredRouteIds = new Set(freeRoutes.map(fr => fr.routeId));
        return routes.filter(route => 
            editMode ? true : !configuredRouteIds.has(route.id)
        );
    };

    // 统计卡片数据
    const getTotalStats = () => {
        const totalRoutes = freeRoutes.length;
        const activeRoutes = freeRoutes.filter(r => r.isActive).length;
        const totalTodayUsage = Object.values(usageStats).reduce(
            (sum, stats) => sum + stats.todayUsageCount, 0
        );
        const totalTodayLimit = freeRoutes.reduce(
            (sum, route) => sum + route.dailyLimit, 0
        );
        
        return {
            totalRoutes,
            activeRoutes,
            totalTodayUsage,
            totalTodayLimit,
            usageRate: totalTodayLimit > 0 ? (totalTodayUsage / totalTodayLimit * 100).toFixed(1) : '0'
        };
    };

    const stats = getTotalStats();

    return (
        <div>
            <Card variant="borderless">
                <div style={{ marginBottom: 24 }}>
                    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: 16 }}>
                        <Title level={2}>免费路由管理</Title>
                        <Space>
                            <Button
                                icon={<ReloadOutlined />}
                                onClick={handleRefresh}
                                loading={loading}
                            >
                                刷新
                            </Button>
                            <Button
                                type="primary"
                                icon={<PlusOutlined />}
                                onClick={showAddModal}
                            >
                                配置免费路由
                            </Button>
                        </Space>
                    </div>

                    {/* 统计概览 */}
                    <Row gutter={16} style={{ marginBottom: 16 }}>
                        <Col span={6}>
                            <Card size="small">
                                <Statistic
                                    title="总路由数"
                                    value={stats.totalRoutes}
                                    prefix={<ApiOutlined />}
                                />
                            </Card>
                        </Col>
                        <Col span={6}>
                            <Card size="small">
                                <Statistic
                                    title="启用路由"
                                    value={stats.activeRoutes}
                                    valueStyle={{ color: '#3f8600' }}
                                />
                            </Card>
                        </Col>
                        <Col span={6}>
                            <Card size="small">
                                <Statistic
                                    title="今日使用"
                                    value={stats.totalTodayUsage}
                                    suffix={`/ ${stats.totalTodayLimit}`}
                                />
                            </Card>
                        </Col>
                        <Col span={6}>
                            <Card size="small">
                                <Statistic
                                    title="今日使用率"
                                    value={parseFloat(stats.usageRate)}
                                    precision={1}
                                    suffix="%"
                                    valueStyle={{ 
                                        color: parseFloat(stats.usageRate) > 80 ? '#cf1322' : '#3f8600' 
                                    }}
                                />
                            </Card>
                        </Col>
                    </Row>
                </div>

                <Tabs activeKey={activeTab} onChange={setActiveTab}>
                    <TabPane tab="配置列表" key="list">
                        {freeRoutes.length === 0 ? (
                            <Empty
                                image={Empty.PRESENTED_IMAGE_SIMPLE}
                                description="暂无免费路由配置"
                            >
                                <Button type="primary" onClick={showAddModal}>
                                    立即配置
                                </Button>
                            </Empty>
                        ) : (
                            <Table
                                columns={columns}
                                dataSource={freeRoutes}
                                rowKey="routeId"
                                loading={loading}
                                pagination={{ 
                                    pageSize: 10,
                                    showSizeChanger: true,
                                    showQuickJumper: true,
                                    showTotal: (total, range) => 
                                        `第 ${range[0]}-${range[1]} 条，共 ${total} 条`
                                }}
                                scroll={{ x: 1200 }}
                            />
                        )}
                    </TabPane>
                    <TabPane tab="使用分析" key="analytics">
                        <FreeRouteAnalytics
                            freeRoutes={freeRoutes}
                            onRouteChange={(routeId) => {
                                // 可以在这里处理路由切换
                                console.log('Analytics route changed:', routeId);
                            }}
                        />
                    </TabPane>
                    <TabPane tab="IP访问控制" key="ip-control">
                        <FreeRouteIpControl
                            freeRoutes={freeRoutes}
                            onRouteChange={(routeId) => {
                                console.log('IP control route changed:', routeId);
                            }}
                        />
                    </TabPane>
                </Tabs>

                {/* 配置表单弹窗 */}
                <Modal
                    title={editMode ? '编辑免费路由配置' : '配置免费路由'}
                    open={visible}
                    onOk={handleSubmit}
                    onCancel={handleCancel}
                    destroyOnClose
                    width={600}
                    okText={editMode ? '更新' : '配置'}
                    cancelText="取消"
                >
                    <Form
                        form={form}
                        layout="vertical"
                        initialValues={{
                            dailyLimit: 1000,
                            weeklyLimit: 7000,
                            monthlyLimit: 30000,
                            ipDailyLimit: 100,
                            requireAuth: false,
                            isActive: true,
                        }}
                    >
                        <Form.Item
                            name="routeId"
                            label="选择路由"
                            rules={[{ required: true, message: '请选择要配置的路由' }]}
                        >
                            <Select
                                placeholder="选择一个路由进行配置"
                                disabled={editMode}
                                showSearch
                                optionFilterProp="children"
                            >
                                {getAvailableRoutes().map(route => (
                                    <Option key={route.id} value={route.id}>
                                        <Space>
                                            <Text code>{route.path}</Text>
                                            <Text type="secondary">
                                                {route.targetUrl}
                                            </Text>
                                        </Space>
                                    </Option>
                                ))}
                            </Select>
                        </Form.Item>

                        <Row gutter={16}>
                            <Col span={12}>
                                <Form.Item
                                    name="dailyLimit"
                                    label="日访问限制"
                                    rules={[
                                        { required: true, message: '请输入日访问限制' },
                                        { type: 'number', min: 1, max: 100000, message: '范围: 1-100000' }
                                    ]}
                                >
                                    <InputNumber
                                        style={{ width: '100%' }}
                                        placeholder="每日最大访问次数"
                                        min={1}
                                        max={100000}
                                    />
                                </Form.Item>
                            </Col>
                            <Col span={12}>
                                <Form.Item
                                    name="weeklyLimit"
                                    label="周访问限制"
                                    rules={[
                                        { required: true, message: '请输入周访问限制' },
                                        { type: 'number', min: 1, max: 700000, message: '范围: 1-700000' }
                                    ]}
                                >
                                    <InputNumber
                                        style={{ width: '100%' }}
                                        placeholder="每周最大访问次数"
                                        min={1}
                                        max={700000}
                                    />
                                </Form.Item>
                            </Col>
                        </Row>

                        <Row gutter={16}>
                            <Col span={12}>
                                <Form.Item
                                    name="monthlyLimit"
                                    label="月访问限制"
                                    rules={[
                                        { required: true, message: '请输入月访问限制' },
                                        { type: 'number', min: 1, max: 3000000, message: '范围: 1-3000000' }
                                    ]}
                                >
                                    <InputNumber
                                        style={{ width: '100%' }}
                                        placeholder="每月最大访问次数"
                                        min={1}
                                        max={3000000}
                                    />
                                </Form.Item>
                            </Col>
                            <Col span={12}>
                                <Form.Item
                                    name="ipDailyLimit"
                                    label="IP日限制"
                                    rules={[
                                        { required: true, message: '请输入IP日限制' },
                                        { type: 'number', min: 1, max: 10000, message: '范围: 1-10000' }
                                    ]}
                                >
                                    <InputNumber
                                        style={{ width: '100%' }}
                                        placeholder="单IP每日最大访问次数"
                                        min={1}
                                        max={10000}
                                    />
                                </Form.Item>
                            </Col>
                        </Row>

                        <Row gutter={16}>
                            <Col span={12}>
                                <Form.Item
                                    name="requireAuth"
                                    label="是否需要认证"
                                    valuePropName="checked"
                                >
                                    <Switch 
                                        checkedChildren="需要认证" 
                                        unCheckedChildren="无需认证" 
                                    />
                                </Form.Item>
                            </Col>
                            {editMode && (
                                <Col span={12}>
                                    <Form.Item
                                        name="isActive"
                                        label="配置状态"
                                        valuePropName="checked"
                                    >
                                        <Switch 
                                            checkedChildren="启用" 
                                            unCheckedChildren="禁用" 
                                        />
                                    </Form.Item>
                                </Col>
                            )}
                        </Row>

                        <Form.Item>
                            <div style={{ 
                                padding: '12px', 
                                backgroundColor: '#f6f8fa', 
                                borderRadius: '6px',
                                border: '1px solid #e1e5e9' 
                            }}>
                                <Text type="secondary" style={{ fontSize: '12px' }}>
                                    <InfoCircleOutlined style={{ marginRight: 4 }} />
                                    配置说明：免费路由将根据设置的限制自动控制访问频次，超出限制的请求将被拒绝。
                                    IP限制独立于总体限制，两者都会生效。
                                </Text>
                            </div>
                        </Form.Item>
                    </Form>
                </Modal>
            </Card>
        </div>
    );
};

export default FreeRouteManagement;