import React, { useState, useEffect, useCallback } from 'react';
import {
    Table,
    Button,
    Input,
    Space,
    Popconfirm,
    message,
    Tag,
    Pagination,
    Select,
    Switch,
    Card,
    Progress,
    Radio,
    Row,
    Col,
    Tooltip,
    Modal
} from 'antd';
import {
    SearchOutlined,
    UploadOutlined,
    DeleteOutlined,
    EyeOutlined,
    EditOutlined,
    FileImageOutlined,
    FileOutlined,
    FilePdfOutlined,
    FileZipOutlined,
    FileUnknownOutlined,
    AppstoreOutlined,
    BarsOutlined,
    ReloadOutlined,
    DownOutlined,
    FilterOutlined
} from '@ant-design/icons';
import {
    getMediaFiles,
    getStorageUsage,
    deleteMediaFile,
    updateMediaFile,
    MediaFile,
    MediaFileQueryParams,
    StorageUsageInfo,
    batchDeleteMediaFiles,
    BatchDeleteResult,
    getCategoryTree,
    MediaCategory
} from '@/services/mediaService';
import UploadMediaModal from './UploadMediaModal';
import EditMediaModal from './EditMediaModal';
import { formatDate, formatFileSize } from '@/utils/formatter';

const { Option } = Select;
const { Search } = Input;

// 文件类型图标映射
const fileTypeIcons: { [key: string]: React.ReactNode } = {
    'image/jpeg': <FileImageOutlined />,
    'image/png': <FileImageOutlined />,
    'image/gif': <FileImageOutlined />,
    'image/webp': <FileImageOutlined />,
    'application/pdf': <FilePdfOutlined />,
    'application/zip': <FileZipOutlined />,
    'application/x-zip-compressed': <FileZipOutlined />,
    // ...可以添加更多类型
};

/**
 * 获取文件对应的图标
 */
const getFileIcon = (fileType: string) => {
    for (const key in fileTypeIcons) {
        if (fileType.startsWith(key)) {
            return fileTypeIcons[key];
        }
    }
    return <FileOutlined />; // 默认图标
};

export interface MediaFileListProps {
    onlyActive?: boolean;
}

/**
 * 媒体文件列表组件
 */
const MediaFileList: React.FC<MediaFileListProps> = ({ onlyActive = null }) => {
    const [mediaFiles, setMediaFiles] = useState<MediaFile[]>([]);
    const [loading, setLoading] = useState<boolean>(false);
    const [pagination, setPagination] = useState({ current: 1, pageSize: 10, total: 0 });
    const [filters, setFilters] = useState<{
        fileType: string;
        keyword: string;
        categoryId?: string;
    }>({
        fileType: '',
        keyword: '',
        categoryId: undefined
    });
    const [storageUsage, setStorageUsage] = useState<StorageUsageInfo | null>(null);
    const [loadingStorage, setLoadingStorage] = useState<boolean>(false);
    const [uploadVisible, setUploadVisible] = useState<boolean>(false);
    const [editVisible, setEditVisible] = useState<boolean>(false);
    const [currentFile, setCurrentFile] = useState<MediaFile | null>(null);
    const [displayMode, setDisplayMode] = useState<'list' | 'card'>('list'); // 添加显示模式状态，默认为列表
    // 新增状态 - 选中的文件ID
    const [selectedFileIds, setSelectedFileIds] = useState<string[]>([]);
    // 新增状态 - 批量删除确认对话框
    const [batchDeleteModalVisible, setBatchDeleteModalVisible] = useState<boolean>(false);
    // 新增状态 - 批量删除确认加载状态
    const [batchDeleteLoading, setBatchDeleteLoading] = useState<boolean>(false);
    const [categories, setCategories] = useState<MediaCategory[]>([]);
    const [categoryModalVisible, setCategoryModalVisible] = useState(false);
    // 添加新的状态管理
    const [previewVisible, setPreviewVisible] = useState<boolean>(false);
    const [previewFile, setPreviewFile] = useState<MediaFile | null>(null);

    // 获取媒体文件列表
    const fetchMediaFiles = useCallback(async (page = pagination.current, size = pagination.pageSize) => {
        setLoading(true);
        try {
            const queryParams: MediaFileQueryParams = {
                pageIndex: page,
                pageSize: size,
                keyword: filters.keyword,
            };

            // 只有在明确指定onlyActive值时才传递
            if (onlyActive === true || onlyActive === false) {
                queryParams.onlyActive = onlyActive;
            }

            if (filters.fileType) {
                queryParams.fileType = filters.fileType;
            }

            if (filters.categoryId) {
                queryParams.categoryId = filters.categoryId;
            }

            const result = await getMediaFiles(queryParams);
            if (result) {
                setMediaFiles(result.items || []);
                setPagination({
                    current: result.page,
                    pageSize: result.pageSize,
                    total: result.total,
                });
            } else {
                setMediaFiles([]);
                setPagination({ current: 1, pageSize: 10, total: 0 });
                message.error('获取媒体文件列表失败');
            }
        } catch (error) {
            console.error('获取媒体文件列表失败', error);
            message.error('获取媒体文件列表失败');
        } finally {
            setLoading(false);
        }
    }, [filters, pagination.current, pagination.pageSize, onlyActive]);

    // 获取存储使用情况
    const fetchStorageUsage = useCallback(async () => {
        setLoadingStorage(true);
        try {
            const result = await getStorageUsage();
            if (result) {
                setStorageUsage(result);
            } else {
                message.error('获取存储空间信息失败');
            }
        } catch (error) {
            console.error('获取存储空间信息失败', error);
            message.error('获取存储空间信息失败');
        } finally {
            setLoadingStorage(false);
        }
    }, []);

    // 加载分类列表
    const loadCategories = useCallback(async () => {
        try {
            const result = await getCategoryTree();
            if (result) {
                setCategories(result);
            }
        } catch (error) {
            console.error('加载分类失败:', error);
        }
    }, []);

    // 初始化加载
    useEffect(() => {
        // 只在组件首次挂载时执行一次
        const initLoad = async () => {
            await Promise.all([
                fetchMediaFiles(pagination.current, pagination.pageSize),
                fetchStorageUsage(),
                loadCategories()
            ]);
        };

        initLoad();
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, []);  // 空依赖数组确保只运行一次

    // 监听过滤条件变化
    useEffect(() => {
        fetchMediaFiles(1); // 过滤条件变化时重置到第一页
        // eslint-disable-next-line react-hooks/exhaustive-deps
    }, [filters]);

    // 处理分页变化
    const handleTableChange = (page: number, pageSize?: number) => {
        fetchMediaFiles(page, pageSize || pagination.pageSize);
    };

    // 处理筛选变化
    const handleFilterChange = (changedFilters: Partial<MediaFileQueryParams>) => {
        setFilters(prev => ({ ...prev, ...changedFilters, pageIndex: 1 })); // 重置页码到第一页
        // 注意：实际的获取数据将在useEffect中因为filters变化而触发
    };

    // 搜索处理
    const handleSearch = (value: string) => {
        handleFilterChange({ keyword: value });
        fetchMediaFiles(1); // 立即触发搜索
    };

    // 刷新数据
    const handleRefresh = () => {
        fetchMediaFiles();
        fetchStorageUsage();
        message.success('数据已刷新');
    }

    // 处理删除
    const handleDelete = async (id: string) => {
        try {
            const success = await deleteMediaFile(id);
            if (success) {
                message.success('删除成功');
                fetchMediaFiles(); // 重新加载列表
                fetchStorageUsage(); // 更新存储空间
            } else {
                message.error('删除失败');
            }
        } catch (error) {
            console.error('删除失败', error);
            message.error('删除失败');
        }
    };

    // 处理编辑
    const handleEdit = (file: MediaFile) => {
        setCurrentFile(file);
        setEditVisible(true);
    };

    // 编辑成功回调
    const handleEditSuccess = () => {
        setEditVisible(false);
        setCurrentFile(null);
        fetchMediaFiles(); // 重新加载列表以更新信息
    };

    // 上传成功回调
    const handleUploadSuccess = () => {
        setUploadVisible(false);
        fetchMediaFiles(); // 重新加载列表
        fetchStorageUsage(); // 更新存储空间
    };

    // 切换文件状态
    const handleToggleActive = async (file: MediaFile) => {
        try {
            const updatedFile = await updateMediaFile(file.id, { isActive: !file.isActive });
            if (updatedFile) {
                message.success(`文件 "${updatedFile.fileName}" 状态已${updatedFile.isActive ? '启用' : '禁用'}`);
                // 更新列表中的数据，避免重新请求
                setMediaFiles(prevFiles => prevFiles.map(f => f.id === updatedFile.id ? updatedFile : f));
            } else {
                message.error('更新文件状态失败');
            }
        } catch (error) {
            console.error('更新文件状态失败', error);
            message.error('更新文件状态失败');
        }
    };

    // 处理批量删除
    const handleBatchDelete = async () => {
        if (selectedFileIds.length === 0) {
            message.warning('请至少选择一个文件');
            return;
        }

        setBatchDeleteModalVisible(true);
    };

    // 执行批量删除
    const confirmBatchDelete = async () => {
        if (selectedFileIds.length === 0) {
            message.warning('请至少选择一个文件');
            setBatchDeleteModalVisible(false);
            return;
        }

        setBatchDeleteLoading(true);
        try {
            const result = await batchDeleteMediaFiles(selectedFileIds);
            if (result) {
                message.success(`批量删除完成，成功: ${result.successCount}，失败: ${result.failCount}，总计: ${result.totalCount}`);
                // 如果有失败的文件，可以给出提示
                if (result.failCount > 0) {
                    message.warning('部分文件删除失败，可能是因为文件不存在或没有权限');
                }

                fetchMediaFiles(); // 重新加载列表
                fetchStorageUsage(); // 更新存储空间
                setSelectedFileIds([]); // 清空选择
            } else {
                message.error('批量删除失败');
            }
        } catch (error) {
            console.error('批量删除失败', error);
            message.error('批量删除操作失败');
        } finally {
            setBatchDeleteLoading(false);
            setBatchDeleteModalVisible(false);
        }
    };

    // 处理表格行选择变化
    const rowSelection = {
        selectedRowKeys: selectedFileIds,
        onChange: (selectedRowKeys: React.Key[]) => {
            setSelectedFileIds(selectedRowKeys.map(key => key.toString()));
        }
    };

    // 判断是否为图片类型
    const isImageFile = (fileType: string): boolean => {
        return fileType.startsWith('image/');
    };

    // 获取卡片封面
    const getCardCover = (file: MediaFile) => {
        if (isImageFile(file.fileType)) {
            return (
                <div style={{
                    height: 140,
                    display: 'flex',
                    justifyContent: 'center',
                    alignItems: 'center',
                    overflow: 'hidden',
                    backgroundColor: '#f5f5f5',
                    borderBottom: '1px solid #e8e8e8',
                    position: 'relative' // 添加相对定位
                }}>
                    <img
                        alt={file.fileName}
                        src={`${file.url}?t=${new Date().getTime()}`} // 添加时间戳防止缓存
                        style={{
                            width: 'auto',
                            height: 'auto',
                            maxWidth: '100%',
                            maxHeight: '140px',
                            objectFit: 'contain',
                            display: 'block'
                        }}
                        loading="lazy"
                        onLoad={(e) => {
                            // 图片加载成功时，确保显示
                            e.currentTarget.style.display = 'block';
                        }}
                        onError={(e) => {
                            // 图片加载失败时显示图标
                            console.error(`图片加载失败: ${file.url}`, e);
                            const target = e.currentTarget;
                            target.style.display = 'none';
                            const parent = target.parentElement;
                            if (parent) {
                                // 检查是否已添加错误图标
                                if (!parent.querySelector('.anticon-file-image')) {
                                    const icon = document.createElement('div');
                                    icon.innerHTML = '<span class="anticon anticon-file-image" style="font-size: 48px; color: #bbb;"></span>';
                                    parent.appendChild(icon.firstChild as Node);
                                }
                            }
                        }}
                    />
                </div>
            );
        }

        // 非图片类型显示类型图标
        return (
            <div style={{
                height: 140,
                display: 'flex',
                justifyContent: 'center',
                alignItems: 'center',
                backgroundColor: '#f5f5f5',
                borderBottom: '1px solid #e8e8e8'
            }}>
                {React.cloneElement(getFileIcon(file.fileType) as React.ReactElement, {
                    style: { fontSize: 48, color: '#bbb' }
                })}
            </div>
        );
    };

    // 列表视图的列定义
    const columns = [
        {
            title: '预览',
            dataIndex: 'url',
            key: 'preview',
            width: 80,
            align: 'center' as const,
            render: (url: string, record: MediaFile) => (
                <Button
                    icon={getFileIcon(record.fileType)}
                    type="text"
                    onClick={() => window.open(url, '_blank')} // 暂时用新标签页打开
                />
            ),
        },
        {
            title: '文件名',
            dataIndex: 'fileName',
            key: 'fileName',
            sorter: (a: MediaFile, b: MediaFile) => a.fileName.localeCompare(b.fileName),
            render: (text: string) => <Tooltip title={text}><span>{text}</span></Tooltip>,
        },
        {
            title: '类型',
            dataIndex: 'fileType',
            key: 'fileType',
            width: 150,
            filters: [
                { text: '图片', value: 'image' },
                { text: '视频', value: 'video' },
                { text: '音频', value: 'audio' },
                { text: 'PDF', value: 'application/pdf' },
                { text: '压缩包', value: 'application/zip' },
            ],
            onFilter: (value: string | boolean | number, record: MediaFile) =>
                typeof value === 'string' && record.fileType.startsWith(value),
            render: (type: string) => <Tag>{type}</Tag>,
        },
        {
            title: '大小',
            dataIndex: 'sizeInMB',
            key: 'sizeInMB',
            width: 100,
            sorter: (a: MediaFile, b: MediaFile) => a.sizeInMB - b.sizeInMB,
            render: (sizeInMB: number) => formatFileSize(sizeInMB * 1024 * 1024),
        },
        {
            title: '上传时间',
            dataIndex: 'createdAt',
            key: 'createdAt',
            width: 180,
            sorter: (a: MediaFile, b: MediaFile) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime(),
            render: (date: string) => formatDate(date),
        },
        {
            title: '状态',
            dataIndex: 'isActive',
            key: 'isActive',
            width: 80,
            filters: [
                { text: '启用', value: true },
                { text: '禁用', value: false },
            ],
            onFilter: (value: string | number | boolean, record: MediaFile) => record.isActive === value,
            render: (isActive: boolean, record: MediaFile) => (
                <Switch checked={isActive} onChange={() => handleToggleActive(record)} size="small" />
            ),
        },
        {
            title: '操作',
            key: 'action',
            width: 150,
            align: 'center' as const,
            render: (_: any, record: MediaFile) => (
                <Space size="small">
                    <Tooltip title="编辑">
                        <Button icon={<EditOutlined />} type="text" onClick={() => handleEdit(record)} />
                    </Tooltip>
                    <Popconfirm
                        title={`确定删除文件 "${record.fileName}" 吗？`}
                        onConfirm={() => handleDelete(record.id)}
                        okText="确定"
                        cancelText="取消"
                    >
                        <Tooltip title="删除">
                            <Button icon={<DeleteOutlined />} type="text" danger />
                        </Tooltip>
                    </Popconfirm>
                    {/* 可以添加更多操作，如下载 */}
                    <Tooltip title="下载">
                        <Button icon={<UploadOutlined rotate={180} />} type="text" onClick={() => window.open(record.url + '?download=true', '_blank')} />
                    </Tooltip>
                    {/* 添加预览按钮 */}
                    <Tooltip title="预览">
                        <Button icon={<EyeOutlined />} type="text" onClick={() => handlePreview(record)} />
                    </Tooltip>
                </Space>
            ),
        },
    ];

    // 递归构建分类选择器选项
    const renderCategoryOptions = (categories: MediaCategory[], level = 0): React.ReactNode[] => {
        return categories.flatMap(category => {
            const prefix = level > 0 ? '└ '.padStart(level * 2, '　') : '';

            const options: React.ReactNode[] = [
                <Select.Option key={category.id} value={category.id}>
                    {prefix + category.name}
                </Select.Option>
            ];

            if (category.children && category.children.length > 0) {
                options.push(...renderCategoryOptions(category.children, level + 1));
            }

            return options;
        });
    };

    // 分类筛选弹窗
    const renderCategoryModal = () => (
        <Modal
            title="按分类筛选"
            open={categoryModalVisible}
            onCancel={() => setCategoryModalVisible(false)}
            footer={[
                <Button
                    key="clear"
                    onClick={() => {
                        handleFilterChange({ categoryId: undefined });
                        setCategoryModalVisible(false);
                    }}
                >
                    清除筛选
                </Button>,
                <Button
                    key="cancel"
                    onClick={() => setCategoryModalVisible(false)}
                >
                    取消
                </Button>,
                <Button
                    key="apply"
                    type="primary"
                    onClick={() => {
                        fetchMediaFiles();
                        setCategoryModalVisible(false);
                    }}
                >
                    应用
                </Button>
            ]}
        >
            <Select
                style={{ width: '100%' }}
                placeholder="选择分类"
                value={filters.categoryId}
                onChange={(value) => handleFilterChange({ categoryId: value })}
                allowClear
                showSearch
                optionFilterProp="children"
            >
                {renderCategoryOptions(categories)}
            </Select>
        </Modal>
    );

    // 处理预览
    const handlePreview = (file: MediaFile) => {
        setPreviewFile(file);
        setPreviewVisible(true);
    };

    // 卡片渲染逻辑
    const renderCards = () => (
        <Row gutter={[16, 16]}>
            {mediaFiles.map(file => (
                <Col key={file.id} xs={24} sm={12} md={8} lg={6} xl={4}>
                    <Card
                        hoverable
                        style={{ height: '100%' }}
                        styles={{ body: { padding: '12px' } }}
                        cover={getCardCover(file)}
                        actions={[
                            <Tooltip title="编辑"><EditOutlined key="edit" onClick={() => handleEdit(file)} /></Tooltip>,
                            <Tooltip title="预览"><EyeOutlined key="preview" onClick={() => handlePreview(file)} /></Tooltip>,
                            <Popconfirm
                                title={`确定删除文件 "${file.fileName}" 吗？`}
                                onConfirm={() => handleDelete(file.id)}
                            >
                                <Tooltip title="删除"><DeleteOutlined key="delete" /></Tooltip>
                            </Popconfirm>,
                        ]}
                    >
                        <Card.Meta
                            avatar={getFileIcon(file.fileType)}
                            title={<Tooltip title={file.fileName}>{file.fileName}</Tooltip>}
                            description={
                                <Space direction="vertical" size="small" style={{ width: '100%' }}>
                                    <div style={{ display: 'flex', justifyContent: 'space-between' }}>
                                        <span>{formatFileSize(file.sizeInMB * 1024 * 1024)}</span>
                                        <Switch
                                            checked={file.isActive}
                                            onChange={() => handleToggleActive(file)}
                                            size="small"
                                        />
                                    </div>
                                    <span style={{ fontSize: '12px', color: '#999' }}>{formatDate(file.createdAt)}</span>
                                </Space>
                            }
                        />
                    </Card>
                </Col>
            ))}
        </Row>
    );

    return (
        <div style={{ padding: 24 }}>
            {/* 存储空间信息 */}
            {storageUsage && (
                <Progress
                    percent={storageUsage.usagePercentage}
                    format={() => `${formatFileSize(storageUsage.usedMB * 1024 * 1024)} / ${formatFileSize(storageUsage.totalMB * 1024 * 1024)}`}
                    style={{ marginBottom: 16 }}
                    status={storageUsage.usagePercentage > 90 ? 'exception' : undefined}
                />
            )}

            {/* 操作栏 */}
            <Card variant="borderless" style={{ marginBottom: 16 }}>
                <Row justify="space-between" align="middle" gutter={16}>
                    <Col flex="auto">
                        <Space wrap>
                            <Button type="primary" icon={<UploadOutlined />} onClick={() => setUploadVisible(true)}>
                                上传文件
                            </Button>
                            {/* 新增批量删除按钮 */}
                            <Button
                                danger
                                icon={<DeleteOutlined />}
                                onClick={handleBatchDelete}
                                disabled={selectedFileIds.length === 0}
                            >
                                批量删除
                            </Button>
                            <Select
                                value={filters.fileType}
                                style={{ width: 120 }}
                                onChange={(value) => handleFilterChange({ fileType: value })}
                                allowClear
                                placeholder="文件类型"
                            >
                                <Option value="">所有类型</Option>
                                <Option value="image">图片</Option>
                                <Option value="video">视频</Option>
                                <Option value="audio">音频</Option>
                                <Option value="application/pdf">PDF</Option>
                                <Option value="application/zip">压缩包</Option>
                                {/* 可以添加更多类型 */}
                            </Select>
                            <Button
                                icon={<FilterOutlined />}
                                onClick={() => setCategoryModalVisible(true)}
                                type={filters.categoryId ? "primary" : "default"}
                            >
                                分类筛选
                            </Button>
                            <Search
                                placeholder="搜索文件名或描述"
                                value={filters.keyword}
                                onChange={(e) => handleFilterChange({ keyword: e.target.value })}
                                onSearch={handleSearch}
                                style={{ width: 250 }}
                                allowClear
                            />
                            <Button icon={<ReloadOutlined />} onClick={handleRefresh}>刷新</Button>
                        </Space>
                    </Col>
                    <Col>
                        <Radio.Group
                            onChange={(e) => setDisplayMode(e.target.value)}
                            value={displayMode}
                            optionType="button"
                            buttonStyle="solid"
                        >
                            <Radio.Button value="list"><BarsOutlined /></Radio.Button>
                            <Radio.Button value="card"><AppstoreOutlined /></Radio.Button>
                        </Radio.Group>
                    </Col>
                </Row>
            </Card>

            {/* 根据显示模式渲染列表或卡片 */}
            {displayMode === 'list' ? (
                <Table
                    columns={columns as any}
                    dataSource={mediaFiles}
                    loading={loading}
                    rowKey="id"
                    pagination={false} // 使用自定义分页
                    scroll={{ x: 'max-content' }} // 保证表格横向滚动
                    rowSelection={rowSelection} // 新增行选择功能
                />
            ) : (
                renderCards()
            )}

            {/* 自定义分页 */}
            {pagination.total > 0 && (
                <Pagination
                    style={{ marginTop: 16, textAlign: 'right' }}
                    current={pagination.current}
                    pageSize={pagination.pageSize}
                    total={pagination.total}
                    showSizeChanger
                    showQuickJumper
                    pageSizeOptions={['10', '20', '50', '100']}
                    onChange={handleTableChange}
                    onShowSizeChange={handleTableChange}
                />
            )}

            {/* 上传弹窗 */}
            {uploadVisible && (
                <UploadMediaModal
                    visible={uploadVisible}
                    onCancel={() => setUploadVisible(false)}
                    onSuccess={handleUploadSuccess}
                />
            )}

            {/* 编辑弹窗 */}
            {editVisible && currentFile && (
                <EditMediaModal
                    visible={editVisible}
                    file={currentFile}
                    onCancel={() => setEditVisible(false)}
                    onSuccess={handleEditSuccess}
                />
            )}

            {/* 批量删除确认对话框 */}
            <Modal
                title="批量删除确认"
                open={batchDeleteModalVisible}
                onCancel={() => setBatchDeleteModalVisible(false)}
                footer={[
                    <Button key="cancel" onClick={() => setBatchDeleteModalVisible(false)}>
                        取消
                    </Button>,
                    <Button
                        key="submit"
                        type="primary"
                        danger
                        loading={batchDeleteLoading}
                        onClick={confirmBatchDelete}
                    >
                        确认删除
                    </Button>,
                ]}
            >
                <p>您确定要删除选中的 {selectedFileIds.length} 个文件吗？</p>
                <p>此操作不可恢复，请谨慎操作。</p>
            </Modal>

            {/* 分类筛选弹窗 */}
            {renderCategoryModal()}

            {/* 文件预览模态框 */}
            <Modal
                title={previewFile?.fileName || '文件预览'}
                open={previewVisible}
                onCancel={() => setPreviewVisible(false)}
                footer={null}
                width={800}
                style={{ top: 20 }}
                styles={{ body: { padding: '24px', maxHeight: 'calc(100vh - 200px)', overflow: 'auto' } }}
            >
                {previewFile && (
                    <div className="file-preview-container">
                        {isImageFile(previewFile.fileType) ? (
                            // 图片预览
                            <div style={{ textAlign: 'center' }}>
                                <img
                                    src={previewFile.url}
                                    alt={previewFile.fileName}
                                    style={{ maxWidth: '100%', maxHeight: 'calc(100vh - 300px)' }}
                                />
                            </div>
                        ) : previewFile.fileType === 'application/pdf' ? (
                            // PDF预览
                            <div style={{ height: 'calc(100vh - 300px)' }}>
                                <iframe
                                    src={`${previewFile.url}#toolbar=0&navpanes=0`}
                                    title={previewFile.fileName}
                                    width="100%"
                                    height="100%"
                                    style={{ border: 'none' }}
                                />
                            </div>
                        ) : previewFile.fileType.startsWith('video/') ? (
                            // 视频预览
                            <div style={{ textAlign: 'center' }}>
                                <video
                                    src={previewFile.url}
                                    controls
                                    style={{ maxWidth: '100%', maxHeight: 'calc(100vh - 300px)' }}
                                >
                                    您的浏览器不支持视频预览
                                </video>
                            </div>
                        ) : previewFile.fileType.startsWith('audio/') ? (
                            // 音频预览
                            <div style={{ textAlign: 'center', padding: '20px 0' }}>
                                <audio src={previewFile.url} controls style={{ width: '100%' }}>
                                    您的浏览器不支持音频预览
                                </audio>
                                <div style={{ marginTop: 20, display: 'flex', justifyContent: 'center', alignItems: 'center' }}>
                                    <div style={{ fontSize: 48, color: '#bbb', marginRight: 20 }}>
                                        {getFileIcon(previewFile.fileType)}
                                    </div>
                                    <div>
                                        <h3>{previewFile.fileName}</h3>
                                        <p>{formatFileSize(previewFile.sizeInMB * 1024 * 1024)}</p>
                                    </div>
                                </div>
                            </div>
                        ) : (
                            // 其他文件类型
                            <div style={{ textAlign: 'center', padding: '40px 0' }}>
                                <div style={{ fontSize: 64, color: '#bbb', marginBottom: 20 }}>
                                    {getFileIcon(previewFile.fileType)}
                                </div>
                                <h2>{previewFile.fileName}</h2>
                                <p style={{ marginBottom: 20 }}>{formatFileSize(previewFile.sizeInMB * 1024 * 1024)}</p>
                                <p>此文件类型不支持在线预览</p>
                                <Button
                                    type="primary"
                                    icon={<UploadOutlined rotate={180} />}
                                    style={{ marginTop: 20 }}
                                    onClick={() => window.open(previewFile.url + '?download=true', '_blank')}
                                >
                                    下载文件
                                </Button>
                            </div>
                        )}
                    </div>
                )}
            </Modal>
        </div>
    );
};

export default MediaFileList; 