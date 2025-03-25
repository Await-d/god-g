import React from 'react';
import { Input as AntInput, InputProps as AntInputProps } from 'antd';
import { SizeType } from 'antd/es/config-provider/SizeContext';

export interface InputProps extends Omit<AntInputProps, 'size'> {
    /**
     * 输入框大小
     */
    size?: SizeType;
    /**
     * 是否禁用
     */
    disabled?: boolean;
    /**
     * 是否显示清除按钮
     */
    allowClear?: boolean;
    /**
     * 前缀图标
     */
    prefix?: React.ReactNode;
    /**
     * 后缀图标
     */
    suffix?: React.ReactNode;
    /**
     * 边框
     */
    bordered?: boolean;
    /**
     * 自定义类名
     */
    className?: string;
    /**
     * 自定义样式
     */
    style?: React.CSSProperties;
    /**
     * 最大长度
     */
    maxLength?: number;
    /**
     * 自动获取焦点
     */
    autoFocus?: boolean;
    /**
     * 占位符
     */
    placeholder?: string;
}

/**
 * 自定义输入框组件，基于Ant Design的Input组件封装
 */
const Input: React.FC<InputProps> = ({
    size = 'middle',
    disabled = false,
    allowClear = true,
    prefix,
    suffix,
    bordered = true,
    className = '',
    style,
    maxLength,
    autoFocus = false,
    placeholder,
    ...restProps
}) => {
    return (
        <AntInput
            size={size}
            disabled={disabled}
            allowClear={allowClear}
            prefix={prefix}
            suffix={suffix}
            bordered={bordered}
            className={className}
            style={style}
            maxLength={maxLength}
            autoFocus={autoFocus}
            placeholder={placeholder}
            {...restProps}
        />
    );
};

export const { TextArea, Password, Search } = AntInput;

export default Input; 