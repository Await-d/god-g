import React, { useState } from 'react';
import { Tabs } from 'antd';
import MediaFileList from '@/components/media/MediaFileList';
import MediaCategoryList from '@/components/media/MediaCategoryList';
import { FileOutlined, FolderOutlined } from '@ant-design/icons';

/**
 * 媒体管理页面
 */
const MediaManagement: React.FC = () => {
    const items = [
        {
            key: 'files',
            label: (
                <span>
                    <FileOutlined />
                    媒体文件管理
                </span>
            ),
            children: <MediaFileList />,
        },
        {
            key: 'categories',
            label: (
                <span>
                    <FolderOutlined />
                    媒体分类管理
                </span>
            ),
            children: <MediaCategoryList />,
        },
    ];

    return (
        <div className="media-management-page">
            <Tabs defaultActiveKey="files" items={items} />
        </div>
    );
};

export default MediaManagement; 