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
import { Routes, Route, Navigate } from 'react-router-dom';
import AuthRoute from '@/components/AuthRoute';
import { getRoutes, getNoLayoutRoutes } from '@/router/routes';
import AppLayout from '@/components/layout/AppLayout';
import './App.css';

const App: React.FC = () => {
    const routes = getRoutes();
    const noLayoutRoutes = getNoLayoutRoutes();

    return (
        <Routes>
            {/* 不需要默认布局的路由 */}
            {noLayoutRoutes.map(route => (
                <Route
                    key={route.key}
                    path={route.path}
                    element={
                        route.isPublic ? (
                            route.element
                        ) : (
                            <AuthRoute
                                permission={route.permission}
                                role={route.role}
                            >
                                {route.element}
                            </AuthRoute>
                        )
                    }
                />
            ))}

            {/* 使用默认布局的路由 */}
            <Route element={<AppLayout />}>
                {routes
                    .filter(route => !noLayoutRoutes.some(nlr => nlr.key === route.key))
                    .map(route => (
                        <Route
                            key={route.key}
                            path={route.path}
                            element={
                                route.isPublic ? (
                                    route.element
                                ) : (
                                    <AuthRoute
                                        permission={route.permission}
                                        role={route.role}
                                    >
                                        {route.element}
                                    </AuthRoute>
                                )
                            }
                        />
                    ))}
            </Route>
        </Routes>
    );
};

export default App; 