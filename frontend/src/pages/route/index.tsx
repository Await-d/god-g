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
    Empty,
    Alert,
    List,
    Descriptions
} from 'antd';
import {
    PlusOutlined,
    SearchOutlined,
    ReloadOutlined,
    EditOutlined,
    DeleteOutlined,
    LinkOutlined,
    EyeOutlined,
    FileTextOutlined,
    Html5Outlined,
    FileOutlined,
    FileImageOutlined,
    AudioOutlined,
    VideoCameraOutlined,
    CopyOutlined,
    InfoCircleOutlined,
    WarningOutlined,
    DownloadOutlined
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
import styles from './index.module.css';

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
    const handleTableChange = (pagination: any, filters: any, sorter: any) => {
        // 处理排序
        const newFilters = { ...filters } as RouteQueryParams;

        // 如果有排序字段，添加到过滤器
        if (sorter && sorter.field) {
            newFilters.orderBy = sorter.field;
            newFilters.isAscending = sorter.order === 'ascend';
        }

        setFilters(newFilters);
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

            // 检查返回结果
            if (!result) {
                setPreviewError('未获取到预览数据');
                setPreviewResult(null);
                return;
            }

            // 根据响应类型处理数据
            // 如果返回了响应类型但没有适当的数据字段，尝试转换
            if (result.responseType === CustomRouteResponseType.Json && !result.jsonData && result.content) {
                try {
                    result.jsonData = JSON.parse(result.content);
                } catch (e) {
                    console.warn('无法解析JSON:', result.content);
                }
            }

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
     * 根据响应类型获取适当的图标
     */
    const getResponseTypeIcon = (responseType?: number) => {
        // 如果没有提供响应类型，使用默认值
        const type = responseType !== undefined ? responseType : CustomRouteResponseType.Text;

        switch (type) {
            case CustomRouteResponseType.Text:
                return <FileTextOutlined style={{ marginRight: 8 }} />;
            case CustomRouteResponseType.Html:
                return <Html5Outlined style={{ marginRight: 8 }} />;
            case CustomRouteResponseType.Json:
                return <FileOutlined style={{ marginRight: 8 }} />;
            case CustomRouteResponseType.Xml:
                return <FileTextOutlined style={{ marginRight: 8 }} />;
            case CustomRouteResponseType.Image:
                return <FileImageOutlined style={{ marginRight: 8 }} />;
            case CustomRouteResponseType.Audio:
                return <AudioOutlined style={{ marginRight: 8 }} />;
            case CustomRouteResponseType.Video:
                return <VideoCameraOutlined style={{ marginRight: 8 }} />;
            case CustomRouteResponseType.FileStream:
                return <FileOutlined style={{ marginRight: 8 }} />;
            default:
                return <FileOutlined style={{ marginRight: 8 }} />;
        }
    };

    /**
     * 渲染预览结果
     */
    const renderPreviewContent = () => {
        if (previewLoading) {
            return (
                <div style={{ display: 'flex', flexDirection: 'column', alignItems: 'center', justifyContent: 'center', padding: '40px 0' }}>
                    <Spin size="large">
                        <div style={{ padding: '20px', textAlign: 'center' }}>
                            <Text>预览加载中...</Text>
                        </div>
                    </Spin>
                </div>
            );
        }

        if (previewError) {
            return (
                <div style={{ textAlign: 'center', padding: '30px 0' }}>
                    <div style={{ marginBottom: 16 }}>
                        <WarningOutlined style={{ fontSize: 32, color: '#ff4d4f' }} />
                    </div>
                    <Text type="danger" strong style={{ fontSize: 16 }}>{previewError}</Text>
                </div>
            );
        }

        if (!previewResult) {
            return (
                <Empty
                    image={Empty.PRESENTED_IMAGE_SIMPLE}
                    description="暂无预览数据"
                    style={{ margin: '40px 0' }}
                />
            );
        }

        // 确保previewingRoute不为空
        if (!previewingRoute) {
            return <Empty description="无法确定路由信息" />;
        }

        return (
            <div className={styles['route-preview-content']}>
                {/* 响应概览 */}
                <Card
                    size="small"
                    title={<Space><InfoCircleOutlined /> 响应信息</Space>}
                    bordered={false}
                    style={{ marginBottom: 16 }}
                >
                    <Descriptions column={{ xs: 1, sm: 2, md: 3 }} size="small">
                        <Descriptions.Item label="响应类型">
                            <Space>
                                {getResponseTypeIcon(previewResult.responseType)}
                                {previewResult.responseTypeName}
                            </Space>
                        </Descriptions.Item>
                        <Descriptions.Item label="内容类型">{previewResult.contentType}</Descriptions.Item>
                        <Descriptions.Item label="执行时间">
                            {previewResult.executionTimeMs} ms
                            {previewResult.isFromCache && <Tag color="blue" style={{ marginLeft: 8 }}>来自缓存</Tag>}
                        </Descriptions.Item>
                    </Descriptions>
                </Card>

                {/* 文本内容 - 根据实际内容而非路由配置的类型来显示 */}
                {previewResult.content && (
                    <Card
                        size="small"
                        title={
                            <Space>
                                {getResponseTypeIcon(previewResult.responseType)}
                                {previewResult.responseType === CustomRouteResponseType.Html ? 'HTML内容' :
                                    previewResult.responseType === CustomRouteResponseType.Json ? 'JSON内容' :
                                        previewResult.responseType === CustomRouteResponseType.Xml ? 'XML内容' : '文本内容'}
                            </Space>
                        }
                        style={{ marginBottom: 16 }}
                        styles={{ body: { maxHeight: '300px', overflow: 'auto' } }}
                        extra={
                            <Tooltip title="复制内容">
                                <Button
                                    type="text"
                                    icon={<CopyOutlined />}
                                    onClick={() => {
                                        navigator.clipboard.writeText(previewResult.content || '');
                                        message.success('内容已复制到剪贴板');
                                    }}
                                />
                            </Tooltip>
                        }
                    >
                        {/* 对HTML内容特殊处理 */}
                        {previewResult.responseType === CustomRouteResponseType.Html ? (
                            <div>
                                <Alert
                                    message="HTML内容预览"
                                    description="以下是HTML内容的渲染效果。"
                                    type="info"
                                    showIcon
                                    style={{ marginBottom: 8 }}
                                />
                                <iframe
                                    srcDoc={previewResult.content}
                                    title="HTML预览"
                                    style={{ width: '100%', height: '280px', border: 'none', borderRadius: '4px', backgroundColor: '#f5f5f5' }}
                                    sandbox="allow-same-origin allow-scripts"
                                />
                            </div>
                        ) : (
                            <pre style={{
                                whiteSpace: 'pre-wrap',
                                wordBreak: 'break-all',
                                backgroundColor: '#f5f5f5',
                                padding: '8px',
                                borderRadius: '4px',
                                fontSize: '13px',
                                fontFamily: 'monospace'
                            }}>
                                {previewResult.content}
                            </pre>
                        )}
                    </Card>
                )}

                {/* JSON数据 */}
                {previewResult.jsonData && (
                    <Card
                        size="small"
                        title={<Space><FileOutlined /> JSON数据</Space>}
                        style={{ marginBottom: 16 }}
                        styles={{ body: { maxHeight: '300px', overflow: 'auto' } }}
                        extra={
                            <Tooltip title="复制JSON">
                                <Button
                                    type="text"
                                    icon={<CopyOutlined />}
                                    onClick={() => {
                                        navigator.clipboard.writeText(JSON.stringify(previewResult.jsonData, null, 2) || '');
                                        message.success('JSON已复制到剪贴板');
                                    }}
                                />
                            </Tooltip>
                        }
                    >
                        <pre style={{
                            whiteSpace: 'pre-wrap',
                            wordBreak: 'break-all',
                            backgroundColor: '#f5f5f5',
                            padding: '8px',
                            borderRadius: '4px',
                            fontSize: '13px',
                            fontFamily: 'monospace'
                        }}>
                            {JSON.stringify(previewResult.jsonData, null, 2)}
                        </pre>
                    </Card>
                )}

                {/* 重定向URL */}
                {previewResult.redirectUrl && (
                    <Card
                        size="small"
                        title={<Space><LinkOutlined /> 重定向URL</Space>}
                        style={{ marginBottom: 16 }}
                        extra={
                            <Button
                                type="primary"
                                size="small"
                                icon={<LinkOutlined />}
                                onClick={() => window.open(previewResult.redirectUrl, '_blank')}
                            >
                                访问
                            </Button>
                        }
                    >
                        <Input
                            value={previewResult.redirectUrl}
                            readOnly
                            addonAfter={
                                <Tooltip title="复制URL">
                                    <CopyOutlined
                                        onClick={() => {
                                            navigator.clipboard.writeText(previewResult.redirectUrl);
                                            message.success('URL已复制到剪贴板');
                                        }}
                                        style={{ cursor: 'pointer' }}
                                    />
                                </Tooltip>
                            }
                        />
                    </Card>
                )}

                {/* 文件路径 */}
                {previewResult.filePaths && previewResult.filePaths.length > 0 && (
                    <Card
                        size="small"
                        title={<Space><FileOutlined /> 文件路径</Space>}
                        style={{ marginBottom: 16 }}
                        styles={{ body: { maxHeight: '300px', overflow: 'auto' } }}
                    >
                        <List
                            itemLayout="horizontal"
                            dataSource={previewResult.filePaths}
                            renderItem={(path: string, index: number) => (
                                <List.Item
                                    actions={[
                                        <Button
                                            key="copy"
                                            type="link"
                                            icon={<CopyOutlined />}
                                            onClick={() => {
                                                navigator.clipboard.writeText(path);
                                                message.success('文件路径已复制');
                                            }}
                                        >
                                            复制
                                        </Button>,
                                        <Button
                                            key="open"
                                            type="link"
                                            icon={<LinkOutlined />}
                                            onClick={() => window.open(path, '_blank')}
                                        >
                                            打开
                                        </Button>
                                    ]}
                                >
                                    <List.Item.Meta
                                        avatar={<FileOutlined />}
                                        title={`文件 ${index + 1}`}
                                        description={path}
                                    />
                                </List.Item>
                            )}
                        />
                    </Card>
                )}

                {/* 图片预览 */}
                {previewResult.responseType === CustomRouteResponseType.Image &&
                    previewResult.filePaths && previewResult.filePaths.length > 0 && (
                        <Card
                            size="small"
                            title={<Space><FileImageOutlined /> 图片预览</Space>}
                            style={{ marginBottom: 16 }}
                            styles={{ body: { textAlign: 'center', padding: '16px' } }}
                            extra={
                                <Button
                                    type="link"
                                    icon={<DownloadOutlined />}
                                    onClick={() => {
                                        const a = document.createElement('a');
                                        a.href = previewResult.filePaths[0];
                                        a.download = previewResult.filePaths[0].split('/').pop() || 'image';
                                        document.body.appendChild(a);
                                        a.click();
                                        document.body.removeChild(a);
                                    }}
                                >
                                    下载
                                </Button>
                            }
                        >
                            <div style={{
                                display: 'flex',
                                justifyContent: 'center',
                                alignItems: 'center',
                                backgroundColor: '#f0f0f0',
                                borderRadius: '4px',
                                minHeight: '200px',
                                padding: '8px'
                            }}>
                                <img
                                    src={previewResult.filePaths[0]}
                                    alt="图片预览"
                                    style={{
                                        maxWidth: '100%',
                                        maxHeight: '300px',
                                        boxShadow: '0 2px 8px rgba(0,0,0,0.15)',
                                        borderRadius: '2px'
                                    }}
                                />
                            </div>
                        </Card>
                    )}

                {/* 视频预览 */}
                {previewResult.responseType === CustomRouteResponseType.Video &&
                    previewResult.filePaths && previewResult.filePaths.length > 0 && (
                        <Card
                            size="small"
                            title={<Space><VideoCameraOutlined /> 视频预览</Space>}
                            style={{ marginBottom: 16 }}
                            styles={{ body: { textAlign: 'center', padding: '16px' } }}
                        >
                            <div style={{
                                backgroundColor: '#000',
                                borderRadius: '4px',
                                padding: '8px'
                            }}>
                                <video
                                    src={previewResult.filePaths[0]}
                                    controls
                                    style={{ maxWidth: '100%', maxHeight: '300px' }}
                                />
                            </div>
                        </Card>
                    )}

                {/* 音频预览 */}
                {previewResult.responseType === CustomRouteResponseType.Audio &&
                    previewResult.filePaths && previewResult.filePaths.length > 0 && (
                        <Card
                            size="small"
                            title={<Space><AudioOutlined /> 音频预览</Space>}
                            style={{ marginBottom: 16 }}
                            styles={{ body: { padding: '16px' } }}
                        >
                            <div style={{
                                backgroundColor: '#f5f5f5',
                                borderRadius: '4px',
                                padding: '16px'
                            }}>
                                <audio
                                    src={previewResult.filePaths[0]}
                                    controls
                                    style={{ width: '100%' }}
                                />
                            </div>
                        </Card>
                    )}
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
            title: '访问次数',
            dataIndex: 'accessCount',
            key: 'accessCount',
            width: 100,
            sorter: true,
            sortDirections: ['descend', 'ascend'] as any,
            render: (count: number) => (
                <Badge
                    count={count || 0}
                    overflowCount={9999}
                    showZero
                    style={{
                        backgroundColor: count > 0 ? '#1677ff' : '#d9d9d9',
                        fontSize: '12px',
                        padding: '0 6px'
                    }}
                />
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
            title={
                <Space size="middle">
                    <span>自定义路由管理</span>
                    <Tag color="blue">{routes.length > 0 ? `共${pagination.total}条` : '暂无数据'}</Tag>
                </Space>
            }
            className={styles['route-management-card']}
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
            <div style={{ marginBottom: 16, backgroundColor: '#f5f5f5', padding: '16px', borderRadius: '4px' }}>
                <Space size="middle" wrap>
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
                    <Select
                        placeholder="访问量"
                        allowClear
                        style={{ width: 110 }}
                        onChange={(value) => handleFilterChange('accessCountFilter', value)}
                    >
                        <Option value="low">较少 (0-10)</Option>
                        <Option value="medium">中等 (11-100)</Option>
                        <Option value="high">较多 (&gt;100)</Option>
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
                bordered
                size="middle"
                className={styles['route-table']}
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
                title={
                    <Space>
                        {previewingRoute && previewResult ? getResponseTypeIcon(previewResult.responseType) : null}
                        {previewingRoute ? `预览路由: ${previewingRoute.name}` : "路由预览"}
                    </Space>
                }
                open={previewVisible}
                width={800}
                centered
                destroyOnClose
                className={styles['route-preview-modal']}
                onCancel={handleClosePreview}
                footer={[
                    <Button key="close" onClick={handleClosePreview}>
                        关闭
                    </Button>,
                    previewingRoute && (
                        <Button
                            key="open"
                            type="primary"
                            icon={<LinkOutlined />}
                            onClick={() => openApiRoute(previewingRoute.path)}
                        >
                            在新窗口打开
                        </Button>
                    )
                ]}
            >
                {renderPreviewContent()}
            </Modal>
        </Card>
    );
};

export default RoutePage; 