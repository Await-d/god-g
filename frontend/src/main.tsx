/*
 * @Author: Await
 * @Date: 2025-03-21 20:26:49
 * @LastEditors: Await
 * @LastEditTime: 2025-04-04 20:42:11
 * @Description: 请填写简介
 */
import React from 'react';
import ReactDOM from 'react-dom/client';
import { ConfigProvider as AntdConfigProvider } from 'antd';
import zhCN from 'antd/lib/locale/zh_CN';
import { BrowserRouter } from 'react-router-dom';
import '@ant-design/v5-patch-for-react-19';
import App from './App';
import { AuthProvider } from './contexts/AuthContext'; // 导入AuthProvider
import ConfigProvider from './contexts/ConfigContext'; // 导入ConfigProvider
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

// React Router v7 future配置
const routerFutureConfig: RouterV7FutureConfig = {
    v7_fetcherPersist: true,
    v7_normalizeFormMethod: true,
    v7_partialHydration: true,
    v7_relativeSplatPath: true,
    v7_skipActionErrorRevalidation: true,
    v7_startTransition: true,
};

// 渲染应用 - 使用ConfigProvider作为最外层容器
ReactDOM.createRoot(document.getElementById('root')!).render(
    <React.StrictMode>
        <ConfigProvider>
            <AntdConfigProvider locale={zhCN}>
                <BrowserRouter future={routerFutureConfig as any}>
                    <AuthProvider>
                        <App />
                    </AuthProvider>
                </BrowserRouter>
            </AntdConfigProvider>
        </ConfigProvider>
    </React.StrictMode>
);
