import React, { useState, useEffect } from 'react';
import {
    Card,
    Row,
    Col,
    Statistic,
    Progress,
    Table,
    Select,
    DatePicker,
    Space,
    Typography,
    Spin,
    Empty,
    Tag,
    Tooltip,
    Button
} from 'antd';
import {
    LineChartOutlined,
    PieChartOutlined,
    TrophyOutlined,
    CalendarOutlined,
    ReloadOutlined,
    FileExcelOutlined
} from '@ant-design/icons';
import type { ColumnsType } from 'antd/es/table';
import dayjs, { Dayjs } from 'dayjs';
import activationCodeService, {
    ActivationStats,
    ActivationTrend,
    CodeTypeDistribution,
    RecentActivation
} from '@/services/activationCodeService';

const { RangePicker } = DatePicker;
const { Title, Text } = Typography;
const { Option } = Select;


interface ActivationAnalyticsProps {
    // 可选的外部数据源
    onRefresh?: () => Promise<void>;
    // 是否显示详细图表
    showDetailedCharts?: boolean;
}

/**
 * 激活统计分析组件
 * 提供激活码使用情况的全面统计和可视化
 */
const ActivationAnalytics: React.FC<ActivationAnalyticsProps> = ({
    onRefresh,
    showDetailedCharts = true
}) => {
    const [loading, setLoading] = useState(false);
    const [dateRange, setDateRange] = useState<[Dayjs, Dayjs]>([
        dayjs().subtract(30, 'day'),
        dayjs()
    ]);
    const [selectedType, setSelectedType] = useState<string>('all');

    // 数据状态
    const [stats, setStats] = useState<ActivationStats>({
        totalCodes: 0,
        usedCodes: 0,
        expiredCodes: 0,
        activeCodes: 0,
        usageRate: 0,
        todayActivations: 0,
        weeklyActivations: 0,
        monthlyActivations: 0
    });

    const [trendData, setTrendData] = useState<ActivationTrend[]>([]);
    const [typeDistribution, setTypeDistribution] = useState<CodeTypeDistribution[]>([]);
    const [recentActivations, setRecentActivations] = useState<RecentActivation[]>([]);

    // 模拟数据加载
    useEffect(() => {
        loadAnalyticsData();
    }, [dateRange, selectedType]);

    const loadAnalyticsData = async () => {
        setLoading(true);
        try {
            const dateRangeForApi: [string, string] = [
                dateRange[0].format('YYYY-MM-DD'),
                dateRange[1].format('YYYY-MM-DD')
            ];

            // 并行加载所有数据
            const [statsResult, trendsResult, distributionResult, recentResult] = await Promise.all([
                activationCodeService.getActivationStats(dateRangeForApi),
                activationCodeService.getActivationTrend(dateRangeForApi),
                activationCodeService.getTypeDistribution(dateRangeForApi),
                activationCodeService.getRecentActivations(10)
            ]);

            setStats(statsResult);
            setTrendData(trendsResult);
            setTypeDistribution(distributionResult);
            setRecentActivations(recentResult);
        } catch (error) {
            console.error('Failed to load analytics data:', error);

            // 在错误情况下使用默认值
            setStats({
                totalCodes: 0,
                usedCodes: 0,
                expiredCodes: 0,
                activeCodes: 0,
                usageRate: 0,
                todayActivations: 0,
                weeklyActivations: 0,
                monthlyActivations: 0
            });
            setTrendData([]);
            setTypeDistribution([]);
            setRecentActivations([]);
        } finally {
            setLoading(false);
        }
    };

    const handleRefresh = async () => {
        if (onRefresh) {
            await onRefresh();
        }
        await loadAnalyticsData();
    };

    const handleExport = async () => {
        try {
            setLoading(true);
            const options = {
                format: 'excel' as const,
                includeUsageHistory: true,
                dateRange: [
                    dateRange[0].format('YYYY-MM-DD'),
                    dateRange[1].format('YYYY-MM-DD')
                ] as [string, string],
                types: selectedType !== 'all' ? [selectedType as any] : undefined
            };

            const blob = await activationCodeService.exportCodes(options);

            // 创建下载链接
            const url = window.URL.createObjectURL(blob);
            const link = document.createElement('a');
            link.href = url;
            link.download = `activation-analytics-${dayjs().format('YYYY-MM-DD')}.xlsx`;
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
            window.URL.revokeObjectURL(url);
        } catch (error) {
            console.error('Failed to export analytics data:', error);
        } finally {
            setLoading(false);
        }
    };

    // 最近激活记录表格列配置
    const recentActivationsColumns: ColumnsType<RecentActivation> = [
        {
            title: '激活码',
            dataIndex: 'code',
            key: 'code',
            render: (code: string) => (
                <Text code copyable={{ text: code }}>
                    {code}
                </Text>
            )
        },
        {
            title: '类型',
            dataIndex: 'type',
            key: 'type',
            render: (type: string) => {
                const colorMap: Record<string, string> = {
                    'VIP会员': 'gold',
                    '免费试用': 'blue',
                    '功能解锁': 'green',
                    '存储扩容': 'purple'
                };
                return <Tag color={colorMap[type] || 'default'}>{type}</Tag>;
            }
        },
        {
            title: '用户',
            dataIndex: 'username',
            key: 'username'
        },
        {
            title: '激活时间',
            dataIndex: 'activatedAt',
            key: 'activatedAt',
            render: (date: string) => dayjs(date).format('MM-DD HH:mm')
        },
        {
            title: '状态',
            dataIndex: 'status',
            key: 'status',
            render: (status: string) => {
                const statusConfig = {
                    active: { color: 'green', text: '活跃' },
                    expired: { color: 'red', text: '已过期' },
                    used: { color: 'blue', text: '已使用' }
                };
                const config = statusConfig[status as keyof typeof statusConfig];
                return <Tag color={config.color}>{config.text}</Tag>;
            }
        }
    ];

    return (
        <div>
            {/* 控制面板 */}
            <Card style={{ marginBottom: 16 }}>
                <Row justify="space-between" align="middle">
                    <Col>
                        <Space>
                            <RangePicker
                                value={dateRange}
                                onChange={(dates) => dates && setDateRange(dates as [Dayjs, Dayjs])}
                                format="YYYY-MM-DD"
                            />
                            <Select
                                value={selectedType}
                                onChange={setSelectedType}
                                style={{ width: 120 }}
                            >
                                <Option value="all">全部类型</Option>
                                <Option value="vip">VIP会员</Option>
                                <Option value="trial">免费试用</Option>
                                <Option value="unlock">功能解锁</Option>
                                <Option value="storage">存储扩容</Option>
                            </Select>
                        </Space>
                    </Col>
                    <Col>
                        <Space>
                            <Button
                                icon={<ReloadOutlined />}
                                onClick={handleRefresh}
                                loading={loading}
                            >
                                刷新
                            </Button>
                            <Button
                                icon={<FileExcelOutlined />}
                                onClick={handleExport}
                                type="primary"
                            >
                                导出数据
                            </Button>
                        </Space>
                    </Col>
                </Row>
            </Card>

            <Spin spinning={loading}>
                {/* 统计卡片 */}
                <Row gutter={[16, 16]} style={{ marginBottom: 16 }}>
                    <Col xs={24} sm={12} md={6}>
                        <Card>
                            <Statistic
                                title="总激活码数"
                                value={stats.totalCodes}
                                prefix={<LineChartOutlined />}
                                valueStyle={{ color: '#3f8600' }}
                            />
                        </Card>
                    </Col>
                    <Col xs={24} sm={12} md={6}>
                        <Card>
                            <Statistic
                                title="已使用"
                                value={stats.usedCodes}
                                prefix={<TrophyOutlined />}
                                valueStyle={{ color: '#cf1322' }}
                                suffix={
                                    <Text type="secondary" style={{ fontSize: 12 }}>
                                        / {stats.totalCodes}
                                    </Text>
                                }
                            />
                            <Progress
                                percent={stats.usageRate}
                                size="small"
                                status="active"
                                style={{ marginTop: 8 }}
                            />
                        </Card>
                    </Col>
                    <Col xs={24} sm={12} md={6}>
                        <Card>
                            <Statistic
                                title="今日激活"
                                value={stats.todayActivations}
                                prefix={<CalendarOutlined />}
                                valueStyle={{ color: '#1890ff' }}
                            />
                        </Card>
                    </Col>
                    <Col xs={24} sm={12} md={6}>
                        <Card>
                            <Statistic
                                title="活跃激活码"
                                value={stats.activeCodes}
                                prefix={<PieChartOutlined />}
                                valueStyle={{ color: '#722ed1' }}
                            />
                        </Card>
                    </Col>
                </Row>

                {/* 类型分布 */}
                <Row gutter={[16, 16]} style={{ marginBottom: 16 }}>
                    <Col xs={24} lg={12}>
                        <Card title="激活码类型分布" size="small">
                            {typeDistribution.length > 0 ? (
                                <div>
                                    {typeDistribution.map((item, index) => (
                                        <div key={index} style={{ marginBottom: 16 }}>
                                            <div style={{ marginBottom: 4 }}>
                                                <Text strong>{item.type}</Text>
                                                <Text style={{ float: 'right' }}>
                                                    {item.count} ({item.percentage}%)
                                                </Text>
                                            </div>
                                            <Progress
                                                percent={item.percentage}
                                                strokeColor={item.color}
                                                size="small"
                                            />
                                        </div>
                                    ))}
                                </div>
                            ) : (
                                <Empty description="暂无数据" />
                            )}
                        </Card>
                    </Col>
                    <Col xs={24} lg={12}>
                        <Card title="使用趋势分析" size="small">
                            <Row gutter={16}>
                                <Col span={8}>
                                    <Statistic
                                        title="本周激活"
                                        value={stats.weeklyActivations}
                                        valueStyle={{ fontSize: 20 }}
                                    />
                                </Col>
                                <Col span={8}>
                                    <Statistic
                                        title="本月激活"
                                        value={stats.monthlyActivations}
                                        valueStyle={{ fontSize: 20 }}
                                    />
                                </Col>
                                <Col span={8}>
                                    <Statistic
                                        title="使用率"
                                        value={stats.usageRate}
                                        suffix="%"
                                        valueStyle={{ fontSize: 20, color: '#3f8600' }}
                                    />
                                </Col>
                            </Row>
                            <div style={{ marginTop: 16 }}>
                                <Text type="secondary">
                                    相比上月同期增长 12.5%
                                </Text>
                            </div>
                        </Card>
                    </Col>
                </Row>

                {/* 最近激活记录 */}
                <Card title="最近激活记录" size="small">
                    <Table
                        columns={recentActivationsColumns}
                        dataSource={recentActivations}
                        rowKey="id"
                        pagination={{
                            pageSize: 10,
                            showSizeChanger: true,
                            showQuickJumper: true,
                            showTotal: (total, range) =>
                                `第 ${range[0]}-${range[1]} 条 / 共 ${total} 条`
                        }}
                        size="small"
                    />
                </Card>
            </Spin>
        </div>
    );
};

export default ActivationAnalytics;