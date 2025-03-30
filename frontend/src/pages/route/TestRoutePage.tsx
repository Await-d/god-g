import React, { useState, useEffect } from 'react';
import { Card, Alert, Button, Space, message, Typography, Row, Col } from 'antd';
import { BookOutlined } from '@ant-design/icons';
import { useNavigate, useParams } from 'react-router-dom';
import { RouteTestTool } from '../../components/route';
import routeService, { Route } from '../../services/routeService';
import CustomPageHeader from '../../components/common/CustomPageHeader';

const { Text } = Typography;

const TestRoutePage: React.FC = () => {
    const navigate = useNavigate();
    const { id } = useParams<{ id: string }>();
    const [loading, setLoading] = useState<boolean>(true);
    const [route, setRoute] = useState<Route | null>(null);
    const [error, setError] = useState<string | null>(null);

    // 加载路由信息
    useEffect(() => {
        if (!id) {
            setError('未提供路由ID');
            setLoading(false);
            return;
        }

        // 模拟加载路由数据
        setLoading(true);
        setTimeout(() => {
            // 模拟路由数据
            const mockRoute: Route = {
                id: id,
                name: '示例路由',
                path: '/api/example',
                method: 'GET',
                responseType: 'application/json',
                isActive: true,
                createdAt: new Date().toISOString(),
                updatedAt: new Date().toISOString(),
            };

            setRoute(mockRoute);
            setLoading(false);
        }, 800);

        // 实际使用时替换为以下代码
        // routeService.getRoute(id)
        //   .then(data => {
        //     if (data) {
        //       setRoute(data);
        //     } else {
        //       setError('找不到指定路由');
        //     }
        //   })
        //   .catch(err => {
        //     console.error('加载路由失败:', err);
        //     setError('加载路由信息失败');
        //   })
        //   .finally(() => {
        //     setLoading(false);
        //   });
    }, [id]);

    // 返回路由列表
    const handleBack = () => {
        navigate('/routes');
    };

    // 查看文档
    const handleViewDocs = () => {
        message.info('查看路由文档功能正在开发中');
    };

    if (loading) {
        return (
            <Card loading bordered={false} />
        );
    }

    if (error || !route) {
        return (
            <div>
                <CustomPageHeader
                    onBack={handleBack}
                    title="路由测试"
                    subTitle="测试API路由功能"
                />
                <Card style={{ borderRadius: '8px', boxShadow: '0 2px 8px rgba(0,0,0,0.09)' }}>
                    <Alert
                        message="错误"
                        description={error || '无法加载路由信息'}
                        type="error"
                        showIcon
                    />
                    <div style={{ marginTop: 16 }}>
                        <Button
                            type="primary"
                            onClick={handleBack}
                            style={{ borderRadius: '6px' }}
                        >
                            返回路由列表
                        </Button>
                    </div>
                </Card>
            </div>
        );
    }

    return (
        <div className="test-route-page">
            <CustomPageHeader
                onBack={handleBack}
                title={`测试路由: ${route.name}`}
                subTitle={`${route.method} ${route.path}`}
                extra={[
                    <Button
                        key="docs"
                        icon={<BookOutlined />}
                        onClick={handleViewDocs}
                        style={{ borderRadius: '6px' }}
                    >
                        查看文档
                    </Button>
                ]}
            />

            <Alert
                message="测试环境提示"
                description="此测试工具直接连接到实际API端点。请谨慎使用，避免对生产数据造成影响。"
                type="warning"
                showIcon
                style={{ marginBottom: 16, borderRadius: '6px', animation: 'fadeIn 0.5s ease' }}
            />

            <Card
                bordered={false}
                style={{
                    borderRadius: '8px',
                    boxShadow: '0 2px 8px rgba(0,0,0,0.09)',
                    overflow: 'hidden',
                    animation: 'slideUp 0.5s ease'
                }}
            >
                <RouteTestTool routePath={route.path} routeMethod={route.method} />
            </Card>

            <style jsx global>{`
                .test-route-page {
                    animation: fadeIn 0.5s ease;
                }
                @keyframes fadeIn {
                    from {
                        opacity: 0;
                    }
                    to {
                        opacity: 1;
                    }
                }
                @keyframes slideUp {
                    from {
                        opacity: 0;
                        transform: translateY(20px);
                    }
                    to {
                        opacity: 1;
                        transform: translateY(0);
                    }
                }
            `}</style>
        </div>
    );
};

export default TestRoutePage;