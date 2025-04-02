import React, { useState, useEffect } from 'react';
import { Layout, Menu, Breadcrumb, Avatar, Dropdown, theme } from 'antd';
import { Outlet, useNavigate, useLocation } from 'react-router-dom';
import {
    MenuUnfoldOutlined,
    MenuFoldOutlined,
    UserOutlined,
    LogoutOutlined,
    BellOutlined
} from '@ant-design/icons';
import { getMenuItems } from '@/router/routes';
import { Permission } from '@/types/auth';
import './AppLayout.css';

const { Header, Sider, Content } = Layout;

// 模拟当前用户权限，未来会从实际用户会话中获取
const mockUserPermissions: Permission[] = [
    Permission.DASHBOARD_VIEW,
    Permission.ROUTE_VIEW,
    Permission.ROUTE_TEST,
    Permission.MONITOR_VIEW,
    Permission.MEDIA_MANAGE
];

const AppLayout: React.FC = () => {
    const [collapsed, setCollapsed] = useState(false);
    const [breadcrumbs, setBreadcrumbs] = useState<{ path: string; label: string }[]>([]);
    const navigate = useNavigate();
    const location = useLocation();
    const { token } = theme.useToken();

    // 菜单项
    const menuItems = getMenuItems(mockUserPermissions);

    // 生成面包屑
    useEffect(() => {
        const generateBreadcrumbs = () => {
            const paths = location.pathname.split('/').filter(Boolean);
            let currentPath = '';
            const items = [];

            // 起始项
            items.push({ path: '/dashboard', label: '首页' });

            paths.forEach((path, index) => {
                currentPath += `/${path}`;

                // 尝试查找匹配的菜单项以获取标签
                const findMenuLabel = (menuItems: any[]): string | null => {
                    for (const item of menuItems) {
                        if (item.key === currentPath) {
                            return item.label;
                        }
                        if (item.children) {
                            const label = findMenuLabel(item.children);
                            if (label) return label;
                        }
                    }
                    return null;
                };

                const label = findMenuLabel(menuItems) || path.charAt(0).toUpperCase() + path.slice(1);
                items.push({ path: currentPath, label });
            });

            setBreadcrumbs(items);
        };

        generateBreadcrumbs();
    }, [location.pathname, menuItems]);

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
            onClick: () => navigate('/login')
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
                    defaultSelectedKeys={[location.pathname]}
                    items={menuItems}
                    onClick={({ key }) => navigate(key)}
                />
            </Sider>
            <Layout>
                <Header className="app-header" style={{ background: token.colorBgContainer }}>
                    <div className="header-left">
                        {React.createElement(collapsed ? MenuUnfoldOutlined : MenuFoldOutlined, {
                            className: 'trigger',
                            onClick: () => setCollapsed(!collapsed),
                        })}
                        <Breadcrumb className="breadcrumb">
                            {breadcrumbs.map((item, index) => (
                                <Breadcrumb.Item key={index}>
                                    {index < breadcrumbs.length - 1 ? (
                                        <a onClick={() => navigate(item.path)}>{item.label}</a>
                                    ) : (
                                        item.label
                                    )}
                                </Breadcrumb.Item>
                            ))}
                        </Breadcrumb>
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
                                <span className="username">管理员</span>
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