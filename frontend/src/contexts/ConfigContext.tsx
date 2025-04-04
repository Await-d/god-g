import React, { createContext, useState, useEffect, useContext, ReactNode } from 'react';

// 定义配置类型
export interface GodApiConfig {
    baseURL: string;
    timeout: number;
    uploadLimit: number;
    showApiDebug: boolean;
    enableEncryption: boolean;
    defaultPageSize: number;
    maxCachePage: number;
    enableAPICache: boolean;
    apiCacheExpire: number;
    [key: string]: any;
}

// 默认配置
const defaultConfig: GodApiConfig = {
    baseURL: '',  // 使用相对路径，配合vite代理
    timeout: 10000,
    uploadLimit: 50,
    showApiDebug: true,  // 开启调试
    enableEncryption: false,
    defaultPageSize: 10,
    maxCachePage: 5,
    enableAPICache: true,
    apiCacheExpire: 300
};

interface ConfigContextType {
    config: GodApiConfig;
    isLoading: boolean;
    error: Error | null;
}

// 创建Context
const ConfigContext = createContext<ConfigContextType>({
    config: defaultConfig,
    isLoading: true,
    error: null
});

// 提供用于访问Context的自定义Hook
export const useConfig = () => useContext(ConfigContext);

interface ConfigProviderProps {
    children: ReactNode;
}

export const ConfigProvider: React.FC<ConfigProviderProps> = ({ children }) => {
    const [config, setConfig] = useState<GodApiConfig>(defaultConfig);
    const [isLoading, setIsLoading] = useState<boolean>(true);
    const [error, setError] = useState<Error | null>(null);

    // 加载配置
    useEffect(() => {
        const loadConfig = async () => {
            console.log('开始加载全局配置...');
            setIsLoading(true);

            try {
                // 检查是否已经加载配置
                if (!(window as any).GODAPI_CONFIG) {
                    // 动态加载配置文件
                    console.log('配置未初始化，尝试加载config.js文件...');
                    await new Promise<void>((resolve, reject) => {
                        const script = document.createElement('script');
                        script.src = '/config.js';
                        script.onload = () => {
                            console.log('config.js加载成功，配置对象:', (window as any).GODAPI_CONFIG);
                            resolve();
                        };
                        script.onerror = (err) => {
                            console.error('config.js加载失败:', err);
                            reject(err);
                        };
                        document.head.appendChild(script);
                    });

                    // 二次检查确保配置已加载
                    if (!(window as any).GODAPI_CONFIG) {
                        throw new Error('配置文件已加载但GODAPI_CONFIG对象未定义');
                    }
                } else {
                    console.log('GODAPI_CONFIG已存在，无需加载:', (window as any).GODAPI_CONFIG);
                }

                // 将全局配置合并到本地状态
                setConfig({ ...defaultConfig, ...(window as any).GODAPI_CONFIG });
                console.log('全局配置加载完成并设置到Context');
            } catch (err) {
                console.error('加载全局配置失败，使用默认配置', err);
                // 设置默认配置
                setConfig(defaultConfig);
                setError(err instanceof Error ? err : new Error(String(err)));
            } finally {
                setIsLoading(false);
            }
        };

        loadConfig();
    }, []);

    // 渲染加载状态或子组件
    return (
        <ConfigContext.Provider value={{ config, isLoading, error }}>
            {isLoading ? (
                <div style={{
                    display: 'flex',
                    justifyContent: 'center',
                    alignItems: 'center',
                    height: '100vh',
                    flexDirection: 'column',
                    fontSize: '16px',
                    color: '#333'
                }}>
                    <div style={{ marginBottom: '20px' }}>
                        正在加载应用配置...
                    </div>
                    <div
                        style={{
                            width: '50px',
                            height: '50px',
                            border: '5px solid #f3f3f3',
                            borderTop: '5px solid #3498db',
                            borderRadius: '50%',
                            animation: 'spin 1s linear infinite'
                        }}
                    />
                    <style>
                        {`
              @keyframes spin {
                0% { transform: rotate(0deg); }
                100% { transform: rotate(360deg); }
              }
            `}
                    </style>
                </div>
            ) : (
                children
            )}
        </ConfigContext.Provider>
    );
};

export default ConfigProvider; 