/*
 * @Author: Await
 * @Date: 2025-03-25 20:32:56
 * @LastEditors: Await
 * @LastEditTime: 2025-03-25 20:35:07
 * @Description: 请填写简介
 */
import React from 'react';
import { Button as AntButton, ButtonProps as AntButtonProps } from 'antd';
import { SizeType } from 'antd/es/config-provider/SizeContext';

export interface ButtonProps extends AntButtonProps {
    /**
     * 按钮大小
     */
    size?: SizeType;
    /**
     * 按钮类型
     */
    type?: 'primary' | 'ghost' | 'dashed' | 'link' | 'text' | 'default';
    /**
     * 是否为危险按钮
     */
    danger?: boolean;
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
}

/**
 * 自定义按钮组件，基于Ant Design的Button组件封装
 */
const Button: React.FC<ButtonProps> = ({
    size = 'middle',
    type = 'default',
    danger = false,
    className = '',
    style,
    children,
    ...restProps
}) => {
    return (
        <AntButton
            size={size}
            type={type}
            danger={danger}
            className={className}
            style={style}
            {...restProps}
        >
            {children}
        </AntButton>
    );
};

export default Button; 