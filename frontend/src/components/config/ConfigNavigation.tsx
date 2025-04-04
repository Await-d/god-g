import React from 'react';
import { Menu, Typography, Tooltip, Card } from 'antd';
import {
    ApiOutlined,
    LockOutlined,
    TeamOutlined,
    SettingOutlined,
    GlobalOutlined,
    SafetyCertificateOutlined,
    DatabaseOutlined,
    BellOutlined
} from '@ant-design/icons';
import { Link, useLocation } from 'react-router-dom';
import { useAuth } from '../../contexts/AuthContext';
import { UserRole } from '../../types/auth';

const { Title } = Typography;

interface ConfigItem {
    key: string;
    icon: React.ReactNode;
    label: string;
    path: string;
    tooltip: string;
    adminOnly?: boolean;
}

const configItems: ConfigItem[] = [
    {
        key: 'third-party-auth',
        icon: <SafetyCertificateOutlined />,
        label: '第三方认证',
        path: '/config/third-party-auth',
        tooltip: '配置第三方登录认证服务',
        adminOnly: true
    },
    {
        key: 'users',
        icon: <TeamOutlined />,
        label: '用户管理',
        path: '/config/users',
        tooltip: '管理系统用户账号和权限',
        adminOnly: true
    },
    {
        key: 'api-settings',
        icon: <ApiOutlined />,
        label: 'API设置',
        path: '/config/api-settings',
        tooltip: '全局API配置和策略设置',
        adminOnly: true
    },
    {
        key: 'security',
        icon: <LockOutlined />,
        label: '安全设置',
        path: '/config/security',
        tooltip: '系统安全和访问控制设置',
        adminOnly: true
    },
    {
        key: 'system',
        icon: <SettingOutlined />,
        label: '系统设置',
        path: '/config/system',
        tooltip: '基础系统参数配置',
        adminOnly: true
    },
    {
        key: 'notification',
        icon: <BellOutlined />,
        label: '通知设置',
        path: '/config/notification',
        tooltip: '系统通知和提醒配置',
        adminOnly: false
    },
    {
        key: 'locale',
        icon: <GlobalOutlined />,
        label: '国际化',
        path: '/config/locale',
        tooltip: '语言和地区设置',
        adminOnly: false
    },
    {
        key: 'storage',
        icon: <DatabaseOutlined />,
        label: '存储管理',
        path: '/config/storage',
        tooltip: '文件存储和媒体资源管理',
        adminOnly: true
    }
];

const ConfigNavigation: React.FC = () => {
    const location = useLocation();
    const { hasRole } = useAuth();

    // 检查当前用户是否是管理员
    const isAdmin = hasRole(UserRole.ADMIN);

    // 根据路径获取当前选中的菜单项
    const getSelectedKey = (): string => {
        const path = location.pathname;
        const configItem = configItems.find(item => path.includes(item.key));
        return configItem ? configItem.key : '';
    };

    // 过滤可见的配置项（根据管理员权限）
    const visibleConfigItems = configItems.filter(item => !item.adminOnly || isAdmin);

    return (
        <Card className="config-navigation" bordered={false}>
            <Title level={4} style={{ marginBottom: 16 }}>系统配置</Title>
            <Menu
                mode="vertical"
                selectedKeys={[getSelectedKey()]}
                style={{ borderRight: 0 }}
            >
                {visibleConfigItems.map(item => (
                    <Menu.Item key={item.key} icon={item.icon}>
                        <Tooltip title={item.tooltip} placement="right">
                            <Link to={item.path}>{item.label}</Link>
                        </Tooltip>
                    </Menu.Item>
                ))}
            </Menu>
        </Card>
    );
};

export default ConfigNavigation; 