import React, { useState, useEffect, useCallback } from 'react';
import { Card, Spin, Row, Col, Statistic, Progress, Alert, Button, Tooltip, Select, Space } from 'antd';
import { ReloadOutlined, WarningOutlined, QuestionCircleOutlined } from '@ant-design/icons';
import { Line, Pie } from '@ant-design/charts';
import type { LineConfig, PieConfig } from '@ant-design/charts';
import dayjs from 'dayjs';

// 定义实时使用数据接口
interface UsageData {
    current: {
        activeRequests: number;
        totalRequests: number;
        successRate: number;
        errorRate: number;
        avgResponseTime: number;
        quotaUsed: number;
        quotaTotal: number;
    };
    history: Array<{
        timestamp: string;
        requests: number;
        responseTime: number;
        successRate: number;
        errorRate: number;
    }>;
    distribution: Array<{
        type: string;
        value: number;
    }>;
}

// 组件属性接口
interface UsageMonitorProps {
    refreshInterval?: number; // 刷新间隔，单位毫秒
    routeId?: string; // 路由ID，可选，不传则显示所有路由
    timeRange?: '1h' | '6h' | '12h' | '24h' | '7d' | '30d'; // 时间范围
    onRefresh?: () => void; // 刷新回调
}

// 模拟数据获取函数
const fetchUsageData = async (routeId?: string, timeRange: string = '1h'): Promise<UsageData> => {
    // 实际项目中，这里应该是API调用
    // 模拟网络延迟
    await new Promise(resolve => setTimeout(resolve, 800));

    // 生成一些随机数据
    const now = new Date();
    const history = Array.from({ length: 24 }, (_, i) => {
        const timestamp = new Date(now.getTime() - (23 - i) * 1000 * 60 * 5); // 每5分钟一个点
        return {
            timestamp: timestamp.toISOString(),
            requests: Math.floor(Math.random() * 1000),
            responseTime: Math.random() * 500,
            successRate: 90 + Math.random() * 10,
            errorRate: Math.random() * 10,
        };
    });

    return {
        current: {
            activeRequests: Math.floor(Math.random() * 200),
            totalRequests: Math.floor(Math.random() * 10000),
            successRate: 95 + Math.random() * 5,
            errorRate: Math.random() * 5,
            avgResponseTime: Math.random() * 300,
            quotaUsed: Math.floor(Math.random() * 8000),
            quotaTotal: 10000,
        },
        history,
        distribution: [
            { type: '成功请求', value: Math.floor(Math.random() * 8000) },
            { type: '失败请求', value: Math.floor(Math.random() * 1000) },
            { type: '超时请求', value: Math.floor(Math.random() * 500) },
            { type: '被拒绝请求', value: Math.floor(Math.random() * 500) },
        ],
    };
};

/**
 * 实时使用情况监控组件
 * 
 * 显示API使用的实时数据，包括请求量、响应时间、成功率等
 */
const UsageMonitor: React.FC<UsageMonitorProps> = ({
    refreshInterval = 30000, // 默认30秒刷新一次
    routeId,
    timeRange = '1h',
    onRefresh,
}) => {
    const [loading, setLoading] = useState<boolean>(true);
    const [error, setError] = useState<string | null>(null);
    const [usageData, setUsageData] = useState<UsageData | null>(null);
    const [selectedTimeRange, setSelectedTimeRange] = useState<string>(timeRange);

    // 获取使用数据
    const fetchData = useCallback(async () => {
        try {
            setLoading(true);
            setError(null);
            const data = await fetchUsageData(routeId, selectedTimeRange);
            setUsageData(data);
            onRefresh?.();
        } catch (err) {
            setError('获取使用数据失败，请稍后重试');
            console.error('获取使用数据失败:', err);
        } finally {
            setLoading(false);
        }
    }, [routeId, selectedTimeRange, onRefresh]);

    // 组件挂载和依赖变化时获取数据
    useEffect(() => {
        fetchData();

        // 设置定时刷新
        const intervalId = setInterval(fetchData, refreshInterval);

        // 组件卸载时清除定时器
        return () => clearInterval(intervalId);
    }, [fetchData, refreshInterval]);

    // 请求历史图表配置
    const requestHistoryConfig: LineConfig = {
        data: usageData?.history || [],
        xField: 'timestamp',
        yField: 'requests',
        seriesField: 'type',
        xAxis: {
            title: {
                text: '时间',
            },
            label: {
                formatter: (text) => dayjs(text).format('HH:mm'),
            },
        },
        yAxis: {
            title: {
                text: '请求数',
            },
        },
        tooltip: {
            formatter: (datum) => {
                return { name: '请求数', value: datum.requests };
            },
        },
        animation: true,
        smooth: true,
        point: {
            size: 3,
            shape: 'circle',
        },
    };

    // 响应时间图表配置
    const responseTimeConfig: LineConfig = {
        data: usageData?.history || [],
        xField: 'timestamp',
        yField: 'responseTime',
        xAxis: {
            title: {
                text: '时间',
            },
            label: {
                formatter: (text) => dayjs(text).format('HH:mm'),
            },
        },
        yAxis: {
            title: {
                text: '响应时间 (ms)',
            },
        },
        tooltip: {
            formatter: (datum) => {
                return { name: '响应时间', value: `${datum.responseTime.toFixed(2)} ms` };
            },
        },
        animation: true,
        smooth: true,
        area: {},
        color: '#2563eb',
    };

    // 请求分布图表配置
    const requestDistributionConfig: PieConfig = {
        data: usageData?.distribution || [],
        angleField: 'value',
        colorField: 'type',
        radius: 0.8,
        innerRadius: 0.6,
        label: {
            type: 'inner',
            formatter: '{percentage}',
        },
        interactions: [
            {
                type: 'element-active',
            },
        ],
        statistic: {
            title: {
                content: '请求分布',
            },
            content: {
                style: {
                    fontSize: '14px',
                },
                formatter: () => usageData?.current.totalRequests.toString() || '0',
            },
        },
    };

    // 渲染加载状态
    if (loading && !usageData) {
        return (
            <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: '400px' }}>
                <Spin tip="加载使用数据中..." />
            </div>
        );
    }

    // 渲染错误状态
    if (error && !usageData) {
        return (
            <Alert
                message="加载失败"
                description={error}
                type="error"
                showIcon
                action={
                    <Button size="small" type="primary" onClick={fetchData}>
                        重试
                    </Button>
                }
            />
        );
    }

    return (
        <div className="usage-monitor">
            <div className="usage-monitor-header" style={{ marginBottom: 16, display: 'flex', justifyContent: 'space-between' }}>
                <h2>实时使用情况监控</h2>
                <Space>
                    <Select
                        value={selectedTimeRange}
                        onChange={(value) => setSelectedTimeRange(value)}
                        style={{ width: 120 }}
                        options={[
                            { label: '1小时', value: '1h' },
                            { label: '6小时', value: '6h' },
                            { label: '12小时', value: '12h' },
                            { label: '24小时', value: '24h' },
                            { label: '7天', value: '7d' },
                            { label: '30天', value: '30d' },
                        ]}
                    />
                    <Button
                        icon={<ReloadOutlined />}
                        onClick={fetchData}
                        loading={loading}
                    >
                        刷新
                    </Button>
                </Space>
            </div>

            {/* 当前使用情况统计数据 */}
            <Row gutter={[16, 16]}>
                <Col xs={24} sm={12} md={6}>
                    <Card>
                        <Statistic
                            title="活跃请求数"
                            value={usageData?.current.activeRequests || 0}
                            suffix={
                                <Tooltip title="当前正在处理的请求数量">
                                    <QuestionCircleOutlined style={{ marginLeft: 8 }} />
                                </Tooltip>
                            }
                            valueStyle={{ color: '#1890ff' }}
                        />
                    </Card>
                </Col>
                <Col xs={24} sm={12} md={6}>
                    <Card>
                        <Statistic
                            title="总请求数"
                            value={usageData?.current.totalRequests || 0}
                            valueStyle={{ color: '#52c41a' }}
                            suffix={
                                <Tooltip title="时间段内累计请求数量">
                                    <QuestionCircleOutlined style={{ marginLeft: 8 }} />
                                </Tooltip>
                            }
                        />
                    </Card>
                </Col>
                <Col xs={24} sm={12} md={6}>
                    <Card>
                        <Statistic
                            title="成功率"
                            value={usageData?.current.successRate || 0}
                            precision={2}
                            valueStyle={{ color: usageData?.current.successRate && usageData.current.successRate > 95 ? '#52c41a' : '#faad14' }}
                            suffix="%"
                        />
                        <Progress
                            percent={usageData?.current.successRate || 0}
                            strokeColor={usageData?.current.successRate && usageData.current.successRate > 95 ? '#52c41a' : '#faad14'}
                            showInfo={false}
                            size="small"
                            style={{ marginTop: 8 }}
                        />
                    </Card>
                </Col>
                <Col xs={24} sm={12} md={6}>
                    <Card>
                        <Statistic
                            title="平均响应时间"
                            value={usageData?.current.avgResponseTime || 0}
                            precision={2}
                            valueStyle={{ color: usageData?.current.avgResponseTime && usageData.current.avgResponseTime < 200 ? '#52c41a' : '#faad14' }}
                            suffix="ms"
                        />
                    </Card>
                </Col>
            </Row>

            {/* 配额使用情况 */}
            <Card title="配额使用情况" style={{ marginTop: 16 }}>
                <Row gutter={16} align="middle">
                    <Col span={18}>
                        <Progress
                            percent={(usageData?.current.quotaUsed || 0) / (usageData?.current.quotaTotal || 1) * 100}
                            strokeColor={{
                                '0%': '#108ee9',
                                '100%': usageData?.current.quotaUsed && usageData.current.quotaTotal &&
                                    usageData.current.quotaUsed / usageData.current.quotaTotal > 0.9 ? '#f5222d' : '#52c41a',
                            }}
                            format={percent => `${percent?.toFixed(2)}%`}
                            style={{ marginBottom: 8 }}
                        />
                        <div style={{ display: 'flex', justifyContent: 'space-between' }}>
                            <span>已使用: {usageData?.current.quotaUsed || 0}</span>
                            <span>总配额: {usageData?.current.quotaTotal || 0}</span>
                        </div>
                    </Col>
                    <Col span={6} style={{ textAlign: 'center' }}>
                        {usageData?.current.quotaUsed && usageData.current.quotaTotal &&
                            usageData.current.quotaUsed / usageData.current.quotaTotal > 0.9 && (
                                <Alert
                                    message="配额即将用尽"
                                    type="warning"
                                    showIcon
                                    icon={<WarningOutlined />}
                                    style={{ padding: '4px 8px' }}
                                />
                            )}
                    </Col>
                </Row>
            </Card>

            {/* 图表区域 */}
            <Row gutter={[16, 16]} style={{ marginTop: 16 }}>
                <Col xs={24} lg={12}>
                    <Card title="请求历史">
                        <div style={{ height: 300 }}>
                            <Line {...requestHistoryConfig} />
                        </div>
                    </Card>
                </Col>
                <Col xs={24} lg={12}>
                    <Card title="响应时间">
                        <div style={{ height: 300 }}>
                            <Line {...responseTimeConfig} />
                        </div>
                    </Card>
                </Col>
            </Row>

            <Row gutter={[16, 16]} style={{ marginTop: 16 }}>
                <Col xs={24} lg={12}>
                    <Card title="请求分布">
                        <div style={{ height: 300 }}>
                            <Pie {...requestDistributionConfig} />
                        </div>
                    </Card>
                </Col>
                <Col xs={24} lg={12}>
                    <Card title="错误率趋势">
                        <div style={{ height: 300 }}>
                            <Line
                                {...{
                                    ...requestHistoryConfig,
                                    yField: 'errorRate',
                                    tooltip: {
                                        formatter: (datum) => {
                                            return { name: '错误率', value: `${datum.errorRate.toFixed(2)}%` };
                                        },
                                    },
                                    yAxis: {
                                        title: {
                                            text: '错误率 (%)',
                                        },
                                    },
                                    color: '#ff4d4f',
                                } as LineConfig}
                            />
                        </div>
                    </Card>
                </Col>
            </Row>
        </div>
    );
};

export default UsageMonitor; 