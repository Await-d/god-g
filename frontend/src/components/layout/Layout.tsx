import React, { useState } from 'react';
import { Layout as AntLayout, Menu, Breadcrumb, Avatar, Dropdown, Button, Badge } from 'antd';
import {
    MenuUnfoldOutlined,
    MenuFoldOutlined,
    DashboardOutlined,
    ApiOutlined,
    SettingOutlined,
    UserOutlined,
    BellOutlined,
    LogoutOutlined,
    TeamOutlined
} from '@ant-design/icons';
import { Link, Outlet, useLocation } from 'react-router-dom';
import './Layout.css';

const { Header, Sider, Content } = AntLayout;

const Layout: React.FC = () => {
    const [collapsed, setCollapsed] = useState(false);
    const location = useLocation();

    const toggle = () => {
        setCollapsed(!collapsed);
    };

    // 获取当前菜单选中项
    const getSelectedKeys = () => {
        const pathname = location.pathname;
        if (pathname.startsWith('/routes')) return ['routes'];
        if (pathname.startsWith('/config/third-party-auth')) return ['config-third-party-auth'];
        if (pathname.startsWith('/config')) return ['config'];
        return ['dashboard'];
    };

    // 用户菜单
    const userMenu = (
        <Menu>
            <Menu.Item key="profile" icon={<UserOutlined />}>
                <Link to="/profile">个人设置</Link>
            </Menu.Item>
            <Menu.Divider />
            <Menu.Item key="logout" icon={<LogoutOutlined />}>
                退出登录
            </Menu.Item>
        </Menu>
    );

    // 通知菜单
    const notificationMenu = (
        <Menu>
            <Menu.Item key="1">系统更新通知</Menu.Item>
            <Menu.Item key="2">新用户注册通知</Menu.Item>
            <Menu.Item key="3">数据备份完成</Menu.Item>
            <Menu.Divider />
            <Menu.Item key="all">
                <Link to="/notifications">查看全部通知</Link>
            </Menu.Item>
        </Menu>
    );

    return (
        <AntLayout style={{ minHeight: '100vh' }}>
            <Sider trigger={null} collapsible collapsed={collapsed} width={240}>
                <div className="logo">
                    {collapsed ? 'API' : 'API 管理平台'}
                </div>
                <Menu
                    theme="dark"
                    mode="inline"
                    selectedKeys={getSelectedKeys()}
                >
                    <Menu.Item key="dashboard" icon={<DashboardOutlined />}>
                        <Link to="/">控制台</Link>
                    </Menu.Item>
                    <Menu.Item key="routes" icon={<ApiOutlined />}>
                        <Link to="/routes">路由管理</Link>
                    </Menu.Item>

                    <Menu.SubMenu key="config" title="系统配置" icon={<SettingOutlined />}>
                        <Menu.Item key="config-third-party-auth">
                            <Link to="/config/third-party-auth">第三方认证</Link>
                        </Menu.Item>
                        <Menu.Item key="config-users">
                            <Link to="/config/users">用户管理</Link>
                        </Menu.Item>
                        <Menu.Item key="config-system">
                            <Link to="/config/system">系统设置</Link>
                        </Menu.Item>
                    </Menu.SubMenu>
                </Menu>
            </Sider>
            <AntLayout className="site-layout">
                <Header className="site-layout-header" style={{ padding: 0 }}>
                    <div className="header-container">
                        <div className="header-left">
                            {React.createElement(
                                collapsed ? MenuUnfoldOutlined : MenuFoldOutlined,
                                {
                                    className: 'trigger',
                                    onClick: toggle,
                                }
                            )}
                        </div>
                        <div className="header-right">
                            <Dropdown overlay={notificationMenu} placement="bottomRight">
                                <Badge count={3} size="small">
                                    <Button type="text" icon={<BellOutlined />} />
                                </Badge>
                            </Dropdown>
                            <Dropdown overlay={userMenu} placement="bottomRight">
                                <span className="user-dropdown">
                                    <Avatar icon={<UserOutlined />} />
                                    {!collapsed && <span className="username">管理员</span>}
                                </span>
                            </Dropdown>
                        </div>
                    </div>
                </Header>
                <Content className="site-layout-content">
                    <Outlet />
                </Content>
            </AntLayout>
        </AntLayout>
    );
};

export default Layout; 