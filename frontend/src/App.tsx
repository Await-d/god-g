/*
 * @Author: Await
 * @Date: 2025-03-20 18:59:22
 * @LastEditors: Await
 * @LastEditTime: 2025-03-20 19:11:38
 * @Description: 请填写简介
 */
import React from 'react';
import { Routes, Route } from 'react-router-dom';
import { Layout } from 'antd';
import MainLayout from './layouts/MainLayout';
import Dashboard from './pages/Dashboard';
import RouteManagement from './pages/RouteManagement';
import MediaManagement from './pages/MediaManagement';
import AccessControl from './pages/AccessControl';
import Analytics from './pages/Analytics';
import Settings from './pages/Settings';
import NotFound from './pages/NotFound';

const App: React.FC = () => {
    return (
        <Routes>
            <Route path="/" element={<MainLayout />}>
                <Route index element={<Dashboard />} />
                <Route path="routes" element={<RouteManagement />} />
                <Route path="media" element={<MediaManagement />} />
                <Route path="access" element={<AccessControl />} />
                <Route path="analytics" element={<Analytics />} />
                <Route path="settings" element={<Settings />} />
                <Route path="*" element={<NotFound />} />
            </Route>
        </Routes>
    );
};

export default App; 