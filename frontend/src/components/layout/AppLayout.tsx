import React, { useState, useEffect, useMemo } from 'react';
import { Layout, Menu, Breadcrumb, Avatar, Dropdown, theme } from 'antd';
import type { BreadcrumbProps } from 'antd';
import { Outlet, useNavigate, useLocation } from 'react-router-dom';
import {
    MenuUnfoldOutlined,
    MenuFoldOutlined,
    UserOutlined,
    LogoutOutlined,
    BellOutlined
} from '@ant-design/icons';
import { getMenuItems } from '@/router';
import { useAuth } from '@/contexts/AuthContext';
import './AppLayout.css';

const { Header, Sider, Content } = Layout;

// 模拟当前用户权限已移除，现在使用AuthContext中的真实用户权限

const AppLayout: React.FC = () => {
    const [collapsed, setCollapsed] = useState(false);
    const [breadcrumbItems, setBreadcrumbItems] = useState<BreadcrumbProps['items']>([]);
    const navigate = useNavigate();
    const location = useLocation();
    const { token } = theme.useToken();
    const { user, logout } = useAuth();

    // 使用 useMemo 缓存菜单项，避免每次渲染都重新创建
    const items = useMemo(() =>
        getMenuItems(user?.permissions || [], user?.role),
        [user?.permissions, user?.role]
    );

    // 生成面包屑 (items 格式)
    useEffect(() => {
        const generateBreadcrumbItems = () => {
            const paths = location.pathname.split('/').filter(Boolean);
            let currentPath = '';
            const items: BreadcrumbProps['items'] = [
                { title: <a onClick={() => navigate('/dashboard')}>首页</a> }
            ];

            paths.forEach((path, index) => {
                currentPath += `/${path}`;

                const findMenuLabel = (menuData: any[], targetPath: string): string | null => {
                    for (const item of menuData) {
                        if (item.key === targetPath) {
                            return item.label;
                        }
                        if (item.children) {
                            const label = findMenuLabel(item.children, targetPath);
                            if (label) return label;
                        }
                    }
                    return null;
                };

                const label = findMenuLabel(items, currentPath) || path.charAt(0).toUpperCase() + path.slice(1);

                const isLast = index === paths.length - 1;

                items.push({
                    title: isLast ? label : <a onClick={() => navigate(currentPath)}>{label}</a>
                });
            });

            setBreadcrumbItems(items);
        };

        generateBreadcrumbItems();
    }, [location.pathname, items, navigate]);

    // 用户菜单项
    const userMenuItems = [
        {
            key: '1',
            label: '个人中心',
            icon: <UserOutlined />,
            onClick: () => navigate('/account')
        },
        {
            key: '2',
            label: '退出登录',
            icon: <LogoutOutlined />,
            onClick: () => {
                user && logout();
                navigate('/login');
            }
        }
    ];

    // 页面切换动画
    const pageTransitionStyle = {
        transition: 'all 0.3s ease',
        animation: 'fadeIn 0.5s'
    };

    return (
        <Layout className="app-layout">
            <Sider
                trigger={null}
                collapsible
                collapsed={collapsed}
                width={220}
                className="app-sider"
                theme="dark"
            >
                <div className="logo">
                    {!collapsed ? 'API网关管理系统' : 'API'}
                </div>
                <Menu
                    theme="dark"
                    mode="inline"
                    defaultSelectedKeys={[location.pathname.startsWith('/config') ? '/config' : location.pathname]}
                    selectedKeys={[location.pathname.startsWith('/config') ? '/config' : location.pathname]}
                    items={items}
                    onClick={({ key }) => {
                        // 为了确保导航正常工作，这里直接导航到指定路径
                        navigate(key);
                    }}
                />
            </Sider>
            <Layout>
                <Header className="app-header" style={{ background: token.colorBgContainer }}>
                    <div className="header-left">
                        {React.createElement(collapsed ? MenuUnfoldOutlined : MenuFoldOutlined, {
                            className: 'trigger',
                            onClick: () => setCollapsed(!collapsed),
                        })}
                        <Breadcrumb className="breadcrumb" items={breadcrumbItems} />
                    </div>
                    <div className="header-right">
                        <div className="notification">
                            <BellOutlined />
                        </div>
                        <Dropdown
                            menu={{ items: userMenuItems }}
                            placement="bottomRight"
                            arrow={{ pointAtCenter: true }}
                        >
                            <div className="user-info">
                                <Avatar icon={<UserOutlined />} />
                                <span className="username">{user?.username || '管理员'}</span>
                            </div>
                        </Dropdown>
                    </div>
                </Header>
                <Content className="app-content">
                    <div className="content-container" style={pageTransitionStyle}>
                        <Outlet />
                    </div>
                </Content>
            </Layout>
        </Layout>
    );
};

export default AppLayout;
