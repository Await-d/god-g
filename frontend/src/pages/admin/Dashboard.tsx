import React, { useEffect, useState } from 'react';
import { Row, Col, Card, Spin, Table, Badge, Typography, Space, Alert, Tag, Progress, Statistic } from 'antd';
import { ApiOutlined, FileOutlined, CloudOutlined, AlertOutlined, TeamOutlined, ClockCircleOutlined, CrownOutlined, GiftOutlined, TrophyOutlined, DollarCircleOutlined, KeyOutlined, CheckCircleOutlined } from '@ant-design/icons';
import dashboardService, { SystemOverview, RequestTrend, TopRoute, ResourceUsage, SystemStatus } from '@/services/dashboardService';
import StatCard from '@/components/Dashboard/StatCard';
import OverviewChart from '@/components/Dashboard/OverviewChart';
import { formatBytes } from '@/utils/format';
import vipConfigService, { VipAnalytics } from '@/services/vipConfigService';
import { GitAuthTest } from '@/components/admin';
import GitCredentialService from '@/services/gitCredentialService';
import type { GitCredentialStatistics } from '@/types/git';

const { Title, Text } = Typography;

const Dashboard: React.FC = () => {
    const [loading, setLoading] = useState<boolean>(true);
    const [overview, setOverview] = useState<SystemOverview | null>(null);
    const [systemStatus, setSystemStatus] = useState<SystemStatus | null>(null);
    const [requestTrends, setRequestTrends] = useState<RequestTrend[]>([]);
    const [topRoutes, setTopRoutes] = useState<TopRoute[]>([]);
    const [resourceUsage, setResourceUsage] = useState<ResourceUsage[]>([]);
    const [selectedTimeRange, setSelectedTimeRange] = useState<string>('本周');
    const [error, setError] = useState<string | null>(null);
    
    // VIP相关状态
    const [vipAnalytics, setVipAnalytics] = useState<VipAnalytics | null>(null);
    const [vipLoading, setVipLoading] = useState<boolean>(false);

    // Git凭据相关状态
    const [gitStats, setGitStats] = useState<GitCredentialStatistics | null>(null);
    const [gitLoading, setGitLoading] = useState<boolean>(false);

    const fetchDashboardData = async () => {
        setLoading(true);
        setError(null);

        try {
            // 获取系统概览数据
            const overviewData = await dashboardService.getSystemOverview();
            if (overviewData) {
                setOverview(overviewData);
            }

            // 获取系统状态
            const statusData = await dashboardService.getSystemStatus();
            if (statusData) {
                setSystemStatus(statusData);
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
            const routesData = await dashboardService.getTopRoutes(5);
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

    // 获取VIP分析数据
    const fetchVipAnalytics = async () => {
        setVipLoading(true);
        try {
            const data = await vipConfigService.getVipAnalytics();
            setVipAnalytics(data);
        } catch (err) {
            console.error('获取VIP分析数据失败', err);
        } finally {
            setVipLoading(false);
        }
    };

    // 获取Git凭据统计数据
    const fetchGitStatistics = async () => {
        setGitLoading(true);
        try {
            const data = await GitCredentialService.getStatistics();
            setGitStats(data);
        } catch (err) {
            console.error('获取Git凭据统计数据失败', err);
        } finally {
            setGitLoading(false);
        }
    };

    useEffect(() => {
        fetchDashboardData();
        fetchVipAnalytics();
        fetchGitStatistics();
    }, [selectedTimeRange]);

    const handleTimeRangeChange = (range: string) => {
        setSelectedTimeRange(range);
    };

    const getStatusColor = (status: string) => {
        switch (status) {
            case 'normal':
                return 'success';
            case 'warning':
                return 'warning';
            case 'error':
                return 'error';
            default:
                return 'default';
        }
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
                        title="在线用户"
                        value={systemStatus?.onlineUsers || 0}
                        prefix={<TeamOutlined />}
                        loading={loading}
                    />
                </Col>
            </Row>

            <Row gutter={[16, 16]} style={{ marginTop: '16px' }}>
                <Col xs={24} md={12}>
                    <StatCard
                        title="总请求数"
                        value={overview?.totalRequests || 0}
                        loading={loading}
                        prefix={<ApiOutlined />}
                    />
                </Col>
                <Col xs={24} md={12}>
                    <StatCard
                        title="今日请求"
                        value={overview?.requestsToday || 0}
                        suffix={
                            <span style={{ fontSize: '14px', color: 'rgba(0,0,0,0.45)' }}>
                                {overview?.errorRatesToday ? ` (错误率: ${(overview.errorRatesToday * 100).toFixed(2)}%)` : ''}
                            </span>
                        }
                        loading={loading}
                        prefix={<AlertOutlined style={{
                            color: overview?.errorRatesToday && overview.errorRatesToday > 0.1 ? '#f5222d' : undefined
                        }} />}
                    />
                </Col>
            </Row>

            {/* VIP权益分析卡片 */}
            <Row gutter={[16, 16]} style={{ marginTop: '16px' }}>
                <Col span={24}>
                    <Card
                        title={
                            <Space>
                                <CrownOutlined style={{ color: '#faad14' }} />
                                VIP权益分析概览
                            </Space>
                        }
                        loading={vipLoading}
                        style={{
                            borderRadius: '8px',
                            boxShadow: '0 2px 8px rgba(0, 0, 0, 0.09)'
                        }}
                    >
                        {vipAnalytics ? (
                            <Row gutter={[16, 16]}>
                                <Col xs={12} sm={6}>
                                    <Statistic
                                        title="VIP用户总数"
                                        value={vipAnalytics.totalVipUsers}
                                        prefix={<TeamOutlined />}
                                        valueStyle={{ color: '#1890ff' }}
                                    />
                                </Col>
                                <Col xs={12} sm={6}>
                                    <Statistic
                                        title="活跃VIP用户"
                                        value={vipAnalytics.activeVipUsers}
                                        prefix={<CrownOutlined />}
                                        valueStyle={{ color: '#52c41a' }}
                                        suffix={
                                            <span style={{ fontSize: '14px', color: 'rgba(0,0,0,0.45)' }}>
                                                /{vipAnalytics.totalVipUsers}
                                            </span>
                                        }
                                    />
                                </Col>
                                <Col xs={12} sm={6}>
                                    <Statistic
                                        title="转化率"
                                        value={vipAnalytics.conversionRate}
                                        precision={2}
                                        suffix="%"
                                        prefix={<TrophyOutlined />}
                                        valueStyle={{ 
                                            color: vipAnalytics.conversionRate > 10 ? '#52c41a' : 
                                                   vipAnalytics.conversionRate > 5 ? '#faad14' : '#ff4d4f' 
                                        }}
                                    />
                                </Col>
                                <Col xs={12} sm={6}>
                                    <Statistic
                                        title="总收入"
                                        value={vipAnalytics.totalRevenue}
                                        precision={2}
                                        prefix="¥"
                                        valueStyle={{ color: '#cf1322' }}
                                    />
                                </Col>
                            </Row>
                        ) : (
                            <div style={{ textAlign: 'center', padding: '20px 0' }}>
                                <Spin />
                                <div style={{ marginTop: 8 }}>加载VIP数据中...</div>
                            </div>
                        )}
                    </Card>
                </Col>
            </Row>

            {/* Git凭据统计卡片 */}
            <Row gutter={[16, 16]} style={{ marginTop: '16px' }}>
                <Col span={24}>
                    <Card
                        title={
                            <Space>
                                <KeyOutlined style={{ color: '#1890ff' }} />
                                Git凭据管理概览
                            </Space>
                        }
                        loading={gitLoading}
                        style={{
                            borderRadius: '8px',
                            boxShadow: '0 2px 8px rgba(0, 0, 0, 0.09)'
                        }}
                    >
                        {gitStats ? (
                            <Row gutter={[16, 16]}>
                                <Col xs={12} sm={6}>
                                    <Statistic
                                        title="总凭据数"
                                        value={gitStats.totalCount}
                                        prefix={<KeyOutlined />}
                                        valueStyle={{ color: '#1890ff' }}
                                    />
                                </Col>
                                <Col xs={12} sm={6}>
                                    <Statistic
                                        title="活跃凭据"
                                        value={gitStats.activeCount}
                                        prefix={<CheckCircleOutlined />}
                                        valueStyle={{ color: '#52c41a' }}
                                        suffix={
                                            <span style={{ fontSize: '14px', color: 'rgba(0,0,0,0.45)' }}>
                                                /{gitStats.totalCount}
                                            </span>
                                        }
                                    />
                                </Col>
                                <Col xs={12} sm={6}>
                                    <Statistic
                                        title="即将过期"
                                        value={gitStats.expiringSoonCount}
                                        prefix={<ClockCircleOutlined />}
                                        valueStyle={{
                                            color: gitStats.expiringSoonCount > 0 ? '#faad14' : '#52c41a'
                                        }}
                                    />
                                </Col>
                                <Col xs={12} sm={6}>
                                    <Statistic
                                        title="已过期"
                                        value={gitStats.expiredCount}
                                        prefix={<AlertOutlined />}
                                        valueStyle={{
                                            color: gitStats.expiredCount > 0 ? '#ff4d4f' : '#52c41a'
                                        }}
                                    />
                                </Col>
                            </Row>
                        ) : (
                            <div style={{ textAlign: 'center', padding: '20px 0' }}>
                                <Spin />
                                <div style={{ marginTop: 8 }}>加载Git凭据数据中...</div>
                            </div>
                        )}
                    </Card>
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
                    <Card
                        title="系统状态"
                        loading={loading}
                        style={{
                            height: '100%',
                            borderRadius: '8px',
                            boxShadow: '0 2px 8px rgba(0, 0, 0, 0.09)'
                        }}
                    >
                        {systemStatus && (
                            <Space direction="vertical" style={{ width: '100%' }}>
                                <div>
                                    <Text type="secondary">CPU 使用率</Text>
                                    <Progress
                                        percent={systemStatus.cpuUsage}
                                        status={systemStatus.cpuUsage > 80 ? "exception" : "normal"}
                                        strokeColor={
                                            systemStatus.cpuUsage > 80 ? "#ff4d4f" :
                                                systemStatus.cpuUsage > 60 ? "#faad14" : "#52c41a"
                                        }
                                    />
                                </div>
                                <div>
                                    <Text type="secondary">内存使用率</Text>
                                    <Progress
                                        percent={systemStatus.memoryUsage}
                                        status={systemStatus.memoryUsage > 80 ? "exception" : "normal"}
                                        strokeColor={
                                            systemStatus.memoryUsage > 80 ? "#ff4d4f" :
                                                systemStatus.memoryUsage > 60 ? "#faad14" : "#52c41a"
                                        }
                                    />
                                </div>
                                <div>
                                    <Text type="secondary">磁盘使用率</Text>
                                    <Progress
                                        percent={systemStatus.diskUsage}
                                        status={systemStatus.diskUsage > 90 ? "exception" : "normal"}
                                        strokeColor={
                                            systemStatus.diskUsage > 90 ? "#ff4d4f" :
                                                systemStatus.diskUsage > 70 ? "#faad14" : "#52c41a"
                                        }
                                    />
                                </div>
                                <div style={{ marginTop: '8px' }}>
                                    <Text type="secondary">服务状态</Text>
                                    <div style={{ marginTop: '8px' }}>
                                        {systemStatus.services.map((service, index) => (
                                            <Tag
                                                key={index}
                                                color={getStatusColor(service.status)}
                                                style={{ margin: '0 8px 8px 0' }}
                                            >
                                                {service.name}
                                            </Tag>
                                        ))}
                                    </div>
                                </div>
                            </Space>
                        )}
                    </Card>
                </Col>
            </Row>

            <Row gutter={[16, 16]} style={{ marginTop: '16px' }}>
                <Col xs={24} lg={8}>
                    <Card
                        title="热门路由"
                        loading={loading}
                        style={{
                            borderRadius: '8px',
                            boxShadow: '0 2px 8px rgba(0, 0, 0, 0.09)'
                        }}
                    >
                        <Table
                            dataSource={topRoutes}
                            columns={topRoutesColumns}
                            rowKey="id"
                            size="small"
                            pagination={false}
                        />
                    </Card>
                </Col>
                <Col xs={24} lg={8}>
                    <Card
                        title={
                            <Space>
                                <GiftOutlined />
                                VIP权益使用排行
                            </Space>
                        }
                        loading={vipLoading}
                        style={{
                            borderRadius: '8px',
                            boxShadow: '0 2px 8px rgba(0, 0, 0, 0.09)'
                        }}
                    >
                        {vipAnalytics?.benefitUsageStatistics ? (
                            <div>
                                {vipAnalytics.benefitUsageStatistics
                                    .sort((a, b) => b.totalUsage - a.totalUsage)
                                    .slice(0, 5)
                                    .map((benefit, index) => (
                                        <div key={benefit.benefitType} style={{ 
                                            marginBottom: 12, 
                                            padding: '8px 0',
                                            borderBottom: index < 4 ? '1px solid #f0f0f0' : 'none'
                                        }}>
                                            <div style={{ 
                                                display: 'flex', 
                                                justifyContent: 'space-between', 
                                                alignItems: 'center',
                                                marginBottom: 4
                                            }}>
                                                <div>
                                                    <Badge 
                                                        count={benefit.popularityRank} 
                                                        showZero 
                                                        color={benefit.popularityRank <= 3 ? 'gold' : 'blue'} 
                                                        size="small"
                                                    />
                                                    <Text style={{ marginLeft: 8, fontSize: '13px' }}>
                                                        {vipConfigService.getBenefitTypeText(benefit.benefitType)}
                                                    </Text>
                                                </div>
                                                <Text strong style={{ fontSize: '13px' }}>
                                                    {benefit.totalUsage.toLocaleString()}
                                                </Text>
                                            </div>
                                            <Progress
                                                percent={benefit.averageUsageRate}
                                                size="small"
                                                showInfo={false}
                                                strokeColor={{
                                                    '0%': '#108ee9',
                                                    '100%': '#87d068',
                                                }}
                                            />
                                            <div style={{ 
                                                display: 'flex', 
                                                justifyContent: 'space-between', 
                                                alignItems: 'center',
                                                fontSize: '12px',
                                                color: 'rgba(0,0,0,0.45)'
                                            }}>
                                                <span>{benefit.usersCount} 用户使用</span>
                                                <span>使用率 {benefit.averageUsageRate.toFixed(1)}%</span>
                                            </div>
                                        </div>
                                    ))}
                            </div>
                        ) : (
                            <div style={{ textAlign: 'center', padding: '20px 0' }}>
                                <Spin />
                                <div style={{ marginTop: 8 }}>加载权益数据中...</div>
                            </div>
                        )}
                    </Card>
                </Col>
                <Col xs={24} lg={8}>
                    <Card
                        title="资源使用趋势"
                        loading={loading}
                        style={{
                            borderRadius: '8px',
                            boxShadow: '0 2px 8px rgba(0, 0, 0, 0.09)'
                        }}
                    >
                        <OverviewChart
                            data={
                                resourceUsage.flatMap(item => [
                                    { date: item.date, value: item.cpu, category: 'CPU使用率' },
                                    { date: item.date, value: item.memory, category: '内存使用率' },
                                    { date: item.date, value: item.storage, category: '存储使用率' }
                                ])
                            }
                            title=""
                            loading={loading}
                            height={280}
                        />
                    </Card>
                </Col>
            </Row>
        </div>
    );
};

export default Dashboard;