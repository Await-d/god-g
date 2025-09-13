import React, { useEffect, useState } from 'react';
import { 
    Row, 
    Col, 
    Card, 
    Spin, 
    Alert, 
    Typography, 
    Space, 
    Button, 
    Tag, 
    Progress, 
    Statistic,
    Tabs,
    message
} from 'antd';
import { 
    ShieldOutlined, 
    WarningOutlined, 
    ClockCircleOutlined, 
    GlobalOutlined,
    BarChartOutlined,
    SettingOutlined,
    ReloadOutlined
} from '@ant-design/icons';
import securityService, { SecurityStatistics } from '@/services/securityService';
import StatCard from '@/components/Dashboard/StatCard';
import RateLimitManagement from '@/components/admin/security/RateLimitManagement';
import IpAccessControlManagement from '@/components/admin/security/IpAccessControlManagement';
import SecurityAnalytics from '@/components/admin/security/SecurityAnalytics';
import SecurityEventLog from '@/components/admin/security/SecurityEventLog';

const { Title, Text } = Typography;

const SecurityManagement: React.FC = () => {
    const [loading, setLoading] = useState<boolean>(true);
    const [statistics, setStatistics] = useState<SecurityStatistics | null>(null);
    const [error, setError] = useState<string | null>(null);
    const [refreshing, setRefreshing] = useState<boolean>(false);
    const [activeTab, setActiveTab] = useState<string>('overview');

    const fetchSecurityData = async () => {
        setLoading(true);
        setError(null);

        try {
            const statsData = await securityService.getSecurityStatistics('24h');
            if (statsData) {
                setStatistics(statsData);
            }
        } catch (err) {
            console.error('获取安全数据失败', err);
            setError('获取安全数据失败，请稍后重试');
            message.error('获取安全数据失败');
        } finally {
            setLoading(false);
        }
    };

    const handleRefresh = async () => {
        setRefreshing(true);
        try {
            await fetchSecurityData();
            message.success('数据已刷新');
        } catch (err) {
            message.error('刷新失败');
        } finally {
            setRefreshing(false);
        }
    };

    useEffect(() => {
        fetchSecurityData();
    }, []);

    const getThreatLevelColor = (score: number) => {
        if (score >= 80) return '#ff4d4f'; // Critical - Red
        if (score >= 60) return '#faad14'; // High - Orange
        if (score >= 40) return '#faad14'; // Medium - Yellow
        return '#52c41a'; // Low - Green
    };

    const getThreatLevelText = (score: number) => {
        if (score >= 80) return '严重';
        if (score >= 60) return '高';
        if (score >= 40) return '中';
        return '低';
    };

    const getSeverityColor = (severity: string) => {
        const colorMap: Record<string, string> = {
            critical: 'red',
            high: 'orange',
            medium: 'gold',
            low: 'green'
        };
        return colorMap[severity] || 'default';
    };

    const tabItems = [
        {
            key: 'overview',
            label: (
                <span>
                    <BarChartOutlined />
                    安全概览
                </span>
            ),
            children: (
                <div>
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

                    {/* 安全统计概览 */}
                    <Row gutter={[16, 16]} style={{ marginBottom: '24px' }}>
                        <Col xs={24} sm={12} md={6}>
                            <StatCard
                                title="总请求数"
                                value={statistics?.totalRequests || 0}
                                prefix={<GlobalOutlined />}
                                loading={loading}
                            />
                        </Col>
                        <Col xs={24} sm={12} md={6}>
                            <StatCard
                                title="阻止请求"
                                value={statistics?.blockedRequests || 0}
                                prefix={<ShieldOutlined />}
                                loading={loading}
                                valueStyle={{ color: '#ff4d4f' }}
                            />
                        </Col>
                        <Col xs={24} sm={12} md={6}>
                            <StatCard
                                title="频率限制违规"
                                value={statistics?.rateLimitViolations || 0}
                                prefix={<ClockCircleOutlined />}
                                loading={loading}
                                valueStyle={{ color: '#faad14' }}
                            />
                        </Col>
                        <Col xs={24} sm={12} md={6}>
                            <StatCard
                                title="IP访问违规"
                                value={statistics?.ipAccessViolations || 0}
                                prefix={<WarningOutlined />}
                                loading={loading}
                                valueStyle={{ color: '#faad14' }}
                            />
                        </Col>
                    </Row>

                    <Row gutter={[16, 16]}>
                        <Col xs={24} md={8}>
                            <Card
                                title="威胁等级"
                                loading={loading}
                                style={{
                                    borderRadius: '8px',
                                    boxShadow: '0 2px 8px rgba(0, 0, 0, 0.09)'
                                }}
                            >
                                <div style={{ textAlign: 'center' }}>
                                    <Progress
                                        type="circle"
                                        percent={statistics?.threatScore || 0}
                                        strokeColor={getThreatLevelColor(statistics?.threatScore || 0)}
                                        format={(percent) => (
                                            <div>
                                                <div style={{ fontSize: '24px', fontWeight: 'bold' }}>
                                                    {percent}
                                                </div>
                                                <div style={{ fontSize: '12px', color: '#666' }}>
                                                    {getThreatLevelText(percent || 0)}
                                                </div>
                                            </div>
                                        )}
                                    />
                                    <div style={{ marginTop: '16px' }}>
                                        <Text type="secondary">当前系统威胁等级</Text>
                                    </div>
                                </div>
                            </Card>
                        </Col>
                        <Col xs={24} md={16}>
                            <Card
                                title="主要威胁类型"
                                loading={loading}
                                style={{
                                    borderRadius: '8px',
                                    boxShadow: '0 2px 8px rgba(0, 0, 0, 0.09)'
                                }}
                            >
                                <Space direction="vertical" style={{ width: '100%' }}>
                                    {statistics?.topThreats?.map((threat, index) => (
                                        <div key={index} style={{ 
                                            display: 'flex', 
                                            justifyContent: 'space-between', 
                                            alignItems: 'center',
                                            padding: '8px 0',
                                            borderBottom: index < (statistics.topThreats.length - 1) ? '1px solid #f0f0f0' : 'none'
                                        }}>
                                            <div style={{ flex: 1 }}>
                                                <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                                                    <Text strong>{threat.type}</Text>
                                                    <Tag color={getSeverityColor(threat.severity)}>
                                                        {threat.severity}
                                                    </Tag>
                                                </div>
                                                <Text type="secondary" style={{ fontSize: '12px' }}>
                                                    {threat.description}
                                                </Text>
                                            </div>
                                            <Statistic 
                                                value={threat.count} 
                                                suffix="次"
                                                valueStyle={{ fontSize: '16px' }}
                                            />
                                        </div>
                                    )) || (
                                        <div style={{ textAlign: 'center', color: '#999' }}>
                                            暂无威胁数据
                                        </div>
                                    )}
                                </Space>
                            </Card>
                        </Col>
                    </Row>

                    {/* 安全趋势图表将在SecurityAnalytics组件中显示 */}
                    <Row style={{ marginTop: '16px' }}>
                        <Col span={24}>
                            <SecurityAnalytics />
                        </Col>
                    </Row>
                </div>
            )
        },
        {
            key: 'rate-limit',
            label: (
                <span>
                    <ClockCircleOutlined />
                    频率限制
                </span>
            ),
            children: <RateLimitManagement />
        },
        {
            key: 'ip-access',
            label: (
                <span>
                    <GlobalOutlined />
                    IP访问控制
                </span>
            ),
            children: <IpAccessControlManagement />
        },
        {
            key: 'events',
            label: (
                <span>
                    <WarningOutlined />
                    安全事件
                </span>
            ),
            children: <SecurityEventLog />
        }
    ];

    if (loading && !statistics) {
        return (
            <div style={{ 
                display: 'flex', 
                justifyContent: 'center', 
                alignItems: 'center', 
                height: '400px' 
            }}>
                <Spin size="large" />
            </div>
        );
    }

    return (
        <div style={{ padding: '24px' }}>
            <div style={{ 
                display: 'flex', 
                justifyContent: 'space-between', 
                alignItems: 'center', 
                marginBottom: '24px' 
            }}>
                <Title level={4} style={{ margin: 0 }}>
                    <ShieldOutlined style={{ marginRight: '8px' }} />
                    安全管理
                </Title>
                <Space>
                    <Button 
                        icon={<SettingOutlined />}
                        onClick={() => message.info('配置功能开发中')}
                    >
                        安全配置
                    </Button>
                    <Button 
                        icon={<ReloadOutlined />}
                        loading={refreshing}
                        onClick={handleRefresh}
                    >
                        刷新数据
                    </Button>
                </Space>
            </div>

            <Tabs
                activeKey={activeTab}
                onChange={setActiveTab}
                type="card"
                size="large"
                items={tabItems}
                style={{
                    background: '#fff',
                    borderRadius: '8px',
                    boxShadow: '0 2px 8px rgba(0, 0, 0, 0.09)'
                }}
            />
        </div>
    );
};

export default SecurityManagement;