import React, { useState } from 'react';
import { Table, Space, Button, Tooltip, Modal, Tag } from 'antd';
import { DownloadOutlined, DeleteOutlined, EyeOutlined } from '@ant-design/icons';
import { FileInfo } from '../../types';

export interface FileListProps {
    /**
     * 文件列表数据
     */
    files: FileInfo[];
    /**
     * 加载状态
     */
    loading?: boolean;
    /**
     * 预览文件回调
     */
    onPreview?: (file: FileInfo) => void;
    /**
     * 下载文件回调
     */
    onDownload?: (file: FileInfo) => void;
    /**
     * 删除文件回调
     */
    onDelete?: (file: FileInfo) => void;
    /**
     * 自定义类名
     */
    className?: string;
    /**
     * 自定义样式
     */
    style?: React.CSSProperties;
}

/**
 * 文件列表组件，用于展示和管理文件
 */
const FileList: React.FC<FileListProps> = ({
    files,
    loading = false,
    onPreview,
    onDownload,
    onDelete,
    className = '',
    style,
}) => {
    const [deleteModalVisible, setDeleteModalVisible] = useState(false);
    const [selectedFile, setSelectedFile] = useState<FileInfo | null>(null);

    // 格式化文件大小
    const formatFileSize = (size: number): string => {
        if (size < 1024) {
            return `${size} B`;
        } else if (size < 1024 * 1024) {
            return `${(size / 1024).toFixed(2)} KB`;
        } else if (size < 1024 * 1024 * 1024) {
            return `${(size / (1024 * 1024)).toFixed(2)} MB`;
        } else {
            return `${(size / (1024 * 1024 * 1024)).toFixed(2)} GB`;
        }
    };

    // 获取文件类型标签颜色
    const getFileTypeColor = (mimeType: string): string => {
        if (mimeType.startsWith('image/')) {
            return 'green';
        } else if (mimeType.startsWith('video/')) {
            return 'blue';
        } else if (mimeType.startsWith('audio/')) {
            return 'purple';
        } else if (mimeType.includes('pdf')) {
            return 'red';
        } else if (mimeType.includes('word') || mimeType.includes('document')) {
            return 'cyan';
        } else if (mimeType.includes('excel') || mimeType.includes('sheet')) {
            return 'lime';
        } else {
            return 'default';
        }
    };

    // 处理预览文件
    const handlePreview = (file: FileInfo) => {
        if (onPreview) {
            onPreview(file);
        }
    };

    // 处理下载文件
    const handleDownload = (file: FileInfo) => {
        if (onDownload) {
            onDownload(file);
        }
    };

    // 处理删除文件确认
    const handleDeleteConfirm = (file: FileInfo) => {
        setSelectedFile(file);
        setDeleteModalVisible(true);
    };

    // 处理删除文件
    const handleDelete = () => {
        if (selectedFile && onDelete) {
            onDelete(selectedFile);
        }
        setDeleteModalVisible(false);
        setSelectedFile(null);
    };

    // 表格列定义
    const columns = [
        {
            title: '文件名',
            dataIndex: 'fileName',
            key: 'fileName',
            render: (text: string, record: FileInfo) => (
                <a onClick={() => handlePreview(record)}>{text}</a>
            ),
        },
        {
            title: '类型',
            dataIndex: 'mimeType',
            key: 'mimeType',
            render: (text: string) => (
                <Tag color={getFileTypeColor(text)}>{text}</Tag>
            ),
        },
        {
            title: '大小',
            dataIndex: 'fileSize',
            key: 'fileSize',
            render: (size: number) => formatFileSize(size),
            sorter: (a: FileInfo, b: FileInfo) => a.fileSize - b.fileSize,
        },
        {
            title: '上传日期',
            dataIndex: 'uploadedAt',
            key: 'uploadedAt',
            render: (date: string) => new Date(date).toLocaleString('zh-CN'),
            sorter: (a: FileInfo, b: FileInfo) => new Date(a.uploadedAt).getTime() - new Date(b.uploadedAt).getTime(),
        },
        {
            title: '操作',
            key: 'action',
            render: (_: any, record: FileInfo) => (
                <Space size="middle">
                    <Tooltip title="预览">
                        <Button
                            type="text"
                            icon={<EyeOutlined />}
                            onClick={() => handlePreview(record)}
                        />
                    </Tooltip>
                    <Tooltip title="下载">
                        <Button
                            type="text"
                            icon={<DownloadOutlined />}
                            onClick={() => handleDownload(record)}
                        />
                    </Tooltip>
                    {onDelete && (
                        <Tooltip title="删除">
                            <Button
                                type="text"
                                danger
                                icon={<DeleteOutlined />}
                                onClick={() => handleDeleteConfirm(record)}
                            />
                        </Tooltip>
                    )}
                </Space>
            ),
        },
    ];

    return (
        <div className={className} style={style}>
            <Table
                columns={columns}
                dataSource={files}
                rowKey="id"
                loading={loading}
                pagination={{
                    showSizeChanger: true,
                    showQuickJumper: true,
                    showTotal: (total) => `共 ${total} 条`,
                }}
            />

            <Modal
                title="确认删除"
                open={deleteModalVisible}
                onOk={handleDelete}
                onCancel={() => setDeleteModalVisible(false)}
                okText="删除"
                cancelText="取消"
            >
                <p>确定要删除文件"{selectedFile?.fileName}"吗？此操作不可恢复。</p>
            </Modal>
        </div>
    );
};

export default FileList; 