import React from 'react';
import { Row, Col, Card, Typography, Space } from 'antd';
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
import { Link } from 'react-router-dom';
import { useAuth } from '../../contexts/AuthContext';
import { UserRole } from '../../types/auth';

const { Title, Text } = Typography;

interface ConfigModule {
    key: string;
    title: string;
    description: string;
    icon: React.ReactNode;
    path: string;
    adminOnly?: boolean;
}

const configModules: ConfigModule[] = [
    {
        key: 'third-party-auth',
        title: '第三方认证',
        description: '配置OAuth第三方登录认证，如GitHub、微信等',
        icon: <SafetyCertificateOutlined style={{ fontSize: 24 }} />,
        path: '/config/third-party-auth',
        adminOnly: true
    },
    {
        key: 'users',
        title: '用户管理',
        description: '管理系统用户账号、角色和权限',
        icon: <TeamOutlined style={{ fontSize: 24 }} />,
        path: '/config/users',
        adminOnly: true
    },
    {
        key: 'api-settings',
        title: 'API设置',
        description: '全局API配置、限流策略和安全设置',
        icon: <ApiOutlined style={{ fontSize: 24 }} />,
        path: '/config/api-settings',
        adminOnly: true
    },
    {
        key: 'security',
        title: '安全设置',
        description: '系统安全策略和访问控制设置',
        icon: <LockOutlined style={{ fontSize: 24 }} />,
        path: '/config/security',
        adminOnly: true
    },
    {
        key: 'system',
        title: '系统设置',
        description: '基础系统参数和运行环境配置',
        icon: <SettingOutlined style={{ fontSize: 24 }} />,
        path: '/config/system',
        adminOnly: true
    },
    {
        key: 'notification',
        title: '通知设置',
        description: '系统通知和提醒方式配置',
        icon: <BellOutlined style={{ fontSize: 24 }} />,
        path: '/config/notification',
        adminOnly: false
    },
    {
        key: 'locale',
        title: '国际化',
        description: '语言、时区和地区设置',
        icon: <GlobalOutlined style={{ fontSize: 24 }} />,
        path: '/config/locale',
        adminOnly: false
    },
    {
        key: 'storage',
        title: '存储管理',
        description: '文件存储和媒体资源管理设置',
        icon: <DatabaseOutlined style={{ fontSize: 24 }} />,
        path: '/config/storage',
        adminOnly: true
    }
];

const ConfigIndexPage: React.FC = () => {
    const { hasRole } = useAuth();
    const isAdmin = hasRole(UserRole.ADMIN);

    // 过滤可见的配置模块（根据管理员权限）
    const visibleModules = configModules.filter(item => !item.adminOnly || isAdmin);

    return (
        <div className="config-index-page">
            <Title level={4}>系统配置</Title>
            <Text type="secondary" style={{ marginBottom: 24, display: 'block' }}>
                请选择需要配置的模块
            </Text>

            <Row gutter={[16, 16]}>
                {visibleModules.map(module => (
                    <Col xs={24} sm={12} md={8} lg={6} key={module.key}>
                        <Link to={module.path}>
                            <Card
                                hoverable
                                className="config-module-card"
                                bodyStyle={{ padding: 16 }}
                            >
                                <Space direction="vertical" style={{ width: '100%' }}>
                                    <div style={{ color: '#1890ff', marginBottom: 8 }}>
                                        {module.icon}
                                    </div>
                                    <Title level={5} style={{ margin: 0 }}>{module.title}</Title>
                                    <Text type="secondary">{module.description}</Text>
                                </Space>
                            </Card>
                        </Link>
                    </Col>
                ))}
            </Row>
        </div>
    );
};

export default ConfigIndexPage; 