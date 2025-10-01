import React, { useState, useEffect } from 'react';
import {
    Form,
    Input,
    InputNumber,
    Switch,
    Select,
    Row,
    Col,
    Card,
    Typography,
    Space,
    Alert,
    Divider,
    Tag,
    Statistic,
    Progress,
    Tooltip,
    Button
} from 'antd';
import type { FormInstance } from 'antd/es/form';
import {
    InfoCircleOutlined,
    SecurityScanOutlined,
    ApiOutlined,
    ClockCircleOutlined,
    UserOutlined,
    GlobalOutlined,
    CalculatorOutlined,
    CheckCircleOutlined,
    ExclamationTriangleOutlined
} from '@ant-design/icons';
import freeRouteService, { 
    ConfigureFreeRouteRequest, 
    UpdateFreeRouteQuotaRequest, 
    FreeRouteQuota,
    FreeRouteUsageStats 
} from '../../services/freeRouteService';

const { Title, Text, Paragraph } = Typography;
const { Option } = Select;

interface Route {
    id: string;
    path: string;
    targetUrl: string;
    isActive: boolean;
    name?: string;
}

interface FreeRouteQuotaFormProps {
    form: FormInstance;
    editMode?: boolean;
    currentRoute?: FreeRouteQuota | null;
    routes: Route[];
    onValuesChange?: (changedValues: any, allValues: any) => void;
    loading?: boolean;
}

interface QuotaPreview {
    dailyLimit: number;
    weeklyLimit: number;
    monthlyLimit: number;
    ipDailyLimit: number;
    estimatedConcurrency: number;
    costLevel: 'low' | 'medium' | 'high';
    warnings: string[];
}

const FreeRouteQuotaForm: React.FC<FreeRouteQuotaFormProps> = ({
    form,
    editMode = false,
    currentRoute,
    routes,
    onValuesChange,
    loading = false
}) => {
    const [usageStats, setUsageStats] = useState<FreeRouteUsageStats | null>(null);
    const [statsLoading, setStatsLoading] = useState(false);
    const [quotaPreview, setQuotaPreview] = useState<QuotaPreview | null>(null);

    // 获取可配置的路由选项
    const getAvailableRoutes = () => {
        if (editMode) {
            return routes;
        }
        // 在添加模式下，需要排除已配置的路由
        // 这里简化处理，实际应该从父组件传入已配置的路由ID列表
        return routes.filter(route => route.isActive);
    };

    // 加载路由使用统计
    const loadRouteStats = async (routeId: string) => {
        if (!routeId) return;
        
        setStatsLoading(true);
        try {
            const stats = await freeRouteService.getUsageStatistics(routeId);
            setUsageStats(stats);
        } catch (error) {
            console.error('加载统计数据失败', error);
            setUsageStats(null);
        } finally {
            setStatsLoading(false);
        }
    };

    // 计算配额预览
    const calculateQuotaPreview = (values: any): QuotaPreview => {
        const dailyLimit = values.dailyLimit || 0;
        const weeklyLimit = values.weeklyLimit || 0;
        const monthlyLimit = values.monthlyLimit || 0;
        const ipDailyLimit = values.ipDailyLimit || 0;

        // 估算并发量（假设平均分布在24小时内）
        const estimatedConcurrency = Math.ceil(dailyLimit / 24 / 60); // 每分钟请求数

        // 判断成本级别
        let costLevel: 'low' | 'medium' | 'high' = 'low';
        if (dailyLimit > 10000 || monthlyLimit > 300000) {
            costLevel = 'high';
        } else if (dailyLimit > 1000 || monthlyLimit > 30000) {
            costLevel = 'medium';
        }

        // 生成警告信息
        const warnings: string[] = [];
        
        if (dailyLimit * 7 > weeklyLimit) {
            warnings.push('周限制可能小于日限制的7倍，可能导致周中达到限制');
        }
        
        if (dailyLimit * 30 > monthlyLimit) {
            warnings.push('月限制可能小于日限制的30倍，可能导致月中达到限制');
        }
        
        if (ipDailyLimit > dailyLimit) {
            warnings.push('IP日限制大于总日限制，IP限制将不会生效');
        }
        
        if (estimatedConcurrency > 100) {
            warnings.push('预估并发量较高，请确保后端服务能够承受');
        }

        if (dailyLimit > 50000) {
            warnings.push('日限制过高，建议考虑分级定价或付费方案');
        }

        return {
            dailyLimit,
            weeklyLimit,
            monthlyLimit,
            ipDailyLimit,
            estimatedConcurrency,
            costLevel,
            warnings
        };
    };

    // 处理表单值变化
    const handleValuesChange = (changedValues: any, allValues: any) => {
        // 计算配额预览
        const preview = calculateQuotaPreview(allValues);
        setQuotaPreview(preview);

        // 如果路由ID发生变化，加载统计数据
        if (changedValues.routeId) {
            loadRouteStats(changedValues.routeId);
        }

        // 调用父组件的回调
        onValuesChange?.(changedValues, allValues);
    };

    // 初始化时计算预览
    useEffect(() => {
        const values = form.getFieldsValue();
        const preview = calculateQuotaPreview(values);
        setQuotaPreview(preview);

        if (values.routeId) {
            loadRouteStats(values.routeId);
        }
    }, [form]);

    // 获取成本级别的颜色和文本
    const getCostLevelInfo = (level: 'low' | 'medium' | 'high') => {
        switch (level) {
            case 'low':
                return { color: 'green', text: '低成本' };
            case 'medium':
                return { color: 'orange', text: '中等成本' };
            case 'high':
                return { color: 'red', text: '高成本' };
        }
    };

    // 预设配额模板
    const quotaTemplates = [
        {
            name: '轻量级',
            daily: 100,
            weekly: 700,
            monthly: 3000,
            ipDaily: 10,
            description: '适合个人开发者测试使用'
        },
        {
            name: '标准级',
            daily: 1000,
            weekly: 7000,
            monthly: 30000,
            ipDaily: 100,
            description: '适合小型应用或开发环境'
        },
        {
            name: '专业级',
            daily: 10000,
            weekly: 70000,
            monthly: 300000,
            ipDaily: 1000,
            description: '适合中型应用或生产环境'
        },
        {
            name: '企业级',
            daily: 50000,
            weekly: 350000,
            monthly: 1500000,
            ipDaily: 5000,
            description: '适合大型应用或高并发场景'
        }
    ];

    // 应用配额模板
    const applyTemplate = (template: typeof quotaTemplates[0]) => {
        form.setFieldsValue({
            dailyLimit: template.daily,
            weeklyLimit: template.weekly,
            monthlyLimit: template.monthly,
            ipDailyLimit: template.ipDaily,
        });
        
        const values = form.getFieldsValue();
        handleValuesChange({}, values);
    };

    return (
        <div>
            <Form
                form={form}
                layout="vertical"
                onValuesChange={handleValuesChange}
                initialValues={{
                    dailyLimit: 1000,
                    weeklyLimit: 7000,
                    monthlyLimit: 30000,
                    ipDailyLimit: 100,
                    requireAuth: false,
                    isActive: true,
                }}
            >
                {/* 路由选择 */}
                <Form.Item
                    name="routeId"
                    label={
                        <Space>
                            <ApiOutlined />
                            选择路由
                        </Space>
                    }
                    rules={[{ required: true, message: '请选择要配置的路由' }]}
                >
                    <Select
                        placeholder="选择一个路由进行配置"
                        disabled={editMode}
                        showSearch
                        optionFilterProp="children"
                        loading={loading}
                    >
                        {getAvailableRoutes().map(route => (
                            <Option key={route.id} value={route.id}>
                                <Space direction="vertical" size={0}>
                                    <Text code>{route.path}</Text>
                                    <Text type="secondary" style={{ fontSize: '12px' }}>
                                        {route.targetUrl}
                                    </Text>
                                </Space>
                            </Option>
                        ))}
                    </Select>
                </Form.Item>

                {/* 配额模板 */}
                {!editMode && (
                    <Card size="small" style={{ marginBottom: 16 }}>
                        <Title level={5}>
                            <CalculatorOutlined style={{ marginRight: 8 }} />
                            配额模板
                        </Title>
                        <Space wrap>
                            {quotaTemplates.map((template) => (
                                <Button
                                    key={template.name}
                                    size="small"
                                    onClick={() => applyTemplate(template)}
                                >
                                    {template.name}
                                </Button>
                            ))}
                        </Space>
                        <Paragraph style={{ marginTop: 8, marginBottom: 0 }}>
                            <Text type="secondary" style={{ fontSize: '12px' }}>
                                选择模板可快速填充推荐的配额设置
                            </Text>
                        </Paragraph>
                    </Card>
                )}

                {/* 配额设置 */}
                <Card title="配额限制设置" size="small" style={{ marginBottom: 16 }}>
                    <Row gutter={16}>
                        <Col span={12}>
                            <Form.Item
                                name="dailyLimit"
                                label={
                                    <Space>
                                        <ClockCircleOutlined />
                                        日访问限制
                                    </Space>
                                }
                                rules={[
                                    { required: true, message: '请输入日访问限制' },
                                    { type: 'number', min: 1, max: 100000, message: '范围: 1-100,000' }
                                ]}
                            >
                                <InputNumber
                                    style={{ width: '100%' }}
                                    placeholder="每日最大访问次数"
                                    min={1}
                                    max={100000}
                                    formatter={value => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ',')}
                                    parser={value => value!.replace(/\$\s?|(,*)/g, '')}
                                />
                            </Form.Item>
                        </Col>
                        <Col span={12}>
                            <Form.Item
                                name="weeklyLimit"
                                label={
                                    <Space>
                                        <ClockCircleOutlined />
                                        周访问限制
                                    </Space>
                                }
                                rules={[
                                    { required: true, message: '请输入周访问限制' },
                                    { type: 'number', min: 1, max: 700000, message: '范围: 1-700,000' }
                                ]}
                            >
                                <InputNumber
                                    style={{ width: '100%' }}
                                    placeholder="每周最大访问次数"
                                    min={1}
                                    max={700000}
                                    formatter={value => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ',')}
                                    parser={value => value!.replace(/\$\s?|(,*)/g, '')}
                                />
                            </Form.Item>
                        </Col>
                    </Row>

                    <Row gutter={16}>
                        <Col span={12}>
                            <Form.Item
                                name="monthlyLimit"
                                label={
                                    <Space>
                                        <ClockCircleOutlined />
                                        月访问限制
                                    </Space>
                                }
                                rules={[
                                    { required: true, message: '请输入月访问限制' },
                                    { type: 'number', min: 1, max: 3000000, message: '范围: 1-3,000,000' }
                                ]}
                            >
                                <InputNumber
                                    style={{ width: '100%' }}
                                    placeholder="每月最大访问次数"
                                    min={1}
                                    max={3000000}
                                    formatter={value => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ',')}
                                    parser={value => value!.replace(/\$\s?|(,*)/g, '')}
                                />
                            </Form.Item>
                        </Col>
                        <Col span={12}>
                            <Form.Item
                                name="ipDailyLimit"
                                label={
                                    <Space>
                                        <GlobalOutlined />
                                        IP日限制
                                    </Space>
                                }
                                rules={[
                                    { required: true, message: '请输入IP日限制' },
                                    { type: 'number', min: 1, max: 10000, message: '范围: 1-10,000' }
                                ]}
                            >
                                <InputNumber
                                    style={{ width: '100%' }}
                                    placeholder="单IP每日最大访问次数"
                                    min={1}
                                    max={10000}
                                    formatter={value => `${value}`.replace(/\B(?=(\d{3})+(?!\d))/g, ',')}
                                    parser={value => value!.replace(/\$\s?|(,*)/g, '')}
                                />
                            </Form.Item>
                        </Col>
                    </Row>
                </Card>

                {/* 访问控制设置 */}
                <Card title="访问控制设置" size="small" style={{ marginBottom: 16 }}>
                    <Row gutter={16}>
                        <Col span={12}>
                            <Form.Item
                                name="requireAuth"
                                label={
                                    <Space>
                                        <SecurityScanOutlined />
                                        是否需要认证
                                    </Space>
                                }
                                valuePropName="checked"
                            >
                                <Switch 
                                    checkedChildren="需要认证" 
                                    unCheckedChildren="无需认证" 
                                />
                            </Form.Item>
                        </Col>
                        {editMode && (
                            <Col span={12}>
                                <Form.Item
                                    name="isActive"
                                    label={
                                        <Space>
                                            <CheckCircleOutlined />
                                            配置状态
                                        </Space>
                                    }
                                    valuePropName="checked"
                                >
                                    <Switch 
                                        checkedChildren="启用" 
                                        unCheckedChildren="禁用" 
                                    />
                                </Form.Item>
                            </Col>
                        )}
                    </Row>
                </Card>

                {/* 当前使用统计 */}
                {editMode && usageStats && (
                    <Card 
                        title="当前使用统计" 
                        size="small" 
                        style={{ marginBottom: 16 }}
                        loading={statsLoading}
                    >
                        <Row gutter={16}>
                            <Col span={6}>
                                <Statistic
                                    title="今日使用"
                                    value={usageStats.todayUsageCount}
                                    suffix={`/ ${usageStats.todayRemainingQuota + usageStats.todayUsageCount}`}
                                />
                            </Col>
                            <Col span={6}>
                                <Statistic
                                    title="本周使用"
                                    value={usageStats.weekUsageCount}
                                />
                            </Col>
                            <Col span={6}>
                                <Statistic
                                    title="本月使用"
                                    value={usageStats.monthUsageCount}
                                />
                            </Col>
                            <Col span={6}>
                                <Statistic
                                    title="总使用量"
                                    value={usageStats.totalUsageCount}
                                />
                            </Col>
                        </Row>
                        
                        {usageStats.lastAccessTime && (
                            <div style={{ marginTop: 16 }}>
                                <Text type="secondary">
                                    最后访问时间: {new Date(usageStats.lastAccessTime).toLocaleString('zh-CN')}
                                </Text>
                            </div>
                        )}
                    </Card>
                )}

                {/* 配额预览 */}
                {quotaPreview && (
                    <Card title="配额预览与建议" size="small">
                        <Row gutter={16} style={{ marginBottom: 16 }}>
                            <Col span={6}>
                                <Statistic
                                    title="预估并发量"
                                    value={quotaPreview.estimatedConcurrency}
                                    suffix="req/min"
                                />
                            </Col>
                            <Col span={6}>
                                <Statistic
                                    title="成本级别"
                                    value={getCostLevelInfo(quotaPreview.costLevel).text}
                                    valueStyle={{ 
                                        color: getCostLevelInfo(quotaPreview.costLevel).color 
                                    }}
                                />
                            </Col>
                            <Col span={12}>
                                <div>
                                    <Text strong>配额比例检查</Text>
                                    <div style={{ marginTop: 8 }}>
                                        <Space wrap>
                                            <Tag color={quotaPreview.dailyLimit * 7 <= quotaPreview.weeklyLimit ? 'green' : 'orange'}>
                                                日/周比例
                                            </Tag>
                                            <Tag color={quotaPreview.dailyLimit * 30 <= quotaPreview.monthlyLimit ? 'green' : 'orange'}>
                                                日/月比例
                                            </Tag>
                                            <Tag color={quotaPreview.ipDailyLimit <= quotaPreview.dailyLimit ? 'green' : 'orange'}>
                                                IP限制合理性
                                            </Tag>
                                        </Space>
                                    </div>
                                </div>
                            </Col>
                        </Row>

                        {/* 警告信息 */}
                        {quotaPreview.warnings.length > 0 && (
                            <Alert
                                type="warning"
                                icon={<ExclamationTriangleOutlined />}
                                message="配置建议"
                                description={
                                    <ul style={{ marginBottom: 0, paddingLeft: 20 }}>
                                        {quotaPreview.warnings.map((warning, index) => (
                                            <li key={index}>{warning}</li>
                                        ))}
                                    </ul>
                                }
                                style={{ marginTop: 16 }}
                            />
                        )}

                        {/* 配置说明 */}
                        <Alert
                            type="info"
                            icon={<InfoCircleOutlined />}
                            message="配置说明"
                            description={
                                <div>
                                    <Paragraph style={{ marginBottom: 8 }}>
                                        • <strong>日/周/月限制</strong>: 限制总体访问量，防止服务过载
                                    </Paragraph>
                                    <Paragraph style={{ marginBottom: 8 }}>
                                        • <strong>IP限制</strong>: 防止单一IP过度使用，确保公平性
                                    </Paragraph>
                                    <Paragraph style={{ marginBottom: 0 }}>
                                        • <strong>认证要求</strong>: 启用后只有登录用户可访问，提高安全性
                                    </Paragraph>
                                </div>
                            }
                            style={{ marginTop: 16 }}
                        />
                    </Card>
                )}
            </Form>
        </div>
    );
};

export default FreeRouteQuotaForm;