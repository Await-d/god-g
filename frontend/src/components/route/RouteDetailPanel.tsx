import React from 'react';
import { Tabs, Card, Descriptions, Badge, Tag, Table, Typography, Row, Col, Empty, Spin, Button } from 'antd';
import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, Legend, ResponsiveContainer } from 'recharts';
import { ReloadOutlined } from '@ant-design/icons';
import dayjs from 'dayjs';
import type { TabsProps } from 'antd';
import type { RouteVersion } from '../../services/routeService';
import type { Route, RouteAccessLog } from '../../types/route';

const { Text } = Typography;

interface RouteDetailPanelProps {
    route: Route;
    accessLogs?: RouteAccessLog[];
    versions?: RouteVersion[];
    loading: boolean;
    versionLoading: boolean;
    onRefreshLogs: () => void;
    onRollbackVersion: (version: number) => void;
}

const RouteDetailPanel: React.FC<RouteDetailPanelProps> = ({
    route,
    accessLogs = [],
    versions = [],
    loading,
    versionLoading,
    onRefreshLogs,
    onRollbackVersion,
}) => {

    // 访问日志的表格列定义
    const accessColumns = [
        {
            title: '访问时间',
            dataIndex: 'timestamp',
            key: 'timestamp',
            render: (text: string) => dayjs(text).format('YYYY-MM-DD HH:mm:ss'),
        },
        {
            title: '客户端IP',
            dataIndex: 'clientIp',
            key: 'clientIp',
        },
        {
            title: '状态码',
            dataIndex: 'statusCode',
            key: 'statusCode',
            render: (code: number) => {
                let color = 'green';
                if (code >= 400) color = 'red';
                else if (code >= 300) color = 'orange';
                return <Tag color={color}>{code}</Tag>;
            },
        },
        {
            title: '响应时间(ms)',
            dataIndex: 'responseTime',
            key: 'responseTime',
        },
        {
            title: '用户代理',
            dataIndex: 'userAgent',
            key: 'userAgent',
            ellipsis: true,
        },
        {
            title: '请求参数',
            dataIndex: 'queryParams',
            key: 'queryParams',
            render: (params: Record<string, string>) => {
                if (!params || Object.keys(params).length === 0) return '-';
                return Object.entries(params).map(([key, value]) => (
                    <Tag key={key}>{key}: {value}</Tag>
                ));
            },
        },
    ];

    // 版本历史的表格列定义
    const versionColumns = [
        {
            title: '版本号',
            dataIndex: 'version',
            key: 'version',
        },
        {
            title: '修改时间',
            dataIndex: 'createdAt',
            key: 'createdAt',
            render: (text: string) => dayjs(text).format('YYYY-MM-DD HH:mm:ss'),
        },
        {
            title: '修改人',
            dataIndex: 'createdBy',
            key: 'createdBy',
        },
        {
            title: '修改内容',
            dataIndex: 'changeDescription',
            key: 'changeDescription',
            ellipsis: true,
        },
        {
            title: '操作',
            key: 'action',
            render: (_: any, record: RouteVersion) => (
                <Button type="link" onClick={() => onRollbackVersion(record.version)}>
                    回滚到此版本
                </Button>
            ),
        },
    ];

    // 访问统计
    const getStatisticsData = () => {
        if (!accessLogs || accessLogs.length === 0) return [];

        // 按日期分组
        const groupedByDate = accessLogs.reduce((acc, log) => {
            const date = dayjs(log.timestamp).format('MM-DD');
            if (!acc[date]) {
                acc[date] = { successCount: 0, errorCount: 0, totalResponseTime: 0, count: 0 };
            }

            acc[date].count += 1;
            if (log.statusCode < 400) {
                acc[date].successCount += 1;
            } else {
                acc[date].errorCount += 1;
            }
            acc[date].totalResponseTime += log.responseTime;

            return acc;
        }, {} as Record<string, { successCount: number; errorCount: number; totalResponseTime: number; count: number }>);

        // 转换为图表数据格式
        return Object.entries(groupedByDate).map(([date, stats]) => ({
            date,
            成功请求: stats.successCount,
            错误请求: stats.errorCount,
            平均响应时间: Math.round(stats.totalResponseTime / stats.count),
        }));
    };

    // 选项卡内容
    const items: TabsProps['items'] = [
        {
            key: 'details',
            label: '详细信息',
            children: (
                <Card bordered={false}>
                    <Descriptions title="路由信息" bordered column={2}>
                        <Descriptions.Item label="路由名称">{route.name}</Descriptions.Item>
                        <Descriptions.Item label="路由路径">{route.path}</Descriptions.Item>
                        <Descriptions.Item label="请求方法">
                            <Tag color={
                                route.method === 'GET' ? 'green' :
                                    route.method === 'POST' ? 'blue' :
                                        route.method === 'PUT' ? 'orange' :
                                            route.method === 'DELETE' ? 'red' : 'default'
                            }>
                                {route.method}
                            </Tag>
                        </Descriptions.Item>
                        <Descriptions.Item label="响应类型">{route.responseType}</Descriptions.Item>
                        <Descriptions.Item label="状态">
                            {route.isActive ?
                                <Badge status="success" text="激活" /> :
                                <Badge status="error" text="禁用" />
                            }
                        </Descriptions.Item>
                        <Descriptions.Item label="创建时间">
                            {dayjs(route.createdAt).format('YYYY-MM-DD HH:mm:ss')}
                        </Descriptions.Item>
                        <Descriptions.Item label="最后修改" span={2}>
                            {dayjs(route.updatedAt).format('YYYY-MM-DD HH:mm:ss')}
                        </Descriptions.Item>

                        <Descriptions.Item label="路由描述" span={2}>
                            {route.description || '-'}
                        </Descriptions.Item>

                        {route.tags && route.tags.length > 0 && (
                            <Descriptions.Item label="标签" span={2}>
                                {route.tags.map(tag => <Tag key={tag}>{tag}</Tag>)}
                            </Descriptions.Item>
                        )}

                        <Descriptions.Item label="认证方式">
                            {route.authType === 'none' ? '无需认证' :
                                route.authType === 'apiKey' ? 'API密钥' :
                                    route.authType === 'oauth' ? 'OAuth 2.0' :
                                        route.authType === 'jwt' ? 'JWT令牌' : route.authType}
                        </Descriptions.Item>
                        <Descriptions.Item label="公开访问">
                            {route.isPublic ? '是' : '否'}
                        </Descriptions.Item>

                        <Descriptions.Item label="缓存配置">
                            {route.cacheEnabled ? `启用 (${route.cacheTTL}秒)` : '禁用'}
                        </Descriptions.Item>
                        <Descriptions.Item label="速率限制">
                            {route.rateLimit ? `${route.rateLimit} 次/分钟` : '无限制'}
                        </Descriptions.Item>

                        <Descriptions.Item label="CORS设置" span={2}>
                            {route.corsEnabled ? (
                                route.allowedOrigins && route.allowedOrigins.length > 0 ? (
                                    <>
                                        启用, 允许来源:
                                        {route.allowedOrigins.map(origin => <Tag key={origin}>{origin}</Tag>)}
                                    </>
                                ) : '启用, 允许所有来源'
                            ) : '禁用'}
                        </Descriptions.Item>
                    </Descriptions>
                </Card>
            ),
        },
        {
            key: 'access',
            label: '访问记录',
            children: (
                <Card
                    bordered={false}
                    title="访问记录"
                    extra={
                        <Button icon={<ReloadOutlined />} onClick={onRefreshLogs} loading={loading}>
                            刷新
                        </Button>
                    }
                >
                    {accessLogs.length > 0 ? (
                        <>
                            <Row gutter={16} style={{ marginBottom: 24 }}>
                                <Col span={24}>
                                    <Card title="访问统计" bordered={false}>
                                        <div style={{ height: 300 }}>
                                            <ResponsiveContainer width="100%" height="100%">
                                                <LineChart
                                                    data={getStatisticsData()}
                                                    margin={{ top: 5, right: 30, left: 20, bottom: 5 }}
                                                >
                                                    <CartesianGrid strokeDasharray="3 3" />
                                                    <XAxis dataKey="date" />
                                                    <YAxis yAxisId="left" />
                                                    <YAxis yAxisId="right" orientation="right" />
                                                    <Tooltip />
                                                    <Legend />
                                                    <Line yAxisId="left" type="monotone" dataKey="成功请求" stroke="#52c41a" activeDot={{ r: 8 }} />
                                                    <Line yAxisId="left" type="monotone" dataKey="错误请求" stroke="#f5222d" />
                                                    <Line yAxisId="right" type="monotone" dataKey="平均响应时间" stroke="#1890ff" />
                                                </LineChart>
                                            </ResponsiveContainer>
                                        </div>
                                    </Card>
                                </Col>
                            </Row>
                            <Table
                                columns={accessColumns}
                                dataSource={accessLogs.map((log, index) => ({ ...log, key: index }))}
                                pagination={{ pageSize: 10 }}
                                loading={loading}
                            />
                        </>
                    ) : (
                        <Empty description="暂无访问记录" />
                    )}
                </Card>
            ),
        },
        {
            key: 'versions',
            label: '配置历史',
            children: (
                <Card bordered={false} title="版本历史">
                    <Spin spinning={versionLoading}>
                        {versions.length > 0 ? (
                            <Table
                                columns={versionColumns}
                                dataSource={versions.map((version, index) => ({ ...version, key: index }))}
                                pagination={{ pageSize: 10 }}
                            />
                        ) : (
                            <Empty description="暂无版本历史" />
                        )}
                    </Spin>
                </Card>
            ),
        },
    ];

    return (
        <Tabs defaultActiveKey="details" items={items} />
    );
};

export default RouteDetailPanel; 