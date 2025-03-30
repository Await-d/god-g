import React, { useState, useEffect } from 'react';
import {
    Form,
    Input,
    Button,
    Select,
    Radio,
    Card,
    message,
    Row,
    Col,
    Space,
    Tabs,
    Divider,
    Typography
} from 'antd';
import { SaveOutlined, CheckOutlined, CloseOutlined } from '@ant-design/icons';
import RouteParamValidator, { ParamRule } from './RouteParamValidator';
import RouteResponseTransformer, { ResponseTransformRule } from './RouteResponseTransformer';
import RouteCacheConfig, { CacheConfig } from './RouteCacheConfig';
import RouteStepForm, { RouteStep } from './RouteStepForm';

const { TabPane } = Tabs;
const { Option } = Select;
const { Title } = Typography;

export interface RouteFormData {
    id?: string;
    name: string;
    path: string;
    method: string;
    description?: string;
    status: 'active' | 'inactive' | 'draft';
    responseType: string;
    tags?: string[];
    params?: ParamRule[];
    response?: ResponseTransformRule;
    cache?: CacheConfig;
    steps?: RouteStep[];
}

export interface RouteFormProps {
    initialValues?: RouteFormData;
    onSubmit?: (values: RouteFormData) => void;
    onCancel?: () => void;
    loading?: boolean;
    mode?: 'create' | 'edit' | 'view';
}

const defaultValues: RouteFormData = {
    name: '',
    path: '',
    method: 'GET',
    status: 'draft',
    responseType: 'application/json',
    tags: [],
    params: [],
    response: {
        enabled: false,
        type: 'template',
        template: '{\n  "code": 0,\n  "message": "success",\n  "data": {{response}}\n}',
        contentType: 'application/json',
        statusCode: 200
    },
    cache: {
        enabled: false,
        strategy: 'memory',
        ttl: 5,
        timeUnit: 'minutes'
    },
    steps: []
};

const methodOptions = [
    { label: 'GET', value: 'GET' },
    { label: 'POST', value: 'POST' },
    { label: 'PUT', value: 'PUT' },
    { label: 'DELETE', value: 'DELETE' },
    { label: 'PATCH', value: 'PATCH' },
    { label: 'OPTIONS', value: 'OPTIONS' },
    { label: 'HEAD', value: 'HEAD' }
];

const responseTypeOptions = [
    { label: 'JSON', value: 'application/json' },
    { label: 'XML', value: 'application/xml' },
    { label: 'Text', value: 'text/plain' },
    { label: 'HTML', value: 'text/html' },
    { label: 'Binary', value: 'application/octet-stream' }
];

const statusOptions = [
    { label: '激活', value: 'active' },
    { label: '停用', value: 'inactive' },
    { label: '草稿', value: 'draft' }
];

const RouteForm: React.FC<RouteFormProps> = ({
    initialValues,
    onSubmit,
    onCancel,
    loading = false,
    mode = 'create'
}) => {
    const [form] = Form.useForm();
    const [activeTab, setActiveTab] = useState<string>('basic');
    const [formValues, setFormValues] = useState<RouteFormData>({
        ...defaultValues,
        ...initialValues
    });

    const isViewOnly = mode === 'view';

    useEffect(() => {
        if (initialValues) {
            form.setFieldsValue(initialValues);
            setFormValues({ ...defaultValues, ...initialValues });
        }
    }, [initialValues, form]);

    const handleFinish = (values: RouteFormData) => {
        const finalValues = {
            ...formValues,
            ...values
        };
        onSubmit?.(finalValues);
        message.success(`路由${mode === 'create' ? '创建' : '更新'}成功`);
    };

    const handleValuesChange = (changedValues: any, allValues: any) => {
        setFormValues((prev) => ({ ...prev, ...changedValues }));
    };

    const handleParamsChange = (params: ParamRule[]) => {
        setFormValues((prev) => ({ ...prev, params }));
        form.setFieldsValue({ params });
    };

    const handleResponseChange = (response: ResponseTransformRule) => {
        setFormValues((prev) => ({ ...prev, response }));
        form.setFieldsValue({ response });
    };

    const handleCacheChange = (cache: CacheConfig) => {
        setFormValues((prev) => ({ ...prev, cache }));
        form.setFieldsValue({ cache });
    };

    const handleStepsChange = (steps: RouteStep[]) => {
        setFormValues((prev) => ({ ...prev, steps }));
        form.setFieldsValue({ steps });
    };

    return (
        <Card bordered={false}>
            <Form
                form={form}
                layout="vertical"
                initialValues={formValues}
                onFinish={handleFinish}
                onValuesChange={handleValuesChange}
                disabled={isViewOnly}
            >
                <Tabs activeKey={activeTab} onChange={setActiveTab}>
                    <TabPane tab="基本信息" key="basic">
                        <Row gutter={16}>
                            <Col span={12}>
                                <Form.Item
                                    name="name"
                                    label="路由名称"
                                    rules={[{ required: true, message: '请输入路由名称' }]}
                                >
                                    <Input placeholder="请输入路由名称" />
                                </Form.Item>
                            </Col>
                            <Col span={12}>
                                <Form.Item
                                    name="path"
                                    label="路由路径"
                                    rules={[{ required: true, message: '请输入路由路径' }]}
                                >
                                    <Input placeholder="例如: /api/users/:id" />
                                </Form.Item>
                            </Col>
                        </Row>

                        <Row gutter={16}>
                            <Col span={8}>
                                <Form.Item
                                    name="method"
                                    label="请求方法"
                                    rules={[{ required: true, message: '请选择请求方法' }]}
                                >
                                    <Select placeholder="请选择请求方法">
                                        {methodOptions.map(option => (
                                            <Option key={option.value} value={option.value}>{option.label}</Option>
                                        ))}
                                    </Select>
                                </Form.Item>
                            </Col>
                            <Col span={8}>
                                <Form.Item
                                    name="responseType"
                                    label="响应类型"
                                    rules={[{ required: true, message: '请选择响应类型' }]}
                                >
                                    <Select placeholder="请选择响应类型">
                                        {responseTypeOptions.map(option => (
                                            <Option key={option.value} value={option.value}>{option.label}</Option>
                                        ))}
                                    </Select>
                                </Form.Item>
                            </Col>
                            <Col span={8}>
                                <Form.Item
                                    name="status"
                                    label="状态"
                                    rules={[{ required: true, message: '请选择状态' }]}
                                >
                                    <Radio.Group optionType="button" buttonStyle="solid">
                                        {statusOptions.map(option => (
                                            <Radio.Button key={option.value} value={option.value}>
                                                {option.label}
                                            </Radio.Button>
                                        ))}
                                    </Radio.Group>
                                </Form.Item>
                            </Col>
                        </Row>

                        <Form.Item
                            name="tags"
                            label="标签"
                        >
                            <Select
                                mode="tags"
                                placeholder="输入标签后按回车"
                                style={{ width: '100%' }}
                            />
                        </Form.Item>

                        <Form.Item
                            name="description"
                            label="描述"
                        >
                            <Input.TextArea rows={4} placeholder="请输入路由描述信息" />
                        </Form.Item>
                    </TabPane>

                    <TabPane tab="参数验证" key="params">
                        <Form.Item
                            name="params"
                            noStyle
                        >
                            <RouteParamValidator
                                onChange={handleParamsChange}
                                readOnly={isViewOnly}
                            />
                        </Form.Item>
                    </TabPane>

                    <TabPane tab="路由步骤" key="steps">
                        <Form.Item
                            name="steps"
                            noStyle
                        >
                            <RouteStepForm
                                onChange={handleStepsChange}
                                readOnly={isViewOnly}
                            />
                        </Form.Item>
                    </TabPane>

                    <TabPane tab="响应转换" key="response">
                        <Form.Item
                            name="response"
                            noStyle
                        >
                            <RouteResponseTransformer
                                onChange={handleResponseChange}
                                readOnly={isViewOnly}
                            />
                        </Form.Item>
                    </TabPane>

                    <TabPane tab="缓存配置" key="cache">
                        <Form.Item
                            name="cache"
                            noStyle
                        >
                            <RouteCacheConfig
                                onChange={handleCacheChange}
                                readOnly={isViewOnly}
                            />
                        </Form.Item>
                    </TabPane>
                </Tabs>

                {!isViewOnly && (
                    <Divider />
                )}

                <Form.Item style={{ marginBottom: 0 }}>
                    <Space>
                        {!isViewOnly && (
                            <Button
                                type="primary"
                                htmlType="submit"
                                loading={loading}
                                icon={<SaveOutlined />}
                            >
                                {mode === 'create' ? '创建路由' : '保存修改'}
                            </Button>
                        )}

                        <Button
                            onClick={onCancel}
                            icon={isViewOnly ? <CloseOutlined /> : undefined}
                        >
                            {isViewOnly ? '关闭' : '取消'}
                        </Button>

                        {mode === 'edit' && (
                            <Button type="dashed">
                                测试路由
                            </Button>
                        )}
                    </Space>
                </Form.Item>
            </Form>
        </Card>
    );
};

export default RouteForm; 