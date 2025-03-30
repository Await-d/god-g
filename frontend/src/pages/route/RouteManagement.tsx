import React, { useState, useEffect } from 'react';
import {
    Card,
    Table,
    Button,
    Space,
    Tag,
    Drawer,
    Modal,
    message,
    Typography,
    Row,
    Col,
    Input,
    Select,
    Dropdown,
    Menu
} from 'antd';
import {
    PlusOutlined,
    SearchOutlined,
    EditOutlined,
    DeleteOutlined,
    EyeOutlined,
    MoreOutlined,
    ExportOutlined,
    CopyOutlined,
    PlayCircleOutlined,
    PauseCircleOutlined,
    FilterOutlined
} from '@ant-design/icons';
import RouteForm, { RouteFormData } from '../../components/route/RouteForm';
import RouteDetailPanel from '../../components/route/RouteDetailPanel';
import AdvancedSearchFilter from '../../components/route/AdvancedSearchFilter';
import { useNavigate } from 'react-router-dom';
import type { Route } from '../../services/routeService';
import type { MenuProps } from 'antd';

const { Title } = Typography;
const { Option } = Select;

// 模拟路由数据
const mockRoutes: RouteFormData[] = [
    {
        id: '1',
        name: '获取用户列表',
        path: '/api/users',
        method: 'GET',
        status: 'active',
        responseType: 'application/json',
        description: '获取系统中的用户列表，支持分页和筛选',
        tags: ['用户', '基础接口']
    },
    {
        id: '2',
        name: '用户登录',
        path: '/api/auth/login',
        method: 'POST',
        status: 'active',
        responseType: 'application/json',
        description: '用户登录接口，返回JWT令牌',
        tags: ['认证', '基础接口']
    },
    {
        id: '3',
        name: '更新用户信息',
        path: '/api/users/:id',
        method: 'PUT',
        status: 'inactive',
        responseType: 'application/json',
        description: '更新指定用户的个人信息',
        tags: ['用户', '数据修改']
    },
    {
        id: '4',
        name: '删除用户',
        path: '/api/users/:id',
        method: 'DELETE',
        status: 'draft',
        responseType: 'application/json',
        description: '删除指定用户，仅管理员可操作',
        tags: ['用户', '数据修改']
    }
];

// 模拟访问日志数据
const mockAccessLogs = [
    { id: '1', routeId: '1', timestamp: new Date().getTime() - 3600000, ip: '192.168.1.1', method: 'GET', path: '/api/users', status: 200, duration: 45, userAgent: 'Mozilla/5.0' },
    { id: '2', routeId: '1', timestamp: new Date().getTime() - 7200000, ip: '192.168.1.2', method: 'GET', path: '/api/users', status: 200, duration: 38, userAgent: 'Mozilla/5.0' },
    { id: '3', routeId: '1', timestamp: new Date().getTime() - 10800000, ip: '192.168.1.3', method: 'GET', path: '/api/users', status: 400, duration: 120, userAgent: 'Mozilla/5.0' },
];

// 模拟版本历史数据
const mockVersionHistory = [
    { id: '1', routeId: '1', version: '1.0.2', createdAt: new Date().getTime() - 864000000, createdBy: 'admin', description: '添加缓存支持' },
    { id: '2', routeId: '1', version: '1.0.1', createdAt: new Date().getTime() - 1728000000, createdBy: 'admin', description: '修复参数验证bug' },
    { id: '3', routeId: '1', version: '1.0.0', createdAt: new Date().getTime() - 2592000000, createdBy: 'admin', description: '初始版本' },
];

// 方法选项
const methodOptions = [
    { label: 'GET', value: 'GET' },
    { label: 'POST', value: 'POST' },
    { label: 'PUT', value: 'PUT' },
    { label: 'DELETE', value: 'DELETE' },
    { label: 'PATCH', value: 'PATCH' }
];

// 状态选项
const statusOptions = [
    { label: '激活', value: 'active' },
    { label: '停用', value: 'inactive' },
    { label: '草稿', value: 'draft' }
];

const RouteManagement: React.FC = () => {
    const [routes, setRoutes] = useState<RouteFormData[]>(mockRoutes);
    const [selectedRoute, setSelectedRoute] = useState<RouteFormData | null>(null);
    const [formModalVisible, setFormModalVisible] = useState<boolean>(false);
    const [detailDrawerVisible, setDetailDrawerVisible] = useState<boolean>(false);
    const [formMode, setFormMode] = useState<'create' | 'edit' | 'view'>('create');
    const [loading, setLoading] = useState<boolean>(false);
    const [searchQuery, setSearchQuery] = useState<string>('');
    const [advancedFilterVisible, setAdvancedFilterVisible] = useState<boolean>(false);
    const [filters, setFilters] = useState<any>({
        method: [],
        status: [],
        tags: []
    });
    const navigate = useNavigate();

    // 处理路由提交
    const handleRouteSubmit = (values: RouteFormData) => {
        setLoading(true);
        setTimeout(() => {
            if (formMode === 'create') {
                const newRoute = {
                    ...values,
                    id: `${routes.length + 1}`
                };
                setRoutes([...routes, newRoute]);
                message.success('路由创建成功');
            } else if (formMode === 'edit' && selectedRoute) {
                const updatedRoutes = routes.map(route =>
                    route.id === selectedRoute.id ? { ...route, ...values } : route
                );
                setRoutes(updatedRoutes);
                message.success('路由更新成功');
            }
            setLoading(false);
            setFormModalVisible(false);
        }, 500);
    };

    // 处理路由删除
    const handleDeleteRoute = (id: string | undefined) => {
        if (!id) return;
        Modal.confirm({
            title: '确认删除',
            content: '确定要删除此路由吗？删除后不可恢复',
            okText: '确认',
            cancelText: '取消',
            onOk: () => {
                setRoutes(routes.filter(route => route.id !== id));
                message.success('路由删除成功');
            }
        });
    };

    // 处理路由状态变更
    const handleStatusChange = (id: string | undefined, status: 'active' | 'inactive' | 'draft') => {
        if (!id) return;
        const updatedRoutes = routes.map(route =>
            route.id === id ? { ...route, status } : route
        );
        setRoutes(updatedRoutes);
        message.success(`路由状态已更新为 ${status}`);
    };

    // 处理高级搜索提交
    const handleAdvancedSearch = (values: any) => {
        console.log('高级搜索条件:', values);
        setFilters(values);
        setAdvancedFilterVisible(false);
    };

    // 处理刷新请求
    const handleRefresh = () => {
        setLoading(true);
        setTimeout(() => {
            setLoading(false);
            message.success('数据已刷新');
        }, 500);
    };

    // 过滤路由数据
    const getFilteredRoutes = () => {
        let filtered = [...routes];

        // 简单搜索
        if (searchQuery) {
            const query = searchQuery.toLowerCase();
            filtered = filtered.filter(route =>
                route.name.toLowerCase().includes(query) ||
                route.path.toLowerCase().includes(query) ||
                route.description?.toLowerCase().includes(query)
            );
        }

        // 高级过滤
        if (filters.method && filters.method.length > 0) {
            filtered = filtered.filter(route => filters.method.includes(route.method));
        }

        if (filters.status && filters.status.length > 0) {
            filtered = filtered.filter(route => filters.status.includes(route.status));
        }

        if (filters.tags && filters.tags.length > 0) {
            filtered = filtered.filter(route =>
                route.tags?.some(tag => filters.tags.includes(tag))
            );
        }

        return filtered;
    };

    // 处理路由测试
    const handleTestRoute = (id: string | undefined) => {
        if (id) {
            navigate(`/routes/test/${id}`);
        }
    };

    // 设置表格列配置
    const columns = [
        {
            title: '名称',
            dataIndex: 'name',
            key: 'name',
            render: (text: string, record: RouteFormData) => (
                <a onClick={() => {
                    setSelectedRoute(record);
                    setDetailDrawerVisible(true);
                }}>
                    {text}
                </a>
            )
        },
        {
            title: '路径',
            dataIndex: 'path',
            key: 'path',
        },
        {
            title: '方法',
            dataIndex: 'method',
            key: 'method',
            width: 100,
            render: (method: string) => {
                const colorMap: Record<string, string> = {
                    GET: 'green',
                    POST: 'blue',
                    PUT: 'orange',
                    DELETE: 'red',
                    PATCH: 'purple',
                    OPTIONS: 'grey',
                    HEAD: 'cyan'
                };
                return <Tag color={colorMap[method] || 'default'}>{method}</Tag>;
            }
        },
        {
            title: '状态',
            dataIndex: 'status',
            key: 'status',
            width: 100,
            render: (status: string) => {
                const statusConfig: Record<string, { color: string, text: string }> = {
                    active: { color: 'success', text: '激活' },
                    inactive: { color: 'warning', text: '停用' },
                    draft: { color: 'default', text: '草稿' }
                };
                const config = statusConfig[status] || { color: 'default', text: status };
                return <Tag color={config.color}>{config.text}</Tag>;
            }
        },
        {
            title: '标签',
            dataIndex: 'tags',
            key: 'tags',
            render: (tags: string[]) => (
                <span>
                    {tags?.map(tag => <Tag key={tag}>{tag}</Tag>)}
                </span>
            )
        },
        {
            title: '操作',
            key: 'action',
            width: 180,
            render: (_: any, record: RouteFormData) => {
                // 构建下拉菜单项
                const getMenuItems = (): MenuProps['items'] => {
                    const items: MenuProps['items'] = [
                        {
                            key: 'test',
                            icon: <PlayCircleOutlined />,
                            label: '测试路由'
                        },
                        {
                            type: 'divider'
                        }
                    ];

                    // 根据状态动态添加菜单项
                    if (record.status !== 'active') {
                        items.push({
                            key: 'activate',
                            icon: <PlayCircleOutlined />,
                            label: '激活'
                        });
                    } else {
                        items.push({
                            key: 'deactivate',
                            icon: <PauseCircleOutlined />,
                            label: '禁用'
                        });
                    }

                    items.push(
                        {
                            key: 'duplicate',
                            icon: <CopyOutlined />,
                            label: '复制'
                        },
                        {
                            type: 'divider'
                        },
                        {
                            key: 'delete',
                            icon: <DeleteOutlined />,
                            label: '删除',
                            danger: true
                        }
                    );

                    return items;
                };

                // 处理菜单点击
                const handleMenuClick: MenuProps['onClick'] = ({ key }) => {
                    if (key === 'delete') {
                        handleDeleteRoute(record.id);
                    } else if (key === 'test') {
                        handleTestRoute(record.id);
                    } else if (key === 'activate') {
                        handleStatusChange(record.id, 'active');
                    } else if (key === 'deactivate') {
                        handleStatusChange(record.id, 'inactive');
                    } else if (key === 'duplicate') {
                        // 处理复制
                    }
                };

                return (
                    <Space size="middle">
                        <Button
                            type="text"
                            size="small"
                            icon={<EyeOutlined />}
                            onClick={() => {
                                setSelectedRoute(record);
                                setDetailDrawerVisible(true);
                            }}
                        >
                            查看
                        </Button>
                        <Button
                            type="text"
                            size="small"
                            icon={<EditOutlined />}
                            onClick={() => {
                                setSelectedRoute(record);
                                setFormMode('edit');
                                setFormModalVisible(true);
                            }}
                        >
                            编辑
                        </Button>
                        <Dropdown
                            menu={{
                                items: getMenuItems(),
                                onClick: handleMenuClick
                            }}
                        >
                            <Button
                                type="text"
                                size="small"
                                icon={<MoreOutlined />}
                            />
                        </Dropdown>
                    </Space>
                );
            }
        }
    ];

    return (
        <div className="route-management">
            <Card
                variant="default"
                title={
                    <Row justify="space-between" align="middle">
                        <Col>
                            <Title level={4} style={{ marginBottom: 0 }}>路由管理</Title>
                        </Col>
                        <Col>
                            <Space>
                                <Button
                                    type="primary"
                                    icon={<PlusOutlined />}
                                    onClick={() => {
                                        setFormMode('create');
                                        setSelectedRoute(null);
                                        setFormModalVisible(true);
                                    }}
                                >
                                    新建路由
                                </Button>
                                <Button
                                    icon={<FilterOutlined />}
                                    onClick={() => setAdvancedFilterVisible(true)}
                                >
                                    高级筛选
                                </Button>
                            </Space>
                        </Col>
                    </Row>
                }
                extra={
                    <Input.Search
                        placeholder="搜索路由名称或路径"
                        allowClear
                        style={{ width: 250 }}
                        onSearch={value => setSearchQuery(value)}
                    />
                }
            >
                <Table
                    dataSource={getFilteredRoutes()}
                    columns={columns}
                    rowKey="id"
                    loading={loading}
                    pagination={{
                        pageSize: 10,
                        showSizeChanger: true,
                        showTotal: (total) => `共 ${total} 条记录`
                    }}
                />
            </Card>

            {/* 路由表单弹窗 */}
            <Modal
                title={formMode === 'create' ? '创建新路由' : '编辑路由'}
                open={formModalVisible}
                onCancel={() => setFormModalVisible(false)}
                footer={null}
                width={800}
                destroyOnClose
            >
                <RouteForm
                    initialValues={formMode === 'edit' ? selectedRoute : undefined}
                    onSubmit={handleRouteSubmit}
                    onCancel={() => setFormModalVisible(false)}
                    mode={formMode}
                    loading={loading}
                />
            </Modal>

            {/* 路由详情抽屉 */}
            <Drawer
                title="路由详情"
                width={700}
                open={detailDrawerVisible}
                onClose={() => setDetailDrawerVisible(false)}
                extra={
                    <Space>
                        <Button
                            icon={<EditOutlined />}
                            onClick={() => {
                                setDetailDrawerVisible(false);
                                setFormMode('edit');
                                setFormModalVisible(true);
                            }}
                        >
                            编辑
                        </Button>
                        <Button
                            icon={<PlayCircleOutlined />}
                            onClick={() => handleTestRoute(selectedRoute?.id)}
                        >
                            测试
                        </Button>
                    </Space>
                }
            >
                {selectedRoute && (
                    <RouteDetailPanel
                        route={selectedRoute as unknown as Route}
                        accessLogs={mockAccessLogs.filter(log => log.routeId === selectedRoute.id)}
                        versions={mockVersionHistory.filter(v => v.routeId === selectedRoute.id)}
                        loading={loading}
                        versionLoading={loading}
                        onRefreshLogs={handleRefresh}
                        onRollbackVersion={(version) => console.log(`回滚到版本 ${version}`)}
                    />
                )}
            </Drawer>

            {/* 高级筛选抽屉 */}
            <Drawer
                title="高级筛选"
                width={360}
                open={advancedFilterVisible}
                onClose={() => setAdvancedFilterVisible(false)}
                footer={
                    <div style={{ textAlign: 'right' }}>
                        <Button style={{ marginRight: 8 }} onClick={() => setAdvancedFilterVisible(false)}>
                            取消
                        </Button>
                        <Button type="primary" onClick={() => handleAdvancedSearch(filters)}>
                            应用筛选
                        </Button>
                    </div>
                }
            >
                <AdvancedSearchFilter
                    initialValues={filters}
                    methodOptions={methodOptions}
                    statusOptions={statusOptions}
                    onValuesChange={(changedValues, allValues) => setFilters(allValues)}
                />
            </Drawer>
        </div>
    );
};

export default RouteManagement; 