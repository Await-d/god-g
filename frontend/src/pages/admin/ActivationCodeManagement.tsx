import React, { useState, useEffect } from 'react';
import {
    Card,
    Table,
    Button,
    Space,
    Input,
    Select,
    Tag,
    Modal,
    Form,
    DatePicker,
    InputNumber,
    Checkbox,
    Typography,
    Row,
    Col,
    Breadcrumb,
    Drawer,
    Tabs,
    message,
    Popconfirm,
    Tooltip,
    Upload,
    Dropdown,
    Badge
} from 'antd';
import {
    PlusOutlined,
    SearchOutlined,
    DownloadOutlined,
    DeleteOutlined,
    EditOutlined,
    EyeOutlined,
    ReloadOutlined,
    SettingOutlined,
    FileExcelOutlined,
    FilePdfOutlined,
    CopyOutlined,
    KeyOutlined,
    HomeOutlined,
    DatabaseOutlined,
    QrcodeOutlined,
    BarcodeOutlined,
    CloudUploadOutlined
} from '@ant-design/icons';
import type { ColumnsType } from 'antd/es/table';
import type { TableRowSelection } from 'antd/lib/table/interface';
import type { MenuProps } from 'antd';
import dayjs, { Dayjs } from 'dayjs';
import { QRCodeSVG } from 'qrcode.react';
import ActivationAnalytics from '@/components/admin/ActivationAnalytics';
import activationCodeService, {
    ActivationCode,
    ActivationCodeType,
    ActivationCodeStatus,
    BatchGenerateForm
} from '@/services/activationCodeService';

const { Search } = Input;
const { Option } = Select;
const { RangePicker } = DatePicker;
const { Title, Text, Paragraph } = Typography;
const { TabPane } = Tabs;


/**
 * 激活码管理页面组件
 * 提供完整的激活码管理功能，包括创建、编辑、删除、导出等
 */
const ActivationCodeManagement: React.FC = () => {
    const [loading, setLoading] = useState(false);
    const [activationCodes, setActivationCodes] = useState<ActivationCode[]>([]);
    const [selectedRowKeys, setSelectedRowKeys] = useState<React.Key[]>([]);
    const [searchText, setSearchText] = useState('');
    const [filterType, setFilterType] = useState<string>('all');
    const [filterStatus, setFilterStatus] = useState<string>('all');
    const [activeTab, setActiveTab] = useState('list');

    // 模态框状态
    const [createModalVisible, setCreateModalVisible] = useState(false);
    const [batchModalVisible, setBatchModalVisible] = useState(false);
    const [detailDrawerVisible, setDetailDrawerVisible] = useState(false);
    const [selectedCode, setSelectedCode] = useState<ActivationCode | null>(null);

    // 表单实例
    const [createForm] = Form.useForm();
    const [batchForm] = Form.useForm();

    // 分页状态
    const [pagination, setPagination] = useState({
        current: 1,
        pageSize: 10,
        total: 0
    });

    useEffect(() => {
        loadActivationCodes();
    }, [pagination.current, pagination.pageSize, searchText, filterType, filterStatus]);

    // 加载激活码数据
    const loadActivationCodes = async () => {
        setLoading(true);
        try {
            const query = {
                page: pagination.current,
                pageSize: pagination.pageSize,
                searchText: searchText || undefined,
                type: filterType !== 'all' ? filterType : undefined,
                status: filterStatus !== 'all' ? filterStatus : undefined
            };

            const result = await activationCodeService.getActivationCodes(query);

            setActivationCodes(result.items);
            setPagination(prev => ({
                ...prev,
                total: result.total,
                current: result.page,
                pageSize: result.pageSize
            }));
        } catch (error) {
            console.error('Failed to load activation codes:', error);
            message.error('加载激活码数据失败');

            // Fallback to empty data on error
            setActivationCodes([]);
            setPagination(prev => ({ ...prev, total: 0 }));
        } finally {
            setLoading(false);
        }
    };

    // 创建单个激活码
    const handleCreate = async (values: any) => {
        try {
            setLoading(true);
            await activationCodeService.createActivationCode(values);

            message.success('激活码创建成功');
            setCreateModalVisible(false);
            createForm.resetFields();
            await loadActivationCodes();
        } catch (error) {
            console.error('Failed to create activation code:', error);
            message.error('创建激活码失败');
        } finally {
            setLoading(false);
        }
    };

    // 批量生成激活码
    const handleBatchGenerate = async (values: BatchGenerateForm) => {
        try {
            setLoading(true);
            const codes = await activationCodeService.batchGenerateCodes(values);

            message.success(`成功生成 ${codes.length} 个激活码`);
            setBatchModalVisible(false);
            batchForm.resetFields();
            await loadActivationCodes();
        } catch (error) {
            console.error('Failed to batch generate codes:', error);
            message.error('批量生成失败');
        } finally {
            setLoading(false);
        }
    };

    // 删除激活码
    const handleDelete = async (ids: string[]) => {
        try {
            setLoading(true);
            await activationCodeService.deleteActivationCodes(ids);

            message.success(`成功删除 ${ids.length} 个激活码`);
            setSelectedRowKeys([]);
            await loadActivationCodes();
        } catch (error) {
            console.error('Failed to delete activation codes:', error);
            message.error('删除失败');
        } finally {
            setLoading(false);
        }
    };

    // 导出激活码
    const handleExport = async (format: 'excel' | 'pdf' = 'excel') => {
        try {
            setLoading(true);
            const options = {
                format,
                includeUsageHistory: true,
                types: filterType !== 'all' ? [filterType as any] : undefined,
                statuses: filterStatus !== 'all' ? [filterStatus as any] : undefined
            };

            const blob = await activationCodeService.exportCodes(options);

            // 创建下载链接
            const url = window.URL.createObjectURL(blob);
            const link = document.createElement('a');
            link.href = url;
            link.download = `activation-codes-${dayjs().format('YYYY-MM-DD')}.${format === 'excel' ? 'xlsx' : 'pdf'}`;
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
            window.URL.revokeObjectURL(url);

            message.success(`激活码数据已导出为 ${format.toUpperCase()} 格式`);
        } catch (error) {
            console.error('Failed to export activation codes:', error);
            message.error('导出失败');
        } finally {
            setLoading(false);
        }
    };

    // 复制激活码到剪贴板
    const handleCopy = (code: string) => {
        navigator.clipboard.writeText(code).then(() => {
            message.success('激活码已复制到剪贴板');
        }).catch(() => {
            message.error('复制失败');
        });
    };

    // 查看激活码详情
    const handleViewDetail = (record: ActivationCode) => {
        setSelectedCode(record);
        setDetailDrawerVisible(true);
    };

    // 激活码类型映射
    const typeLabels: Record<ActivationCodeType, string> = {
        [ActivationCodeType.VIP_MEMBERSHIP]: 'VIP会员',
        [ActivationCodeType.FREE_TRIAL]: '免费试用',
        [ActivationCodeType.FEATURE_UNLOCK]: '功能解锁',
        [ActivationCodeType.STORAGE_EXPANSION]: '存储扩容',
        [ActivationCodeType.API_QUOTA]: 'API配额'
    };

    // 状态映射
    const statusLabels: Record<ActivationCodeStatus, { text: string; color: string }> = {
        [ActivationCodeStatus.ACTIVE]: { text: '活跃', color: 'green' },
        [ActivationCodeStatus.USED]: { text: '已使用', color: 'blue' },
        [ActivationCodeStatus.EXPIRED]: { text: '已过期', color: 'red' },
        [ActivationCodeStatus.DISABLED]: { text: '已禁用', color: 'default' }
    };

    // 表格列配置
    const columns: ColumnsType<ActivationCode> = [
        {
            title: '激活码',
            dataIndex: 'code',
            key: 'code',
            width: 150,
            render: (code: string) => (
                <Space>
                    <Text code copyable={{ text: code, onCopy: () => handleCopy(code) }}>
                        {code}
                    </Text>
                </Space>
            )
        },
        {
            title: '类型',
            dataIndex: 'type',
            key: 'type',
            width: 120,
            render: (type: ActivationCodeType) => (
                <Tag color="blue">{typeLabels[type]}</Tag>
            )
        },
        {
            title: '状态',
            dataIndex: 'status',
            key: 'status',
            width: 100,
            render: (status: ActivationCodeStatus) => (
                <Tag color={statusLabels[status].color}>
                    {statusLabels[status].text}
                </Tag>
            )
        },
        {
            title: '使用情况',
            key: 'usage',
            width: 120,
            render: (_, record) => (
                <Text>
                    {record.currentUsageCount}/{record.maxUsageCount}
                </Text>
            )
        },
        {
            title: '有效期',
            key: 'validity',
            width: 180,
            render: (_, record) => (
                <div>
                    <div>{dayjs(record.validFrom).format('MM-DD')}</div>
                    <Text type="secondary" style={{ fontSize: 12 }}>
                        至 {dayjs(record.validTo).format('MM-DD')}
                    </Text>
                </div>
            )
        },
        {
            title: '创建时间',
            dataIndex: 'createdAt',
            key: 'createdAt',
            width: 120,
            render: (date: string) => dayjs(date).format('MM-DD HH:mm')
        },
        {
            title: '操作',
            key: 'actions',
            width: 120,
            fixed: 'right',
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
                    <Tooltip title="生成二维码">
                        <Button
                            type="text"
                            size="small"
                            icon={<QrcodeOutlined />}
                            onClick={() => handleViewDetail(record)}
                        />
                    </Tooltip>
                    <Popconfirm
                        title="确定要删除这个激活码吗？"
                        onConfirm={() => handleDelete([record.id])}
                    >
                        <Tooltip title="删除">
                            <Button
                                type="text"
                                size="small"
                                icon={<DeleteOutlined />}
                                danger
                            />
                        </Tooltip>
                    </Popconfirm>
                </Space>
            )
        }
    ];

    // 行选择配置
    const rowSelection: TableRowSelection<ActivationCode> = {
        selectedRowKeys,
        onChange: setSelectedRowKeys,
        selections: [
            Table.SELECTION_ALL,
            Table.SELECTION_INVERT,
            Table.SELECTION_NONE
        ]
    };

    // 导出菜单
    const exportMenuItems: MenuProps['items'] = [
        {
            key: 'excel',
            label: 'Excel 格式',
            icon: <FileExcelOutlined />,
            onClick: () => handleExport('excel')
        },
        {
            key: 'pdf',
            label: 'PDF 格式',
            icon: <FilePdfOutlined />,
            onClick: () => handleExport('pdf')
        }
    ];

    return (
        <div
            style={{
                padding: '24px',
                background: 'linear-gradient(135deg, #f5f7fa 0%, #c3cfe2 100%)',
                minHeight: '100vh'
            }}
        >
            {/* 页面头部 */}
            <div style={{ marginBottom: '24px' }}>
                <Breadcrumb
                    style={{ marginBottom: '16px' }}
                    items={[
                        {
                            href: '/dashboard',
                            title: (
                                <Space>
                                    <HomeOutlined />
                                    控制台
                                </Space>
                            )
                        },
                        {
                            title: (
                                <Space>
                                    <KeyOutlined />
                                    激活码管理
                                </Space>
                            )
                        }
                    ]}
                />

                <Card
                    style={{
                        borderRadius: '12px',
                        background: 'linear-gradient(135deg, #667eea 0%, #764ba2 100%)',
                        border: 'none',
                        color: 'white'
                    }}
                    bodyStyle={{ padding: '32px 24px' }}
                >
                    <Row align="middle">
                        <Col flex="auto">
                            <Space direction="vertical" size={8}>
                                <Title
                                    level={2}
                                    style={{
                                        margin: 0,
                                        color: 'white',
                                        display: 'flex',
                                        alignItems: 'center'
                                    }}
                                >
                                    <KeyOutlined
                                        style={{
                                            marginRight: 12,
                                            fontSize: '28px',
                                            color: '#ffd700'
                                        }}
                                    />
                                    激活码管理
                                </Title>
                                <Paragraph
                                    style={{
                                        margin: 0,
                                        color: 'rgba(255, 255, 255, 0.9)',
                                        fontSize: '16px'
                                    }}
                                >
                                    创建、管理和分析激活码，为用户提供灵活的激活方式
                                </Paragraph>
                            </Space>
                        </Col>
                        <Col>
                            <div
                                style={{
                                    fontSize: '64px',
                                    color: 'rgba(255, 255, 255, 0.3)'
                                }}
                            >
                                <BarcodeOutlined />
                            </div>
                        </Col>
                    </Row>
                </Card>
            </div>

            {/* 主要内容 */}
            <Card>
                <Tabs activeKey={activeTab} onChange={setActiveTab}>
                    <TabPane tab="激活码列表" key="list">
                        {/* 工具栏 */}
                        <Row justify="space-between" style={{ marginBottom: 16 }}>
                            <Col>
                                <Space>
                                    <Search
                                        placeholder="搜索激活码..."
                                        allowClear
                                        style={{ width: 250 }}
                                        value={searchText}
                                        onChange={(e) => setSearchText(e.target.value)}
                                        onSearch={loadActivationCodes}
                                    />
                                    <Select
                                        placeholder="类型筛选"
                                        style={{ width: 120 }}
                                        value={filterType}
                                        onChange={setFilterType}
                                    >
                                        <Option value="all">全部类型</Option>
                                        <Option value={ActivationCodeType.VIP_MEMBERSHIP}>VIP会员</Option>
                                        <Option value={ActivationCodeType.FREE_TRIAL}>免费试用</Option>
                                        <Option value={ActivationCodeType.FEATURE_UNLOCK}>功能解锁</Option>
                                        <Option value={ActivationCodeType.STORAGE_EXPANSION}>存储扩容</Option>
                                    </Select>
                                    <Select
                                        placeholder="状态筛选"
                                        style={{ width: 100 }}
                                        value={filterStatus}
                                        onChange={setFilterStatus}
                                    >
                                        <Option value="all">全部状态</Option>
                                        <Option value={ActivationCodeStatus.ACTIVE}>活跃</Option>
                                        <Option value={ActivationCodeStatus.USED}>已使用</Option>
                                        <Option value={ActivationCodeStatus.EXPIRED}>已过期</Option>
                                    </Select>
                                </Space>
                            </Col>
                            <Col>
                                <Space>
                                    {selectedRowKeys.length > 0 && (
                                        <Popconfirm
                                            title={`确定要删除选中的 ${selectedRowKeys.length} 个激活码吗？`}
                                            onConfirm={() => handleDelete(selectedRowKeys as string[])}
                                        >
                                            <Button danger icon={<DeleteOutlined />}>
                                                批量删除
                                            </Button>
                                        </Popconfirm>
                                    )}
                                    <Dropdown menu={{ items: exportMenuItems }}>
                                        <Button icon={<DownloadOutlined />}>
                                            导出数据
                                        </Button>
                                    </Dropdown>
                                    <Button
                                        type="primary"
                                        icon={<PlusOutlined />}
                                        onClick={() => setBatchModalVisible(true)}
                                    >
                                        批量生成
                                    </Button>
                                    <Button
                                        icon={<ReloadOutlined />}
                                        onClick={loadActivationCodes}
                                        loading={loading}
                                    >
                                        刷新
                                    </Button>
                                </Space>
                            </Col>
                        </Row>

                        {/* 数据表格 */}
                        <Table
                            columns={columns}
                            dataSource={activationCodes}
                            rowKey="id"
                            rowSelection={rowSelection}
                            loading={loading}
                            pagination={{
                                ...pagination,
                                showSizeChanger: true,
                                showQuickJumper: true,
                                showTotal: (total, range) =>
                                    `第 ${range[0]}-${range[1]} 条 / 共 ${total} 条`
                            }}
                            scroll={{ x: 1200 }}
                        />
                    </TabPane>

                    <TabPane tab="数据分析" key="analytics">
                        <ActivationAnalytics onRefresh={loadActivationCodes} />
                    </TabPane>
                </Tabs>
            </Card>

            {/* 批量生成模态框 */}
            <Modal
                title="批量生成激活码"
                open={batchModalVisible}
                onCancel={() => {
                    setBatchModalVisible(false);
                    batchForm.resetFields();
                }}
                onOk={() => batchForm.submit()}
                confirmLoading={loading}
                width={600}
            >
                <Form
                    form={batchForm}
                    layout="vertical"
                    onFinish={handleBatchGenerate}
                >
                    <Row gutter={16}>
                        <Col span={12}>
                            <Form.Item
                                name="type"
                                label="激活码类型"
                                rules={[{ required: true, message: '请选择类型' }]}
                            >
                                <Select placeholder="选择类型">
                                    <Option value={ActivationCodeType.VIP_MEMBERSHIP}>VIP会员</Option>
                                    <Option value={ActivationCodeType.FREE_TRIAL}>免费试用</Option>
                                    <Option value={ActivationCodeType.FEATURE_UNLOCK}>功能解锁</Option>
                                    <Option value={ActivationCodeType.STORAGE_EXPANSION}>存储扩容</Option>
                                    <Option value={ActivationCodeType.API_QUOTA}>API配额</Option>
                                </Select>
                            </Form.Item>
                        </Col>
                        <Col span={12}>
                            <Form.Item
                                name="count"
                                label="生成数量"
                                rules={[{ required: true, message: '请输入数量' }]}
                                initialValue={10}
                            >
                                <InputNumber min={1} max={1000} style={{ width: '100%' }} />
                            </Form.Item>
                        </Col>
                    </Row>

                    <Form.Item
                        name="description"
                        label="描述信息"
                        rules={[{ required: true, message: '请输入描述' }]}
                    >
                        <Input.TextArea rows={3} placeholder="请输入激活码用途描述" />
                    </Form.Item>

                    <Row gutter={16}>
                        <Col span={12}>
                            <Form.Item
                                name="validDays"
                                label="有效天数"
                                rules={[{ required: true, message: '请输入有效天数' }]}
                                initialValue={30}
                            >
                                <InputNumber min={1} max={365} style={{ width: '100%' }} />
                            </Form.Item>
                        </Col>
                        <Col span={12}>
                            <Form.Item
                                name="maxUsageCount"
                                label="最大使用次数"
                                rules={[{ required: true, message: '请输入使用次数' }]}
                                initialValue={1}
                            >
                                <InputNumber min={1} max={100} style={{ width: '100%' }} />
                            </Form.Item>
                        </Col>
                    </Row>

                    <Row gutter={16}>
                        <Col span={12}>
                            <Form.Item name="prefix" label="前缀（可选）">
                                <Input placeholder="如：VIP2024" />
                            </Form.Item>
                        </Col>
                        <Col span={12}>
                            <Form.Item name="autoActivate" valuePropName="checked" initialValue={false}>
                                <Checkbox>生成后自动激活</Checkbox>
                            </Form.Item>
                        </Col>
                    </Row>
                </Form>
            </Modal>

            {/* 激活码详情抽屉 */}
            <Drawer
                title="激活码详情"
                placement="right"
                onClose={() => setDetailDrawerVisible(false)}
                open={detailDrawerVisible}
                width={500}
            >
                {selectedCode && (
                    <div>
                        <Space direction="vertical" size={16} style={{ width: '100%' }}>
                            {/* 基本信息 */}
                            <Card title="基本信息" size="small">
                                <Space direction="vertical" size={8} style={{ width: '100%' }}>
                                    <div>
                                        <Text strong>激活码：</Text>
                                        <Text code copyable>{selectedCode.code}</Text>
                                    </div>
                                    <div>
                                        <Text strong>类型：</Text>
                                        <Tag color="blue">{typeLabels[selectedCode.type]}</Tag>
                                    </div>
                                    <div>
                                        <Text strong>状态：</Text>
                                        <Tag color={statusLabels[selectedCode.status].color}>
                                            {statusLabels[selectedCode.status].text}
                                        </Tag>
                                    </div>
                                    <div>
                                        <Text strong>描述：</Text>
                                        <Text>{selectedCode.description}</Text>
                                    </div>
                                </Space>
                            </Card>

                            {/* 使用信息 */}
                            <Card title="使用信息" size="small">
                                <Space direction="vertical" size={8} style={{ width: '100%' }}>
                                    <div>
                                        <Text strong>使用次数：</Text>
                                        <Badge
                                            count={selectedCode.currentUsageCount}
                                            style={{ backgroundColor: '#52c41a' }}
                                        />
                                        <Text> / {selectedCode.maxUsageCount}</Text>
                                    </div>
                                    <div>
                                        <Text strong>有效期：</Text>
                                        <div style={{ marginTop: 4 }}>
                                            <Text>从 {dayjs(selectedCode.validFrom).format('YYYY-MM-DD HH:mm')}</Text>
                                        </div>
                                        <div>
                                            <Text>至 {dayjs(selectedCode.validTo).format('YYYY-MM-DD HH:mm')}</Text>
                                        </div>
                                    </div>
                                    {selectedCode.lastUsedAt && (
                                        <>
                                            <div>
                                                <Text strong>最后使用时间：</Text>
                                                <Text>{dayjs(selectedCode.lastUsedAt).format('YYYY-MM-DD HH:mm')}</Text>
                                            </div>
                                            <div>
                                                <Text strong>最后使用者：</Text>
                                                <Text>{selectedCode.lastUsedBy}</Text>
                                            </div>
                                        </>
                                    )}
                                </Space>
                            </Card>

                            {/* 二维码 */}
                            <Card title="二维码" size="small">
                                <div style={{ textAlign: 'center', padding: '16px' }}>
                                    <QRCodeSVG
                                        value={selectedCode.code}
                                        size={150}
                                        level="M"
                                        includeMargin
                                    />
                                    <div style={{ marginTop: 8 }}>
                                        <Text type="secondary">扫描二维码快速激活</Text>
                                    </div>
                                </div>
                            </Card>
                        </Space>
                    </div>
                )}
            </Drawer>
        </div>
    );
};

export default ActivationCodeManagement;