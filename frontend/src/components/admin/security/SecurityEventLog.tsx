import React, { useEffect, useState } from 'react';
import {
    Card,
    Table,
    Space,
    Tag,
    Button,
    Select,
    DatePicker,
    Input,
    message,
    Badge,
    Tooltip,
    Modal,
    Typography,
    Descriptions,
    Row,
    Col,
    Statistic
} from 'antd';
import {
    ReloadOutlined,
    EyeOutlined,
    CheckCircleOutlined,
    ExclamationCircleOutlined,
    FilterOutlined,
    ClearOutlined
} from '@ant-design/icons';
import { ColumnsType } from 'antd/es/table';
import dayjs, { Dayjs } from 'dayjs';
import securityService, { SecurityEvent } from '@/services/securityService';

const { Option } = Select;
const { RangePicker } = DatePicker;
const { Search } = Input;
const { Text } = Typography;

interface SecurityEventLogProps {}

const SecurityEventLog: React.FC<SecurityEventLogProps> = () => {
    const [events, setEvents] = useState<SecurityEvent[]>([]);
    const [loading, setLoading] = useState<boolean>(false);
    const [selectedEvent, setSelectedEvent] = useState<SecurityEvent | null>(null);
    const [detailModalVisible, setDetailModalVisible] = useState<boolean>(false);
    const [pagination, setPagination] = useState({ current: 1, pageSize: 10, total: 0 });
    
    // 过滤器状态
    const [filters, setFilters] = useState<{
        severity?: 'low' | 'medium' | 'high' | 'critical';
        eventType?: string;
        handled?: boolean;
        dateRange?: [Dayjs, Dayjs];
        search?: string;
    }>({});

    const severityOptions = [
        { value: 'low', label: '低', color: 'success' },
        { value: 'medium', label: '中', color: 'warning' },
        { value: 'high', label: '高', color: 'error' },
        { value: 'critical', label: '严重', color: 'error' }
    ];

    const eventTypeOptions = [
        'RateLimit_Violation',
        'IP_Access_Denied',
        'Suspicious_Activity',
        'Brute_Force_Attempt',
        'DDoS_Attack',
        'Malicious_Request',
        'Authentication_Failure',
        'Authorization_Failure'
    ];

    const fetchEvents = async (page = 1, size = 10, currentFilters = filters) => {
        setLoading(true);
        try {
            const params: any = {
                pageIndex: page - 1,
                pageSize: size,
                severity: currentFilters.severity,
                eventType: currentFilters.eventType,
                handled: currentFilters.handled,
                search: currentFilters.search
            };

            if (currentFilters.dateRange) {
                params.startDate = currentFilters.dateRange[0].toISOString();
                params.endDate = currentFilters.dateRange[1].toISOString();
            }

            const response = await securityService.getSecurityEvents(params);
            if (response) {
                setEvents(response.items);
                setPagination({
                    current: page,
                    pageSize: size,
                    total: response.totalCount
                });
            }
        } catch (error) {
            message.error('获取安全事件失败');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchEvents();
    }, []);

    const handleMarkAsHandled = async (eventId: string) => {
        try {
            await securityService.markEventAsHandled(eventId);
            message.success('事件已标记为已处理');
            fetchEvents(pagination.current, pagination.pageSize);
        } catch (error) {
            message.error('标记事件失败');
        }
    };

    const handleViewDetail = (event: SecurityEvent) => {
        setSelectedEvent(event);
        setDetailModalVisible(true);
    };

    const handleFilterChange = (key: string, value: any) => {
        const newFilters = { ...filters, [key]: value };
        setFilters(newFilters);
        fetchEvents(1, pagination.pageSize, newFilters);
    };

    const handleClearFilters = () => {
        const clearedFilters = {};
        setFilters(clearedFilters);
        fetchEvents(1, pagination.pageSize, clearedFilters);
    };

    const getSeverityColor = (severity: string) => {
        const option = severityOptions.find(opt => opt.value === severity);
        return option?.color || 'default';
    };

    const getSeverityText = (severity: string) => {
        const option = severityOptions.find(opt => opt.value === severity);
        return option?.label || severity;
    };

    const getEventTypeColor = (eventType: string) => {
        const colorMap: Record<string, string> = {
            'RateLimit_Violation': 'orange',
            'IP_Access_Denied': 'red',
            'Suspicious_Activity': 'purple',
            'Brute_Force_Attempt': 'red',
            'DDoS_Attack': 'red',
            'Malicious_Request': 'red',
            'Authentication_Failure': 'orange',
            'Authorization_Failure': 'orange'
        };
        return colorMap[eventType] || 'blue';
    };

    const getEventTypeText = (eventType: string) => {
        const textMap: Record<string, string> = {
            'RateLimit_Violation': '频率限制违规',
            'IP_Access_Denied': 'IP访问拒绝',
            'Suspicious_Activity': '可疑活动',
            'Brute_Force_Attempt': '暴力破解尝试',
            'DDoS_Attack': 'DDoS攻击',
            'Malicious_Request': '恶意请求',
            'Authentication_Failure': '认证失败',
            'Authorization_Failure': '授权失败'
        };
        return textMap[eventType] || eventType;
    };

    const columns: ColumnsType<SecurityEvent> = [
        {
            title: '时间',
            dataIndex: 'timestamp',
            key: 'timestamp',
            width: 160,
            render: (date) => (
                <Tooltip title={new Date(date).toLocaleString()}>
                    <span>{dayjs(date).format('MM-DD HH:mm:ss')}</span>
                </Tooltip>
            ),
            sorter: (a, b) => new Date(a.timestamp).getTime() - new Date(b.timestamp).getTime(),
            defaultSortOrder: 'descend'
        },
        {
            title: '事件类型',
            dataIndex: 'eventType',
            key: 'eventType',
            width: 140,
            render: (type) => (
                <Tag color={getEventTypeColor(type)}>
                    {getEventTypeText(type)}
                </Tag>
            )
        },
        {
            title: '严重性',
            dataIndex: 'severity',
            key: 'severity',
            width: 100,
            render: (severity) => (
                <Badge 
                    status={getSeverityColor(severity) as any} 
                    text={getSeverityText(severity)} 
                />
            ),
            filters: severityOptions.map(opt => ({ text: opt.label, value: opt.value })),
            onFilter: (value, record) => record.severity === value
        },
        {
            title: 'IP地址',
            dataIndex: 'ipAddress',
            key: 'ipAddress',
            width: 130,
            render: (ip) => (
                <code style={{ fontSize: '12px', background: '#f5f5f5', padding: '2px 4px' }}>
                    {ip}
                </code>
            )
        },
        {
            title: '端点',
            dataIndex: 'endpoint',
            key: 'endpoint',
            ellipsis: true,
            render: (endpoint) => (
                <Tooltip title={endpoint}>
                    <code style={{ fontSize: '12px' }}>{endpoint}</code>
                </Tooltip>
            )
        },
        {
            title: '方法',
            dataIndex: 'method',
            key: 'method',
            width: 80,
            render: (method) => (
                <Tag color="blue" style={{ fontSize: '11px' }}>{method}</Tag>
            )
        },
        {
            title: '状态',
            dataIndex: 'handled',
            key: 'handled',
            width: 90,
            render: (handled) => (
                <Badge 
                    status={handled ? 'success' : 'error'} 
                    text={handled ? '已处理' : '待处理'} 
                />
            ),
            filters: [
                { text: '已处理', value: true },
                { text: '待处理', value: false }
            ],
            onFilter: (value, record) => record.handled === value
        },
        {
            title: '操作',
            key: 'actions',
            width: 120,
            render: (_, record) => (
                <Space size="small">
                    <Tooltip title="查看详情">
                        <Button
                            type="text"
                            size="small"
                            icon={<EyeOutlined />}
                            onClick={() => handleViewDetail(record)}
                        />
                    </Tooltip>
                    {!record.handled && (
                        <Tooltip title="标记为已处理">
                            <Button
                                type="text"
                                size="small"
                                icon={<CheckCircleOutlined />}
                                onClick={() => handleMarkAsHandled(record.id)}
                                style={{ color: '#52c41a' }}
                            />
                        </Tooltip>
                    )}
                </Space>
            )
        }
    ];

    // 统计数据
    const totalEvents = pagination.total;
    const handledEvents = events.filter(e => e.handled).length;
    const pendingEvents = events.filter(e => !e.handled).length;
    const criticalEvents = events.filter(e => e.severity === 'critical').length;

    return (
        <div>
            {/* 统计概览 */}
            <Row gutter={[16, 16]} style={{ marginBottom: '16px' }}>
                <Col xs={24} sm={6}>
                    <Card size="small">
                        <Statistic 
                            title="总事件数" 
                            value={totalEvents} 
                            prefix={<ExclamationCircleOutlined />} 
                        />
                    </Card>
                </Col>
                <Col xs={24} sm={6}>
                    <Card size="small">
                        <Statistic 
                            title="待处理事件" 
                            value={pendingEvents} 
                            prefix={<Badge status="error" />} 
                            valueStyle={{ color: '#ff4d4f' }}
                        />
                    </Card>
                </Col>
                <Col xs={24} sm={6}>
                    <Card size="small">
                        <Statistic 
                            title="已处理事件" 
                            value={handledEvents} 
                            prefix={<Badge status="success" />} 
                            valueStyle={{ color: '#52c41a' }}
                        />
                    </Card>
                </Col>
                <Col xs={24} sm={6}>
                    <Card size="small">
                        <Statistic 
                            title="严重事件" 
                            value={criticalEvents} 
                            prefix={<ExclamationCircleOutlined />} 
                            valueStyle={{ color: '#ff4d4f' }}
                        />
                    </Card>
                </Col>
            </Row>

            <Card
                title="安全事件日志"
                extra={
                    <Button
                        icon={<ReloadOutlined />}
                        onClick={() => fetchEvents(pagination.current, pagination.pageSize)}
                        loading={loading}
                    >
                        刷新
                    </Button>
                }
            >
                {/* 过滤器 */}
                <div style={{ 
                    marginBottom: '16px', 
                    padding: '16px', 
                    background: '#fafafa', 
                    borderRadius: '6px' 
                }}>
                    <Row gutter={[16, 8]}>
                        <Col xs={24} sm={12} md={6}>
                            <label style={{ display: 'block', marginBottom: '4px', fontSize: '12px' }}>
                                严重性
                            </label>
                            <Select
                                placeholder="选择严重性"
                                allowClear
                                style={{ width: '100%' }}
                                value={filters.severity}
                                onChange={(value) => handleFilterChange('severity', value)}
                            >
                                {severityOptions.map(opt => (
                                    <Option key={opt.value} value={opt.value}>
                                        <Badge status={opt.color as any} text={opt.label} />
                                    </Option>
                                ))}
                            </Select>
                        </Col>
                        <Col xs={24} sm={12} md={6}>
                            <label style={{ display: 'block', marginBottom: '4px', fontSize: '12px' }}>
                                事件类型
                            </label>
                            <Select
                                placeholder="选择事件类型"
                                allowClear
                                style={{ width: '100%' }}
                                value={filters.eventType}
                                onChange={(value) => handleFilterChange('eventType', value)}
                            >
                                {eventTypeOptions.map(type => (
                                    <Option key={type} value={type}>
                                        {getEventTypeText(type)}
                                    </Option>
                                ))}
                            </Select>
                        </Col>
                        <Col xs={24} sm={12} md={6}>
                            <label style={{ display: 'block', marginBottom: '4px', fontSize: '12px' }}>
                                处理状态
                            </label>
                            <Select
                                placeholder="选择处理状态"
                                allowClear
                                style={{ width: '100%' }}
                                value={filters.handled}
                                onChange={(value) => handleFilterChange('handled', value)}
                            >
                                <Option value={false}>
                                    <Badge status="error" text="待处理" />
                                </Option>
                                <Option value={true}>
                                    <Badge status="success" text="已处理" />
                                </Option>
                            </Select>
                        </Col>
                        <Col xs={24} sm={12} md={6}>
                            <label style={{ display: 'block', marginBottom: '4px', fontSize: '12px' }}>
                                时间范围
                            </label>
                            <RangePicker
                                style={{ width: '100%' }}
                                value={filters.dateRange}
                                onChange={(dates) => handleFilterChange('dateRange', dates)}
                                showTime
                                format="MM-DD HH:mm"
                            />
                        </Col>
                    </Row>
                    <Row gutter={[16, 8]} style={{ marginTop: '8px' }}>
                        <Col xs={24} sm={18}>
                            <label style={{ display: 'block', marginBottom: '4px', fontSize: '12px' }}>
                                搜索
                            </label>
                            <Search
                                placeholder="搜索IP地址、端点或描述"
                                value={filters.search}
                                onChange={(e) => handleFilterChange('search', e.target.value || undefined)}
                                onSearch={(value) => handleFilterChange('search', value || undefined)}
                                allowClear
                            />
                        </Col>
                        <Col xs={24} sm={6} style={{ display: 'flex', alignItems: 'end' }}>
                            <Space>
                                <Button
                                    icon={<FilterOutlined />}
                                    onClick={() => fetchEvents(1, pagination.pageSize)}
                                >
                                    应用过滤器
                                </Button>
                                <Button
                                    icon={<ClearOutlined />}
                                    onClick={handleClearFilters}
                                >
                                    清空过滤器
                                </Button>
                            </Space>
                        </Col>
                    </Row>
                </div>

                <Table
                    columns={columns}
                    dataSource={events}
                    loading={loading}
                    rowKey="id"
                    size="small"
                    pagination={{
                        current: pagination.current,
                        pageSize: pagination.pageSize,
                        total: pagination.total,
                        showSizeChanger: true,
                        showQuickJumper: true,
                        showTotal: (total, range) => `第 ${range?.[0]}-${range?.[1]} 条，共 ${total} 条`,
                        onChange: (page, size) => fetchEvents(page, size || 10)
                    }}
                    rowClassName={(record) => 
                        !record.handled && record.severity === 'critical' ? 'critical-event-row' : ''
                    }
                />
            </Card>

            {/* 事件详情模态框 */}
            <Modal
                title="安全事件详情"
                open={detailModalVisible}
                onCancel={() => setDetailModalVisible(false)}
                width={800}
                footer={[
                    <Button key="close" onClick={() => setDetailModalVisible(false)}>
                        关闭
                    </Button>,
                    selectedEvent && !selectedEvent.handled && (
                        <Button
                            key="handle"
                            type="primary"
                            icon={<CheckCircleOutlined />}
                            onClick={() => {
                                if (selectedEvent) {
                                    handleMarkAsHandled(selectedEvent.id);
                                    setDetailModalVisible(false);
                                }
                            }}
                        >
                            标记为已处理
                        </Button>
                    )
                ]}
            >
                {selectedEvent && (
                    <Descriptions column={2} bordered size="small">
                        <Descriptions.Item label="事件ID" span={2}>
                            <code>{selectedEvent.id}</code>
                        </Descriptions.Item>
                        <Descriptions.Item label="事件类型">
                            <Tag color={getEventTypeColor(selectedEvent.eventType)}>
                                {getEventTypeText(selectedEvent.eventType)}
                            </Tag>
                        </Descriptions.Item>
                        <Descriptions.Item label="严重性">
                            <Badge 
                                status={getSeverityColor(selectedEvent.severity) as any} 
                                text={getSeverityText(selectedEvent.severity)} 
                            />
                        </Descriptions.Item>
                        <Descriptions.Item label="IP地址">
                            <code>{selectedEvent.ipAddress}</code>
                        </Descriptions.Item>
                        <Descriptions.Item label="User Agent" span={1}>
                            <Text ellipsis style={{ maxWidth: '200px' }} title={selectedEvent.userAgent}>
                                {selectedEvent.userAgent}
                            </Text>
                        </Descriptions.Item>
                        <Descriptions.Item label="端点">
                            <code>{selectedEvent.endpoint}</code>
                        </Descriptions.Item>
                        <Descriptions.Item label="HTTP方法">
                            <Tag color="blue">{selectedEvent.method}</Tag>
                        </Descriptions.Item>
                        <Descriptions.Item label="发生时间" span={2}>
                            {new Date(selectedEvent.timestamp).toLocaleString()}
                        </Descriptions.Item>
                        <Descriptions.Item label="处理状态" span={2}>
                            <Badge 
                                status={selectedEvent.handled ? 'success' : 'error'} 
                                text={selectedEvent.handled ? '已处理' : '待处理'} 
                            />
                        </Descriptions.Item>
                        <Descriptions.Item label="描述" span={2}>
                            <Text>{selectedEvent.description}</Text>
                        </Descriptions.Item>
                    </Descriptions>
                )}
            </Modal>

            <style>{`
                .critical-event-row {
                    background-color: #fff2f0 !important;
                }
                .critical-event-row:hover {
                    background-color: #ffede8 !important;
                }
            `}</style>
        </div>
    );
};

export default SecurityEventLog;