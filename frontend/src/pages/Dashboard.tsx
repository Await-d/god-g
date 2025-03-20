import React from 'react';
import { Row, Col, Card, Statistic, Typography, Table } from 'antd';
import {
    ApiOutlined,
    PictureOutlined,
    UserOutlined,
    LineChartOutlined
} from '@ant-design/icons';

const { Title } = Typography;

const Dashboard: React.FC = () => {
    // 模拟数据
    const recentRoutesData = [
        {
            key: '1',
            name: '图片API',
            path: '/api/images/random',
            method: 'GET',
            hits: 1254,
        },
        {
            key: '2',
            name: '视频API',
            path: '/api/videos/featured',
            method: 'GET',
            hits: 876,
        },
        {
            key: '3',
            name: '文本API',
            path: '/api/texts/quote',
            method: 'GET',
            hits: 543,
        },
    ];

    const columns = [
        {
            title: '路由名称',
            dataIndex: 'name',
            key: 'name',
        },
        {
            title: '路径',
            dataIndex: 'path',
            key: 'path',
        },
        {
            title: '方法',
            dataIndex: 'method',
            key: 'method',
        },
        {
            title: '访问次数',
            dataIndex: 'hits',
            key: 'hits',
        },
    ];

    return (
        <div>
            <Title level={2}>控制台</Title>
            <Row gutter={16}>
                <Col span={6}>
                    <Card>
                        <Statistic
                            title="动态路由总数"
                            value={42}
                            prefix={<ApiOutlined />}
                        />
                    </Card>
                </Col>
                <Col span={6}>
                    <Card>
                        <Statistic
                            title="媒体资源总数"
                            value={1328}
                            prefix={<PictureOutlined />}
                        />
                    </Card>
                </Col>
                <Col span={6}>
                    <Card>
                        <Statistic
                            title="活跃API令牌"
                            value={16}
                            prefix={<UserOutlined />}
                        />
                    </Card>
                </Col>
                <Col span={6}>
                    <Card>
                        <Statistic
                            title="本周API调用"
                            value={8846}
                            prefix={<LineChartOutlined />}
                        />
                    </Card>
                </Col>
            </Row>

            <div style={{ marginTop: 20 }}>
                <Title level={4}>热门API路由</Title>
                <Table dataSource={recentRoutesData} columns={columns} />
            </div>
        </div>
    );
};

export default Dashboard; 