import React, { useState, useEffect, useCallback } from 'react';
import {
    Card,
    Form,
    Input,
    InputNumber,
    Select,
    Switch,
    Button,
    Table,
    Space,
    Modal,
    message,
    Popconfirm,
    Tag,
    Tooltip,
    Row,
    Col,
    Statistic,
    Alert,
    Divider,
    DatePicker,
    Badge,
    Progress,
    Typography,
    Tabs,
    Collapse,
    Empty,
    Spin,
    Descriptions,
    Result,
    notification,
    Skeleton,
    FloatButton
} from 'antd';
import type { ColumnsType, TableProps } from 'antd/es/table';
import type { FormInstance } from 'antd/es/form';
import {
    PlusOutlined,
    EditOutlined,
    DeleteOutlined,
    SettingOutlined,
    ApiOutlined,
    CloudServerOutlined,
    DashboardOutlined,
    CustomerServiceOutlined,
    ExperimentOutlined,
    DownloadOutlined,
    GlobalOutlined,
    BarChartOutlined,
    CopyOutlined,
    AppstoreAddOutlined,
    ThunderboltOutlined,
    GiftOutlined,
    CheckCircleOutlined,
    ExclamationCircleOutlined,
    InfoCircleOutlined,
    EyeOutlined,
    StarOutlined
} from '@ant-design/icons';
import dayjs from 'dayjs';
import vipConfigService, { 
    BenefitConfiguration, 
    BenefitTemplate, 
    CreateBenefitConfigurationRequest,
    UpdateBenefitConfigurationRequest,
    CreateBenefitTemplateRequest,
    BatchCreateBenefitRequest,
    VipBenefitType,
    VipPlanType,
    VipAnalytics
} from '../../services/vipConfigService';

const { Title, Text, Paragraph } = Typography;
const { Option } = Select;
const { RangePicker } = DatePicker;
const { TabPane } = Tabs;
const { Panel } = Collapse;
const { TextArea } = Input;

interface VipBenefitConfigProps {
    className?: string;
}

interface ConfigFormData {
    planId?: string;
    benefitType?: VipBenefitType;
    name?: string;
    description?: string;
    benefitValue?: number;
    unit?: string;
    priority?: number;
    validFrom?: dayjs.Dayjs;
    validTo?: dayjs.Dayjs;
    configurationJson?: string;
    tags?: string;
    templateId?: string;
}

interface BatchConfigData {
    planType: VipPlanType;
    configurations: Array<{
        benefitType: VipBenefitType;
        name: string;
        description: string;
        benefitValue: number;
    }>;
}

const VipBenefitConfig: React.FC<VipBenefitConfigProps> = ({ className }) => {
    const [form] = Form.useForm<ConfigFormData>();
    const [templateForm] = Form.useForm();
    const [batchForm] = Form.useForm<BatchConfigData>();
    
    // 状态管理
    const [configurations, setConfigurations] = useState<BenefitConfiguration[]>([]);
    const [templates, setTemplates] = useState<BenefitTemplate[]>([]);
    const [analytics, setAnalytics] = useState<VipAnalytics | null>(null);
    const [loading, setLoading] = useState(false);
    const [submitting, setSubmitting] = useState(false);
    const [modalVisible, setModalVisible] = useState(false);
    const [templateModalVisible, setTemplateModalVisible] = useState(false);
    const [batchModalVisible, setBatchModalVisible] = useState(false);
    const [analyticsModalVisible, setAnalyticsModalVisible] = useState(false);
    const [editingConfig, setEditingConfig] = useState<BenefitConfiguration | null>(null);
    const [selectedRowKeys, setSelectedRowKeys] = useState<string[]>([]);
    const [searchText, setSearchText] = useState('');
    const [filterType, setFilterType] = useState<string>('all');
    const [tableLoading, setTableLoading] = useState(false);

    // 加载数据
    const loadConfigurations = useCallback(async (showLoading = true) => {
        try {
            if (showLoading) {
                setTableLoading(true);
            }
            const data = await vipConfigService.getBenefitConfigurations();
            setConfigurations(data);
        } catch (error: any) {
            const errorMsg = error?.message || '加载权益配置失败';
            notification.error({
                message: '加载失败',
                description: errorMsg,
                placement: 'topRight',
            });
            console.error('Load configurations error:', error);
        } finally {
            if (showLoading) {
                setTableLoading(false);
            }
        }
    }, []);

    const loadTemplates = useCallback(async () => {
        try {
            const data = await vipConfigService.getBenefitTemplates();
            setTemplates(data);
        } catch (error: any) {
            const errorMsg = error?.message || '加载模板失败';
            notification.error({
                message: '模板加载失败',
                description: errorMsg,
                placement: 'topRight',
            });
            console.error('Load templates error:', error);
        }
    }, []);

    const loadAnalytics = useCallback(async () => {
        try {
            setLoading(true);
            const data = await vipConfigService.getVipAnalytics();
            setAnalytics(data);
        } catch (error: any) {
            const errorMsg = error?.message || '加载分析数据失败';
            notification.error({
                message: '数据加载失败',
                description: errorMsg,
                placement: 'topRight',
            });
            console.error('Load analytics error:', error);
        } finally {
            setLoading(false);
        }
    }, []);

    useEffect(() => {
        loadConfigurations();
        loadTemplates();
    }, [loadConfigurations, loadTemplates]);

    // 权益类型图标映射
    const getBenefitIcon = (type: string) => {
        const iconMap: Record<string, React.ReactNode> = {
            CustomRouteQuota: <ApiOutlined />,
            MediaStorageQuota: <CloudServerOutlined />,
            ApiRateLimit: <DashboardOutlined />,
            PrioritySupport: <CustomerServiceOutlined />,
            AdvancedFeatures: <ExperimentOutlined />,
            DataExport: <DownloadOutlined />,
            CustomDomain: <GlobalOutlined />,
            AnalyticsAccess: <BarChartOutlined />
        };
        return iconMap[type] || <SettingOutlined />;
    };

    // 表格列定义
    const columns: ColumnsType<BenefitConfiguration> = [
        {
            title: '权益名称',
            dataIndex: 'name',
            key: 'name',
            render: (text, record) => (
                <Space>
                    {getBenefitIcon(record.benefitType)}
                    <div>
                        <div style={{ fontWeight: 500 }}>{text}</div>
                        <Text type="secondary" style={{ fontSize: '12px' }}>
                            {vipConfigService.getBenefitTypeText(record.benefitType)}
                        </Text>
                    </div>
                </Space>
            ),
        },
        {
            title: '计划类型',
            dataIndex: 'planId',
            key: 'planId',
            render: (planId) => {
                // 这里应该根据实际的计划数据来显示，简化处理
                const planType = 'Standard'; // 实际应该从planId获取对应的计划类型
                return (
                    <Tag color={vipConfigService.getPlanTypeColor(planType)}>
                        {vipConfigService.getPlanTypeText(planType)}
                    </Tag>
                );
            },
        },
        {
            title: '权益数值',
            dataIndex: 'benefitValue',
            key: 'benefitValue',
            render: (value, record) => (
                <Text strong>
                    {vipConfigService.formatBenefitValue(value, record.unit)}
                </Text>
            ),
        },
        {
            title: '优先级',
            dataIndex: 'priority',
            key: 'priority',
            sorter: (a, b) => a.priority - b.priority,
            render: (priority) => (
                <Badge count={priority} showZero color="blue" />
            ),
        },
        {
            title: '状态',
            key: 'status',
            render: (_, record) => {
                const isActive = record.isActive && record.isValidNow;
                return (
                    <Space>
                        <Badge 
                            status={isActive ? 'success' : 'default'} 
                            text={isActive ? '生效中' : '已禁用'} 
                        />
                        {record.isTemplate && <Tag color="purple">模板</Tag>}
                    </Space>
                );
            },
        },
        {
            title: '有效期',
            key: 'validity',
            render: (_, record) => {
                if (!record.validFrom && !record.validTo) {
                    return <Text type="secondary">永久有效</Text>;
                }
                return (
                    <div>
                        {record.validFrom && (
                            <div style={{ fontSize: '12px' }}>
                                起: {dayjs(record.validFrom).format('YYYY-MM-DD')}
                            </div>
                        )}
                        {record.validTo && (
                            <div style={{ fontSize: '12px' }}>
                                止: {dayjs(record.validTo).format('YYYY-MM-DD')}
                            </div>
                        )}
                    </div>
                );
            },
        },
        {
            title: '操作',
            key: 'actions',
            render: (_, record) => (
                <Space>
                    <Tooltip title="编辑">
                        <Button
                            type="text"
                            size="small"
                            icon={<EditOutlined />}
                            onClick={() => handleEdit(record)}
                            aria-label={`编辑 ${record.name}`}
                        />
                    </Tooltip>
                    <Tooltip title="复制">
                        <Button
                            type="text"
                            size="small"
                            icon={<CopyOutlined />}
                            onClick={() => handleCopy(record)}
                            aria-label={`复制 ${record.name}`}
                        />
                    </Tooltip>
                    <Tooltip title="查看详情">
                        <Button
                            type="text"
                            size="small"
                            icon={<EyeOutlined />}
                            onClick={() => handleViewDetail(record)}
                            aria-label={`查看 ${record.name} 详情`}
                        />
                    </Tooltip>
                    <Popconfirm
                        title="确定要删除这个权益配置吗？"
                        onConfirm={() => handleDelete(record.id)}
                        okText="确定"
                        cancelText="取消"
                    >
                        <Button
                            type="text"
                            size="small"
                            danger
                            icon={<DeleteOutlined />}
                            aria-label={`删除 ${record.name}`}
                        />
                    </Popconfirm>
                </Space>
            ),
        },
    ];

    // 事件处理
    const handleAdd = () => {
        setEditingConfig(null);
        form.resetFields();
        setModalVisible(true);
    };

    const handleEdit = (record: BenefitConfiguration) => {
        setEditingConfig(record);
        form.setFieldsValue({
            ...record,
            benefitType: record.benefitType as VipBenefitType,
            validFrom: record.validFrom ? dayjs(record.validFrom) : undefined,
            validTo: record.validTo ? dayjs(record.validTo) : undefined,
        });
        setModalVisible(true);
    };

    const handleCopy = (record: BenefitConfiguration) => {
        setEditingConfig(null);
        form.setFieldsValue({
            ...record,
            name: `${record.name} (副本)`,
            benefitType: record.benefitType as VipBenefitType,
            validFrom: record.validFrom ? dayjs(record.validFrom) : undefined,
            validTo: record.validTo ? dayjs(record.validTo) : undefined,
        });
        setModalVisible(true);
    };

    const handleViewDetail = (record: BenefitConfiguration) => {
        Modal.info({
            title: `权益配置详情 - ${record.name}`,
            width: 600,
            content: (
                <div style={{ marginTop: 16 }}>
                    <Descriptions column={2}>
                        <Descriptions.Item label="权益类型">
                            <Space>
                                {getBenefitIcon(record.benefitType)}
                                {vipConfigService.getBenefitTypeText(record.benefitType)}
                            </Space>
                        </Descriptions.Item>
                        <Descriptions.Item label="权益数值">
                            {vipConfigService.formatBenefitValue(record.benefitValue, record.unit)}
                        </Descriptions.Item>
                        <Descriptions.Item label="优先级">{record.priority}</Descriptions.Item>
                        <Descriptions.Item label="排序">{record.sortOrder}</Descriptions.Item>
                        <Descriptions.Item label="状态" span={2}>
                            <Badge 
                                status={record.isActive && record.isValidNow ? 'success' : 'default'} 
                                text={record.isActive && record.isValidNow ? '生效中' : '已禁用'} 
                            />
                        </Descriptions.Item>
                        {record.description && (
                            <Descriptions.Item label="描述" span={2}>
                                {record.description}
                            </Descriptions.Item>
                        )}
                        {record.tags && (
                            <Descriptions.Item label="标签" span={2}>
                                {record.tags.split(',').map(tag => (
                                    <Tag key={tag}>{tag.trim()}</Tag>
                                ))}
                            </Descriptions.Item>
                        )}
                        {record.configurationJson && (
                            <Descriptions.Item label="配置JSON" span={2}>
                                <pre style={{ backgroundColor: '#f5f5f5', padding: 8, fontSize: '12px' }}>
                                    {JSON.stringify(JSON.parse(record.configurationJson), null, 2)}
                                </pre>
                            </Descriptions.Item>
                        )}
                    </Descriptions>
                </div>
            ),
        });
    };

    const handleDelete = async (id: string) => {
        try {
            const config = configurations.find(c => c.id === id);
            await vipConfigService.deleteBenefitConfiguration(id);
            notification.success({
                message: '删除成功',
                description: config ? `权益配置 "${config.name}" 已被删除` : '权益配置已被删除',
                placement: 'topRight',
            });
            loadConfigurations(false);
        } catch (error: any) {
            const errorMsg = error?.message || '删除失败';
            notification.error({
                message: '删除失败',
                description: errorMsg,
                placement: 'topRight',
            });
            console.error('Delete configuration error:', error);
        }
    };

    const handleSubmit = async () => {
        try {
            setSubmitting(true);
            const values = await form.validateFields();
            
            // 表单数据验证
            if (values.validFrom && values.validTo && values.validFrom.isAfter(values.validTo)) {
                message.error('生效开始时间不能晚于结束时间');
                return;
            }
            
            if (editingConfig) {
                const updateData: UpdateBenefitConfigurationRequest = {
                    name: values.name!,
                    description: values.description,
                    benefitValue: values.benefitValue!,
                    unit: values.unit,
                    priority: values.priority,
                    validFrom: values.validFrom?.toISOString(),
                    validTo: values.validTo?.toISOString(),
                    configurationJson: values.configurationJson,
                    tags: values.tags,
                };
                await vipConfigService.updateBenefitConfiguration(editingConfig.id, updateData);
                notification.success({
                    message: '更新成功',
                    description: `权益配置 "${values.name}" 已成功更新`,
                    placement: 'topRight',
                });
            } else {
                const createData: CreateBenefitConfigurationRequest = {
                    planId: values.planId || '00000000-0000-0000-0000-000000000000',
                    benefitType: values.benefitType!,
                    name: values.name!,
                    description: values.description,
                    benefitValue: values.benefitValue!,
                    unit: values.unit,
                    priority: values.priority,
                    validFrom: values.validFrom?.toISOString(),
                    validTo: values.validTo?.toISOString(),
                    configurationJson: values.configurationJson,
                    tags: values.tags,
                    templateId: values.templateId,
                };
                await vipConfigService.createBenefitConfiguration(createData);
                notification.success({
                    message: '创建成功',
                    description: `权益配置 "${values.name}" 已成功创建`,
                    placement: 'topRight',
                });
            }

            setModalVisible(false);
            loadConfigurations(false);
        } catch (error: any) {
            if (error?.errorFields) {
                // 表单验证错误，显示友好提示
                const firstError = error.errorFields[0];
                message.error(`请检查${firstError.name[0]}字段: ${firstError.errors[0]}`);
                return;
            }
            
            const errorMsg = error?.message || (editingConfig ? '更新失败' : '创建失败');
            notification.error({
                message: editingConfig ? '更新失败' : '创建失败',
                description: errorMsg,
                placement: 'topRight',
            });
            console.error('Submit configuration error:', error);
        } finally {
            setSubmitting(false);
        }
    };

    const handleBatchCreate = async () => {
        try {
            setSubmitting(true);
            const values = await batchForm.validateFields();
            
            // 数据验证
            if (!values.configurations || values.configurations.length === 0) {
                message.warning('请添加至少一个权益配置');
                return;
            }
            
            const requestData: BatchCreateBenefitRequest = {
                configurations: values.configurations.map(config => ({
                    planId: '00000000-0000-0000-0000-000000000000', // 应该根据planType获取实际的planId
                    ...config
                }))
            };

            await vipConfigService.batchCreateBenefitConfigurations(requestData);
            notification.success({
                message: '批量创建成功',
                description: `成功创建 ${values.configurations.length} 个权益配置`,
                placement: 'topRight',
            });
            setBatchModalVisible(false);
            batchForm.resetFields();
            loadConfigurations(false);
        } catch (error: any) {
            if (error?.errorFields) {
                const firstError = error.errorFields[0];
                message.error(`请检查第${firstError.name[0] + 1}个配置: ${firstError.errors[0]}`);
                return;
            }
            
            const errorMsg = error?.message || '批量创建失败';
            notification.error({
                message: '批量创建失败',
                description: errorMsg,
                placement: 'topRight',
            });
            console.error('Batch create error:', error);
        } finally {
            setSubmitting(false);
        }
    };

    const handleCreateTemplate = async () => {
        try {
            const values = await templateForm.validateFields();
            await vipConfigService.createBenefitTemplate(values);
            message.success('模板创建成功');
            setTemplateModalVisible(false);
            templateForm.resetFields();
            loadTemplates();
        } catch (error: any) {
            if (error?.errorFields) {
                return;
            }
            message.error('模板创建失败');
            console.error('Create template error:', error);
        }
    };

    const handleBatchDelete = async () => {
        if (selectedRowKeys.length === 0) {
            message.warning('请选择要删除的配置');
            return;
        }

        const selectedConfigs = configurations.filter(c => selectedRowKeys.includes(c.id));
        
        Modal.confirm({
            title: `确定要删除 ${selectedRowKeys.length} 个权益配置吗？`,
            content: (
                <div>
                    <p style={{ marginBottom: 8 }}>此操作不可撤销，将删除以下配置：</p>
                    <ul style={{ maxHeight: 120, overflow: 'auto' }}>
                        {selectedConfigs.map(config => (
                            <li key={config.id}>{config.name}</li>
                        ))}
                    </ul>
                </div>
            ),
            okText: '确定删除',
            cancelText: '取消',
            okButtonProps: { danger: true },
            onOk: async () => {
                const modal = Modal.info({
                    title: '正在删除...',
                    content: (
                        <div style={{ textAlign: 'center', padding: '20px 0' }}>
                            <Spin size="large" />
                            <div style={{ marginTop: 16 }}>正在删除配置，请稍候...</div>
                        </div>
                    ),
                    footer: null,
                    closable: false,
                    maskClosable: false,
                });
                
                try {
                    await Promise.all(
                        selectedRowKeys.map(id => vipConfigService.deleteBenefitConfiguration(id))
                    );
                    modal.destroy();
                    notification.success({
                        message: '批量删除成功',
                        description: `成功删除 ${selectedRowKeys.length} 个权益配置`,
                        placement: 'topRight',
                    });
                    setSelectedRowKeys([]);
                    loadConfigurations(false);
                } catch (error: any) {
                    modal.destroy();
                    const errorMsg = error?.message || '批量删除失败';
                    notification.error({
                        message: '批量删除失败',
                        description: errorMsg,
                        placement: 'topRight',
                    });
                    console.error('Batch delete error:', error);
                }
            },
        });
    };

    const rowSelection: TableProps<BenefitConfiguration>['rowSelection'] = {
        selectedRowKeys,
        onChange: (keys: React.Key[]) => setSelectedRowKeys(keys as string[]),
        getCheckboxProps: (record: BenefitConfiguration) => ({
            disabled: record.isTemplate, // 禁用模板行的选择
        }),
    };

    // 权益模板预设
    const benefitTemplates = [
        {
            name: '基础套餐',
            planType: VipPlanType.Basic,
            benefits: [
                { type: VipBenefitType.CustomRouteQuota, name: '自定义路由配额', value: 5, unit: '个' },
                { type: VipBenefitType.MediaStorageQuota, name: '媒体存储配额', value: 1024, unit: 'MB' },
            ]
        },
        {
            name: '标准套餐',
            planType: VipPlanType.Standard,
            benefits: [
                { type: VipBenefitType.CustomRouteQuota, name: '自定义路由配额', value: 20, unit: '个' },
                { type: VipBenefitType.MediaStorageQuota, name: '媒体存储配额', value: 5120, unit: 'MB' },
                { type: VipBenefitType.PrioritySupport, name: '优先客服支持', value: 1, unit: '项' },
            ]
        },
        {
            name: '专业套餐',
            planType: VipPlanType.Premium,
            benefits: [
                { type: VipBenefitType.CustomRouteQuota, name: '自定义路由配额', value: 50, unit: '个' },
                { type: VipBenefitType.MediaStorageQuota, name: '媒体存储配额', value: 10240, unit: 'MB' },
                { type: VipBenefitType.PrioritySupport, name: '优先客服支持', value: 1, unit: '项' },
                { type: VipBenefitType.AdvancedFeatures, name: '高级功能', value: 1, unit: '项' },
                { type: VipBenefitType.DataExport, name: '数据导出', value: 1, unit: '项' },
            ]
        }
    ];

    const applyTemplate = (template: typeof benefitTemplates[0]) => {
        batchForm.setFieldsValue({
            planType: template.planType,
            configurations: template.benefits.map(benefit => ({
                benefitType: benefit.type,
                name: benefit.name,
                description: `${template.name} - ${benefit.name}`,
                benefitValue: benefit.value,
            }))
        });
    };

    return (
        <div className={className}>
            <Card>
                <div style={{ marginBottom: 16 }}>
                    <Row justify="space-between" align="middle" style={{ flexWrap: 'wrap' }}>
                        <Col xs={24} sm={24} md={12} lg={12}>
                            <Title level={4} style={{ margin: 0 }}>
                                <GiftOutlined style={{ marginRight: 8, color: '#faad14' }} />
                                VIP权益配置管理
                            </Title>
                        </Col>
                        <Col xs={24} sm={24} md={12} lg={12} style={{ textAlign: 'right', marginTop: 16 }}>
                            <Space wrap size={8}>
                                <Button
                                    icon={<BarChartOutlined />}
                                    onClick={() => {
                                        loadAnalytics();
                                        setAnalyticsModalVisible(true);
                                    }}
                                    aria-label="查看分析数据"
                                    size="middle"
                                >
                                    分析数据
                                </Button>
                                <Button
                                    icon={<AppstoreAddOutlined />}
                                    onClick={() => setBatchModalVisible(true)}
                                    aria-label="批量创建权益配置"
                                    size="middle"
                                >
                                    批量创建
                                </Button>
                                <Button
                                    type="primary"
                                    icon={<PlusOutlined />}
                                    onClick={handleAdd}
                                    aria-label="新增权益配置"
                                    size="middle"
                                >
                                    新增配置
                                </Button>
                            </Space>
                        </Col>
                    </Row>
                </div>

                {/* 统计卡片 - 响应式设计 */}
                <Row gutter={[16, 16]} style={{ marginBottom: 16 }}>
                    <Col xs={24} sm={12} md={6}>
                        <Card size="small" hoverable>
                            <Statistic
                                title="总配置数"
                                value={configurations.length}
                                prefix={<SettingOutlined style={{ color: '#1890ff' }} />}
                            />
                        </Card>
                    </Col>
                    <Col xs={24} sm={12} md={6}>
                        <Card size="small" hoverable>
                            <Statistic
                                title="生效配置"
                                value={configurations.filter(c => c.isActive && c.isValidNow).length}
                                prefix={<CheckCircleOutlined style={{ color: '#3f8600' }} />}
                                valueStyle={{ color: '#3f8600' }}
                            />
                        </Card>
                    </Col>
                    <Col xs={24} sm={12} md={6}>
                        <Card size="small" hoverable>
                            <Statistic
                                title="权益模板"
                                value={templates.length}
                                prefix={<StarOutlined style={{ color: '#faad14' }} />}
                                valueStyle={{ color: '#1890ff' }}
                            />
                        </Card>
                    </Col>
                    <Col xs={24} sm={12} md={6}>
                        <Card size="small" hoverable>
                            <Statistic
                                title="已选配置"
                                value={selectedRowKeys.length}
                                prefix={<ExclamationCircleOutlined style={{ color: selectedRowKeys.length > 0 ? '#faad14' : '#d9d9d9' }} />}
                                valueStyle={{ color: selectedRowKeys.length > 0 ? '#faad14' : '#8c8c8c' }}
                            />
                        </Card>
                    </Col>
                </Row>

                {/* 批量操作栏 */}
                {selectedRowKeys.length > 0 && (
                    <Alert
                        message={
                            <Space>
                                <Text>已选择 {selectedRowKeys.length} 项</Text>
                                <Button size="small" type="link" danger onClick={handleBatchDelete}>
                                    批量删除
                                </Button>
                                <Button size="small" type="link" onClick={() => setSelectedRowKeys([])}>
                                    取消选择
                                </Button>
                            </Space>
                        }
                        type="info"
                        showIcon
                        style={{ marginBottom: 16 }}
                    />
                )}

                {/* 搜索和筛选 - 响应式设计 */}
                <Row gutter={[16, 16]} style={{ marginBottom: 16 }}>
                    <Col xs={24} sm={24} md={16} lg={18}>
                        <Input.Search
                            placeholder="搜索权益名称或描述..."
                            value={searchText}
                            onChange={(e) => setSearchText(e.target.value)}
                            onSearch={(value) => setSearchText(value)}
                            allowClear
                            size="middle"
                            enterButton="搜索"
                            style={{ width: '100%' }}
                            aria-label="搜索权益配置"
                        />
                    </Col>
                    <Col xs={24} sm={24} md={8} lg={6}>
                        <Select
                            placeholder="筛选权益类型"
                            value={filterType}
                            onChange={setFilterType}
                            style={{ width: '100%' }}
                            size="middle"
                            aria-label="按权益类型筛选"
                        >
                            <Option value="all">全部类型</Option>
                            {Object.values(VipBenefitType).map(type => (
                                <Option key={type} value={type}>
                                    <Space>
                                        {getBenefitIcon(type)}
                                        {vipConfigService.getBenefitTypeText(type)}
                                    </Space>
                                </Option>
                            ))}
                        </Select>
                    </Col>
                </Row>

                {/* 配置表格 */}
                <Table
                    columns={columns}
                    dataSource={configurations.filter(config => {
                        const matchesSearch = !searchText ||
                            config.name.toLowerCase().includes(searchText.toLowerCase()) ||
                            config.description?.toLowerCase().includes(searchText.toLowerCase());
                        const matchesType = filterType === 'all' || config.benefitType === filterType;
                        return matchesSearch && matchesType;
                    })}
                    rowKey="id"
                    loading={tableLoading}
                    rowSelection={rowSelection}
                    pagination={{
                        total: configurations.filter(config => {
                            const matchesSearch = !searchText ||
                                config.name.toLowerCase().includes(searchText.toLowerCase()) ||
                                config.description?.toLowerCase().includes(searchText.toLowerCase());
                            const matchesType = filterType === 'all' || config.benefitType === filterType;
                            return matchesSearch && matchesType;
                        }).length,
                        pageSize: 10,
                        showSizeChanger: true,
                        showQuickJumper: true,
                        showTotal: (total, range) => `共 ${total} 条，第 ${range[0]}-${range[1]} 条`,
                        pageSizeOptions: ['10', '20', '50', '100'],
                    }}
                    scroll={{ x: 1200, y: 600 }}
                    size="middle"
                    locale={{
                        emptyText: (
                            <Empty
                                image={Empty.PRESENTED_IMAGE_SIMPLE}
                                description={
                                    searchText || filterType !== 'all'
                                        ? '没有找到符合条件的权益配置'
                                        : '暂无权益配置数据'
                                }
                            />
                        )
                    }}
                />
            </Card>

            {/* 新增/编辑模态框 */}
            <Modal
                title={(
                    <Space>
                        <GiftOutlined />
                        {editingConfig ? '编辑权益配置' : '新增权益配置'}
                    </Space>
                )}
                open={modalVisible}
                onOk={handleSubmit}
                onCancel={() => {
                    if (submitting) {
                        return;
                    }
                    setModalVisible(false);
                }}
                width={800}
                destroyOnClose
                confirmLoading={submitting}
                okText={editingConfig ? '保存修改' : '创建配置'}
                cancelText="取消"
                maskClosable={!submitting}
                closable={!submitting}
            >
                <Form form={form} layout="vertical" requiredMark="optional">
                    <Row gutter={16}>
                        <Col xs={24} sm={24} md={12}>
                            <Form.Item
                                name="benefitType"
                                label="权益类型"
                                rules={[{ required: true, message: '请选择权益类型，这是必填项' }]}
                                extra="选择该权益配置所属的权益类型"
                            >
                                <Select
                                    placeholder="请选择权益类型"
                                    aria-label="权益类型选择器"
                                    showSearch
                                    optionFilterProp="children"
                                    filterOption={(input, option) =>
                                        (option?.children as unknown as string)
                                            ?.toLowerCase()
                                            .includes(input.toLowerCase())
                                    }
                                >
                                    {Object.values(VipBenefitType).map(type => (
                                        <Option key={type} value={type}>
                                            <Space>
                                                {getBenefitIcon(type)}
                                                {vipConfigService.getBenefitTypeText(type)}
                                            </Space>
                                        </Option>
                                    ))}
                                </Select>
                            </Form.Item>
                        </Col>
                        <Col xs={24} sm={24} md={12}>
                            <Form.Item
                                name="name"
                                label="权益名称"
                                rules={[
                                    { required: true, message: '请输入权益名称，这是必填项' },
                                    { max: 100, message: '权益名称不能超过100个字符' },
                                    { min: 2, message: '权益名称至少销2个字符' }
                                ]}
                                extra="为该权益配置起一个清晰易懂的名称"
                            >
                                <Input
                                    placeholder="请输入权益名称，如“自定义路由配额”"
                                    aria-label="权益名称输入框"
                                    showCount
                                    maxLength={100}
                                />
                            </Form.Item>
                        </Col>
                    </Row>

                    <Form.Item
                        name="description"
                        label="权益描述"
                        rules={[{ max: 500, message: '权益描述不能超过500个字符' }]}
                        extra="详细描述该权益的作用和使用方法（可选）"
                    >
                        <TextArea
                            rows={3}
                            placeholder="请输入权益描述，如“用户可以创建更多的自定义路由，提高API管理灵活性”"
                            aria-label="权益描述输入框"
                            showCount
                            maxLength={500}
                            autoSize={{ minRows: 3, maxRows: 6 }}
                        />
                    </Form.Item>

                    <Row gutter={16}>
                        <Col xs={24} sm={24} md={12}>
                            <Form.Item
                                name="benefitValue"
                                label="权益数值"
                                rules={[
                                    { required: true, message: '请输入权益数值，这是必填项' },
                                    { type: 'number', min: 0, message: '数值必须大于等于0' },
                                    { type: 'number', max: 999999999, message: '数值不能超过9亿' }
                                ]}
                                extra="设置该权益的具体数值，如配额个数、存储大小等"
                            >
                                <InputNumber
                                    style={{ width: '100%' }}
                                    placeholder="请输入权益数值"
                                    min={0}
                                    max={999999999}
                                    step={1}
                                    precision={0}
                                    formatter={value => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ',')}
                                    parser={(value: string | undefined) => {
                                        const parsed = value?.replace(/\$\s?|(,*)/g, '') || '';
                                        return parsed === '' ? 0 : Number(parsed);
                                    }}
                                    aria-label="权益数值输入框"
                                />
                            </Form.Item>
                        </Col>
                        <Col xs={24} sm={24} md={12}>
                            <Form.Item
                                name="unit"
                                label="权益单位"
                                rules={[{ max: 20, message: '单位名称不能超过20个字符' }]}
                                extra="数值的单位，如“个”、“MB”、“项”等（可选）"
                            >
                                <Input
                                    placeholder="请输入单位，如“个”、“MB”、“项”"
                                    aria-label="权益单位输入框"
                                    showCount
                                    maxLength={20}
                                />
                            </Form.Item>
                        </Col>
                    </Row>

                    <Row gutter={16}>
                        <Col xs={24} sm={24} md={12}>
                            <Form.Item
                                name="priority"
                                label="优先级"
                                rules={[
                                    { type: 'number', min: 0, message: '优先级必须大于等于0' },
                                    { type: 'number', max: 999, message: '优先级不能超过999' }
                                ]}
                                extra="设置权益的优先级，数字越大优先级越高（可选）"
                            >
                                <InputNumber
                                    style={{ width: '100%' }}
                                    placeholder="请输入优先级数值"
                                    min={0}
                                    max={999}
                                    step={1}
                                    precision={0}
                                    aria-label="优先级输入框"
                                />
                            </Form.Item>
                        </Col>
                        <Col xs={24} sm={24} md={12}>
                            <Form.Item
                                name="tags"
                                label="标签"
                                rules={[{ max: 200, message: '所有标签总长度不能超过200个字符' }]}
                                extra="用逗号分隔多个标签，用于分类和检索（可选）"
                            >
                                <Input
                                    placeholder="请输入标签，如“热门,推荐,新手”"
                                    aria-label="标签输入框"
                                    showCount
                                    maxLength={200}
                                />
                            </Form.Item>
                        </Col>
                    </Row>

                    <Row gutter={16}>
                        <Col xs={24} sm={24} md={12}>
                            <Form.Item
                                name="validFrom"
                                label="生效开始时间"
                                extra="设置该权益配置的生效开始时间（可选）"
                            >
                                <DatePicker
                                    style={{ width: '100%' }}
                                    placeholder="请选择开始日期"
                                    showTime
                                    format="YYYY-MM-DD HH:mm:ss"
                                    aria-label="生效开始时间选择器"
                                />
                            </Form.Item>
                        </Col>
                        <Col xs={24} sm={24} md={12}>
                            <Form.Item
                                name="validTo"
                                label="生效结束时间"
                                extra="设置该权益配置的生效结束时间（可选）"
                            >
                                <DatePicker
                                    style={{ width: '100%' }}
                                    placeholder="请选择结束日期"
                                    showTime
                                    format="YYYY-MM-DD HH:mm:ss"
                                    aria-label="生效结束时间选择器"
                                />
                            </Form.Item>
                        </Col>
                    </Row>

                    <Form.Item
                        name="configurationJson"
                        label="配置JSON"
                        rules={[
                            { max: 5000, message: '配置JSON不能超过5000个字符' },
                            {
                                validator: (_, value) => {
                                    if (!value) return Promise.resolve();
                                    try {
                                        JSON.parse(value);
                                        return Promise.resolve();
                                    } catch {
                                        return Promise.reject('请输入正确的JSON格式');
                                    }
                                }
                            }
                        ]}
                        extra="高级配置项，用于JSON格式存储复杂配置（可选）"
                    >
                        <TextArea
                            rows={4}
                            placeholder='请输入正确的JSON格式，如：{"maxFiles": 100, "allowedTypes": ["image", "video"]}'
                            aria-label="配置JSON输入框"
                            showCount
                            maxLength={5000}
                            autoSize={{ minRows: 4, maxRows: 10 }}
                        />
                    </Form.Item>
                </Form>
            </Modal>

            {/* 批量创建模态框 */}
            <Modal
                title={(
                    <Space>
                        <AppstoreAddOutlined />
                        批量创建权益配置
                    </Space>
                )}
                open={batchModalVisible}
                onOk={handleBatchCreate}
                onCancel={() => {
                    if (submitting) {
                        return;
                    }
                    setBatchModalVisible(false);
                }}
                width={900}
                destroyOnClose
                confirmLoading={submitting}
                okText="批量创建"
                cancelText="取消"
                maskClosable={!submitting}
                closable={!submitting}
            >
                <div style={{ marginBottom: 16 }}>
                    <Title level={5}>选择预设模板</Title>
                    <Space wrap>
                        {benefitTemplates.map((template) => (
                            <Button
                                key={template.name}
                                onClick={() => applyTemplate(template)}
                                icon={<ThunderboltOutlined />}
                            >
                                {template.name}
                            </Button>
                        ))}
                    </Space>
                </div>

                <Form form={batchForm} layout="vertical">
                    <Form.Item
                        name="planType"
                        label="计划类型"
                        rules={[{ required: true, message: '请选择计划类型' }]}
                    >
                        <Select placeholder="选择计划类型">
                            {Object.values(VipPlanType).map(type => (
                                <Option key={type} value={type}>
                                    <Tag color={vipConfigService.getPlanTypeColor(type)}>
                                        {vipConfigService.getPlanTypeText(type)}
                                    </Tag>
                                </Option>
                            ))}
                        </Select>
                    </Form.Item>

                    <Form.List name="configurations">
                        {(fields, { add, remove }) => (
                            <>
                                {fields.map(({ key, name, ...restField }) => (
                                    <Card key={key} size="small" style={{ marginBottom: 8 }}>
                                        <Row gutter={16}>
                                            <Col span={6}>
                                                <Form.Item
                                                    {...restField}
                                                    name={[name, 'benefitType']}
                                                    rules={[{ required: true, message: '请选择权益类型' }]}
                                                >
                                                    <Select placeholder="权益类型" size="small">
                                                        {Object.values(VipBenefitType).map(type => (
                                                            <Option key={type} value={type}>
                                                                {vipConfigService.getBenefitTypeText(type)}
                                                            </Option>
                                                        ))}
                                                    </Select>
                                                </Form.Item>
                                            </Col>
                                            <Col span={6}>
                                                <Form.Item
                                                    {...restField}
                                                    name={[name, 'name']}
                                                    rules={[{ required: true, message: '请输入名称' }]}
                                                >
                                                    <Input placeholder="权益名称" size="small" />
                                                </Form.Item>
                                            </Col>
                                            <Col span={6}>
                                                <Form.Item
                                                    {...restField}
                                                    name={[name, 'benefitValue']}
                                                    rules={[{ required: true, message: '请输入数值' }]}
                                                >
                                                    <InputNumber
                                                        placeholder="权益数值"
                                                        size="small"
                                                        style={{ width: '100%' }}
                                                        min={0}
                                                    />
                                                </Form.Item>
                                            </Col>
                                            <Col span={5}>
                                                <Form.Item
                                                    {...restField}
                                                    name={[name, 'description']}
                                                >
                                                    <Input placeholder="描述" size="small" />
                                                </Form.Item>
                                            </Col>
                                            <Col span={1}>
                                                <Button
                                                    type="text"
                                                    danger
                                                    size="small"
                                                    icon={<DeleteOutlined />}
                                                    onClick={() => remove(name)}
                                                />
                                            </Col>
                                        </Row>
                                    </Card>
                                ))}
                                <Form.Item>
                                    <Button
                                        type="dashed"
                                        onClick={() => add()}
                                        block
                                        icon={<PlusOutlined />}
                                    >
                                        添加权益配置
                                    </Button>
                                </Form.Item>
                            </>
                        )}
                    </Form.List>
                </Form>
            </Modal>

            {/* 分析数据模态框 */}
            <Modal
                title="VIP权益分析数据"
                open={analyticsModalVisible}
                onCancel={() => setAnalyticsModalVisible(false)}
                width={1000}
                footer={null}
            >
                {analytics ? (
                    <Tabs defaultActiveKey="overview">
                        <TabPane tab="概览" key="overview">
                            <Row gutter={16}>
                                <Col span={6}>
                                    <Statistic
                                        title="VIP用户总数"
                                        value={analytics.totalVipUsers}
                                        prefix={<CustomerServiceOutlined />}
                                    />
                                </Col>
                                <Col span={6}>
                                    <Statistic
                                        title="活跃用户"
                                        value={analytics.activeVipUsers}
                                        prefix={<CheckCircleOutlined />}
                                        valueStyle={{ color: '#3f8600' }}
                                    />
                                </Col>
                                <Col span={6}>
                                    <Statistic
                                        title="转化率"
                                        value={analytics.conversionRate}
                                        suffix="%"
                                        precision={2}
                                        valueStyle={{ color: '#1890ff' }}
                                    />
                                </Col>
                                <Col span={6}>
                                    <Statistic
                                        title="总收入"
                                        value={analytics.totalRevenue}
                                        prefix="¥"
                                        precision={2}
                                        valueStyle={{ color: '#cf1322' }}
                                    />
                                </Col>
                            </Row>
                        </TabPane>
                        <TabPane tab="计划统计" key="plans">
                            <Table
                                dataSource={analytics.planStatistics}
                                columns={[
                                    {
                                        title: '计划类型',
                                        dataIndex: 'planType',
                                        render: (type) => (
                                            <Tag color={vipConfigService.getPlanTypeColor(type)}>
                                                {vipConfigService.getPlanTypeText(type)}
                                            </Tag>
                                        ),
                                    },
                                    { title: '用户数量', dataIndex: 'userCount' },
                                    { 
                                        title: '收入', 
                                        dataIndex: 'revenue',
                                        render: (value) => `¥${value.toFixed(2)}`
                                    },
                                    { 
                                        title: '转化率', 
                                        dataIndex: 'conversionRate',
                                        render: (value) => `${value.toFixed(2)}%`
                                    },
                                    { 
                                        title: '续费率', 
                                        dataIndex: 'renewalRate',
                                        render: (value) => (
                                            <Progress 
                                                percent={value} 
                                                size="small" 
                                                format={(percent) => `${percent?.toFixed(1)}%`}
                                            />
                                        )
                                    },
                                ]}
                                pagination={false}
                                size="small"
                            />
                        </TabPane>
                        <TabPane tab="权益使用" key="benefits">
                            <Table
                                dataSource={analytics.benefitUsageStatistics}
                                columns={[
                                    {
                                        title: '权益类型',
                                        dataIndex: 'benefitType',
                                        render: (type) => (
                                            <Space>
                                                {getBenefitIcon(type)}
                                                {vipConfigService.getBenefitTypeText(type)}
                                            </Space>
                                        ),
                                    },
                                    { title: '使用用户数', dataIndex: 'usersCount' },
                                    { 
                                        title: '总使用次数', 
                                        dataIndex: 'totalUsage',
                                        render: (value) => value.toLocaleString()
                                    },
                                    { 
                                        title: '平均使用率', 
                                        dataIndex: 'averageUsageRate',
                                        render: (value) => (
                                            <Progress 
                                                percent={value} 
                                                size="small" 
                                                format={(percent) => `${percent?.toFixed(1)}%`}
                                            />
                                        )
                                    },
                                    { 
                                        title: '受欢迎程度', 
                                        dataIndex: 'popularityRank',
                                        render: (rank) => (
                                            <Badge 
                                                count={rank} 
                                                showZero 
                                                color={rank <= 3 ? 'gold' : 'blue'} 
                                            />
                                        )
                                    },
                                ]}
                                pagination={false}
                                size="small"
                            />
                        </TabPane>
                    </Tabs>
                ) : (
                    <div style={{ textAlign: 'center', padding: '50px 0' }}>
                        <Spin size="large" tip="正在加载分析数据...">
                            <div style={{ minHeight: 100 }} />
                        </Spin>
                    </div>
                )}
            </Modal>
            
            {/* 浮动按钮 - 快捷操作 */}
            <FloatButton.Group
                type="primary"
                style={{ right: 24, bottom: 24 }}
                icon={<PlusOutlined />}
                tooltip="快速操作"
            >
                <FloatButton
                    icon={<PlusOutlined />}
                    tooltip="新增配置"
                    onClick={handleAdd}
                />
                <FloatButton
                    icon={<BulkOutlined />}
                    tooltip="批量创建"
                    onClick={() => setBatchModalVisible(true)}
                />
                <FloatButton
                    icon={<BarChartOutlined />}
                    tooltip="分析数据"
                    onClick={() => {
                        loadAnalytics();
                        setAnalyticsModalVisible(true);
                    }}
                />
            </FloatButton.Group>
        </div>
    );
};

export default VipBenefitConfig;