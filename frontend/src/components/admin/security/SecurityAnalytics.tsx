import React, { useEffect, useState } from 'react';
import { 
    Card, 
    Row, 
    Col, 
    Select, 
    Spin, 
    Empty, 
    message,
    Space,
    Typography,
    Tag,
    Button,
    Statistic
} from 'antd';
import { 
    ReloadOutlined,
    TrendingUpOutlined,
    WarningOutlined,
    ShieldOutlined
} from '@ant-design/icons';
import { Line, Column, Pie } from '@ant-design/charts';
import securityService, { SecurityTrend, ThreatInfo } from '@/services/securityService';

const { Option } = Select;
const { Title, Text } = Typography;

interface SecurityAnalyticsProps {}

const SecurityAnalytics: React.FC<SecurityAnalyticsProps> = () => {
    const [trends, setTrends] = useState<SecurityTrend[]>([]);
    const [threats, setThreats] = useState<ThreatInfo[]>([]);
    const [loading, setLoading] = useState<boolean>(false);
    const [timeRange, setTimeRange] = useState<'24h' | '7d' | '30d' | '90d'>('7d');

    const fetchAnalyticsData = async (range: '24h' | '7d' | '30d' | '90d' = timeRange) => {
        setLoading(true);
        try {
            // 获取安全趋势数据
            const trendsData = await securityService.getSecurityTrends(range);
            if (trendsData) {
                setTrends(trendsData);
            }

            // 获取威胁统计数据
            const statsData = await securityService.getSecurityStatistics(range);
            if (statsData?.topThreats) {
                setThreats(statsData.topThreats);
            }
        } catch (error) {
            console.error('获取安全分析数据失败', error);
            message.error('获取安全分析数据失败');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchAnalyticsData();
    }, [timeRange]);

    const handleTimeRangeChange = (value: '24h' | '7d' | '30d' | '90d') => {
        setTimeRange(value);
        fetchAnalyticsData(value);
    };

    const handleRefresh = () => {
        fetchAnalyticsData(timeRange);
    };

    // 安全趋势图表配置
    const trendChartData = trends.map(item => [
        { date: item.date, value: item.requests, type: '总请求' },
        { date: item.date, value: item.blocked, type: '阻止请求' },
        { date: item.date, value: item.violations, type: '违规次数' }
    ]).flat();

    const trendConfig = {
        data: trendChartData,
        xField: 'date',
        yField: 'value',
        seriesField: 'type',
        smooth: true,
        height: 300,
        color: ['#52c41a', '#ff4d4f', '#faad14'],
        xAxis: {
            type: 'time',
            tickCount: 7,
        },
        yAxis: {
            label: {
                formatter: (v: string) => `${Number(v).toLocaleString()}`
            }
        },
        legend: {
            position: 'top' as const,
        },
        tooltip: {
            formatter: (datum: any) => ({
                name: datum.type,
                value: `${datum.value.toLocaleString()} 次`
            })
        },
        point: {
            size: 3,
            shape: 'circle',
        },
    };

    // 阻止率柱状图数据
    const blockRateData = trends.map(item => ({
        date: item.date,
        rate: item.requests > 0 ? ((item.blocked / item.requests) * 100) : 0
    }));

    const blockRateConfig = {
        data: blockRateData,
        xField: 'date',
        yField: 'rate',
        height: 250,
        color: '#ff7875',
        columnWidthRatio: 0.6,
        xAxis: {
            type: 'time',
            tickCount: 7,
        },
        yAxis: {
            label: {
                formatter: (v: string) => `${Number(v).toFixed(1)}%`
            },
            max: Math.max(...blockRateData.map(d => d.rate)) * 1.2 || 10
        },
        tooltip: {
            formatter: (datum: any) => ({
                name: '阻止率',
                value: `${datum.rate.toFixed(2)}%`
            })
        },
        meta: {
            rate: {
                alias: '阻止率 (%)'
            }
        }
    };

    // 威胁类型饼图数据
    const threatPieData = threats.map(threat => ({
        type: threat.type,
        value: threat.count,
        severity: threat.severity
    }));

    const threatPieConfig = {
        data: threatPieData,
        angleField: 'value',
        colorField: 'type',
        height: 250,
        radius: 0.8,
        innerRadius: 0.4,
        label: {
            type: 'inner',
            offset: '-30%',
            content: ({ percent }: any) => `${(percent * 100).toFixed(0)}%`,
            style: {
                fontSize: 12,
                textAlign: 'center',
            },
        },
        legend: {
            position: 'bottom' as const,
            itemHeight: 20,
        },
        tooltip: {
            formatter: (datum: any) => ({
                name: datum.type,
                value: `${datum.value} 次`
            })
        },
        interactions: [
            { type: 'element-active' }
        ]
    };

    // 计算统计数据
    const totalRequests = trends.reduce((sum, item) => sum + item.requests, 0);
    const totalBlocked = trends.reduce((sum, item) => sum + item.blocked, 0);
    const totalViolations = trends.reduce((sum, item) => sum + item.violations, 0);
    const averageBlockRate = totalRequests > 0 ? (totalBlocked / totalRequests) * 100 : 0;

    const getSeverityColor = (severity: string) => {
        const colorMap: Record<string, string> = {
            critical: '#ff4d4f',
            high: '#ff7a45',
            medium: '#faad14',
            low: '#52c41a'
        };
        return colorMap[severity] || '#d9d9d9';
    };

    const getSeverityText = (severity: string) => {
        const textMap: Record<string, string> = {
            critical: '严重',
            high: '高',
            medium: '中',
            low: '低'
        };
        return textMap[severity] || severity;
    };

    return (
        <div>
            <Card
                title={
                    <Space>
                        <TrendingUpOutlined />
                        <span>安全分析</span>
                    </Space>
                }
                extra={
                    <Space>
                        <Select
                            value={timeRange}
                            onChange={handleTimeRangeChange}
                            style={{ width: 100 }}
                        >
                            <Option value="24h">24小时</Option>
                            <Option value="7d">7天</Option>
                            <Option value="30d">30天</Option>
                            <Option value="90d">90天</Option>
                        </Select>
                        <Button 
                            icon={<ReloadOutlined />}
                            onClick={handleRefresh}
                            loading={loading}
                        >
                            刷新
                        </Button>
                    </Space>
                }
                style={{
                    borderRadius: '8px',
                    boxShadow: '0 2px 8px rgba(0, 0, 0, 0.09)'
                }}
            >
                {loading ? (
                    <div style={{ 
                        display: 'flex', 
                        justifyContent: 'center', 
                        alignItems: 'center', 
                        height: '300px' 
                    }}>
                        <Spin size="large" />
                    </div>
                ) : (
                    <>
                        {/* 统计概览 */}
                        <Row gutter={[16, 16]} style={{ marginBottom: '24px' }}>
                            <Col xs={24} sm={6}>
                                <Statistic
                                    title="总请求数"
                                    value={totalRequests}
                                    prefix={<ShieldOutlined />}
                                    valueStyle={{ color: '#1890ff' }}
                                />
                            </Col>
                            <Col xs={24} sm={6}>
                                <Statistic
                                    title="阻止请求"
                                    value={totalBlocked}
                                    prefix={<WarningOutlined />}
                                    valueStyle={{ color: '#ff4d4f' }}
                                />
                            </Col>
                            <Col xs={24} sm={6}>
                                <Statistic
                                    title="违规次数"
                                    value={totalViolations}
                                    valueStyle={{ color: '#faad14' }}
                                />
                            </Col>
                            <Col xs={24} sm={6}>
                                <Statistic
                                    title="平均阻止率"
                                    value={averageBlockRate}
                                    precision={2}
                                    suffix="%"
                                    valueStyle={{ 
                                        color: averageBlockRate > 10 ? '#ff4d4f' : '#52c41a' 
                                    }}
                                />
                            </Col>
                        </Row>

                        {/* 图表区域 */}
                        <Row gutter={[16, 16]}>
                            <Col xs={24} lg={16}>
                                <Card 
                                    title="安全趋势" 
                                    size="small"
                                    style={{ height: '380px' }}
                                >
                                    {trendChartData.length > 0 ? (
                                        <Line {...trendConfig} />
                                    ) : (
                                        <Empty 
                                            description="暂无趋势数据"
                                            style={{ marginTop: '100px' }}
                                        />
                                    )}
                                </Card>
                            </Col>
                            <Col xs={24} lg={8}>
                                <Card 
                                    title="威胁类型分布" 
                                    size="small"
                                    style={{ height: '380px' }}
                                >
                                    {threatPieData.length > 0 ? (
                                        <Pie {...threatPieConfig} />
                                    ) : (
                                        <Empty 
                                            description="暂无威胁数据"
                                            style={{ marginTop: '80px' }}
                                        />
                                    )}
                                </Card>
                            </Col>
                        </Row>

                        <Row gutter={[16, 16]} style={{ marginTop: '16px' }}>
                            <Col xs={24} lg={12}>
                                <Card 
                                    title="阻止率趋势" 
                                    size="small"
                                    style={{ height: '330px' }}
                                >
                                    {blockRateData.length > 0 ? (
                                        <Column {...blockRateConfig} />
                                    ) : (
                                        <Empty 
                                            description="暂无阻止率数据"
                                            style={{ marginTop: '80px' }}
                                        />
                                    )}
                                </Card>
                            </Col>
                            <Col xs={24} lg={12}>
                                <Card 
                                    title="威胁详情" 
                                    size="small"
                                    style={{ height: '330px', overflow: 'auto' }}
                                >
                                    {threats.length > 0 ? (
                                        <Space direction="vertical" style={{ width: '100%' }}>
                                            {threats.map((threat, index) => (
                                                <div 
                                                    key={index}
                                                    style={{
                                                        padding: '12px',
                                                        border: '1px solid #f0f0f0',
                                                        borderRadius: '6px',
                                                        background: '#fafafa'
                                                    }}
                                                >
                                                    <div style={{ 
                                                        display: 'flex', 
                                                        justifyContent: 'space-between',
                                                        alignItems: 'center',
                                                        marginBottom: '4px'
                                                    }}>
                                                        <Text strong style={{ fontSize: '14px' }}>
                                                            {threat.type}
                                                        </Text>
                                                        <Tag color={getSeverityColor(threat.severity)}>
                                                            {getSeverityText(threat.severity)}
                                                        </Tag>
                                                    </div>
                                                    <div style={{ 
                                                        display: 'flex', 
                                                        justifyContent: 'space-between',
                                                        alignItems: 'center'
                                                    }}>
                                                        <Text type="secondary" style={{ fontSize: '12px' }}>
                                                            {threat.description}
                                                        </Text>
                                                        <Text strong style={{ color: '#ff4d4f' }}>
                                                            {threat.count} 次
                                                        </Text>
                                                    </div>
                                                </div>
                                            ))}
                                        </Space>
                                    ) : (
                                        <Empty 
                                            description="暂无威胁详情"
                                            style={{ marginTop: '80px' }}
                                        />
                                    )}
                                </Card>
                            </Col>
                        </Row>
                    </>
                )}
            </Card>
        </div>
    );
};

export default SecurityAnalytics;