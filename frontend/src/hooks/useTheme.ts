import { useState, useEffect } from 'react';
import { ThemeType, ThemeConfig } from '../types';

const LOCAL_STORAGE_KEY = 'god_api_theme';

const defaultLightTheme: ThemeConfig = {
    type: 'light',
    primaryColor: '#1890ff',
    compact: false,
};

const defaultDarkTheme: ThemeConfig = {
    type: 'dark',
    primaryColor: '#177ddc',
    compact: false,
};

/**
 * 使用主题的钩子函数
 * @returns 主题相关状态和方法
 */
export const useTheme = () => {
    // 读取本地存储的主题
    const getStoredTheme = (): ThemeConfig => {
        try {
            const storedTheme = localStorage.getItem(LOCAL_STORAGE_KEY);
            if (storedTheme) {
                return JSON.parse(storedTheme);
            }
        } catch (error) {
            console.error('读取主题配置失败:', error);
        }
        // 默认使用浏览器首选主题
        const prefersDarkMode = window.matchMedia('(prefers-color-scheme: dark)').matches;
        return prefersDarkMode ? defaultDarkTheme : defaultLightTheme;
    };

    const [themeConfig, setThemeConfig] = useState<ThemeConfig>(getStoredTheme);

    // 更新主题并保存到本地
    const updateTheme = (newConfig: Partial<ThemeConfig>) => {
        const updatedConfig = { ...themeConfig, ...newConfig };
        setThemeConfig(updatedConfig);
        try {
            localStorage.setItem(LOCAL_STORAGE_KEY, JSON.stringify(updatedConfig));
        } catch (error) {
            console.error('保存主题配置失败:', error);
        }
    };

    // 切换主题类型
    const toggleTheme = () => {
        const newType: ThemeType = themeConfig.type === 'light' ? 'dark' : 'light';
        updateTheme({
            type: newType,
            primaryColor: newType === 'light' ? defaultLightTheme.primaryColor : defaultDarkTheme.primaryColor,
        });
    };

    // 设置指定主题类型
    const setThemeType = (type: ThemeType) => {
        if (type !== themeConfig.type) {
            updateTheme({
                type,
                primaryColor: type === 'light' ? defaultLightTheme.primaryColor : defaultDarkTheme.primaryColor,
            });
        }
    };

    // 设置主题主色调
    const setPrimaryColor = (color: string) => {
        updateTheme({ primaryColor: color });
    };

    // 设置紧凑模式
    const setCompactMode = (compact: boolean) => {
        updateTheme({ compact });
    };

    // 应用主题到文档
    useEffect(() => {
        document.documentElement.setAttribute('data-theme', themeConfig.type);
        if (themeConfig.type === 'dark') {
            document.body.classList.add('dark-theme');
        } else {
            document.body.classList.remove('dark-theme');
        }

        // 设置CSS变量
        document.documentElement.style.setProperty('--primary-color', themeConfig.primaryColor);
        document.documentElement.style.setProperty('--theme-mode', themeConfig.type);
        document.documentElement.style.setProperty('--compact-mode', themeConfig.compact ? '1' : '0');
    }, [themeConfig]);

    return {
        themeConfig,
        toggleTheme,
        setThemeType,
        setPrimaryColor,
        setCompactMode,
    };
};

export default useTheme; 