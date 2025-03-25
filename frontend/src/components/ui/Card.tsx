import React from 'react';
import { Card as AntCard, CardProps as AntCardProps } from 'antd';

export interface CardProps extends AntCardProps {
    /**
     * 卡片标题
     */
    title?: React.ReactNode;
    /**
     * 是否有边框
     */
    bordered?: boolean;
    /**
     * 卡片封面
     */
    cover?: React.ReactNode;
    /**
     * 额外的操作区域
     */
    extra?: React.ReactNode;
    /**
     * 自定义类名
     */
    className?: string;
    /**
     * 自定义样式
     */
    style?: React.CSSProperties;
    /**
     * 子元素
     */
    children?: React.ReactNode;
    /**
     * 卡片内容区域的自定义样式
     */
    bodyStyle?: React.CSSProperties;
    /**
     * 鼠标悬浮时是否显示阴影
     */
    hoverable?: boolean;
}

/**
 * 自定义卡片组件，基于Ant Design的Card组件封装
 */
const Card: React.FC<CardProps> = ({
    title,
    bordered = true,
    cover,
    extra,
    className = '',
    style,
    children,
    bodyStyle,
    hoverable = false,
    ...restProps
}) => {
    return (
        <AntCard
            title={title}
            bordered={bordered}
            cover={cover}
            extra={extra}
            className={className}
            style={style}
            bodyStyle={bodyStyle}
            hoverable={hoverable}
            {...restProps}
        >
            {children}
        </AntCard>
    );
};

export default Card; 