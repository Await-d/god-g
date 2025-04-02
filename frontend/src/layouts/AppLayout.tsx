import React, { useState, useEffect } from 'react';
import { Routes, Route, useNavigate, useLocation } from 'react-router-dom';
import { Layout, Menu, Avatar, Dropdown, Space, type MenuProps, Spin, Badge } from 'antd';
import {
    MenuUnfoldOutlined,
    MenuFoldOutlined,
    UserOutlined,
    DownOutlined,
    LogoutOutlined,
    SettingOutlined,
    BellOutlined,
    ApiOutlined
} from '@ant-design/icons';

// 导入路由配置
import routes, { getMenuItems } from '@/router/routes';
// 导入组件
import Breadcrumb from '@/components/common/Breadcrumb';
import PageTransition from '@/components/common/PageTransition';
import AuthRoute from '@/components/AuthRoute';
import ThemeSwitcher from '@/components/ui/ThemeSwitcher';
// 导入菜单工具
import { getSelectedMenuKeys } from '@/router/menuUtils';
// 导入权限相关
import { useAuth } from '@/contexts/AuthContext';
import { Permission, ROLE_PERMISSIONS } from '@/types/auth';
// 导入主题钩子
import { useTheme } from '@/hooks/useTheme';
// 导入样式
import './AppLayout.css';

const { Header, Sider, Content } = Layout;

const AppLayout: React.FC = () => {
    const [collapsed, setCollapsed] = useState(false);
    const navigate = useNavigate();
    const location = useLocation();
    const { user, logout } = useAuth();
    const { themeConfig, toggleTheme } = useTheme();
    const [pageLoading, setPageLoading] = useState(false);

    // 监听路由变化，添加页面加载效果
    useEffect(() => {
        const handleRouteChange = () => {
            setPageLoading(true);
            const timer = setTimeout(() => {
                setPageLoading(false);
            }, 300);
            return () => clearTimeout(timer);
        };

        handleRouteChange();
    }, [location.pathname]);

    // 处理菜单点击
    const handleMenuClick = ({ key }: { key: string }) => {
        navigate(key);
    };

    // 用户下拉菜单
    const userDropdownItems: MenuProps['items'] = [
        {
            key: 'account',
            icon: <UserOutlined />,
            label: '个人中心',
            onClick: () => navigate('/account')
        },
        {
            key: 'settings',
            icon: <SettingOutlined />,
            label: '设置',
            onClick: () => navigate('/settings')
        },
        {
            type: 'divider'
        },
        {
            key: 'logout',
            icon: <LogoutOutlined />,
            label: '退出登录',
            onClick: () => {
                logout();
                navigate('/login');
            }
        }
    ];

    // 获取用户权限
    const userPermissions = user?.permissions || (user ? ROLE_PERMISSIONS[user.role] : []);

    // 获取菜单项，通过user的权限过滤
    const menuItems = getMenuItems(userPermissions);

    // 获取选中的菜单项
    const selectedKeys = [location.pathname];

    if (!user) {
        return null; // 用户未登录时不渲染内容，由AuthRoute处理重定向
    }

    return (
        <Layout className="app-layout">
            <Sider
                trigger={null}
                collapsible
                collapsed={collapsed}
                className="app-sider"
                width={250}
            >
                <div className="logo-container">
                    <ApiOutlined style={{ marginRight: collapsed ? 0 : 10, fontSize: 20 }} />
                    {!collapsed && 'God API 管理系统'}
                </div>
                <Menu
                    theme="dark"
                    mode="inline"
                    selectedKeys={selectedKeys}
                    defaultOpenKeys={['/monitor']}
                    onClick={handleMenuClick}
                    items={menuItems}
                    className="app-menu"
                />
            </Sider>
            <Layout>
                <Header className="app-header">
                    <div className="header-left">
                        {React.createElement(
                            collapsed ? MenuUnfoldOutlined : MenuFoldOutlined,
                            {
                                className: 'trigger',
                                onClick: () => setCollapsed(!collapsed),
                            }
                        )}
                    </div>

                    {/* 通知和用户信息 */}
                    <div className="user-info">
                        <ThemeSwitcher
                            currentTheme={themeConfig.type}
                            onThemeChange={toggleTheme}
                            style={{ marginRight: '16px' }}
                        />
                        <Badge count={5} size="small" className="notification-badge">
                            <BellOutlined
                                style={{ fontSize: 18, padding: '0 16px', cursor: 'pointer' }}
                                onClick={() => navigate('/notifications')}
                            />
                        </Badge>

                        <Dropdown menu={{ items: userDropdownItems }} placement="bottomRight">
                            <Space className="user-dropdown">
                                <Avatar
                                    src={user.avatar}
                                    icon={<UserOutlined />}
                                    size="default"
                                />
                                <span className="username">{user.username}</span>
                                <DownOutlined className="dropdown-icon" />
                            </Space>
                        </Dropdown>
                    </div>
                </Header>

                <Content className="app-content">
                    {/* 添加面包屑导航 */}
                    <Breadcrumb />

                    {/* 使用页面过渡动画 */}
                    <Spin spinning={pageLoading} tip="加载中..." style={{ maxHeight: 'unset' }}>
                        <PageTransition classNames="slide-from-right" timeout={400}>
                            <Routes>
                                {routes.map(route => {
                                    if (route.children) {
                                        // 有子路由的情况
                                        return (
                                            <Route key={route.path} path={route.path}>
                                                {route.element && (
                                                    <Route
                                                        index
                                                        element={
                                                            <AuthRoute
                                                                permission={route.permission}
                                                                role={route.role}
                                                            >
                                                                {route.element}
                                                            </AuthRoute>
                                                        }
                                                    />
                                                )}
                                                {route.children.map(child => (
                                                    <Route
                                                        key={child.path}
                                                        path={child.path.replace(route.path + '/', '')}
                                                        element={
                                                            <AuthRoute
                                                                permission={child.permission}
                                                                role={child.role}
                                                            >
                                                                {child.element}
                                                            </AuthRoute>
                                                        }
                                                    />
                                                ))}
                                            </Route>
                                        );
                                    } else if (!route.isPublic) {
                                        // 普通路由
                                        return (
                                            <Route
                                                key={route.path}
                                                path={route.path.replace(/^\//, '')}
                                                element={
                                                    <AuthRoute
                                                        permission={route.permission}
                                                        role={route.role}
                                                    >
                                                        {route.element}
                                                    </AuthRoute>
                                                }
                                            />
                                        );
                                    }
                                    return null;
                                })}
                            </Routes>
                        </PageTransition>
                    </Spin>
                </Content>
            </Layout>
        </Layout>
    );
};

export default AppLayout; 