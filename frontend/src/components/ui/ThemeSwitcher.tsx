import React from 'react';
import { Switch, Tooltip, Space } from 'antd';
import { BulbOutlined, BulbFilled } from '@ant-design/icons';
import { ThemeType } from '../../types';

export interface ThemeSwitcherProps {
    /**
     * 当前主题
     */
    currentTheme: ThemeType;
    /**
     * 主题切换回调
     */
    onThemeChange: (theme: ThemeType) => void;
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
 * 主题切换组件，用于在亮色和暗色主题之间切换
 */
const ThemeSwitcher: React.FC<ThemeSwitcherProps> = ({
    currentTheme,
    onThemeChange,
    className = '',
    style,
}) => {
    const isDarkMode = currentTheme === 'dark';

    // 处理主题切换
    const handleThemeChange = (checked: boolean) => {
        const newTheme: ThemeType = checked ? 'dark' : 'light';
        onThemeChange(newTheme);
    };

    return (
        <Tooltip
            title={isDarkMode ? '切换到亮色模式' : '切换到暗色模式'}
            placement="bottom"
        >
            <div className={`theme-switcher ${className}`} style={style}>
                <Space align="center">
                    {isDarkMode ? <BulbFilled /> : <BulbOutlined />}
                    <Switch
                        checked={isDarkMode}
                        onChange={handleThemeChange}
                        size="small"
                        checkedChildren="暗"
                        unCheckedChildren="亮"
                    />
                </Space>
            </div>
        </Tooltip>
    );
};

export default ThemeSwitcher; 