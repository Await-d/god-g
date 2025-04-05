import React, { useEffect } from 'react';
import { Row, Col, Card, Alert, Breadcrumb, Typography, Space } from 'antd';
import { HomeOutlined, SettingOutlined } from '@ant-design/icons';
import { Link, Outlet, useNavigate, useLocation } from 'react-router-dom';
import ConfigNavigation from '../../components/config/ConfigNavigation';
import { useAuth } from '../../contexts/AuthContext';
import { UserRole } from '../../types/auth';
import type { BreadcrumbItemType } from 'antd/es/breadcrumb/Breadcrumb';

const { Title } = Typography;

// 根据路径获取页面标题
const getPageTitle = (pathname: string): string => {
    if (pathname === '/config') return '系统配置面板';
    if (pathname.includes('third-party-auth')) return '第三方认证配置';
    if (pathname.includes('users')) return '用户管理配置';
    if (pathname.includes('api-settings')) return 'API设置配置';
    if (pathname.includes('security')) return '安全设置配置';
    if (pathname.includes('system')) return '系统设置配置';
    if (pathname.includes('notification')) return '通知设置配置';
    if (pathname.includes('storage')) return '存储管理配置';
    return '系统配置';
};

const ConfigLayout: React.FC = () => {
    const { user, hasRole } = useAuth();
    const navigate = useNavigate();
    const location = useLocation();
    const isAdmin = hasRole(UserRole.ADMIN);

    // 获取当前页面标题
    const pageTitle = getPageTitle(location.pathname);

    // 权限控制：只有管理员可以访问配置页面
    useEffect(() => {
        if (!user) {
            // 用户未登录，重定向到登录页
            navigate('/login', { replace: true });
            return;
        }

        if (!isAdmin) {
            // 非管理员用户，重定向到403页面
            navigate('/403', { replace: true });
        }
    }, [user, isAdmin, navigate]);

    if (!user || !isAdmin) {
        return null; // 等待重定向，不渲染内容
    }

    // 构建面包屑导航项
    const breadcrumbItems: BreadcrumbItemType[] = [
        {
            title: <Link to="/"><HomeOutlined /> 首页</Link>
        },
        {
            title: <Link to="/config"><SettingOutlined /> 系统设置</Link>
        }
    ];

    // 如果不是配置首页，添加当前页面标题
    if (location.pathname !== '/config') {
        breadcrumbItems.push({
            title: pageTitle
        });
    }

    return (
        <div className="config-layout" style={{ animation: 'fadeIn 0.3s ease-in-out' }}>
            <Card variant="borderless" style={{ marginBottom: 16 }}>
                <Breadcrumb items={breadcrumbItems} />

                <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginTop: 16 }}>
                    <Title level={3}>{pageTitle}</Title>
                </div>

                <Alert
                    message="管理员权限提示"
                    description="您正在使用管理员权限访问系统配置。请谨慎操作，所有更改将被记录。"
                    type="warning"
                    showIcon
                    style={{ marginTop: 16 }}
                />
            </Card>

            <Row gutter={16}>
                <Col xs={24} sm={24} md={6} lg={5} xl={4}>
                    <ConfigNavigation />
                </Col>
                <Col xs={24} sm={24} md={18} lg={19} xl={20}>
                    <Card className="config-content" variant="borderless">
                        <Outlet />
                    </Card>
                </Col>
            </Row>
        </div>
    );
};

export default ConfigLayout; 