/*
 * @Author: Await
 * @Date: 2025-03-21 20:26:49
 * @LastEditors: Await
 * @LastEditTime: 2025-03-29 21:48:57
 * @Description: 请填写简介
 */
import React from 'react';
import ReactDOM from 'react-dom/client';
import { ConfigProvider } from 'antd';
import zhCN from 'antd/lib/locale/zh_CN';
import { BrowserRouter } from 'react-router-dom';
import '@ant-design/v5-patch-for-react-19';
import App from './App';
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
    // 检查是否已经加载配置
    if (!(window as any).GODAPI_CONFIG) {
        try {
            // 动态加载配置文件
            console.log('加载全局配置...');
            await new Promise((resolve, reject) => {
                const script = document.createElement('script');
                script.src = '/config.js';
                script.onload = resolve;
                script.onerror = reject;
                document.head.appendChild(script);
            });
            console.log('全局配置加载完成');
        } catch (error) {
            console.error('加载全局配置失败', error);
            // 设置默认配置
            (window as any).GODAPI_CONFIG = {
                baseURL: '/api/v1',
                timeout: 10000,
                uploadLimit: 50,
                showApiDebug: false,
                enableEncryption: false,
                defaultPageSize: 10,
                maxCachePage: 5,
                enableAPICache: true,
                apiCacheExpire: 300
            };
        }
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
                    <App />
                </BrowserRouter>
            </ConfigProvider>
        </React.StrictMode>
    );
};

// 启动应用
loadConfig(); 