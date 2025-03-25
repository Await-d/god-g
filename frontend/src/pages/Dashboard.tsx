import React, { useState, useEffect } from 'react';
import { Row, Col, Card, Statistic, Typography, Table, Spin, Alert } from 'antd';
import {
    ApiOutlined,
    PictureOutlined,
    UserOutlined,
    LineChartOutlined
} from '@ant-design/icons';
import dashboardService, { DashboardStats, PopularRoute } from '../services/dashboardService';

const { Title } = Typography;

const Dashboard: React.FC = () => {
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);
    const [stats, setStats] = useState<DashboardStats | null>(null);
    const [popularRoutes, setPopularRoutes] = useState<PopularRoute[]>([]);

    // 加载数据
    useEffect(() => {
        const fetchData = async () => {
            setLoading(true);
            setError(null);
            try {
                // 并行获取统计数据和热门路由
                const [statsData, routesData] = await Promise.all([
                    dashboardService.getStats(),
                    dashboardService.getPopularRoutes(5)
                ]);

                if (statsData) {
                    setStats(statsData);
                } else {
                    setError('获取统计数据失败');
                }

                if (routesData) {
                    setPopularRoutes(routesData);
                } else {
                    setError('获取热门路由数据失败');
                }
            } catch (err) {
                console.error('仪表盘数据加载失败', err);
                setError('仪表盘数据加载失败，请刷新重试');
            } finally {
                setLoading(false);
            }
        };

        fetchData();
    }, []);

    const columns = [
        {
            title: '路由名称',
            dataIndex: 'name',
            key: 'name',
        },
        {
            title: '路径',
            dataIndex: 'path',
            key: 'path',
        },
        {
            title: '方法',
            dataIndex: 'method',
            key: 'method',
        },
        {
            title: '访问次数',
            dataIndex: 'hits',
            key: 'hits',
        },
    ];

    if (loading) {
        return <Spin tip="加载中..." size="large" style={{ display: 'flex', justifyContent: 'center', margin: '100px 0' }} />;
    }

    if (error) {
        return <Alert message="错误" description={error} type="error" showIcon />;
    }

    return (
        <div>
            <Title level={2}>控制台</Title>
            <Row gutter={16}>
                <Col span={6}>
                    <Card>
                        <Statistic
                            title="动态路由总数"
                            value={stats?.routeCount || 0}
                            prefix={<ApiOutlined />}
                        />
                    </Card>
                </Col>
                <Col span={6}>
                    <Card>
                        <Statistic
                            title="媒体资源总数"
                            value={stats?.mediaCount || 0}
                            prefix={<PictureOutlined />}
                        />
                    </Card>
                </Col>
                <Col span={6}>
                    <Card>
                        <Statistic
                            title="活跃API令牌"
                            value={stats?.activeTokenCount || 0}
                            prefix={<UserOutlined />}
                        />
                    </Card>
                </Col>
                <Col span={6}>
                    <Card>
                        <Statistic
                            title="本周API调用"
                            value={stats?.weeklyApiCalls || 0}
                            prefix={<LineChartOutlined />}
                        />
                    </Card>
                </Col>
            </Row>

            <div style={{ marginTop: 20 }}>
                <Title level={4}>热门API路由</Title>
                <Table
                    dataSource={popularRoutes}
                    columns={columns}
                    rowKey="id"
                    pagination={false}
                />
            </div>
        </div>
    );
};

export default Dashboard;