import React from 'react';
import { Tag, Typography, Space, Divider } from 'antd';
import { ContentItem } from '../../types';
import Card from '../ui/Card';

const { Title, Text, Paragraph } = Typography;

export interface ContentCardProps {
    /**
     * 内容数据
     */
    content: ContentItem;
    /**
     * 是否显示完整内容
     */
    showFullContent?: boolean;
    /**
     * 点击查看详情回调
     */
    onViewDetail?: (id: string) => void;
    /**
     * 点击编辑回调
     */
    onEdit?: (id: string) => void;
    /**
     * 点击删除回调
     */
    onDelete?: (id: string) => void;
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
 * 内容卡片组件，用于展示内容项
 */
const ContentCard: React.FC<ContentCardProps> = ({
    content,
    showFullContent = false,
    onViewDetail,
    onEdit,
    onDelete,
    className = '',
    style,
}) => {
    const handleViewDetail = () => {
        onViewDetail?.(content.id);
    };

    const handleEdit = (e: React.MouseEvent) => {
        e.stopPropagation();
        onEdit?.(content.id);
    };

    const handleDelete = (e: React.MouseEvent) => {
        e.stopPropagation();
        onDelete?.(content.id);
    };

    // 计算简短描述
    const getShortContent = () => {
        if (showFullContent) return content.content;
        return content.content.length > 150
            ? `${content.content.substring(0, 150)}...`
            : content.content;
    };

    // 格式化日期
    const formatDate = (dateStr?: string) => {
        if (!dateStr) return '';
        const date = new Date(dateStr);
        return date.toLocaleDateString('zh-CN', {
            year: 'numeric',
            month: 'long',
            day: 'numeric',
        });
    };

    return (
        <Card
            hoverable
            className={`content-card ${className}`}
            style={style}
            onClick={handleViewDetail}
            title={
                <Title level={4} ellipsis={{ rows: 1 }}>
                    {content.title}
                </Title>
            }
            extra={
                <Space>
                    {content.isPublished ? (
                        <Tag color="green">已发布</Tag>
                    ) : (
                        <Tag color="orange">草稿</Tag>
                    )}
                    {content.isPublished && content.publishedAt && (
                        <Text type="secondary">
                            发布于: {formatDate(content.publishedAt)}
                        </Text>
                    )}
                </Space>
            }
        >
            <Paragraph ellipsis={{ rows: showFullContent ? 100 : 3 }}>
                {getShortContent()}
            </Paragraph>

            <Divider style={{ margin: '12px 0' }} />

            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <Space>
                    {content.tags.map((tag) => (
                        <Tag key={tag} color="blue">
                            {tag}
                        </Tag>
                    ))}
                </Space>

                <Space>
                    <Text type="secondary">创建于: {formatDate(content.createdAt)}</Text>
                    {content.updatedAt && (
                        <Text type="secondary">更新于: {formatDate(content.updatedAt)}</Text>
                    )}
                </Space>
            </div>

            {(onEdit || onDelete) && (
                <div style={{ marginTop: 16, textAlign: 'right' }}>
                    <Space>
                        {onEdit && (
                            <a onClick={handleEdit}>编辑</a>
                        )}
                        {onDelete && (
                            <a onClick={handleDelete}>删除</a>
                        )}
                    </Space>
                </div>
            )}
        </Card>
    );
};

export default ContentCard; 