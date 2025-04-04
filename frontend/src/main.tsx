/*
 * @Author: Await
 * @Date: 2025-03-21 20:26:49
 * @LastEditors: Await
 * @LastEditTime: 2025-04-04 10:12:43
 * @Description: 请填写简介
 */
import React from 'react';
import ReactDOM from 'react-dom/client';
import { ConfigProvider } from 'antd';
import zhCN from 'antd/lib/locale/zh_CN';
import { BrowserRouter } from 'react-router-dom';
import '@ant-design/v5-patch-for-react-19';
import App from './App';
import { AuthProvider } from './contexts/AuthContext'; // 导入AuthProvider
import './index.css';
import './styles/components/media.css'; // 导入媒体管理相关样式
import './styles/components/page-transitions.css';

// 类型定义扩展，支持React Router v7的future标志
interface RouterV7FutureConfig {
    v7_fetcherPersist?: boolean;
    v7_normalizeFormMethod?: boolean;
    v7_partialHydration?: boolean;
    v7_relativeSplatPath?: boolean;
    v7_skipActionErrorRevalidation?: boolean;
    v7_startTransition?: boolean;
}

// 加载全局配置
const loadConfig = async () => {
    console.log('开始加载全局配置...');

    // 检查是否已经加载配置
    if (!(window as any).GODAPI_CONFIG) {
        try {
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

            console.log('全局配置加载完成');
        } catch (error) {
            console.error('加载全局配置失败，使用默认配置', error);
            // 设置默认配置
            (window as any).GODAPI_CONFIG = {
                baseURL: '/api',  // 使用相对路径，配合vite代理
                timeout: 10000,
                uploadLimit: 50,
                showApiDebug: true,  // 开启调试
                enableEncryption: false,
                defaultPageSize: 10,
                maxCachePage: 5,
                enableAPICache: true,
                apiCacheExpire: 300
            };
            console.log('已设置默认配置:', (window as any).GODAPI_CONFIG);
        }
    } else {
        console.log('GODAPI_CONFIG已存在，无需加载:', (window as any).GODAPI_CONFIG);
    }

    // React Router v7 future配置
    const routerFutureConfig: RouterV7FutureConfig = {
        v7_fetcherPersist: true,
        v7_normalizeFormMethod: true,
        v7_partialHydration: true,
        v7_relativeSplatPath: true,
        v7_skipActionErrorRevalidation: true,
        v7_startTransition: true,
    };

    // 渲染应用
    ReactDOM.createRoot(document.getElementById('root')!).render(
        <React.StrictMode>
            <ConfigProvider locale={zhCN}>
                <BrowserRouter
                    future={routerFutureConfig as any}
                >
                    <AuthProvider>
                        <App />
                    </AuthProvider>
                </BrowserRouter>
            </ConfigProvider>
        </React.StrictMode>
    );
};

// 启动应用
loadConfig(); 