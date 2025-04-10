/*
 * @Author: Await
 * @Date: 2025-04-10 20:48:36
 * @LastEditors: Await
 * @LastEditTime: 2025-04-10 20:50:29
 * @Description: 请填写简介
 */
import React, { useState, useEffect } from 'react';
import { Card, Alert, Button, Space, message, Typography, Row, Col, Spin } from 'antd';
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

        const fetchRouteData = async () => {
            try {
                setLoading(true);
                const routeData = await routeService.getRoute(id);

                if (routeData) {
                    setRoute(routeData);
                } else {
                    setError('找不到指定路由');
                }
            } catch (err) {
                console.error('加载路由失败:', err);
                setError('加载路由信息失败');
            } finally {
                setLoading(false);
            }
        };

        fetchRouteData();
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
            <div className="loading-container" style={{ padding: '40px', textAlign: 'center' }}>
                <Spin size="large" tip="加载路由信息..." />
            </div>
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

    // 执行测试
    const handleExecuteTest = async (headers: any, queryParams: any, body: any) => {
        try {
            message.loading('执行测试请求...', 1);

            const result = await routeService.testRoute(route.id, {
                headers,
                params: queryParams,
                body
            });

            if (result) {
                message.success('测试成功');
                return result;
            } else {
                throw new Error('测试失败');
            }
        } catch (error) {
            console.error('测试失败:', error);
            message.error('测试失败');
            return null;
        }
    };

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
                <RouteTestTool
                    routePath={route.path}
                    routeMethod={route.method}
                    onExecute={handleExecuteTest}
                />
            </Card>

            <style>
                {`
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
                `}
            </style>
        </div>
    );
};

export default TestRoutePage;