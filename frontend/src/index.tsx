/*
 * @Author: Await
 * @Date: 2025-03-20 18:59:00
 * @LastEditors: Await
 * @LastEditTime: 2025-04-04 20:48:58
 * @Description: 请填写简介
 */
// 这个文件已被main.tsx替代，保留以兼容旧代码
import React from 'react';
import ReactDOM from 'react-dom/client';
import { createBrowserRouter, RouterProvider } from 'react-router-dom';
import { ConfigProvider } from 'antd';
import zhCN from 'antd/lib/locale/zh_CN';
import routes from './routes';
import './index.css';
import './styles/animations.css'; // 导入全局动画样式

// 重定向到main.tsx
console.warn('index.tsx被废弃，请使用main.tsx作为入口文件');

// 创建路由器
const router = createBrowserRouter(routes);

// 渲染应用
const root = ReactDOM.createRoot(
    document.getElementById('root') as HTMLElement
);

root.render(
    <React.StrictMode>
        <ConfigProvider locale={zhCN}>
            <RouterProvider router={router} />
        </ConfigProvider>
    </React.StrictMode>
); 