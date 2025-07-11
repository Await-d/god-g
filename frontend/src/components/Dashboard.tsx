import React, { useState, useEffect } from 'react';
import { Card, Row, Col, Statistic, Table, Progress, Typography, Divider, Alert } from 'antd';
import {
    ApiOutlined,
    ClockCircleOutlined,
    UserOutlined,
    RiseOutlined,
    FallOutlined
} from '@ant-design/icons';
import type { ColumnsType } from 'antd/es/table';

const { Title } = Typography;

// 定义路由访问记录类型
interface RouteAccessRecord {
    key: string;
    routeName: string;
    path: string;
    accessCount: number;
    responseTime: number;
    successRate: number;
}

// 模拟数据
const recentAccessData: RouteAccessRecord[] = [
    {
        key: '1',
        routeName: '用户登录',
        path: '/api/auth/login',
        accessCount: 1243,
        responseTime: 56,
        successRate: 99.8,
    },
    {
        key: '2',
        routeName: '用户注册',
        path: '/api/auth/register',
        accessCount: 890,
        responseTime: 78,
        successRate: 99.5,
    },
    {
        key: '3',
        routeName: '获取用户信息',
        path: '/api/users/info',
        accessCount: 2546,
        responseTime: 45,
        successRate: 100,
    },
    {
        key: '4',
        routeName: '产品列表',
        path: '/api/products',
        accessCount: 3120,
        responseTime: 102,
        successRate: 98.7,
    },
    {
        key: '5',
        routeName: '订单创建',
        path: '/api/orders/create',
        accessCount: 765,
        responseTime: 134,
        successRate: 97.2,
    },
];

const Dashboard: React.FC = () => {
    const [loading, setLoading] = useState(true);
    const [statistics, setStatistics] = useState({
        totalRoutes: 0,
        activeRoutes: 0,
        totalAccess: 0,
        avgResponseTime: 0,
        newUsers: 0,
        totalUsers: 0,
        cpuUsage: 0,
        memoryUsage: 0,
    });

    // 模拟加载数据
    useEffect(() => {
        const timer = setTimeout(() => {
            setStatistics({
                totalRoutes: 127,
                activeRoutes: 98,
                totalAccess: 257462,
                avgResponseTime: 67,
                newUsers: 142,
                totalUsers: 4328,
                cpuUsage: 32,
                memoryUsage: 47,
            });
            setLoading(false);
        }, 1000);

        return () => clearTimeout(timer);
    }, []);

    // 定义表格列
    const columns: ColumnsType<RouteAccessRecord> = [
        {
            title: '路由名称',
            dataIndex: 'routeName',
            key: 'routeName',
        },
        {
            title: '路径',
            dataIndex: 'path',
            key: 'path',
            render: (text) => <code>{text}</code>,
        },
        {
            title: '访问次数',
            dataIndex: 'accessCount',
            key: 'accessCount',
            sorter: (a, b) => a.accessCount - b.accessCount,
        },
        {
            title: '平均响应时间(ms)',
            dataIndex: 'responseTime',
            key: 'responseTime',
            sorter: (a, b) => a.responseTime - b.responseTime,
            render: (value) => (
                <span style={{ color: value > 100 ? '#f5222d' : value > 70 ? '#faad14' : '#52c41a' }}>
                    {value}
                </span>
            ),
        },
        {
            title: '成功率',
            dataIndex: 'successRate',
            key: 'successRate',
            render: (value) => (
                <Progress
                    percent={value}
                    size="small"
                    status={value < 95 ? 'exception' : 'normal'}
                    format={(percent) => `${percent?.toFixed(1)}%`}
                />
            ),
        },
    ];

    return (
        <div>
            <Title level={2}>系统概览</Title>

            <Alert
                message="系统运行正常"
                description="所有服务组件正常运行，最近系统更新于2023-07-15"
                type="success"
                showIcon
                style={{ marginBottom: 24 }}
            />

            <Row gutter={[16, 16]}>
                <Col span={6}>
                    <Card loading={loading} hoverable>
                        <Statistic
                            title="路由总数"
                            value={statistics.totalRoutes}
                            prefix={<ApiOutlined />}
                            suffix={<small>/ {statistics.activeRoutes} 活跃</small>}
                        />
                    </Card>
                </Col>
                <Col span={6}>
                    <Card loading={loading} hoverable>
                        <Statistic
                            title="总访问量"
                            value={statistics.totalAccess}
                            prefix={<RiseOutlined />}
                            valueStyle={{ color: '#3f8600' }}
                        />
                    </Card>
                </Col>
                <Col span={6}>
                    <Card loading={loading} hoverable>
                        <Statistic
                            title="平均响应时间"
                            value={statistics.avgResponseTime}
                            prefix={<ClockCircleOutlined />}
                            suffix="ms"
                            valueStyle={{ color: statistics.avgResponseTime > 100 ? '#cf1322' : '#3f8600' }}
                        />
                    </Card>
                </Col>
                <Col span={6}>
                    <Card loading={loading} hoverable>
                        <Statistic
                            title="新增用户"
                            value={statistics.newUsers}
                            prefix={<UserOutlined />}
                            suffix={<small>/ {statistics.totalUsers} 总用户</small>}
                        />
                    </Card>
                </Col>
            </Row>

            <Divider />

            <Row gutter={[16, 16]}>
                <Col span={12}>
                    <Card
                        title="系统资源使用"
                        loading={loading}
                    >
                        <Row gutter={16}>
                            <Col span={12}>
                                <Statistic
                                    title="CPU 使用率"
                                    value={statistics.cpuUsage}
                                    suffix="%"
                                    valueStyle={{ color: statistics.cpuUsage > 80 ? '#cf1322' : '#3f8600' }}
                                />
                                <Progress
                                    percent={statistics.cpuUsage}
                                    status={statistics.cpuUsage > 80 ? 'exception' : 'normal'}
                                    strokeColor={{
                                        '0%': '#108ee9',
                                        '100%': statistics.cpuUsage > 80 ? '#cf1322' : '#87d068',
                                    }}
                                />
                            </Col>
                            <Col span={12}>
                                <Statistic
                                    title="内存使用率"
                                    value={statistics.memoryUsage}
                                    suffix="%"
                                    valueStyle={{ color: statistics.memoryUsage > 80 ? '#cf1322' : '#3f8600' }}
                                />
                                <Progress
                                    percent={statistics.memoryUsage}
                                    status={statistics.memoryUsage > 80 ? 'exception' : 'normal'}
                                    strokeColor={{
                                        '0%': '#108ee9',
                                        '100%': statistics.memoryUsage > 80 ? '#cf1322' : '#87d068',
                                    }}
                                />
                            </Col>
                        </Row>
                    </Card>
                </Col>

                <Col span={12}>
                    <Card
                        title="系统状态"
                        loading={loading}
                    >
                        <Row gutter={[16, 16]}>
                            <Col span={8}>
                                <Statistic
                                    title="在线用户"
                                    value={237}
                                    valueStyle={{ color: '#3f8600' }}
                                />
                            </Col>
                            <Col span={8}>
                                <Statistic
                                    title="今日请求"
                                    value={8432}
                                    valueStyle={{ color: '#3f8600' }}
                                />
                            </Col>
                            <Col span={8}>
                                <Statistic
                                    title="错误率"
                                    value={0.6}
                                    suffix="%"
                                    precision={1}
                                    valueStyle={{ color: '#cf1322' }}
                                />
                            </Col>
                        </Row>
                    </Card>
                </Col>
            </Row>

            <Divider />

            <Card title="热门路由访问统计" style={{ marginTop: 16 }}>
                <Table
                    columns={columns}
                    dataSource={recentAccessData}
                    pagination={false}
                    loading={loading}
                />
            </Card>
        </div>
    );
};

export default Dashboard; 