/*
 * @Author: Await
 * @Date: 2025-03-20 18:59:22
 * @LastEditors: Await
 * @LastEditTime: 2025-03-30 18:30:17
 * @Description: 请填写简介
 */
import React, { useState, useEffect } from 'react';
import { Route, Routes, Navigate, useNavigate, useLocation } from 'react-router-dom';
import { Layout, Menu, theme, Typography } from 'antd';
import {
    MenuUnfoldOutlined,
    MenuFoldOutlined,
    UserOutlined,
    ApiOutlined,
    DashboardOutlined,
    SettingOutlined,
    TeamOutlined,
    LineChartOutlined
} from '@ant-design/icons';
import RouteManagement from './pages/route/RouteManagement';
import TestRoutePage from './pages/route/TestRoutePage';
import UsageMonitorPage from './pages/monitor/UsageMonitorPage';

const { Header, Sider, Content } = Layout;
const { Title, Paragraph } = Typography;

// 未实现页面的占位组件
const UnderDevelopmentPage: React.FC<{ pageName: string }> = ({ pageName }) => (
    <div style={{ textAlign: 'center', padding: '50px 0' }}>
        <Title level={3}>页面开发中</Title>
        <Paragraph>{pageName}功能正在开发中，敬请期待...</Paragraph>
    </div>
);

const App: React.FC = () => {
    const [collapsed, setCollapsed] = useState(false);
    const navigate = useNavigate();
    const location = useLocation();
    const {
        token: { colorBgContainer, borderRadiusLG },
    } = theme.useToken();

    // 从路径中获取当前选中的菜单项
    const getSelectedMenuKeys = () => {
        const { pathname } = location;

        // 处理二级路由
        if (pathname.startsWith('/monitor/')) {
            if (pathname.includes('/performance')) {
                return ['monitor', 'performance'];
            } else if (pathname.includes('/usage')) {
                return ['monitor', 'usage'];
            }
            return ['monitor'];
        }

        // 处理一级路由
        const mainPath = pathname.split('/')[1];
        return mainPath ? [mainPath] : ['routes']; // 默认选中routes
    };

    // 处理菜单点击
    const handleMenuClick = ({ key }: { key: string }) => {
        // 处理有子菜单的情况
        if (key === 'performance') {
            navigate('/monitor/performance');
        } else if (key === 'usage') {
            navigate('/monitor/usage');
        } else if (key === 'monitor') {
            // 点击监控中心父菜单时，默认导航到使用情况页面
            navigate('/monitor/usage');
        } else {
            // 直接导航到对应路径
            navigate(`/${key}`);
        }
    };

    return (
        <Layout style={{ minHeight: '100vh' }}>
            <Sider trigger={null} collapsible collapsed={collapsed}>
                <div style={{ height: 32, margin: 16, background: 'rgba(255, 255, 255, 0.2)' }} />
                <Menu
                    theme="dark"
                    mode="inline"
                    selectedKeys={getSelectedMenuKeys()}
                    defaultOpenKeys={['monitor']}
                    onClick={handleMenuClick}
                    items={[
                        {
                            key: 'dashboard',
                            icon: <DashboardOutlined />,
                            label: '仪表盘',
                        },
                        {
                            key: 'routes',
                            icon: <ApiOutlined />,
                            label: '路由管理',
                        },
                        {
                            key: 'monitor',
                            icon: <LineChartOutlined />,
                            label: '监控中心',
                            children: [
                                {
                                    key: 'usage',
                                    label: '使用情况',
                                },
                                {
                                    key: 'performance',
                                    label: '性能监控',
                                }
                            ]
                        },
                        {
                            key: 'services',
                            icon: <TeamOutlined />,
                            label: '服务管理',
                        },
                        {
                            key: 'settings',
                            icon: <SettingOutlined />,
                            label: '系统设置',
                        },
                    ]}
                />
            </Sider>
            <Layout>
                <Header style={{ padding: 0, background: colorBgContainer }}>
                    {React.createElement(collapsed ? MenuUnfoldOutlined : MenuFoldOutlined, {
                        className: 'trigger',
                        onClick: () => setCollapsed(!collapsed),
                        style: { padding: '0 24px', fontSize: '18px' },
                    })}
                </Header>
                <Content
                    style={{
                        margin: '24px 16px',
                        padding: 24,
                        background: colorBgContainer,
                        borderRadius: borderRadiusLG,
                    }}
                >
                    <Routes>
                        <Route path="/routes" element={<RouteManagement />} />
                        <Route path="/routes/test/:id" element={<TestRoutePage />} />
                        <Route path="/monitor/usage" element={<UsageMonitorPage />} />
                        {/* 添加其他路由 */}
                        <Route path="/dashboard" element={<UnderDevelopmentPage pageName="仪表盘" />} />
                        <Route path="/monitor/performance" element={<UnderDevelopmentPage pageName="性能监控" />} />
                        <Route path="/services" element={<UnderDevelopmentPage pageName="服务管理" />} />
                        <Route path="/settings" element={<UnderDevelopmentPage pageName="系统设置" />} />
                        <Route path="/" element={<Navigate to="/routes" replace />} />
                    </Routes>
                </Content>
            </Layout>
        </Layout>
    );
};

export default App; 