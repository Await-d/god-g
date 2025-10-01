import React, { useState, useEffect } from 'react';
import {
    Card,
    Row,
    Col,
    Select,
    DatePicker,
    Button,
    Space,
    Typography,
    Statistic,
    Table,
    Tag,
    Empty,
    Spin,
    Alert,
    Radio,
    Tooltip,
    Progress,
    Divider
} from 'antd';
import type { ColumnsType } from 'antd/es/table';
import {
    LineChartOutlined,
    BarChartOutlined,
    PieChartOutlined,
    ReloadOutlined,
    DownloadOutlined,
    InfoCircleOutlined,
    TrendingUpOutlined,
    UserOutlined,
    GlobalOutlined,
    ClockCircleOutlined
} from '@ant-design/icons';
import { Line, Column, Pie, Area } from '@ant-design/charts';
import dayjs, { Dayjs } from 'dayjs';
import freeRouteService, { FreeRouteQuota, FreeRouteAnalytics } from '../../services/freeRouteService';

const { Title, Text } = Typography;
const { RangePicker } = DatePicker;
const { Option } = Select;

interface FreeRouteAnalyticsProps {
    freeRoutes?: FreeRouteQuota[];
    onRouteChange?: (routeId: string) => void;
    initialRouteId?: string;
}

interface ChartType {
    key: string;
    label: string;
    icon: React.ReactNode;
}

const chartTypes: ChartType[] = [
    { key: 'line', label: '趋势图', icon: <LineChartOutlined /> },
    { key: 'area', label: '面积图', icon: <TrendingUpOutlined /> },
    { key: 'column', label: '柱状图', icon: <BarChartOutlined /> },
];

const FreeRouteAnalytics: React.FC<FreeRouteAnalyticsProps> = ({
    freeRoutes = [],
    onRouteChange,
    initialRouteId
}) => {
    const [selectedRouteId, setSelectedRouteId] = useState<string>(initialRouteId || '');
    const [dateRange, setDateRange] = useState<[Dayjs, Dayjs]>([
        dayjs().subtract(7, 'day'),
        dayjs()
    ]);
    const [analyticsData, setAnalyticsData] = useState<FreeRouteAnalytics | null>(null);
    const [loading, setLoading] = useState(false);
    const [chartType, setChartType] = useState<string>('line');
    const [refreshing, setRefreshing] = useState(false);

    // 加载分析数据
    const loadAnalyticsData = async () => {
        if (!selectedRouteId) return;

        setLoading(true);
        try {
            const [startTime, endTime] = dateRange;
            const data = await freeRouteService.getFreeRouteAnalytics(
                selectedRouteId,
                startTime.toISOString(),
                endTime.toISOString()
            );
            setAnalyticsData(data);
        } catch (error) {
            console.error('加载分析数据失败', error);
            setAnalyticsData(null);
        } finally {
            setLoading(false);
        }
    };

    // 刷新数据
    const handleRefresh = async () => {
        setRefreshing(true);
        await loadAnalyticsData();
        setRefreshing(false);
    };

    // 路由变化处理
    const handleRouteChange = (routeId: string) => {
        setSelectedRouteId(routeId);
        onRouteChange?.(routeId);
    };

    // 日期范围变化处理
    const handleDateRangeChange = (dates: any) => {
        if (dates && dates.length === 2) {
            setDateRange([dates[0], dates[1]]);
        }
    };

    // 初始加载
    useEffect(() => {
        if (selectedRouteId) {
            loadAnalyticsData();
        }
    }, [selectedRouteId, dateRange]);

    // 如果没有提供路由且有路由数据，自动选择第一个
    useEffect(() => {
        if (!selectedRouteId && freeRoutes.length > 0) {
            setSelectedRouteId(freeRoutes[0].routeId);
        }
    }, [freeRoutes, selectedRouteId]);

    // 获取选中的路由信息
    const selectedRoute = freeRoutes.find(route => route.routeId === selectedRouteId);

    // 时间序列图表数据处理
    const getTimeSeriesData = () => {
        if (!analyticsData) return [];
        
        return analyticsData.timeSeriesData.map(item => ({
            date: dayjs(item.timestamp).format('MM-DD HH:mm'),
            requests: item.requestCount,
            uniqueIPs: item.uniqueIpCount,
            responseTime: item.averageResponseTime,
            errors: item.errorCount,
            category: '请求量'
        }));
    };

    // 状态码分布数据
    const getStatusCodeData = () => {
        if (!analyticsData) return [];
        
        return analyticsData.statusCodeStats.map(item => ({
            type: `${item.statusCode} (${item.statusCodeName})`,
            value: item.count,
            percentage: item.percentage
        }));
    };

    // Top IP 表格列定义
    const ipStatsColumns: ColumnsType<any> = [
        {
            title: 'IP地址',
            dataIndex: 'ipAddress',
            key: 'ipAddress',
            render: (ip: string) => (
                <Text code>{ip}</Text>
            ),
        },
        {
            title: '请求次数',
            dataIndex: 'requestCount',
            key: 'requestCount',
            sorter: (a, b) => a.requestCount - b.requestCount,
            render: (count: number) => count.toLocaleString(),
        },
        {
            title: '错误次数',
            dataIndex: 'errorCount',
            key: 'errorCount',
            sorter: (a, b) => a.errorCount - b.errorCount,
            render: (count: number) => (
                <Text type={count > 0 ? 'danger' : 'secondary'}>
                    {count.toLocaleString()}
                </Text>
            ),
        },
        {
            title: '使用占比',
            dataIndex: 'percentage',
            key: 'percentage',
            render: (percentage: number) => (
                <Progress 
                    percent={percentage} 
                    size="small" 
                    format={(percent) => `${percent?.toFixed(1)}%`}
                />
            ),
        },
        {
            title: '最后访问',
            dataIndex: 'lastAccessTime',
            key: 'lastAccessTime',
            render: (time: string) => dayjs(time).format('MM-DD HH:mm'),
        },
    ];

    // 用户代理统计表格列
    const userAgentColumns: ColumnsType<any> = [
        {
            title: '用户代理',
            dataIndex: 'userAgent',
            key: 'userAgent',
            ellipsis: true,
            render: (ua: string) => (
                <Tooltip title={ua}>
                    <Text ellipsis style={{ maxWidth: 200 }}>
                        {ua}
                    </Text>
                </Tooltip>
            ),
        },
        {
            title: '浏览器',
            dataIndex: 'browserName',
            key: 'browserName',
            render: (browser: string) => browser || '-',
        },
        {
            title: '操作系统',
            dataIndex: 'operatingSystem',
            key: 'operatingSystem',
            render: (os: string) => os || '-',
        },
        {
            title: '访问次数',
            dataIndex: 'count',
            key: 'count',
            sorter: (a, b) => a.count - b.count,
            render: (count: number) => count.toLocaleString(),
        },
        {
            title: '占比',
            dataIndex: 'percentage',
            key: 'percentage',
            render: (percentage: number) => `${percentage.toFixed(1)}%`,
        },
    ];

    // 渲染图表
    const renderChart = () => {
        const data = getTimeSeriesData();
        if (data.length === 0) return <Empty description="暂无数据" />;

        const baseConfig = {
            data: data,
            height: 300,
            xField: 'date',
            yField: 'requests',
            smooth: true,
            animation: {
                appear: {
                    animation: 'path-in',
                    duration: 1000,
                },
            },
        };

        switch (chartType) {
            case 'area':
                return <Area {...baseConfig} />;
            case 'column':
                return <Column {...baseConfig} />;
            default:
                return <Line {...baseConfig} />;
        }
    };

    if (freeRoutes.length === 0) {
        return (
            <Card>
                <Empty 
                    description="暂无免费路由配置" 
                    image={Empty.PRESENTED_IMAGE_SIMPLE}
                />
            </Card>
        );
    }

    return (
        <div>
            {/* 控制面板 */}
            <Card size="small" style={{ marginBottom: 16 }}>
                <Row gutter={16} align="middle">
                    <Col span={8}>
                        <Space>
                            <Text strong>选择路由:</Text>
                            <Select
                                style={{ width: 300 }}
                                value={selectedRouteId}
                                onChange={handleRouteChange}
                                placeholder="选择要分析的路由"
                            >
                                {freeRoutes.map(route => (
                                    <Option key={route.routeId} value={route.routeId}>
                                        <Space>
                                            <Text code>{route.routePath}</Text>
                                            <Text type="secondary">{route.routeName}</Text>
                                        </Space>
                                    </Option>
                                ))}
                            </Select>
                        </Space>
                    </Col>
                    <Col span={8}>
                        <Space>
                            <Text strong>时间范围:</Text>
                            <RangePicker
                                value={dateRange}
                                onChange={handleDateRangeChange}
                                format="YYYY-MM-DD"
                                allowClear={false}
                            />
                        </Space>
                    </Col>
                    <Col span={8} style={{ textAlign: 'right' }}>
                        <Space>
                            <Button
                                icon={<ReloadOutlined />}
                                onClick={handleRefresh}
                                loading={refreshing}
                            >
                                刷新
                            </Button>
                            <Button
                                icon={<DownloadOutlined />}
                                onClick={() => {
                                    // 导出功能实现
                                    console.log('导出数据');
                                }}
                            >
                                导出
                            </Button>
                        </Space>
                    </Col>
                </Row>
            </Card>

            {loading ? (
                <Card>
                    <div style={{ textAlign: 'center', padding: '50px 0' }}>
                        <Spin size="large" />
                        <div style={{ marginTop: 16 }}>
                            <Text type="secondary">正在加载分析数据...</Text>
                        </div>
                    </div>
                </Card>
            ) : !analyticsData ? (
                <Card>
                    <Alert
                        type="info"
                        message="请选择路由和时间范围进行分析"
                        description="选择一个免费路由配置和合适的时间范围，查看详细的使用分析数据。"
                        showIcon
                    />
                </Card>
            ) : (
                <>
                    {/* 路由概览信息 */}
                    {selectedRoute && (
                        <Card size="small" style={{ marginBottom: 16 }}>
                            <Row gutter={16}>
                                <Col span={6}>
                                    <Space direction="vertical" size={0}>
                                        <Text type="secondary">路由路径</Text>
                                        <Text code strong>{selectedRoute.routePath}</Text>
                                    </Space>
                                </Col>
                                <Col span={6}>
                                    <Space direction="vertical" size={0}>
                                        <Text type="secondary">配额限制</Text>
                                        <Text>
                                            日:{selectedRoute.dailyLimit.toLocaleString()} | 
                                            月:{selectedRoute.monthlyLimit.toLocaleString()}
                                        </Text>
                                    </Space>
                                </Col>
                                <Col span={6}>
                                    <Space direction="vertical" size={0}>
                                        <Text type="secondary">状态</Text>
                                        <Space>
                                            <Tag color={selectedRoute.isActive ? 'success' : 'error'}>
                                                {selectedRoute.isActive ? '启用' : '禁用'}
                                            </Tag>
                                            {selectedRoute.requireAuth && (
                                                <Tag color="blue">需认证</Tag>
                                            )}
                                        </Space>
                                    </Space>
                                </Col>
                                <Col span={6}>
                                    <Space direction="vertical" size={0}>
                                        <Text type="secondary">分析时间段</Text>
                                        <Text>
                                            {analyticsData.timeRange.daysSpan} 天
                                            ({dayjs(analyticsData.timeRange.startTime).format('MM-DD')} 
                                            ~ {dayjs(analyticsData.timeRange.endTime).format('MM-DD')})
                                        </Text>
                                    </Space>
                                </Col>
                            </Row>
                        </Card>
                    )}

                    {/* 统计概览 */}
                    <Card size="small" style={{ marginBottom: 16 }}>
                        <Row gutter={16}>
                            <Col span={4}>
                                <Statistic
                                    title="总请求数"
                                    value={analyticsData.overallStats.totalRequests}
                                    prefix={<TrendingUpOutlined />}
                                    formatter={(value) => value.toLocaleString()}
                                />
                            </Col>
                            <Col span={4}>
                                <Statistic
                                    title="独立IP数"
                                    value={analyticsData.overallStats.uniqueIps}
                                    prefix={<GlobalOutlined />}
                                    formatter={(value) => value.toLocaleString()}
                                />
                            </Col>
                            <Col span={4}>
                                <Statistic
                                    title="平均响应时间"
                                    value={analyticsData.overallStats.averageResponseTime}
                                    suffix="ms"
                                    prefix={<ClockCircleOutlined />}
                                    precision={0}
                                />
                            </Col>
                            <Col span={4}>
                                <Statistic
                                    title="成功率"
                                    value={analyticsData.overallStats.successRate}
                                    suffix="%"
                                    precision={1}
                                    valueStyle={{ 
                                        color: analyticsData.overallStats.successRate > 95 ? '#3f8600' : '#cf1322' 
                                    }}
                                />
                            </Col>
                            <Col span={4}>
                                <Statistic
                                    title="错误率"
                                    value={analyticsData.overallStats.errorRate}
                                    suffix="%"
                                    precision={1}
                                    valueStyle={{ color: '#cf1322' }}
                                />
                            </Col>
                            <Col span={4}>
                                <Statistic
                                    title="峰值请求量"
                                    value={analyticsData.overallStats.peakRequestVolume}
                                    formatter={(value) => value.toLocaleString()}
                                />
                            </Col>
                        </Row>
                        {analyticsData.overallStats.peakTime && (
                            <div style={{ marginTop: 16 }}>
                                <Text type="secondary">
                                    <InfoCircleOutlined style={{ marginRight: 4 }} />
                                    峰值时间: {dayjs(analyticsData.overallStats.peakTime).format('YYYY-MM-DD HH:mm:ss')}
                                </Text>
                            </div>
                        )}
                    </Card>

                    {/* 趋势图表 */}
                    <Card
                        title={
                            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                                <span>请求趋势分析</span>
                                <Radio.Group
                                    value={chartType}
                                    onChange={(e) => setChartType(e.target.value)}
                                    optionType="button"
                                    buttonStyle="solid"
                                    size="small"
                                >
                                    {chartTypes.map(type => (
                                        <Radio.Button key={type.key} value={type.key}>
                                            {type.icon} {type.label}
                                        </Radio.Button>
                                    ))}
                                </Radio.Group>
                            </div>
                        }
                        size="small"
                        style={{ marginBottom: 16 }}
                    >
                        {renderChart()}
                    </Card>

                    <Row gutter={16}>
                        {/* 状态码分布 */}
                        <Col span={12}>
                            <Card title="状态码分布" size="small">
                                {getStatusCodeData().length > 0 ? (
                                    <Pie
                                        data={getStatusCodeData()}
                                        angleField="value"
                                        colorField="type"
                                        radius={0.8}
                                        height={300}
                                        legend={{ position: 'bottom' }}
                                        label={{
                                            type: 'outer',
                                            content: '{name}: {percentage}%',
                                        }}
                                    />
                                ) : (
                                    <Empty description="暂无状态码数据" />
                                )}
                            </Card>
                        </Col>

                        {/* Top IP统计 */}
                        <Col span={12}>
                            <Card title="Top IP访问统计" size="small">
                                <Table
                                    columns={ipStatsColumns}
                                    dataSource={analyticsData.topIpStats}
                                    rowKey="ipAddress"
                                    size="small"
                                    pagination={{ pageSize: 5 }}
                                    scroll={{ y: 250 }}
                                />
                            </Card>
                        </Col>
                    </Row>

                    {/* 用户代理统计 */}
                    <Card title="用户代理分析" size="small" style={{ marginTop: 16 }}>
                        <Table
                            columns={userAgentColumns}
                            dataSource={analyticsData.userAgentStats}
                            rowKey="userAgent"
                            size="small"
                            pagination={{ pageSize: 10 }}
                        />
                    </Card>
                </>
            )}
        </div>
    );
};

export default FreeRouteAnalytics;