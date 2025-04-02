import React, { useState, useEffect } from 'react';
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
    Progress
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
    FileUnknownOutlined
} from '@ant-design/icons';
import {
    getMediaFiles,
    getStorageUsage,
    deleteMediaFile,
    updateMediaFile,
    MediaFile,
    MediaFileQueryParams
} from '@/services/mediaService';
import UploadMediaModal from './UploadMediaModal';
import EditMediaModal from './EditMediaModal';
import { formatDate, formatFileSize } from '@/utils/formatter';

const { Option } = Select;

/**
 * 媒体文件列表组件
 */
const MediaFileList: React.FC = () => {
    // 状态
    const [files, setFiles] = useState<MediaFile[]>([]);
    const [loading, setLoading] = useState<boolean>(false);
    const [total, setTotal] = useState<number>(0);
    const [uploadVisible, setUploadVisible] = useState<boolean>(false);
    const [editVisible, setEditVisible] = useState<boolean>(false);
    const [currentFile, setCurrentFile] = useState<MediaFile | null>(null);
    const [storageUsage, setStorageUsage] = useState<{ used: number, total: number }>({ used: 0, total: 1 });

    // 查询参数
    const [queryParams, setQueryParams] = useState<MediaFileQueryParams>({
        pageIndex: 1,
        pageSize: 10,
        onlyActive: undefined,
        fileType: undefined,
        keyword: undefined
    });

    // 加载数据
    const loadData = async () => {
        setLoading(true);
        try {
            const result = await getMediaFiles(queryParams);
            if (result) {
                setFiles(result.items);
                setTotal(result.total);
            }

            // 加载存储使用情况
            const usage = await getStorageUsage();
            if (usage) {
                setStorageUsage(usage);
            }
        } catch (error) {
            console.error('加载媒体文件失败', error);
            message.error('加载媒体文件失败');
        } finally {
            setLoading(false);
        }
    };

    // 首次加载
    useEffect(() => {
        loadData();
    }, []);

    // 参数变化时重新加载
    useEffect(() => {
        loadData();
    }, [queryParams]);

    // 处理搜索
    const handleSearch = (value: string) => {
        setQueryParams({ ...queryParams, keyword: value, pageIndex: 1 });
    };

    // 处理文件类型筛选
    const handleFileTypeChange = (value: string) => {
        setQueryParams({ ...queryParams, fileType: value, pageIndex: 1 });
    };

    // 处理状态筛选
    const handleStatusChange = (value: boolean | undefined) => {
        setQueryParams({ ...queryParams, onlyActive: value, pageIndex: 1 });
    };

    // 处理分页变化
    const handlePageChange = (page: number, pageSize?: number) => {
        setQueryParams({
            ...queryParams,
            pageIndex: page,
            pageSize: pageSize || queryParams.pageSize
        });
    };

    // 处理删除
    const handleDelete = async (id: string) => {
        try {
            const success = await deleteMediaFile(id);
            if (success) {
                message.success('删除成功');
                loadData();
            } else {
                message.error('删除失败');
            }
        } catch (error) {
            console.error('删除文件失败', error);
            message.error('删除文件失败');
        }
    };

    // 处理状态切换
    const handleStatusToggle = async (file: MediaFile, active: boolean) => {
        try {
            const result = await updateMediaFile(file.id, { isActive: active });
            if (result) {
                message.success(`文件已${active ? '激活' : '停用'}`);
                loadData();
            }
        } catch (error) {
            console.error('更新文件状态失败', error);
            message.error('更新文件状态失败');
        }
    };

    // 处理编辑
    const handleEdit = (file: MediaFile) => {
        setCurrentFile(file);
        setEditVisible(true);
    };

    // 上传完成回调
    const handleUploadSuccess = () => {
        setUploadVisible(false);
        loadData();
        message.success('上传成功');
    };

    // 编辑完成回调
    const handleEditSuccess = () => {
        setEditVisible(false);
        loadData();
        message.success('更新成功');
    };

    // 获取文件图标
    const getFileIcon = (fileType: string) => {
        if (fileType.startsWith('image/')) {
            return <FileImageOutlined />;
        } else if (fileType.startsWith('application/pdf')) {
            return <FilePdfOutlined />;
        } else if (fileType.includes('zip') || fileType.includes('compressed')) {
            return <FileZipOutlined />;
        } else {
            return <FileUnknownOutlined />;
        }
    };

    // 表格列定义
    const columns = [
        {
            title: '文件名',
            dataIndex: 'fileName',
            key: 'fileName',
            render: (text: string, record: MediaFile) => (
                <Space>
                    {getFileIcon(record.fileType)}
                    <a href={record.url} target="_blank" rel="noopener noreferrer">
                        {text}
                    </a>
                </Space>
            ),
        },
        {
            title: '文件类型',
            dataIndex: 'fileType',
            key: 'fileType',
            width: 120,
        },
        {
            title: '大小',
            dataIndex: 'sizeInMB',
            key: 'sizeInMB',
            width: 100,
            render: (size: number) => `${size} MB`,
        },
        {
            title: '状态',
            dataIndex: 'isActive',
            key: 'isActive',
            width: 100,
            render: (active: boolean) => (
                <Tag color={active ? 'green' : 'red'}>
                    {active ? '可用' : '停用'}
                </Tag>
            ),
        },
        {
            title: '创建时间',
            dataIndex: 'createdAt',
            key: 'createdAt',
            width: 160,
            render: (date: string) => formatDate(date),
        },
        {
            title: '操作',
            key: 'action',
            width: 200,
            render: (_, record: MediaFile) => (
                <Space size="small">
                    <Button
                        type="text"
                        icon={<EyeOutlined />}
                        onClick={() => window.open(record.url, '_blank')}
                    />
                    <Button
                        type="text"
                        icon={<EditOutlined />}
                        onClick={() => handleEdit(record)}
                    />
                    <Switch
                        size="small"
                        checked={record.isActive}
                        onChange={(checked) => handleStatusToggle(record, checked)}
                    />
                    <Popconfirm
                        title="确定要删除该文件吗？"
                        onConfirm={() => handleDelete(record.id)}
                        okText="删除"
                        cancelText="取消"
                    >
                        <Button type="text" danger icon={<DeleteOutlined />} />
                    </Popconfirm>
                </Space>
            ),
        },
    ];

    return (
        <div className="media-file-list">
            <Card
                title="存储使用情况"
                size="small"
                style={{ marginBottom: 16 }}
            >
                <Progress
                    percent={Math.round((storageUsage.used / storageUsage.total) * 100)}
                    status={storageUsage.used > storageUsage.total * 0.9 ? 'exception' : 'normal'}
                />
                <div style={{ marginTop: 8 }}>
                    已使用: {storageUsage.used} MB / 总容量: {storageUsage.total} MB
                </div>
            </Card>

            <Card>
                <div style={{ marginBottom: 16 }}>
                    <Space>
                        <Input.Search
                            placeholder="搜索文件名或描述"
                            onSearch={handleSearch}
                            style={{ width: 250 }}
                            allowClear
                        />
                        <Select
                            placeholder="文件类型"
                            style={{ width: 150 }}
                            onChange={handleFileTypeChange}
                            allowClear
                        >
                            <Option value="image/jpeg">JPEG图片</Option>
                            <Option value="image/png">PNG图片</Option>
                            <Option value="image/gif">GIF图片</Option>
                            <Option value="application/pdf">PDF文档</Option>
                            <Option value="video/mp4">MP4视频</Option>
                            <Option value="audio/mpeg">MP3音频</Option>
                        </Select>
                        <Select
                            placeholder="状态"
                            style={{ width: 100 }}
                            onChange={handleStatusChange}
                            allowClear
                        >
                            <Option value="true">可用</Option>
                            <Option value="false">停用</Option>
                        </Select>
                        <Button
                            type="primary"
                            icon={<UploadOutlined />}
                            onClick={() => setUploadVisible(true)}
                        >
                            上传文件
                        </Button>
                    </Space>
                </div>

                <Table
                    columns={columns}
                    dataSource={files}
                    rowKey="id"
                    loading={loading}
                    pagination={false}
                />

                <div style={{ marginTop: 16, textAlign: 'right' }}>
                    <Pagination
                        current={queryParams.pageIndex}
                        pageSize={queryParams.pageSize}
                        total={total}
                        showSizeChanger
                        showQuickJumper
                        showTotal={(total) => `共 ${total} 条记录`}
                        onChange={handlePageChange}
                        onShowSizeChange={(current, size) => handlePageChange(1, size)}
                    />
                </div>
            </Card>

            {/* 上传文件弹窗 */}
            {uploadVisible && (
                <UploadMediaModal
                    visible={uploadVisible}
                    onCancel={() => setUploadVisible(false)}
                    onSuccess={handleUploadSuccess}
                />
            )}

            {/* 编辑文件弹窗 */}
            {editVisible && currentFile && (
                <EditMediaModal
                    visible={editVisible}
                    file={currentFile}
                    onCancel={() => setEditVisible(false)}
                    onSuccess={handleEditSuccess}
                />
            )}
        </div>
    );
};

export default MediaFileList; 