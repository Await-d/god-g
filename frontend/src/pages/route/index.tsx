import React, { useState, useEffect } from 'react';
import {
    Space,
    Table,
    Button,
    message,
    Popconfirm,
    Card,
    Tag,
    Input,
    Select,
    Switch,
    Tooltip,
    Badge,
    Modal,
    Spin,
    Typography,
    Empty
} from 'antd';
import {
    PlusOutlined,
    SearchOutlined,
    ReloadOutlined,
    EditOutlined,
    DeleteOutlined,
    LinkOutlined,
    EyeOutlined
} from '@ant-design/icons';
import routeService from '@/services/routeService';
import {
    Route,
    RouteQueryParams,
    CustomRouteTargetType,
    CustomRouteResponseType,
    RouteExecuteResponse,
    RouteList
} from '@/types/route';
import { useNavigate } from 'react-router-dom';
import dayjs from 'dayjs';
import RouteFormModal from './components/RouteFormModal';

const { Option } = Select;
const { Text } = Typography;

/**
 * 路由目标类型标签颜色映射
 */
const targetTypeColors = {
    [CustomRouteTargetType.Text]: 'blue',
    [CustomRouteTargetType.Image]: 'purple',
    [CustomRouteTargetType.Music]: 'green',
    [CustomRouteTargetType.Video]: 'magenta',
    [CustomRouteTargetType.ExternalUrl]: 'orange'
};

/**
 * 路由目标类型名称映射
 */
const targetTypeNames = {
    [CustomRouteTargetType.Text]: '文字',
    [CustomRouteTargetType.Image]: '图片',
    [CustomRouteTargetType.Music]: '音乐',
    [CustomRouteTargetType.Video]: '视频',
    [CustomRouteTargetType.ExternalUrl]: '外部URL'
};

/**
 * 路由响应类型名称映射
 */
const responseTypeNames = {
    [CustomRouteResponseType.Text]: '文本',
    [CustomRouteResponseType.Json]: 'JSON',
    [CustomRouteResponseType.Html]: 'HTML',
    [CustomRouteResponseType.Image]: '图片',
    [CustomRouteResponseType.Video]: '视频',
    [CustomRouteResponseType.Audio]: '音频',
    [CustomRouteResponseType.FileStream]: '文件流',
    [CustomRouteResponseType.Xml]: 'XML'
};

/**
 * 路由列表页面
 */
const RoutePage: React.FC = () => {
    const navigate = useNavigate();
    const [loading, setLoading] = useState<boolean>(false);
    const [routes, setRoutes] = useState<RouteList[]>([]);
    const [pagination, setPagination] = useState({
        current: 1,
        pageSize: 10,
        total: 0
    });
    const [filters, setFilters] = useState<RouteQueryParams>({});
    const [showCreateModal, setShowCreateModal] = useState<boolean>(false);
    const [editingRoute, setEditingRoute] = useState<Route | null>(null);

    // 预览相关状态
    const [previewVisible, setPreviewVisible] = useState<boolean>(false);
    const [previewLoading, setPreviewLoading] = useState<boolean>(false);
    const [previewResult, setPreviewResult] = useState<RouteExecuteResponse | null>(null);
    const [previewError, setPreviewError] = useState<string>('');
    const [previewingRoute, setPreviewingRoute] = useState<RouteList | null>(null);

    /**
     * 获取API基础URL
     */
    const getApiBaseUrl = () => {
        // 从window全局对象中获取配置
        const config = (window as any).GODAPI_CONFIG;
        // 如果配置不存在，使用默认值
        if (!config) {
            return '/api';
        }
        return config.baseURL || '/api';
    };

    /**
     * 打开真实API路由地址
     */
    const openApiRoute = (path: string) => {
        const baseUrl = getApiBaseUrl();
        const apiUrl = `${baseUrl}${path.startsWith('/') ? path : `/${path}`}`;
        window.open(apiUrl, '_blank');
    };

    /**
     * 加载路由列表
     */
    const loadRoutes = async (page: number = 1, pageSize: number = 10) => {
        try {
            setLoading(true);
            const params: RouteQueryParams = {
                ...filters,
                pageIndex: page,
                pageSize
            };

            const response = await routeService.getRoutes(params);
            if (response) {
                setRoutes(response.items);
                setPagination({
                    current: response.page || 1,
                    pageSize: response.pageSize,
                    total: response.total || 0
                });
            }
        } catch (error) {
            console.error('加载路由列表失败:', error);
            message.error('加载路由列表失败');
        } finally {
            setLoading(false);
        }
    };

    /**
     * 初始加载
     */
    useEffect(() => {
        loadRoutes();
    }, []);

    /**
     * 处理表格变更
     */
    const handleTableChange = (pagination: any) => {
        loadRoutes(pagination.current, pagination.pageSize);
    };

    /**
     * 处理搜索
     */
    const handleSearch = (value: string) => {
        const newFilters = { ...filters, keyword: value };
        setFilters(newFilters);
        loadRoutes(1, pagination.pageSize);
    };

    /**
     * 处理过滤器变更
     */
    const handleFilterChange = (key: string, value: any) => {
        const newFilters = { ...filters } as any;
        newFilters[key] = value;
        if (value === undefined || value === null || value === '') {
            delete newFilters[key];
        }
        setFilters(newFilters);
        loadRoutes(1, pagination.pageSize);
    };

    /**
     * 处理删除路由
     */
    const handleDelete = async (id: string) => {
        try {
            setLoading(true);
            const success = await routeService.deleteRoute(id);
            if (success) {
                message.success('删除路由成功');
                loadRoutes(pagination.current, pagination.pageSize);
            } else {
                message.error('删除路由失败');
            }
        } catch (error) {
            console.error('删除路由失败:', error);
            message.error('删除路由失败');
        } finally {
            setLoading(false);
        }
    };

    /**
     * 切换路由活跃状态
     */
    const toggleRouteActive = async (id: string, isActive: boolean) => {
        try {
            setLoading(true);
            const success = await routeService.toggleRouteActive(id, isActive);
            if (success) {
                message.success(`${isActive ? '启用' : '禁用'}路由成功`);
                loadRoutes(pagination.current, pagination.pageSize);
            } else {
                message.error(`${isActive ? '启用' : '禁用'}路由失败`);
            }
        } catch (error) {
            console.error(`${isActive ? '启用' : '禁用'}路由失败:`, error);
            message.error(`${isActive ? '启用' : '禁用'}路由失败`);
        } finally {
            setLoading(false);
        }
    };

    /**
     * 处理编辑路由
     */
    const handleEdit = (record: Route) => {
        setEditingRoute(record);
        setShowCreateModal(true);
    };

    /**
     * 处理创建/编辑完成
     */
    const handleFormFinish = () => {
        setShowCreateModal(false);
        setEditingRoute(null);
        loadRoutes(pagination.current, pagination.pageSize);
    };

    /**
     * 预览路由
     */
    const previewRoute = async (path: string, record: RouteList) => {
        try {
            setPreviewVisible(true);
            setPreviewLoading(true);
            setPreviewError('');
            setPreviewingRoute(record);

            // 调用路由执行接口
            const result = await routeService.executeRoute(
                path,
                undefined,  // 不传递参数
                undefined   // 不传递密码
            );

            setPreviewResult(result);
        } catch (error: any) {
            console.error('预览路由失败:', error);
            setPreviewError(error.message || '预览失败，请检查路由配置');
            setPreviewResult(null);
        } finally {
            setPreviewLoading(false);
        }
    };

    /**
     * 关闭预览模态框
     */
    const handleClosePreview = () => {
        setPreviewVisible(false);
        setPreviewingRoute(null);
        setPreviewResult(null);
        setPreviewError('');
    };

    /**
     * 渲染预览结果
     */
    const renderPreviewContent = () => {
        if (previewLoading) {
            return (
                <div style={{ textAlign: 'center', padding: '30px 0' }}>
                    <Spin>
                        <div style={{ padding: '30px', textAlign: 'center' }}>
                            <Text>预览加载中...</Text>
                        </div>
                    </Spin>
                </div>
            );
        }

        if (previewError) {
            return (
                <div style={{ textAlign: 'center', padding: '20px 0' }}>
                    <Text type="danger">{previewError}</Text>
                </div>
            );
        }

        if (!previewResult) {
            return <Empty description="暂无预览数据" />;
        }

        // 确保previewingRoute不为空
        if (!previewingRoute) {
            return <Empty description="无法确定路由信息" />;
        }

        // 获取响应类型
        const responseType = previewingRoute.responseType;

        return (
            <div>
                <div style={{ marginBottom: 16 }}>
                    <Text type="secondary">响应类型: {previewResult.responseTypeName}</Text>
                </div>

                {/* 内容展示 */}
                {(responseType === CustomRouteResponseType.Text ||
                    responseType === CustomRouteResponseType.Html ||
                    responseType === CustomRouteResponseType.Xml) && (
                        <Card
                            size="small"
                            title="内容"
                            style={{ marginTop: 16 }}
                            styles={{ body: { maxHeight: '300px', overflow: 'auto' } }}
                        >
                            <pre style={{ whiteSpace: 'pre-wrap', wordBreak: 'break-all' }}>
                                {previewResult.content}
                            </pre>
                        </Card>
                    )}

                {/* JSON数据 */}
                {responseType === CustomRouteResponseType.Json && previewResult.jsonData && (
                    <Card
                        size="small"
                        title="JSON数据"
                        style={{ marginTop: 16 }}
                        styles={{ body: { maxHeight: '300px', overflow: 'auto' } }}
                    >
                        <pre style={{ whiteSpace: 'pre-wrap', wordBreak: 'break-all' }}>
                            {JSON.stringify(previewResult.jsonData, null, 2)}
                        </pre>
                    </Card>
                )}

                {/* 重定向URL */}
                {previewResult.redirectUrl && (
                    <Card size="small" title="重定向URL" style={{ marginTop: 16 }}>
                        <a href={previewResult.redirectUrl} target="_blank" rel="noopener noreferrer">
                            {previewResult.redirectUrl}
                        </a>
                    </Card>
                )}

                {/* 文件路径 */}
                {previewResult.filePaths && previewResult.filePaths.length > 0 && (
                    <Card
                        size="small"
                        title="文件路径"
                        style={{ marginTop: 16 }}
                        styles={{ body: { maxHeight: '300px', overflow: 'auto' } }}
                    >
                        <ul>
                            {previewResult.filePaths.map((path: string, index: number) => (
                                <li key={index}>
                                    <Text copyable>{path}</Text>
                                </li>
                            ))}
                        </ul>
                    </Card>
                )}

                {/* 图片预览 */}
                {responseType === CustomRouteResponseType.Image && previewResult.filePaths && previewResult.filePaths.length > 0 && (
                    <Card
                        size="small"
                        title="图片预览"
                        style={{ marginTop: 16 }}
                        styles={{ body: { textAlign: 'center' } }}
                    >
                        <img
                            src={previewResult.filePaths[0]}
                            alt="图片预览"
                            style={{ maxWidth: '100%', maxHeight: '300px' }}
                        />
                    </Card>
                )}

                {/* 执行信息 */}
                <div style={{ marginTop: 16 }}>
                    <Text type="secondary">
                        执行时间: {previewResult.executionTimeMs}ms |
                        {previewResult.isFromCache ? ' 来自缓存' : ' 实时生成'}
                    </Text>
                </div>
            </div>
        );
    };

    /**
     * 表格列定义
     */
    const columns = [
        {
            title: '名称',
            dataIndex: 'name',
            key: 'name',
            width: 180,
            render: (text: string, record: RouteList) => (
                <Space>
                    {text}
                </Space>
            )
        },
        {
            title: '路径',
            dataIndex: 'path',
            key: 'path',
            width: 180,
            render: (text: string) => (
                <Tooltip title={text}>
                    <div style={{ maxWidth: 160, overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>
                        {text}
                    </div>
                </Tooltip>
            )
        },
        {
            title: '目标类型',
            dataIndex: 'targetType',
            key: 'targetType',
            width: 120,
            render: (type: CustomRouteTargetType) => (
                <Tag color={targetTypeColors[type] || 'default'}>
                    {targetTypeNames[type] || '未知'}
                </Tag>
            )
        },
        {
            title: '响应类型',
            dataIndex: 'responseType',
            key: 'responseType',
            width: 120,
            render: (type: CustomRouteResponseType) => (
                <Tag>
                    {responseTypeNames[type] || '未知'}
                </Tag>
            )
        },
        {
            title: '状态',
            dataIndex: 'isActive',
            key: 'isActive',
            width: 80,
            render: (isActive: boolean, record: RouteList) => (
                <Switch
                    checked={isActive}
                    size="small"
                    onChange={(checked) => toggleRouteActive(record.id, checked)}
                />
            )
        },
        {
            title: '创建时间',
            dataIndex: 'createdAt',
            key: 'createdAt',
            width: 160,
            render: (text: string) => dayjs(text).format('YYYY-MM-DD HH:mm')
        },
        {
            title: '操作',
            key: 'action',
            width: 230,
            render: (_: any, record: RouteList) => (
                <Space size="small">
                    <Tooltip title="预览">
                        <Button
                            type="link"
                            size="small"
                            icon={<EyeOutlined />}
                            onClick={() => previewRoute(record.path, record)}
                        />
                    </Tooltip>
                    <Tooltip title="跳转到API地址">
                        <Button
                            type="primary"
                            size="small"
                            icon={<LinkOutlined />}
                            onClick={() => openApiRoute(record.path)}
                        >
                            跳转
                        </Button>
                    </Tooltip>
                    <Tooltip title="编辑">
                        <Button
                            type="link"
                            size="small"
                            icon={<EditOutlined />}
                            onClick={() => handleEdit(record as unknown as Route)}
                        />
                    </Tooltip>
                    <Popconfirm
                        title="确定要删除该路由吗？"
                        onConfirm={() => handleDelete(record.id)}
                    >
                        <Tooltip title="删除">
                            <Button
                                type="link"
                                size="small"
                                danger
                                icon={<DeleteOutlined />}
                            />
                        </Tooltip>
                    </Popconfirm>
                </Space>
            )
        }
    ];

    return (
        <Card
            title="自定义路由管理"
            extra={
                <Space>
                    <Button
                        type="primary"
                        icon={<PlusOutlined />}
                        onClick={() => {
                            setEditingRoute(null);
                            setShowCreateModal(true);
                        }}
                    >
                        创建路由
                    </Button>
                    <Button
                        icon={<ReloadOutlined />}
                        onClick={() => loadRoutes(pagination.current, pagination.pageSize)}
                    >
                        刷新
                    </Button>
                </Space>
            }
        >
            <div style={{ marginBottom: 16 }}>
                <Space size="middle">
                    <Input.Search
                        placeholder="搜索路由名称或路径"
                        allowClear
                        enterButton={<SearchOutlined />}
                        onSearch={handleSearch}
                        style={{ width: 300 }}
                    />
                    <Select
                        placeholder="目标类型"
                        allowClear
                        style={{ width: 140 }}
                        onChange={(value) => handleFilterChange('targetType', value)}
                    >
                        {Object.entries(targetTypeNames).map(([value, name]) => (
                            <Option key={value} value={value}>
                                {name}
                            </Option>
                        ))}
                    </Select>
                    <Select
                        placeholder="响应类型"
                        allowClear
                        style={{ width: 140 }}
                        onChange={(value) => handleFilterChange('responseType', value)}
                    >
                        {Object.entries(responseTypeNames).map(([value, name]) => (
                            <Option key={value} value={value}>
                                {name}
                            </Option>
                        ))}
                    </Select>
                    <Select
                        placeholder="状态"
                        allowClear
                        style={{ width: 100 }}
                        onChange={(value) => handleFilterChange('isActive', value)}
                    >
                        <Option value="true">已启用</Option>
                        <Option value="false">已禁用</Option>
                    </Select>
                </Space>
            </div>

            <Table
                rowKey="id"
                columns={columns}
                dataSource={routes}
                pagination={{
                    ...pagination,
                    showSizeChanger: true,
                    showQuickJumper: true,
                    showTotal: (total) => `共 ${total} 条记录`
                }}
                loading={loading}
                onChange={handleTableChange}
                scroll={{ x: 1200 }}
            />

            {showCreateModal && (
                <RouteFormModal
                    visible={showCreateModal}
                    route={editingRoute}
                    onCancel={() => {
                        setShowCreateModal(false);
                        setEditingRoute(null);
                    }}
                    onFinish={handleFormFinish}
                />
            )}

            {/* 预览模态框 */}
            <Modal
                title={previewingRoute ? `预览路由: ${previewingRoute.name}` : "路由预览"}
                open={previewVisible}
                width={700}
                onCancel={handleClosePreview}
                footer={[
                    <Button key="close" onClick={handleClosePreview}>
                        关闭
                    </Button>
                ]}
            >
                {renderPreviewContent()}
            </Modal>
        </Card>
    );
};

export default RoutePage; 