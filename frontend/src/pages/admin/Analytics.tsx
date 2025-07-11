import React, { useState } from 'react';
import {
    Typography,
    Row,
    Col,
    Card,
    Statistic,
    Table,
    DatePicker,
    Button,
    Tabs,
    Select,
    Radio,
    Space,
    Divider
} from 'antd';
import {
    BarChartOutlined,
    LineChartOutlined,
    PieChartOutlined,
    DownloadOutlined,
    ReloadOutlined,
    GlobalOutlined,
    ClockCircleOutlined,
    UserOutlined
} from '@ant-design/icons';

const { Title } = Typography;
const { RangePicker } = DatePicker;
const { TabPane } = Tabs;
const { Option } = Select;

interface AccessLogData {
    key: string;
    route: string;
    method: string;
    statusCode: number;
    responseTime: number;
    ip: string;
    country: string;
    timestamp: string;
}

const Analytics: React.FC = () => {
    const [activeTab, setActiveTab] = useState('overview');
    const [dateRange, setDateRange] = useState([null, null]);
    const [chartType, setChartType] = useState('daily');

    // 模拟数据
    const accessLogsData: AccessLogData[] = [
        {
            key: '1',
            route: '/api/images/random',
            method: 'GET',
            statusCode: 200,
            responseTime: 85,
            ip: '192.168.1.1',
            country: '中国',
            timestamp: '2023-03-15 14:32:45'
        },
        {
            key: '2',
            route: '/api/videos/daily',
            method: 'GET',
            statusCode: 200,
            responseTime: 120,
            ip: '192.168.1.2',
            country: '美国',
            timestamp: '2023-03-15 14:30:12'
        },
        {
            key: '3',
            route: '/api/quotes/random',
            method: 'GET',
            statusCode: 404,
            responseTime: 45,
            ip: '192.168.1.3',
            country: '日本',
            timestamp: '2023-03-15 14:28:36'
        },
        {
            key: '4',
            route: '/api/images/upload',
            method: 'POST',
            statusCode: 201,
            responseTime: 230,
            ip: '192.168.1.4',
            country: '德国',
            timestamp: '2023-03-15 14:25:54'
        },
        {
            key: '5',
            route: '/api/images/random',
            method: 'GET',
            statusCode: 200,
            responseTime: 78,
            ip: '192.168.1.5',
            country: '英国',
            timestamp: '2023-03-15 14:22:18'
        },
    ];

    const columns = [
        {
            title: '路由',
            dataIndex: 'route',
            key: 'route',
        },
        {
            title: '方法',
            dataIndex: 'method',
            key: 'method',
        },
        {
            title: '状态码',
            dataIndex: 'statusCode',
            key: 'statusCode',
            render: (statusCode: number) => {
                let color = 'green';
                if (statusCode >= 400) color = 'red';
                else if (statusCode >= 300) color = 'orange';
                return <span style={{ color }}>{statusCode}</span>;
            },
        },
        {
            title: '响应时间(ms)',
            dataIndex: 'responseTime',
            key: 'responseTime',
        },
        {
            title: 'IP地址',
            dataIndex: 'ip',
            key: 'ip',
        },
        {
            title: '国家/地区',
            dataIndex: 'country',
            key: 'country',
        },
        {
            title: '时间',
            dataIndex: 'timestamp',
            key: 'timestamp',
        },
    ];

    return (
        <div>
            <Title level={2}>数据分析</Title>

            <div style={{ marginBottom: 16 }}>
                <Space size="large">
                    <RangePicker onChange={(dates) => setDateRange(dates as any)} />
                    <Button type="primary" icon={<ReloadOutlined />}>刷新数据</Button>
                    <Button icon={<DownloadOutlined />}>导出报表</Button>
                </Space>
            </div>

            <Tabs activeKey={activeTab} onChange={setActiveTab}>
                <TabPane tab="概览" key="overview">
                    <Row gutter={16}>
                        <Col span={6}>
                            <Card>
                                <Statistic
                                    title="总请求数"
                                    value={8846}
                                    prefix={<BarChartOutlined />}
                                />
                            </Card>
                        </Col>
                        <Col span={6}>
                            <Card>
                                <Statistic
                                    title="平均响应时间"
                                    value={112}
                                    suffix="ms"
                                    prefix={<ClockCircleOutlined />}
                                />
                            </Card>
                        </Col>
                        <Col span={6}>
                            <Card>
                                <Statistic
                                    title="独立访问IP"
                                    value={254}
                                    prefix={<GlobalOutlined />}
                                />
                            </Card>
                        </Col>
                        <Col span={6}>
                            <Card>
                                <Statistic
                                    title="API调用成功率"
                                    value={98.5}
                                    suffix="%"
                                    prefix={<PieChartOutlined />}
                                />
                            </Card>
                        </Col>
                    </Row>

                    <Divider />

                    <div style={{ marginBottom: 16 }}>
                        <Title level={4}>访问趋势</Title>
                        <div style={{ marginBottom: 16 }}>
                            <Radio.Group value={chartType} onChange={(e) => setChartType(e.target.value)}>
                                <Radio.Button value="hourly">小时</Radio.Button>
                                <Radio.Button value="daily">天</Radio.Button>
                                <Radio.Button value="weekly">周</Radio.Button>
                                <Radio.Button value="monthly">月</Radio.Button>
                            </Radio.Group>
                        </div>
                        <div style={{ height: 300, background: '#f0f0f0', display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
                            {/* 实际项目中这里应该使用图表组件，例如 ECharts 或 Recharts */}
                            <p>此处应该展示 {chartType} 访问趋势图表</p>
                        </div>
                    </div>
                </TabPane>

                <TabPane tab="访问日志" key="logs">
                    <Table columns={columns} dataSource={accessLogsData} />
                </TabPane>

                <TabPane tab="用户画像" key="profiles">
                    <div style={{ marginBottom: 16 }}>
                        <Title level={4}>用户地区分布</Title>
                        <div style={{ height: 300, background: '#f0f0f0', display: 'flex', alignItems: 'center', justifyContent: 'center', marginBottom: 20 }}>
                            {/* 实际项目中这里应该使用地图可视化组件 */}
                            <p>此处应该展示地区分布地图</p>
                        </div>
                    </div>

                    <Row gutter={16}>
                        <Col span={12}>
                            <Card title="热门设备类型">
                                <div style={{ height: 200, background: '#f0f0f0', display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
                                    <p>设备类型饼图</p>
                                </div>
                            </Card>
                        </Col>
                        <Col span={12}>
                            <Card title="热门浏览器">
                                <div style={{ height: 200, background: '#f0f0f0', display: 'flex', alignItems: 'center', justifyContent: 'center' }}>
                                    <p>浏览器饼图</p>
                                </div>
                            </Card>
                        </Col>
                    </Row>
                </TabPane>

                <TabPane tab="自定义报表" key="reports">
                    <Row gutter={16}>
                        <Col span={6}>
                            <Card title="选择报表类型">
                                <Select defaultValue="traffic" style={{ width: '100%' }}>
                                    <Option value="traffic">流量报表</Option>
                                    <Option value="performance">性能报表</Option>
                                    <Option value="errors">错误报表</Option>
                                    <Option value="users">用户报表</Option>
                                </Select>
                            </Card>
                        </Col>
                        <Col span={18}>
                            <Card title="配置报表维度">
                                <p>此处为报表配置选项</p>
                            </Card>
                        </Col>
                    </Row>
                </TabPane>
            </Tabs>
        </div>
    );
};

export default Analytics; 