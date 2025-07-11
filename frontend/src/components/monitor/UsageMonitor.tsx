import React, { useState, useEffect, useCallback } from 'react';
import { Card, Spin, Row, Col, Statistic, Progress, Alert, Button, Tooltip, Select, Space } from 'antd';
import { ReloadOutlined, WarningOutlined, QuestionCircleOutlined } from '@ant-design/icons';
import { Line, Pie } from '@ant-design/charts';
import type { LineConfig, PieConfig } from '@ant-design/charts';
import dayjs from 'dayjs';
import monitorService from '@/services/monitorService';

// 使用数据接口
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
            
            // 转换时间范围
            const apiTimespan = monitorService.convertTimeRange(selectedTimeRange as any);
            
            // 获取API使用概览
            const overview = await monitorService.getApiUsageOverview(apiTimespan);
            
            // 获取API调用趋势-请求数
            const requestsTrend = await monitorService.getApiUsageTrend('requests', apiTimespan);
            
            // 获取API调用趋势-响应时间
            const responseTimeTrend = await monitorService.getApiUsageTrend('responseTime', apiTimespan);
            
            // 获取API调用趋势-错误率
            const errorRateTrend = await monitorService.getApiUsageTrend('errorRate', apiTimespan);
            
            // 获取配额使用情况
            const quotaData = await monitorService.getQuotaUsage('requests');
            
            // 如果所有请求都成功，构建UsageData对象
            if (overview && requestsTrend && responseTimeTrend && errorRateTrend) {
                // 构建历史数据点
                const historyData = [];
                for (let i = 0; i < requestsTrend.timestamps.length; i++) {
                    historyData.push({
                        timestamp: requestsTrend.timestamps[i],
                        requests: requestsTrend.values[i],
                        responseTime: responseTimeTrend.values[i],
                        successRate: 100 - errorRateTrend.values[i],
                        errorRate: errorRateTrend.values[i]
                    });
                }
                
                // 构建请求分布数据
                const statusCodeTotal = Object.values(overview.statusCodes).reduce((sum, val) => sum + val, 0);
                const distribution = [];
                
                // 成功请求 (2xx)
                const successCodes = Object.entries(overview.statusCodes)
                    .filter(([code]) => code.startsWith('2'))
                    .reduce((sum, [, count]) => sum + count, 0);
                distribution.push({
                    type: '成功请求',
                    value: successCodes
                });
                
                // 客户端错误 (4xx)
                const clientErrors = Object.entries(overview.statusCodes)
                    .filter(([code]) => code.startsWith('4'))
                    .reduce((sum, [, count]) => sum + count, 0);
                distribution.push({
                    type: '客户端错误',
                    value: clientErrors
                });
                
                // 服务器错误 (5xx)
                const serverErrors = Object.entries(overview.statusCodes)
                    .filter(([code]) => code.startsWith('5'))
                    .reduce((sum, [, count]) => sum + count, 0);
                distribution.push({
                    type: '服务器错误',
                    value: serverErrors
                });
                
                // 重定向 (3xx)
                const redirects = Object.entries(overview.statusCodes)
                    .filter(([code]) => code.startsWith('3'))
                    .reduce((sum, [, count]) => sum + count, 0);
                distribution.push({
                    type: '重定向',
                    value: redirects
                });
                
                // 构建完整的使用数据对象
                const data: UsageData = {
                    current: {
                        activeRequests: overview.peakRequests || 0,
                        totalRequests: overview.totalRequests || 0,
                        successRate: overview.successRate || 0,
                        errorRate: overview.errorRate || 0,
                        avgResponseTime: overview.averageResponseTime || 0,
                        quotaUsed: quotaData?.summary.used || 0,
                        quotaTotal: quotaData?.summary.allocated || 10000
                    },
                    history: historyData,
                    distribution
                };
                
                setUsageData(data);
            } else {
                throw new Error('获取数据失败');
            }
            
            onRefresh?.();
        } catch (err) {
            console.error('获取使用数据失败:', err);
            setError('获取使用数据失败，请稍后重试');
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
                formatter: (text: string) => dayjs(text).format('HH:mm'),
            },
        },
        yAxis: {
            title: {
                text: '请求数',
            },
        },
        tooltip: {
            formatter: (datum: any) => {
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
                formatter: (text: string) => dayjs(text).format('HH:mm'),
            },
        },
        yAxis: {
            title: {
                text: '响应时间 (ms)',
            },
        },
        tooltip: {
            formatter: (datum: any) => {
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
                        type="primary"
                        icon={<ReloadOutlined />}
                        onClick={fetchData}
                        loading={loading}
                    >
                        刷新
                    </Button>
                </Space>
            </div>

            <Row gutter={[16, 16]}>
                <Col xs={24} sm={12} md={6}>
                    <Card>
                        <Statistic
                            title={
                                <span>
                                    当前活跃请求
                                    <Tooltip title="每分钟最高请求数">
                                        <QuestionCircleOutlined style={{ marginLeft: 8, color: '#999' }} />
                                    </Tooltip>
                                </span>
                            }
                            value={usageData?.current.activeRequests}
                            suffix="req/min"
                            valueStyle={{ color: '#1890ff' }}
                        />
                    </Card>
                </Col>
                <Col xs={24} sm={12} md={6}>
                    <Card>
                        <Statistic
                            title="总请求数"
                            value={usageData?.current.totalRequests}
                            valueStyle={{ color: '#52c41a' }}
                        />
                    </Card>
                </Col>
                <Col xs={24} sm={12} md={6}>
                    <Card>
                        <Statistic
                            title="平均响应时间"
                            value={usageData?.current.avgResponseTime}
                            suffix="ms"
                            precision={1}
                            valueStyle={{
                                color: usageData?.current.avgResponseTime && usageData.current.avgResponseTime > 300
                                    ? '#f5222d'
                                    : usageData?.current.avgResponseTime && usageData.current.avgResponseTime > 100
                                        ? '#faad14'
                                        : '#52c41a'
                            }}
                        />
                    </Card>
                </Col>
                <Col xs={24} sm={12} md={6}>
                    <Card>
                        <Statistic
                            title={
                                <span>
                                    成功率
                                    {usageData?.current.successRate && usageData.current.successRate < 99 && (
                                        <Tooltip title="成功率低于99%">
                                            <WarningOutlined style={{ marginLeft: 8, color: '#faad14' }} />
                                        </Tooltip>
                                    )}
                                </span>
                            }
                            value={usageData?.current.successRate}
                            suffix="%"
                            precision={2}
                            valueStyle={{
                                color: usageData?.current.successRate && usageData.current.successRate < 95
                                    ? '#f5222d'
                                    : usageData?.current.successRate && usageData.current.successRate < 99
                                        ? '#faad14'
                                        : '#52c41a'
                            }}
                        />
                    </Card>
                </Col>
            </Row>

            <Row gutter={[16, 16]} style={{ marginTop: 16 }}>
                <Col xs={24} md={18}>
                    <Card title="请求历史">
                        <Line {...requestHistoryConfig} loading={loading} />
                    </Card>
                </Col>
                <Col xs={24} md={6}>
                    <Card title="请求配额使用" style={{ height: '100%' }}>
                        <div style={{ marginBottom: 16 }}>
                            <Progress
                                type="dashboard"
                                percent={Math.round((usageData?.current.quotaUsed || 0) / (usageData?.current.quotaTotal || 1) * 100)}
                                width={160}
                                format={(percent) => `${percent}%`}
                                status={
                                    (usageData?.current.quotaUsed || 0) / (usageData?.current.quotaTotal || 1) > 0.9
                                        ? 'exception'
                                        : (usageData?.current.quotaUsed || 0) / (usageData?.current.quotaTotal || 1) > 0.7
                                            ? 'normal'
                                            : 'success'
                                }
                            />
                        </div>
                        <div>
                            <Statistic
                                title="已用 / 总配额"
                                value={usageData?.current.quotaUsed || 0}
                                suffix={` / ${usageData?.current.quotaTotal || 0}`}
                                precision={0}
                            />
                        </div>
                    </Card>
                </Col>
            </Row>

            <Row gutter={[16, 16]} style={{ marginTop: 16 }}>
                <Col xs={24} md={12}>
                    <Card title="响应时间趋势">
                        <Line {...responseTimeConfig} loading={loading} />
                    </Card>
                </Col>
                <Col xs={24} md={12}>
                    <Card title="请求类型分布">
                        <Pie {...requestDistributionConfig} loading={loading} />
                    </Card>
                </Col>
            </Row>
        </div>
    );
};

export default UsageMonitor;