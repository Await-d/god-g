import React from 'react';
import {
    DashboardOutlined,
    ApiOutlined,
    LineChartOutlined,
    FileImageOutlined,
    TeamOutlined,
    SettingOutlined,
    UserOutlined,
    HomeOutlined,
    LinkOutlined,
    SafetyCertificateOutlined,
    DatabaseOutlined,
    BellOutlined,
    LockOutlined,
    SafetyCertificateOutlined as ShieldOutlined,
    CrownOutlined,
    KeyOutlined,
    BarcodeOutlined
} from '@ant-design/icons';
import { Permission, UserRole } from '@/types/auth';
import PermissionGuard from '@/components/PermissionGuard';

// 导入页面组件
import Home from '@/pages/home/Home'; // 导入新的门户页组件
import UsageMonitorPage from '@/pages/monitor/UsageMonitorPage';
import MediaManagement from '@/pages/admin/MediaManagement';
import NotFound from '@/pages/errors/NotFound';
import Error403 from '@/pages/errors/403'; // 导入403错误页面
import Login from '@/pages/auth/Login';
import Register from '@/pages/auth/Register'; // 导入注册页面
import FreeApiShowcase from '@/pages/home/FreeApiShowcase'; // 导入免费API展示页面
import ApiDetail from '@/pages/home/ApiDetail'; // 导入API详情页面
import OAuthCallback from '@/pages/auth/OAuthCallback'; // 导入回调页面
import Dashboard from '@/pages/admin/Dashboard'; // 导入仪表盘页面
import UserProfile from '@/pages/admin/UserProfile'; // 导入个人中心页面
import RoutePage from '@/pages/route'; // 导入路由管理页面
import SecurityManagement from '@/pages/admin/SecurityManagement'; // 导入安全管理页面
import VipBenefitManagement from '@/pages/admin/VipBenefitManagement'; // 导入VIP权益管理页面
import GitCredentialManagement from '@/pages/admin/GitCredentialManagement'; // 导入Git凭据管理页面
import ActivationCodeManagement from '@/pages/admin/ActivationCodeManagement'; // 导入激活码管理页面
import CodeActivation from '@/pages/activation/CodeActivation'; // 导入激活码激活页面

// 导入配置页面组件
import ConfigLayout from '@/pages/config/ConfigLayout';
import ConfigIndexPage from '@/pages/config/ConfigIndexPage';
import ThirdPartyAuthPage from '@/pages/config/ThirdPartyAuthPage';
import UserManagementPage from '@/pages/config/UserManagementPage';
import ApiSettingsPage from '@/pages/config/ApiSettingsPage';
import SecuritySettingsPage from '@/pages/config/SecuritySettingsPage';
import SystemSettingsPage from '@/pages/config/SystemSettingsPage';
import NotificationSettingsPage from '@/pages/config/NotificationSettingsPage';
import StorageManagementPage from '@/pages/config/StorageManagementPage';
import GitCredentialManager from '@/components/git/GitCredentialManager';

// 未实现页面的占位组件
const UnderDevelopmentPage: React.FC<{ pageName: string }> = ({ pageName }) => (
    <div style={{ textAlign: 'center', padding: '50px 0' }}>
        <h3>页面开发中</h3>
        <p>{pageName}功能正在开发中，敬请期待...</p>
    </div>
);

// 路由类型定义
export interface RouteConfig {
    path?: string;
    key: string;
    index?: boolean;
    label?: string;
    icon?: React.ReactNode;
    element?: React.ReactNode;
    children?: RouteConfig[];
    hideInMenu?: boolean;
    permission?: Permission;
    role?: UserRole;
    isPublic?: boolean;
    noLayout?: boolean; // 添加标记不需要应用布局的属性
}

// 路由配置
const routes: RouteConfig[] = [
    {
        path: '/',
        key: 'home',
        label: '门户页',
        icon: <HomeOutlined />,
        element: <Home />,
        isPublic: true,
        noLayout: true, // 门户页不需要使用默认布局
        hideInMenu: true // 不在菜单中显示
    },
    {
        path: '/free-api',
        key: 'free-api',
        element: <FreeApiShowcase />,
        isPublic: true,
        noLayout: true, // 免费API展示页面不需要默认布局
        hideInMenu: true
    },
    {
        path: '/free-api/:apiId',
        key: 'free-api-detail',
        element: <ApiDetail />,
        isPublic: true,
        noLayout: true, // API详情页不需要默认布局
        hideInMenu: true
    },
    {
        path: '/dashboard',
        key: 'dashboard',
        label: '仪表盘',
        icon: <DashboardOutlined />,
        element: (
            <PermissionGuard permission={Permission.DASHBOARD_VIEW}>
                <Dashboard />
            </PermissionGuard>
        ),
        permission: Permission.DASHBOARD_VIEW
    },
    {
        path: '/monitor',
        key: 'monitor',
        label: '监控中心',
        icon: <LineChartOutlined />,
        permission: Permission.MONITOR_VIEW,
        children: [
            {
                path: '/monitor/usage',
                key: 'usage',
                label: '使用情况',
                element: (
                    <PermissionGuard permission={Permission.MONITOR_VIEW}>
                        <UsageMonitorPage />
                    </PermissionGuard>
                ),
                permission: Permission.MONITOR_VIEW
            },
            {
                path: '/monitor/performance',
                key: 'performance',
                label: '性能监控',
                element: (
                    <PermissionGuard permission={Permission.MONITOR_VIEW}>
                        <UnderDevelopmentPage pageName="性能监控" />
                    </PermissionGuard>
                ),
                permission: Permission.MONITOR_PERFORMANCE
            }
        ]
    },
    {
        path: '/routes',
        key: 'routes',
        label: '路由管理',
        icon: <LinkOutlined />,
        element: (
            <PermissionGuard permission={Permission.ROUTE_VIEW}>
                <RoutePage />
            </PermissionGuard>
        ),
        permission: Permission.ROUTE_VIEW
    },
    {
        path: '/media',
        key: 'media',
        label: '媒体管理',
        icon: <FileImageOutlined />,
        element: (
            <PermissionGuard permission={Permission.MEDIA_VIEW}>
                <MediaManagement />
            </PermissionGuard>
        ),
        permission: Permission.MEDIA_VIEW
    },
    {
        path: '/security',
        key: 'security',
        label: '安全管理',
        icon: <ShieldOutlined />,
        element: (
            <PermissionGuard permission={Permission.SECURITY_VIEW}>
                <SecurityManagement />
            </PermissionGuard>
        ),
        permission: Permission.SECURITY_VIEW
    },
    {
        path: '/vip-management',
        key: 'vip-management',
        label: 'VIP权益管理',
        icon: <CrownOutlined />,
        element: (
            <PermissionGuard permission={Permission.VIP_VIEW}>
                <VipBenefitManagement />
            </PermissionGuard>
        ),
        permission: Permission.VIP_VIEW,
        role: UserRole.ADMIN // 只有管理员可以访问
    },
    {
        path: '/git-credentials',
        key: 'git-credentials',
        label: 'Git凭据管理',
        icon: <KeyOutlined />,
        element: (
            <PermissionGuard permission={Permission.ADMIN_VIEW}>
                <GitCredentialManagement />
            </PermissionGuard>
        ),
        permission: Permission.ADMIN_VIEW,
        role: UserRole.ADMIN // 只有管理员可以访问
    },
    {
        path: '/activation-codes',
        key: 'activation-codes',
        label: '激活码管理',
        icon: <BarcodeOutlined />,
        element: (
            <PermissionGuard permission={Permission.ACTIVATION_VIEW}>
                <ActivationCodeManagement />
            </PermissionGuard>
        ),
        permission: Permission.ACTIVATION_VIEW,
        role: UserRole.ADMIN // 只有管理员可以访问
    },
    {
        path: '/activate',
        key: 'activate',
        label: '激活权益',
        icon: <KeyOutlined />,
        element: <CodeActivation />,
        isPublic: true,
        noLayout: true, // 激活页面使用独立布局
        hideInMenu: true // 不在菜单中显示
    },
    {
        path: '/config',
        key: 'config',
        label: '系统配置',
        icon: <SettingOutlined />,
        role: UserRole.ADMIN,
        element: <ConfigLayout />,
        children: [
            {
                index: true,
                key: 'config-index',
                hideInMenu: true,
                element: <ConfigIndexPage />
            },
            {
                path: 'third-party-auth',
                key: 'third-party-auth',
                label: '第三方认证',
                icon: <SafetyCertificateOutlined />,
                element: <ThirdPartyAuthPage />
            },
            {
                path: 'users',
                key: 'user-management',
                label: '用户管理',
                icon: <TeamOutlined />,
                element: <UserManagementPage />
            },
            {
                path: 'api-settings',
                key: 'api-settings',
                label: 'API设置',
                icon: <ApiOutlined />,
                element: <ApiSettingsPage />
            },
            {
                path: 'security',
                key: 'security-settings',
                label: '安全设置',
                icon: <LockOutlined />,
                element: <SecuritySettingsPage />
            },
            {
                path: 'system',
                key: 'system-settings',
                label: '系统设置',
                icon: <SettingOutlined />,
                element: <SystemSettingsPage />
            },
            {
                path: 'notification',
                key: 'notification-settings',
                label: '通知设置',
                icon: <BellOutlined />,
                element: <NotificationSettingsPage />
            },
            {
                path: 'storage',
                key: 'storage-management',
                label: '存储管理',
                icon: <DatabaseOutlined />,
                element: <StorageManagementPage />
            },
            {
                path: 'git-credentials',
                key: 'git-credentials',
                label: 'Git凭据管理',
                icon: <KeyOutlined />,
                element: <GitCredentialManager />
            }
        ]
    },
    {
        path: '/account',
        key: 'account',
        label: '个人中心',
        icon: <UserOutlined />,
        element: <UserProfile />,
        hideInMenu: true
    },
    {
        path: '/login',
        key: 'login',
        element: <Login />,
        hideInMenu: true,
        isPublic: true,
        noLayout: true
    },
    {
        path: '/register',
        key: 'register',
        element: <Register />,
        hideInMenu: true,
        isPublic: true,
        noLayout: true
    },
    {
        path: '/oauth/callback', // 第三方登录回调路径
        key: 'oauth-callback',
        element: <OAuthCallback />,
        hideInMenu: true,
        isPublic: true,
        noLayout: true // 回调页面通常不需要布局
    },
    {
        path: '/403',
        key: 'forbidden',
        element: <Error403 />,
        hideInMenu: true,
        isPublic: true,
        noLayout: true
    },
    {
        path: '*',
        key: 'not-found',
        element: <NotFound />,
        hideInMenu: true,
        isPublic: true,
        noLayout: true
    }
];

// 生成菜单配置（过滤掉不在菜单中显示的项）
export const getMenuItems = (userPermissions: Permission[] = [], userRole?: UserRole) => {
    const convertToMenuItem = (route: RouteConfig) => {
        if (route.hideInMenu) {
            return null;
        }

        // 管理员可以访问所有菜单项，跳过权限检查
        const isAdmin = userRole === UserRole.ADMIN;

        // 只有非管理员才需要权限检查
        if (!isAdmin && route.permission && !userPermissions.includes(route.permission)) {
            return null;
        }

        // 角色检查
        if (route.role && userRole !== route.role && !isAdmin) {
            return null;
        }

        const menuItem: any = {
            key: route.path, // 使用路径作为key，便于导航
            icon: route.icon,
            label: route.label
        };

        // 特殊处理 '/config' 路由，使其在侧边栏中只显示为一个菜单项，没有子菜单
        // 通过外部导航进入后，内部导航再提供子菜单项
        if (route.path === '/config') {
            return menuItem;
        }

        if (route.children && route.children.length > 0) {
            const childItems = route.children
                .map(convertToMenuItem)
                .filter(Boolean);

            if (childItems.length) {
                menuItem.children = childItems;
            } else {
                // 如果没有可见的子菜单，则不显示此菜单项 (除非父菜单本身没有权限要求)
                if (route.permission || route.role) {
                    return null;
                }
            }
        }

        return menuItem;
    };

    return routes.map(convertToMenuItem).filter(Boolean);
};

// 获取所有路由配置
export const getRoutes = () => {
    return routes;
};

// 获取公共路由（不需要权限的路由）
export const getPublicRoutes = () => {
    return routes.filter(route => route.isPublic);
};

// 获取不需要使用主布局的路由
export const getNoLayoutRoutes = () => {
    return routes.filter(route => route.noLayout);
};

// 重新导出所有函数，确保它们可以被正确导入
export { routes };
export default routes;
