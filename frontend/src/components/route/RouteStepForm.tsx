import React, { useState } from 'react';
import { Form, Input, Button, Select, Switch, Tabs, Steps, Card, Row, Col, Divider, InputNumber, Radio, message } from 'antd';
import { CodeOutlined, LockOutlined, SettingOutlined } from '@ant-design/icons';
import type { TabsProps } from 'antd';
import type { Route, RouteCreateData, RouteUpdateData } from '../../services/routeService';

const { Option } = Select;
const { TextArea } = Input;
const { Step } = Steps;

// 定义RouteStep类型
export interface RouteStep {
    title: string;
    icon: React.ReactNode;
    content: React.ReactNode;
}

interface RouteStepFormProps {
    initialValues?: Route;
    onSubmit: (values: RouteCreateData | RouteUpdateData) => void;
    onCancel: () => void;
    isEdit: boolean;
    loading?: boolean;
}

const RouteStepForm: React.FC<RouteStepFormProps> = ({
    initialValues,
    onSubmit,
    onCancel,
    isEdit,
    loading = false
}) => {
    const [form] = Form.useForm();
    const [currentStep, setCurrentStep] = useState(0);
    const [isAdvanced, setIsAdvanced] = useState(false);

    // 设置表单初始值
    React.useEffect(() => {
        if (initialValues) {
            form.setFieldsValue({
                ...initialValues,
                // 确保高级设置有默认值
                cacheEnabled: initialValues.cacheEnabled ?? false,
                cacheTTL: initialValues.cacheTTL ?? 300,
                rateLimit: initialValues.rateLimit ?? 100,
                authType: initialValues.authType ?? 'none',
                isPublic: initialValues.isPublic ?? true,
            });

            // 检查是否有高级设置
            if (
                initialValues.cacheEnabled ||
                initialValues.rateLimit !== 100 ||
                initialValues.authType !== 'none'
            ) {
                setIsAdvanced(true);
            }
        }
    }, [initialValues, form]);

    // 提交表单
    const handleSubmit = async () => {
        try {
            const values = await form.validateFields();
            onSubmit(values);
        } catch (error) {
            console.error('表单验证失败:', error);
        }
    };

    // 下一步
    const handleNext = async () => {
        try {
            if (currentStep === 0) {
                // 验证基本信息表单
                await form.validateFields(['name', 'path', 'method', 'responseType', 'description']);
            } else if (currentStep === 1) {
                // 验证权限设置表单
                await form.validateFields(['isPublic', 'authType', 'allowedRoles']);
            }
            setCurrentStep(currentStep + 1);
        } catch (error) {
            console.error('表单验证失败:', error);
        }
    };

    // 上一步
    const handlePrev = () => {
        setCurrentStep(currentStep - 1);
    };

    // 步骤内容
    const steps = [
        {
            title: '基本信息',
            icon: <CodeOutlined />,
            content: (
                <div style={{ marginTop: 24 }}>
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
                                rules={[
                                    { required: true, message: '请输入路由路径' },
                                    { pattern: /^\//, message: '路径必须以/开头' }
                                ]}
                            >
                                <Input placeholder="请输入路由路径，例如: /api/users" />
                            </Form.Item>
                        </Col>
                    </Row>

                    <Row gutter={16}>
                        <Col span={12}>
                            <Form.Item
                                name="method"
                                label="请求方法"
                                rules={[{ required: true, message: '请选择请求方法' }]}
                            >
                                <Select placeholder="请选择请求方法">
                                    <Option value="GET">GET</Option>
                                    <Option value="POST">POST</Option>
                                    <Option value="PUT">PUT</Option>
                                    <Option value="DELETE">DELETE</Option>
                                    <Option value="PATCH">PATCH</Option>
                                </Select>
                            </Form.Item>
                        </Col>
                        <Col span={12}>
                            <Form.Item
                                name="responseType"
                                label="响应类型"
                                rules={[{ required: true, message: '请选择响应类型' }]}
                            >
                                <Select placeholder="请选择响应类型">
                                    <Option value="JSON">JSON</Option>
                                    <Option value="XML">XML</Option>
                                    <Option value="TEXT">TEXT</Option>
                                    <Option value="BINARY">BINARY</Option>
                                </Select>
                            </Form.Item>
                        </Col>
                    </Row>

                    <Form.Item
                        name="description"
                        label="路由描述"
                    >
                        <TextArea rows={4} placeholder="请输入路由描述信息" />
                    </Form.Item>

                    <Form.Item
                        name="tags"
                        label="标签"
                    >
                        <Select mode="tags" placeholder="请输入标签，回车确认" />
                    </Form.Item>
                </div>
            ),
        },
        {
            title: '权限设置',
            icon: <LockOutlined />,
            content: (
                <div style={{ marginTop: 24 }}>
                    <Form.Item
                        name="isPublic"
                        label="公开访问"
                        valuePropName="checked"
                    >
                        <Switch
                            checkedChildren="公开"
                            unCheckedChildren="私有"
                            onChange={(checked) => {
                                if (checked) {
                                    form.setFieldValue('authType', 'none');
                                }
                            }}
                        />
                    </Form.Item>

                    <Form.Item
                        name="authType"
                        label="认证方式"
                        rules={[{ required: true, message: '请选择认证方式' }]}
                    >
                        <Radio.Group disabled={form.getFieldValue('isPublic')}>
                            <Radio value="none">无需认证</Radio>
                            <Radio value="apiKey">API密钥</Radio>
                            <Radio value="oauth">OAuth 2.0</Radio>
                            <Radio value="jwt">JWT令牌</Radio>
                        </Radio.Group>
                    </Form.Item>

                    {form.getFieldValue('authType') !== 'none' && (
                        <Form.Item
                            name="allowedRoles"
                            label="允许的角色"
                        >
                            <Select mode="multiple" placeholder="请选择允许访问的角色">
                                <Option value="admin">管理员</Option>
                                <Option value="user">普通用户</Option>
                                <Option value="guest">访客</Option>
                                <Option value="api">API用户</Option>
                            </Select>
                        </Form.Item>
                    )}

                    <Form.Item
                        name="ipWhitelist"
                        label="IP白名单"
                    >
                        <Select mode="tags" placeholder="输入IP地址，回车确认" />
                    </Form.Item>
                </div>
            ),
        },
        {
            title: '高级配置',
            icon: <SettingOutlined />,
            content: (
                <div style={{ marginTop: 24 }}>
                    <Divider orientation="left">缓存设置</Divider>
                    <Row gutter={16}>
                        <Col span={12}>
                            <Form.Item
                                name="cacheEnabled"
                                label="启用缓存"
                                valuePropName="checked"
                            >
                                <Switch checkedChildren="开启" unCheckedChildren="关闭" />
                            </Form.Item>
                        </Col>
                        <Col span={12}>
                            <Form.Item
                                name="cacheTTL"
                                label="缓存时间(秒)"
                                dependencies={['cacheEnabled']}
                            >
                                <InputNumber
                                    min={1}
                                    max={3600}
                                    disabled={!form.getFieldValue('cacheEnabled')}
                                    style={{ width: '100%' }}
                                />
                            </Form.Item>
                        </Col>
                    </Row>

                    <Divider orientation="left">限流设置</Divider>
                    <Form.Item
                        name="rateLimit"
                        label="速率限制(次/分钟)"
                    >
                        <InputNumber min={1} max={10000} style={{ width: '100%' }} />
                    </Form.Item>

                    <Divider orientation="left">安全设置</Divider>
                    <Form.Item
                        name="corsEnabled"
                        label="启用CORS"
                        valuePropName="checked"
                    >
                        <Switch checkedChildren="开启" unCheckedChildren="关闭" />
                    </Form.Item>

                    <Form.Item
                        name="allowedOrigins"
                        label="允许的来源"
                        dependencies={['corsEnabled']}
                    >
                        <Select
                            mode="tags"
                            placeholder="输入允许的域名，回车确认"
                            disabled={!form.getFieldValue('corsEnabled')}
                        />
                    </Form.Item>

                    <Form.Item
                        name="securityLevel"
                        label="安全级别"
                    >
                        <Select placeholder="请选择安全级别">
                            <Option value="low">低(基本验证)</Option>
                            <Option value="medium">中(增加请求验证)</Option>
                            <Option value="high">高(严格安全控制)</Option>
                        </Select>
                    </Form.Item>
                </div>
            ),
        },
    ];

    return (
        <div>
            <Steps current={currentStep} style={{ marginBottom: 24 }}>
                {steps.map((step) => (
                    <Step key={step.title} title={step.title} icon={step.icon} />
                ))}
            </Steps>

            <Form
                form={form}
                layout="vertical"
                initialValues={{
                    method: 'GET',
                    responseType: 'JSON',
                    isPublic: true,
                    authType: 'none',
                    cacheEnabled: false,
                    cacheTTL: 300,
                    rateLimit: 100,
                    corsEnabled: false,
                    securityLevel: 'medium',
                }}
            >
                <Card bordered={false}>
                    {steps[currentStep].content}
                </Card>

                <div style={{ marginTop: 24, textAlign: 'right' }}>
                    {currentStep > 0 && (
                        <Button style={{ marginRight: 8 }} onClick={handlePrev}>
                            上一步
                        </Button>
                    )}
                    {currentStep < steps.length - 1 && (
                        <Button type="primary" onClick={handleNext}>
                            下一步
                        </Button>
                    )}
                    {currentStep === steps.length - 1 && (
                        <Button type="primary" loading={loading} onClick={handleSubmit}>
                            {isEdit ? '保存修改' : '创建路由'}
                        </Button>
                    )}
                    <Button style={{ marginLeft: 8 }} onClick={onCancel}>
                        取消
                    </Button>
                </div>
            </Form>
        </div>
    );
};

export default RouteStepForm; 