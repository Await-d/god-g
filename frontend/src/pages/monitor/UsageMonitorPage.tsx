/*
 * @Author: Await
 * @Date: 2025-03-30 16:26:11
 * @LastEditors: Await
 * @LastEditTime: 2025-03-30 18:45:20
 * @Description: 请填写简介
 */
import React, { useState } from 'react';
import { Card, Select, Breadcrumb, Tabs, Typography, Layout } from 'antd';
import { HomeOutlined, LineChartOutlined, DashboardOutlined } from '@ant-design/icons';
import { UsageMonitor } from '../../components/monitor';
import './styles.css';

const { TabPane } = Tabs;
const { Title } = Typography;
const { Content } = Layout;

/**
 * 使用情况监控页面
 * 
 * 集成UsageMonitor组件，提供路由选择和时间范围选择功能
 */
const UsageMonitorPage: React.FC = () => {
    const [selectedRoute, setSelectedRoute] = useState<string | undefined>(undefined);

    // 模拟的路由列表数据
    const routes = [
        { id: '1', name: '用户API' },
        { id: '2', name: '内容API' },
        { id: '3', name: '媒体API' },
        { id: '4', name: '认证API' },
        { id: '5', name: '统计API' },
    ];

    return (
        <Content className="usage-monitor-page">
            <div className="page-header">
                <Breadcrumb>
                    <Breadcrumb.Item>
                        <a href="/dashboard">
                            <HomeOutlined /> 首页
                        </a>
                    </Breadcrumb.Item>
                    <Breadcrumb.Item>
                        <a href="/monitor">
                            <DashboardOutlined /> 监控中心
                        </a>
                    </Breadcrumb.Item>
                    <Breadcrumb.Item>
                        <LineChartOutlined /> 使用情况
                    </Breadcrumb.Item>
                </Breadcrumb>
                <Title level={2} className="page-title">使用情况监控</Title>
            </div>

            <Card className="route-selector-card" variant="default">
                <div className="route-selector">
                    <span>选择要监控的路由：</span>
                    <Select
                        placeholder="所有路由"
                        className="route-select"
                        onChange={value => setSelectedRoute(value)}
                        allowClear
                        options={[
                            { label: '所有路由', value: undefined },
                            ...routes.map(route => ({ label: route.name, value: route.id })),
                        ]}
                    />
                </div>
            </Card>

            <Tabs defaultActiveKey="realtime" className="monitor-tabs">
                <TabPane tab="实时监控" key="realtime">
                    <div className="tab-content">
                        <UsageMonitor
                            routeId={selectedRoute}
                            refreshInterval={30000}
                            timeRange="1h"
                        />
                    </div>
                </TabPane>
                <TabPane tab="历史趋势" key="history">
                    <Card className="placeholder-card" variant="borderless">
                        <div className="placeholder-content">
                            历史趋势分析功能正在开发中...
                        </div>
                    </Card>
                </TabPane>
                <TabPane tab="配额分析" key="quota">
                    <Card className="placeholder-card" variant="borderless">
                        <div className="placeholder-content">
                            配额分析功能正在开发中...
                        </div>
                    </Card>
                </TabPane>
            </Tabs>
        </Content>
    );
};

export default UsageMonitorPage; 