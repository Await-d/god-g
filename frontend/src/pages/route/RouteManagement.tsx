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
    Menu,
    Radio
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
import AdvancedSearchFilter, { AdvancedSearchFilterProps } from '../../components/route/AdvancedSearchFilter';
import { useNavigate } from 'react-router-dom';
import type { Route } from '../../services/routeService';
import type { MenuProps } from 'antd';
import routeService, { RouteCreateData, RouteUpdateData, RouteQueryParams, CustomRoute } from '../../services/routeService';

const { Title } = Typography;
const { Option } = Select;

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

// 添加一个模板选项常量
const templateOptions = [
    { label: '空白模板', value: 'blank', template: '{}' },
    { label: '用户信息', value: 'user', template: '{\n  "id": "{{uuid}}",\n  "name": "{{name}}",\n  "email": "{{email}}",\n  "age": {{number 18 65}},\n  "isActive": {{boolean}},\n  "createdAt": "{{date}}"\n}' },
    { label: '商品列表', value: 'products', template: '{\n  "products": [\n    {{#repeat 5 10}}\n    {\n      "id": "{{uuid}}",\n      "name": "{{commerce.productName}}",\n      "price": {{commerce.price}},\n      "category": "{{commerce.department}}",\n      "inStock": {{boolean}}\n    }{{#unless @last}},{{/unless}}\n    {{/repeat}}\n  ],\n  "total": {{number 10 100}},\n  "page": 1,\n  "pageSize": 10\n}' },
    { label: '错误响应', value: 'error', template: '{\n  "error": true,\n  "code": "{{random "ERROR_001" "ERROR_002" "ERROR_003"}}",\n  "message": "{{random "Invalid request" "Unauthorized" "Resource not found"}}",\n  "timestamp": "{{date}}"\n}' }
];

// 将CustomRoute转换为Route的适配器函数
const adaptCustomRouteToRoute = (customRoute: CustomRoute): Route => {
    return {
        id: customRoute.id,
        name: customRoute.targetUrl.split('/').pop() || customRoute.path, // 使用目标URL的最后一部分作为名称
        path: customRoute.path,
        method: 'GET', // 默认方法，实际应该从服务器获取
        responseType: 'application/json', // 默认响应类型
        isActive: customRoute.isActive,
        createdAt: customRoute.createdAt,
        updatedAt: customRoute.updatedAt
    };
};

// 添加status和tags属性到Route类型
interface RouteWithMeta extends Route {
    status?: 'active' | 'inactive' | 'draft';
    tags?: string[];
}

// 转换Route为RouteFormData
const routeToFormData = (route: Route): RouteFormData => {
    return {
        id: route.id,
        name: route.name,
        path: route.path,
        method: route.method,
        responseType: route.responseType,
        responseTemplate: route.responseTemplate,
        description: route.description,
        status: route.isActive ? 'active' : 'inactive',
        tags: [] // 默认空标签数组
    };
};

const RouteManagement: React.FC = () => {
    const [routes, setRoutes] = useState<RouteWithMeta[]>([]);
    const [selectedRoute, setSelectedRoute] = useState<RouteWithMeta | null>(null);
    const [formModalVisible, setFormModalVisible] = useState<boolean>(false);
    const [detailDrawerVisible, setDetailDrawerVisible] = useState<boolean>(false);
    const [formMode, setFormMode] = useState<'create' | 'edit' | 'view'>('create');
    const [loading, setLoading] = useState<boolean>(true);
    const [searchQuery, setSearchQuery] = useState<string>('');
    const [advancedFilterVisible, setAdvancedFilterVisible] = useState<boolean>(false);
    const [filters, setFilters] = useState<{
        method: string[];
        status: string[];
        tags: string[];
    }>({
        method: [],
        status: [],
        tags: []
    });
    const [pagination, setPagination] = useState({
        current: 1,
        pageSize: 10,
        total: 0
    });
    const navigate = useNavigate();
    const [selectedRowKeys, setSelectedRowKeys] = useState<string[]>([]);
    const [exportVisible, setExportVisible] = useState(false);
    const [exportFormat, setExportFormat] = useState<'json' | 'yaml'>('json');
    const [templateDrawerVisible, setTemplateDrawerVisible] = useState<boolean>(false);

    // 加载路由数据
    const loadRoutes = async (params?: RouteQueryParams) => {
        setLoading(true);
        try {
            const queryParams: RouteQueryParams = {
                page: pagination.current,
                pageSize: pagination.pageSize,
                search: searchQuery,
                ...params
            };

            const response = await routeService.getAllRoutes();

            if (response) {
                // 使用适配器函数转换数据类型
                const adaptedRoutes: RouteWithMeta[] = response.map(customRoute => {
                    const route = adaptCustomRouteToRoute(customRoute);
                    return {
                        ...route,
                        // 添加UI需要的额外属性
                        status: customRoute.isActive ? 'active' : 'inactive',
                        tags: [] // 默认空标签数组
                    };
                });

                setRoutes(adaptedRoutes);
                setPagination({
                    ...pagination,
                    total: adaptedRoutes.length
                });
            } else {
                message.error('获取路由列表失败');
            }
        } catch (error) {
            console.error('加载路由失败:', error);
            message.error('获取路由列表失败');
        } finally {
            setLoading(false);
        }
    };

    // 初始加载
    useEffect(() => {
        loadRoutes();
    }, []);

    // 处理路由提交
    const handleRouteSubmit = async (values: RouteFormData) => {
        setLoading(true);
        try {
            if (formMode === 'create') {
                // 创建新路由
                const routeData: RouteCreateData = {
                    name: values.name,
                    path: values.path,
                    method: values.method,
                    responseType: values.responseType,
                    responseTemplate: values.responseTemplate || '{}',
                    description: values.description,
                    isActive: values.status === 'active'
                };

                const result = await routeService.createRoute(routeData);
                if (result) {
                    message.success('路由创建成功');
                    loadRoutes(); // 重新加载路由列表
                }
            } else if (formMode === 'edit' && selectedRoute) {
                // 更新路由
                const routeData: RouteUpdateData = {
                    name: values.name,
                    path: values.path,
                    method: values.method,
                    responseType: values.responseType,
                    responseTemplate: values.responseTemplate,
                    description: values.description,
                    isActive: values.status === 'active'
                };

                const result = await routeService.updateRoute(selectedRoute.id, routeData);
                if (result) {
                    message.success('路由更新成功');
                    loadRoutes(); // 重新加载路由列表
                }
            }
        } catch (error) {
            console.error('保存路由失败:', error);
            message.error('保存路由失败');
        } finally {
            setLoading(false);
            setFormModalVisible(false);
        }
    };

    // 处理路由删除
    const handleDeleteRoute = (id: string | undefined) => {
        if (!id) return;
        Modal.confirm({
            title: '确认删除',
            content: '确定要删除此路由吗？删除后不可恢复',
            okText: '确认',
            cancelText: '取消',
            onOk: async () => {
                try {
                    const result = await routeService.deleteRoute(id);
                    if (result) {
                        message.success('路由删除成功');
                        loadRoutes(); // 重新加载路由列表
                    } else {
                        message.error('删除路由失败');
                    }
                } catch (error) {
                    console.error('删除路由出错:', error);
                    message.error('删除路由失败');
                }
            }
        });
    };

    // 处理路由状态变更
    const handleStatusChange = async (id: string | undefined, active: boolean) => {
        if (!id) return;
        try {
            let result;
            if (active) {
                result = await routeService.activateRoute(id);
            } else {
                result = await routeService.deactivateRoute(id);
            }

            if (result) {
                message.success(`路由状态已${active ? '激活' : '停用'}`);
                loadRoutes(); // 重新加载路由列表
            } else {
                message.error(`${active ? '激活' : '停用'}路由失败`);
            }
        } catch (error) {
            console.error('更改路由状态出错:', error);
            message.error(`${active ? '激活' : '停用'}路由失败`);
        }
    };

    // 处理高级搜索提交
    const handleAdvancedSearch = (values: any) => {
        console.log('高级搜索条件:', values);
        setFilters(values);
        setAdvancedFilterVisible(false);

        // 使用搜索条件重新加载数据
        loadRoutes({
            method: values.method?.length > 0 ? values.method.join(',') : undefined,
            isActive: values.status?.includes('active') ? true :
                values.status?.includes('inactive') ? false : undefined
        });
    };

    // 处理刷新请求
    const handleRefresh = () => {
        loadRoutes();
    };

    // 处理搜索
    const handleSearch = () => {
        setPagination({ ...pagination, current: 1 }); // 重置到第一页
        loadRoutes({ search: searchQuery });
    };

    // 处理表格分页变化
    const handleTableChange = (pagination: any) => {
        setPagination({
            ...pagination,
            current: pagination.current
        });

        loadRoutes({
            page: pagination.current,
            pageSize: pagination.pageSize
        });
    };

    // 处理路由测试
    const handleTestRoute = (id: string | undefined) => {
        if (id) {
            navigate(`/routes/test/${id}`);
        }
    };

    // 处理路由复制
    const handleDuplicateRoute = async (id: string) => {
        if (!id) return;
        try {
            const result = await routeService.duplicateRoute(id);
            if (result) {
                message.success('路由复制成功');
                loadRoutes(); // 重新加载路由列表
            } else {
                message.error('复制路由失败');
            }
        } catch (error) {
            console.error('复制路由出错:', error);
            message.error('复制路由失败');
        }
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
            filtered = filtered.filter(route => {
                // 将Route的isActive属性映射到status
                const routeStatus = route.isActive ? 'active' : 'inactive';
                return filters.status.includes(routeStatus);
            });
        }

        if (filters.tags && filters.tags.length > 0) {
            filtered = filtered.filter(route => {
                // 处理标签过滤
                if (!route.tags || route.tags.length === 0) return false;
                return route.tags.some(tag => filters.tags.includes(tag));
            });
        }

        return filtered;
    };

    // 批量删除路由
    const handleBatchDelete = () => {
        if (selectedRowKeys.length === 0) {
            message.info('请选择要删除的路由');
            return;
        }

        Modal.confirm({
            title: '批量删除',
            content: `确定要删除选中的 ${selectedRowKeys.length} 个路由吗？删除后不可恢复`,
            okText: '确认',
            cancelText: '取消',
            onOk: async () => {
                try {
                    setLoading(true);
                    const promises = selectedRowKeys.map(id => routeService.deleteRoute(id));
                    const results = await Promise.allSettled(promises);

                    const successCount = results.filter(result => result.status === 'fulfilled').length;
                    const failCount = results.length - successCount;

                    if (failCount > 0) {
                        message.warning(`${successCount}个路由删除成功，${failCount}个路由删除失败`);
                    } else {
                        message.success(`${successCount}个路由删除成功`);
                    }

                    setSelectedRowKeys([]);
                    loadRoutes();
                } catch (error) {
                    console.error('批量删除路由失败:', error);
                    message.error('批量删除路由失败');
                } finally {
                    setLoading(false);
                }
            }
        });
    };

    // 批量激活/停用路由
    const handleBatchStatus = (active: boolean) => {
        if (selectedRowKeys.length === 0) {
            message.info(`请选择要${active ? '激活' : '停用'}的路由`);
            return;
        }

        Modal.confirm({
            title: active ? '批量激活' : '批量停用',
            content: `确定要${active ? '激活' : '停用'}选中的 ${selectedRowKeys.length} 个路由吗？`,
            okText: '确认',
            cancelText: '取消',
            onOk: async () => {
                try {
                    setLoading(true);
                    const changeMethod = active ? routeService.activateRoute : routeService.deactivateRoute;
                    const promises = selectedRowKeys.map(id => changeMethod(id));
                    const results = await Promise.allSettled(promises);

                    const successCount = results.filter(result => result.status === 'fulfilled').length;
                    const failCount = results.length - successCount;

                    if (failCount > 0) {
                        message.warning(`${successCount}个路由${active ? '激活' : '停用'}成功，${failCount}个失败`);
                    } else {
                        message.success(`${successCount}个路由${active ? '激活' : '停用'}成功`);
                    }

                    loadRoutes();
                } catch (error) {
                    console.error(`批量${active ? '激活' : '停用'}路由失败:`, error);
                    message.error(`批量${active ? '激活' : '停用'}路由失败`);
                } finally {
                    setLoading(false);
                }
            }
        });
    };

    // 导出选中路由
    const handleExport = () => {
        // 如果没有选中路由，则导出全部
        const routesToExport = selectedRowKeys.length > 0
            ? routes.filter(route => selectedRowKeys.includes(route.id))
            : routes;

        // 准备导出数据
        const exportData = routesToExport.map(route => {
            const { id, name, path, method, responseType, responseTemplate, description, isActive } = route;
            return { id, name, path, method, responseType, responseTemplate, description, isActive };
        });

        // 根据选择的格式导出
        let content = '';
        let fileExt = '';

        if (exportFormat === 'json') {
            content = JSON.stringify(exportData, null, 2);
            fileExt = 'json';
        } else {
            // 简单的YAML转换 (实际项目中应使用专门的YAML库)
            content = exportData.map(item => {
                return Object.entries(item)
                    .map(([key, value]) => {
                        if (value === null || value === undefined) return '';
                        if (typeof value === 'string') return `${key}: "${value}"`;
                        return `${key}: ${value}`;
                    })
                    .filter(Boolean)
                    .join('\n');
            }).join('\n---\n');
            fileExt = 'yaml';
        }

        // 创建下载链接
        const blob = new Blob([content], { type: 'text/plain' });
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `routes-export-${new Date().toISOString().slice(0, 10)}.${fileExt}`;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);

        // 关闭导出对话框
        setExportVisible(false);
        message.success(`已导出${routesToExport.length}个路由`);
    };

    // 行选择配置
    const rowSelection = {
        selectedRowKeys,
        onChange: (keys: React.Key[]) => setSelectedRowKeys(keys as string[]),
    };

    // 设置表格列配置
    const columns = [
        {
            title: '名称',
            dataIndex: 'name',
            key: 'name',
            render: (text: string, record: RouteWithMeta) => (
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
            dataIndex: 'isActive',
            key: 'status',
            width: 100,
            render: (isActive: boolean, record: RouteWithMeta) => {
                const status = record.status || (isActive ? 'active' : 'inactive');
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
            render: (_: any, record: RouteWithMeta) => {
                // 构建下拉菜单项
                const getMenuItems = (record: RouteWithMeta): MenuProps['items'] => {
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
                    if (record.status !== 'active' && !record.isActive) {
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
                        handleStatusChange(record.id, true);
                    } else if (key === 'deactivate') {
                        handleStatusChange(record.id, false);
                    } else if (key === 'duplicate') {
                        handleDuplicateRoute(record.id);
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
                                items: getMenuItems(record as RouteWithMeta),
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

    // 处理模板选择
    const handleTemplateSelect = (template: string) => {
        if (selectedRoute) {
            // 如果在编辑模式，则直接更新所选路由的响应模板
            const updatedRoute = {
                ...selectedRoute,
                responseTemplate: template
            };
            setSelectedRoute(updatedRoute);
        } else {
            // 在创建模式下，将模板存储到临时状态中
            const tempRoute: Partial<RouteWithMeta> = {
                responseTemplate: template
            };
            setSelectedRoute(tempRoute as RouteWithMeta);
        }
        setTemplateDrawerVisible(false);
        // 将表单设置为编辑模式并打开表单模态框
        setFormMode(selectedRoute ? 'edit' : 'create');
        setFormModalVisible(true);
    };

    return (
        <div className="route-management">
            <Card
                variant="outlined"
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
                                    icon={<PlusOutlined />}
                                    onClick={() => {
                                        setFormMode('create');
                                        setSelectedRoute(null);
                                        setTemplateDrawerVisible(true);
                                    }}
                                >
                                    使用模板
                                </Button>

                                <Dropdown
                                    menu={{
                                        items: [
                                            {
                                                key: 'activate',
                                                label: '批量激活',
                                                icon: <PlayCircleOutlined />,
                                                onClick: () => handleBatchStatus(true)
                                            },
                                            {
                                                key: 'deactivate',
                                                label: '批量停用',
                                                icon: <PauseCircleOutlined />,
                                                onClick: () => handleBatchStatus(false)
                                            },
                                            {
                                                key: 'delete',
                                                label: '批量删除',
                                                icon: <DeleteOutlined />,
                                                danger: true,
                                                onClick: handleBatchDelete
                                            },
                                            {
                                                type: 'divider'
                                            },
                                            {
                                                key: 'export',
                                                label: '导出路由',
                                                icon: <ExportOutlined />,
                                                onClick: () => setExportVisible(true)
                                            }
                                        ]
                                    }}
                                >
                                    <Button icon={<MoreOutlined />}>
                                        批量操作 {selectedRowKeys.length > 0 ? `(${selectedRowKeys.length})` : ''}
                                    </Button>
                                </Dropdown>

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
                    rowSelection={rowSelection}
                    dataSource={getFilteredRoutes()}
                    columns={columns}
                    rowKey="id"
                    loading={loading}
                    pagination={{
                        current: pagination.current,
                        pageSize: pagination.pageSize,
                        total: pagination.total,
                        showSizeChanger: true,
                        showTotal: (total) => `共 ${total} 条记录`
                    }}
                    onChange={handleTableChange}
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
                    initialValues={selectedRoute ? routeToFormData(selectedRoute) : undefined}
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
                        route={selectedRoute as Route}
                        accessLogs={[]}
                        versions={[]}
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
                    value={filters}
                    onChange={(values: any) => setFilters(values)}
                    methodOptions={methodOptions}
                    statusOptions={statusOptions}
                    loading={loading}
                />
            </Drawer>

            {/* 导出对话框 */}
            <Modal
                title="导出路由"
                open={exportVisible}
                onCancel={() => setExportVisible(false)}
                onOk={handleExport}
                okText="导出"
                cancelText="取消"
            >
                <p>即将导出{selectedRowKeys.length > 0 ? `选中的${selectedRowKeys.length}个` : '所有'}路由数据。</p>
                <Radio.Group value={exportFormat} onChange={e => setExportFormat(e.target.value)}>
                    <Radio value="json">JSON格式</Radio>
                    <Radio value="yaml">YAML格式</Radio>
                </Radio.Group>
            </Modal>

            {/* 模板选择抽屉 */}
            <Drawer
                title="选择响应模板"
                width={600}
                placement="right"
                onClose={() => setTemplateDrawerVisible(false)}
                open={templateDrawerVisible}
            >
                <Space direction="vertical" style={{ width: '100%' }}>
                    {templateOptions.map(option => (
                        <Card
                            key={option.value}
                            title={option.label}
                            style={{ marginBottom: 16, cursor: 'pointer' }}
                            hoverable
                            variant="outlined"
                            onClick={() => handleTemplateSelect(option.template)}
                        >
                            <pre style={{ maxHeight: 200, overflow: 'auto' }}>
                                {option.template}
                            </pre>
                        </Card>
                    ))}
                </Space>
            </Drawer>
        </div>
    );
};

export default RouteManagement; 