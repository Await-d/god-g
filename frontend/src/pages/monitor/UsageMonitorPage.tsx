import React, { useState, useEffect } from 'react';
import { Card, Select, Breadcrumb, Tabs, Typography, Layout, Button, Space, DatePicker } from 'antd';
import { 
  HomeOutlined, 
  LineChartOutlined, 
  DashboardOutlined, 
  DownloadOutlined,
  FileExcelOutlined,
  FilePdfOutlined
} from '@ant-design/icons';
import { UsageMonitor } from '@/components/monitor';
import monitorService from '@/services/monitorService';
import dayjs from 'dayjs';
import './styles.css';

const { TabPane } = Tabs;
const { Title } = Typography;
const { Content } = Layout;
const { RangePicker } = DatePicker;

/**
 * 使用情况监控页面
 * 
 * 集成UsageMonitor组件，提供路由选择和时间范围选择功能
 */
const UsageMonitorPage: React.FC = () => {
  const [selectedRoute, setSelectedRoute] = useState<string | undefined>(undefined);
  const [routes, setRoutes] = useState<{ id: string; name: string; path: string }[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [dateRange, setDateRange] = useState<[dayjs.Dayjs, dayjs.Dayjs] | null>(null);
  const [exportLoading, setExportLoading] = useState<boolean>(false);
  const [activeTab, setActiveTab] = useState<string>('realtime');

  // 获取可用路由列表
  useEffect(() => {
    const fetchRoutes = async () => {
      try {
        setLoading(true);
        const response = await monitorService.getPopularApis('week', 'requests', 100);
        if (response?.items) {
          const routeList = response.items.map(route => ({
            id: `${route.path}:${route.method}`,
            name: `${route.method} ${route.path}`,
            path: route.path
          }));
          setRoutes(routeList);
        }
      } catch (error) {
        console.error('获取路由列表失败:', error);
      } finally {
        setLoading(false);
      }
    };

    fetchRoutes();
  }, []);

  // 处理导出报告
  const handleExport = async (format: 'csv' | 'excel' | 'pdf') => {
    if (!dateRange) {
      return;
    }

    try {
      setExportLoading(true);
      const startTime = dateRange[0].toISOString();
      const endTime = dateRange[1].toISOString();
      const response = await monitorService.exportMonitorData(
        'api-usage',
        format,
        startTime,
        endTime
      );

      if (response) {
        // 创建下载链接
        const url = window.URL.createObjectURL(new Blob([response]));
        const link = document.createElement('a');
        link.href = url;
        link.setAttribute('download', `api-usage-report-${dayjs().format('YYYY-MM-DD')}.${format}`);
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
      }
    } catch (error) {
      console.error('导出报告失败:', error);
    } finally {
      setExportLoading(false);
    }
  };

  // 生成报告
  const handleGenerateReport = async () => {
    if (!dateRange) {
      return;
    }

    try {
      setExportLoading(true);
      const reportRequest = {
        name: `API使用情况报告-${dayjs().format('YYYY-MM-DD')}`,
        type: 'api-usage',
        timeRange: {
          start: dateRange[0].toISOString(),
          end: dateRange[1].toISOString()
        },
        format: 'pdf',
        sections: ['overview', 'trends', 'top_resources', 'distribution']
      };

      const response = await monitorService.generateReport(reportRequest);
      if (response) {
        // 这里可以显示一个通知，告诉用户报告正在生成
        console.log('报告生成中，ID:', response.reportId);
      }
    } catch (error) {
      console.error('生成报告失败:', error);
    } finally {
      setExportLoading(false);
    }
  };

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

      <Card className="route-selector-card">
        <div className="route-selector">
          <span>选择要监控的路由：</span>
          <Select
            placeholder="所有路由"
            className="route-select"
            onChange={value => setSelectedRoute(value)}
            allowClear
            loading={loading}
            options={[
              { label: '所有路由', value: undefined },
              ...routes.map(route => ({ label: route.name, value: route.id })),
            ]}
            style={{ width: 300 }}
          />
        </div>
      </Card>

      <Tabs 
        defaultActiveKey="realtime" 
        className="monitor-tabs"
        onChange={(key) => setActiveTab(key)}
      >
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
          {activeTab === 'history' && (
            <Card className="export-card">
              <div className="export-controls">
                <Space>
                  <span>选择时间范围：</span>
                  <RangePicker
                    onChange={(dates) => setDateRange(dates as [dayjs.Dayjs, dayjs.Dayjs])}
                  />
                  <Button
                    type="primary"
                    icon={<DownloadOutlined />}
                    onClick={() => handleExport('csv')}
                    disabled={!dateRange || exportLoading}
                    loading={exportLoading}
                  >
                    导出CSV
                  </Button>
                  <Button
                    type="primary"
                    icon={<FileExcelOutlined />}
                    onClick={() => handleExport('excel')}
                    disabled={!dateRange || exportLoading}
                    loading={exportLoading}
                  >
                    导出Excel
                  </Button>
                  <Button
                    type="primary"
                    icon={<FilePdfOutlined />}
                    onClick={() => handleGenerateReport()}
                    disabled={!dateRange || exportLoading}
                    loading={exportLoading}
                  >
                    生成PDF报告
                  </Button>
                </Space>
              </div>
              <div className="history-content">
                {/* 这里可以集成历史趋势分析图表 */}
                <div className="placeholder-content">
                  历史趋势分析功能正在集成中...请先使用导出功能查看详细报告
                </div>
              </div>
            </Card>
          )}
        </TabPane>
        <TabPane tab="配额分析" key="quota">
          {activeTab === 'quota' && (
            <Card className="placeholder-card">
              <div className="quota-controls">
                <Space>
                  <span>配额类型：</span>
                  <Select
                    defaultValue="requests"
                    style={{ width: 120 }}
                    options={[
                      { label: '请求配额', value: 'requests' },
                      { label: '存储配额', value: 'storage' },
                      { label: '带宽配额', value: 'bandwidth' },
                    ]}
                  />
                </Space>
              </div>
              <div className="placeholder-content">
                配额分析功能正在集成中...
              </div>
            </Card>
          )}
        </TabPane>
      </Tabs>
    </Content>
  );
};

export default UsageMonitorPage;