import React, { useState } from 'react';
import { Layout, Menu, theme } from 'antd';
import {
    DashboardOutlined,
    ApiOutlined,
    PictureOutlined,
    KeyOutlined,
    BarChartOutlined,
    SettingOutlined,
    FileTextOutlined,
    UserOutlined
} from '@ant-design/icons';
import { Outlet, useNavigate, useLocation } from 'react-router-dom';

const { Header, Content, Footer, Sider } = Layout;

const MainLayout: React.FC = () => {
    const [collapsed, setCollapsed] = useState(false);
    const navigate = useNavigate();
    const location = useLocation();
    const {
        token: { colorBgContainer, borderRadiusLG },
    } = theme.useToken();

    const menuItems = [
        {
            key: '/',
            icon: <DashboardOutlined />,
            label: '控制台',
        },
        {
            key: '/routes',
            icon: <ApiOutlined />,
            label: '路由管理',
        },
        {
            key: '/media',
            icon: <PictureOutlined />,
            label: '媒体管理',
        },
        {
            key: '/contents',
            icon: <FileTextOutlined />,
            label: '内容管理',
        },
        {
            key: '/users',
            icon: <UserOutlined />,
            label: '用户管理',
        },
        {
            key: '/access',
            icon: <KeyOutlined />,
            label: '访问控制',
        },
        {
            key: '/analytics',
            icon: <BarChartOutlined />,
            label: '数据分析',
        },
        {
            key: '/settings',
            icon: <SettingOutlined />,
            label: '系统设置',
        },
    ];

    const handleMenuClick = (key: string) => {
        navigate(key);
    };

    return (
        <Layout className="app-container">
            <Sider
                collapsible
                collapsed={collapsed}
                onCollapse={(value) => setCollapsed(value)}
                style={{ minHeight: '100vh' }}
            >
                <div style={{ height: 32, margin: 16, background: 'rgba(255, 255, 255, 0.2)' }} />
                <Menu
                    theme="dark"
                    selectedKeys={[location.pathname]}
                    mode="inline"
                    items={menuItems}
                    onClick={({ key }) => handleMenuClick(key)}
                />
            </Sider>
            <Layout>
                <Header style={{ padding: 0, background: colorBgContainer }}>
                    <h1 style={{ margin: '0 16px', color: '#000' }}>GodApi管理系统</h1>
                </Header>
                <Content style={{ margin: '16px' }}>
                    <div
                        style={{
                            padding: 24,
                            minHeight: 360,
                            background: colorBgContainer,
                            borderRadius: borderRadiusLG,
                        }}
                    >
                        <Outlet />
                    </div>
                </Content>
                <Footer style={{ textAlign: 'center' }}>
                    GodApi ©{new Date().getFullYear()} 基于React、Ant Design创建
                </Footer>
            </Layout>
        </Layout>
    );
};

export default MainLayout; 