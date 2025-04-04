/*
 * @Author: Await
 * @Date: 2025-03-20 18:59:00
 * @LastEditors: Await
 * @LastEditTime: 2025-04-04 10:12:22
 * @Description: 请填写简介
 */
// 这个文件已被main.tsx替代，保留以兼容旧代码
import React from 'react';
import ReactDOM from 'react-dom/client';
import { ConfigProvider } from 'antd';
import zhCN from 'antd/lib/locale/zh_CN';
import { BrowserRouter } from 'react-router-dom';
import App from './App';
import './index.css';
import './styles/animations.css'; // 导入全局动画样式

// 重定向到main.tsx
console.warn('index.tsx被废弃，请使用main.tsx作为入口文件');

// 避免重复渲染
if (!window.GODAPI_CONFIG) {
    const root = ReactDOM.createRoot(
        document.getElementById('root') as HTMLElement
    );

    root.render(
        <React.StrictMode>
            <ConfigProvider locale={zhCN}>
                <BrowserRouter>
                    <App />
                </BrowserRouter>
            </ConfigProvider>
        </React.StrictMode>
    );
} 