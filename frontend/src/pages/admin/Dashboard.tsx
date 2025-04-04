import React, { useEffect, useState } from 'react';
import { Row, Col, Card, Spin, Table, Badge, Typography, Space, Alert } from 'antd';
import { ApiOutlined, FileOutlined, CloudOutlined, AlertOutlined } from '@ant-design/icons';
import dashboardService, { SystemOverview, RequestTrend, TopRoute, ResourceUsage } from '@/services/dashboardService';
import StatCard from '@/components/Dashboard/StatCard';
import OverviewChart from '@/components/Dashboard/OverviewChart';
import { formatBytes } from '@/utils/format';

const { Title } = Typography;

const Dashboard: React.FC = () => {
    const [loading, setLoading] = useState<boolean>(true);
    const [overview, setOverview] = useState<SystemOverview | null>(null);
    const [requestTrends, setRequestTrends] = useState<RequestTrend[]>([]);
    const [topRoutes, setTopRoutes] = useState<TopRoute[]>([]);
    const [resourceUsage, setResourceUsage] = useState<ResourceUsage[]>([]);
    const [selectedTimeRange, setSelectedTimeRange] = useState<string>('本周');
    const [error, setError] = useState<string | null>(null);

    const fetchDashboardData = async () => {
        setLoading(true);
        setError(null);

        try {
            // 获取系统概览数据
            const overviewData = await dashboardService.getSystemOverview();
            if (overviewData) {
                setOverview(overviewData);
            }

            // 获取请求趋势数据
            const timeRangeMap: Record<string, string> = {
                '今日': 'day',
                '本周': 'week',
                '本月': 'month',
                '全年': 'year',
            };
            const trendsData = await dashboardService.getRequestTrends(timeRangeMap[selectedTimeRange]);
            if (trendsData) {
                setRequestTrends(trendsData);
            }

            // 获取热门路由数据
            const routesData = await dashboardService.getTopRoutes();
            if (routesData) {
                setTopRoutes(routesData);
            }

            // 获取资源使用数据
            const resourceData = await dashboardService.getResourceUsage();
            if (resourceData) {
                setResourceUsage(resourceData);
            }
        } catch (err) {
            console.error('获取仪表盘数据失败', err);
            setError('获取仪表盘数据失败，请稍后重试');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchDashboardData();
    }, [selectedTimeRange]);

    const handleTimeRangeChange = (range: string) => {
        setSelectedTimeRange(range);
    };

    const topRoutesColumns = [
        {
            title: '路径',
            dataIndex: 'path',
            key: 'path',
            ellipsis: true,
        },
        {
            title: '方法',
            dataIndex: 'method',
            key: 'method',
            width: 90,
            render: (method: string) => {
                const colorMap: Record<string, string> = {
                    GET: 'green',
                    POST: 'blue',
                    PUT: 'orange',
                    DELETE: 'red',
                    PATCH: 'purple',
                };
                return <Badge color={colorMap[method] || 'default'} text={method} />;
            },
        },
        {
            title: '请求数',
            dataIndex: 'requests',
            key: 'requests',
            width: 100,
            sorter: (a: TopRoute, b: TopRoute) => a.requests - b.requests,
        },
        {
            title: '错误率',
            dataIndex: 'errorRate',
            key: 'errorRate',
            width: 100,
            render: (rate: number) => `${(rate * 100).toFixed(2)}%`,
            sorter: (a: TopRoute, b: TopRoute) => a.errorRate - b.errorRate,
        },
    ];

    if (loading && !overview) {
        return <Spin size="large" style={{ display: 'flex', justifyContent: 'center', margin: '100px 0' }} />;
    }

    return (
        <div style={{ padding: '24px' }}>
            <Title level={4} style={{ marginBottom: '24px' }}>系统概览</Title>

            {error && (
                <Alert
                    message="错误"
                    description={error}
                    type="error"
                    showIcon
                    style={{ marginBottom: '24px' }}
                    closable
                />
            )}

            <Row gutter={[16, 16]}>
                <Col xs={24} sm={12} md={6}>
                    <StatCard
                        title="总路由数"
                        value={overview?.totalRoutes || 0}
                        prefix={<ApiOutlined />}
                        loading={loading}
                    />
                </Col>
                <Col xs={24} sm={12} md={6}>
                    <StatCard
                        title="活跃路由"
                        value={overview?.activeRoutes || 0}
                        description="当前激活状态的路由数量"
                        prefix={<ApiOutlined />}
                        loading={loading}
                        trend={overview ? ((overview.activeRoutes / overview.totalRoutes) * 100) - 50 : undefined}
                    />
                </Col>
                <Col xs={24} sm={12} md={6}>
                    <StatCard
                        title="媒体文件"
                        value={overview?.totalMediaFiles || 0}
                        prefix={<FileOutlined />}
                        loading={loading}
                    />
                </Col>
                <Col xs={24} sm={12} md={6}>
                    <StatCard
                        title="存储使用"
                        value={overview?.storageUsed || 0}
                        formatter={(value) => formatBytes(value)}
                        suffix={`/ ${formatBytes(overview?.storageLimit || 0)}`}
                        prefix={<CloudOutlined />}
                        loading={loading}
                        trend={overview ? ((overview.storageUsed / overview.storageLimit) * 100) - 50 : undefined}
                    />
                </Col>
            </Row>

            <Row gutter={[16, 16]} style={{ marginTop: '16px' }}>
                <Col xs={24} md={12}>
                    <StatCard
                        title="总请求数"
                        value={overview?.totalRequests || 0}
                        loading={loading}
                    />
                </Col>
                <Col xs={24} md={12}>
                    <StatCard
                        title="今日请求"
                        value={overview?.requestsToday || 0}
                        suffix={<span style={{ fontSize: '14px', color: 'rgba(0,0,0,0.45)' }}>
                            {overview?.errorRatesToday ? ` (错误率: ${(overview.errorRatesToday * 100).toFixed(2)}%)` : ''}
                        </span>}
                        loading={loading}
                        prefix={<AlertOutlined style={{ color: overview?.errorRatesToday && overview.errorRatesToday > 0.1 ? '#f5222d' : undefined }} />}
                    />
                </Col>
            </Row>

            <Row gutter={[16, 16]} style={{ marginTop: '24px' }}>
                <Col xs={24} lg={16}>
                    <OverviewChart
                        title="请求趋势"
                        data={requestTrends}
                        loading={loading}
                        timeRanges={['今日', '本周', '本月', '全年']}
                        onTimeRangeChange={handleTimeRangeChange}
                        selectedTimeRange={selectedTimeRange}
                        height={320}
                    />
                </Col>
                <Col xs={24} lg={8}>
                    <Card title="热门路由" loading={loading}>
                        <Table
                            dataSource={topRoutes}
                            columns={topRoutesColumns}
                            rowKey="id"
                            size="small"
                            pagination={false}
                        />
                    </Card>
                </Col>
            </Row>

            <Row gutter={[16, 16]} style={{ marginTop: '16px' }}>
                <Col xs={24}>
                    <OverviewChart
                        title="资源使用"
                        data={
                            resourceUsage.flatMap(item => [
                                { date: item.date, value: item.cpu, category: 'CPU使用率' },
                                { date: item.date, value: item.memory, category: '内存使用率' },
                                { date: item.date, value: item.storage, category: '存储使用率' }
                            ])
                        }
                        loading={loading}
                        height={300}
                    />
                </Col>
            </Row>
        </div>
    );
};

export default Dashboard;