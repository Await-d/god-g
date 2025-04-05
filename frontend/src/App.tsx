/*
 * @Author: Await
 * @Date: 2025-03-20 18:59:22
 * @LastEditors: Await
 * @LastEditTime: 2025-04-02 20:48:57
 * @Description: 请填写简介
 */
/*
 * @Author: Await
 * @Date: 2025-03-20 18:59:22
 * @LastEditors: Await
 * @LastEditTime: 2025-04-02 20:30:33
 * @Description: 应用程序主组件
 */
import React from 'react';
import { Routes, Route } from 'react-router-dom';
import AuthRoute from '@/components/AuthRoute';
import { getRoutes, getNoLayoutRoutes, RouteConfig } from '@/router/routes';
import AppLayout from '@/components/layout/AppLayout';
import './App.css';

const App: React.FC = () => {
    const allRoutes = getRoutes();
    // 使用 Set 以提高查找效率
    const noLayoutRouteKeys = new Set(getNoLayoutRoutes().map(r => r.key));

    // 递归函数来渲染路由和子路由
    const renderRoute = (route: RouteConfig): React.ReactNode => {
        // 确定元素，如果不是公共路由，则用 AuthRoute 包裹
        const element = route.isPublic ? (
            route.element
        ) : (
            <AuthRoute permission={route.permission} role={route.role}>
                {route.element}
            </AuthRoute>
        );

        // 处理带有子路由的情况 (通常是布局路由或分组路由)
        if (route.children && route.children.length > 0) {
            return (
                <Route key={route.key} path={route.path} element={element}>
                    {/* 递归渲染子路由 */}
                    {route.children.map(childRoute => renderRoute(childRoute))}
                </Route>
            );
        }

        // 处理索引路由 (index: true)
        if (route.index) {
            return (
                <Route key={route.key} index element={element} />
            );
        }

        // 处理没有子路由的常规路由
        return (
            <Route key={route.key} path={route.path} element={element} />
        );
    };

    // 分离需要布局和不需要布局的路由
    const layoutRoutes = allRoutes.filter(route => !noLayoutRouteKeys.has(route.key));
    const noLayoutRoutes = allRoutes.filter(route => noLayoutRouteKeys.has(route.key));

    return (
        <Routes>
            {/* 渲染不需要 AppLayout 的路由 */}
            {noLayoutRoutes.map(route => renderRoute(route))}

            {/* 渲染需要 AppLayout 的路由 */}
            <Route element={<AppLayout />}>
                {layoutRoutes.map(route => renderRoute(route))}
            </Route>
        </Routes>
    );
};

export default App;
