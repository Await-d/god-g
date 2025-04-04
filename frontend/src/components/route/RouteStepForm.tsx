import React, { useState, useEffect } from 'react';
import { Form, Input, Button, Select, Switch, Steps, Card, Row, Col, Divider, InputNumber, Radio, message } from 'antd';
import { CodeOutlined, LockOutlined, SettingOutlined } from '@ant-design/icons';
import type { TabsProps } from 'antd';
import type { Route, RouteCreateData, RouteUpdateData } from '../../services/routeService';

const { Option } = Select;
const { TextArea } = Input;
const { Step } = Steps;

// 定义RouteStep类型
export interface RouteStep {
    id?: string;
    title: string;
    type: string;
    config: Record<string, any>;
    order: number;
    enabled: boolean;
}

export interface RouteStepFormProps {
    value?: RouteStep[];
    onChange?: (steps: RouteStep[]) => void;
    readOnly?: boolean;
}

const RouteStepForm: React.FC<RouteStepFormProps> = ({
    value = [],
    onChange,
    readOnly = false
}) => {
    const [currentStep, setCurrentStep] = useState(0);
    const [steps, setSteps] = useState<RouteStep[]>(value);
    const [formValues, setFormValues] = useState<Record<string, any>>({
        method: 'GET',
        responseType: 'JSON',
        isPublic: true,
        authType: 'none',
        cacheEnabled: false,
        cacheTTL: 300,
        rateLimit: 100,
        corsEnabled: false,
        securityLevel: 'medium',
    });

    // 监听value变化
    useEffect(() => {
        if (value?.length) {
            setSteps(value);
        }
    }, [value]);

    // 当内部状态变化时，通知父组件
    const updateSteps = (newSteps: RouteStep[]) => {
        setSteps(newSteps);
        onChange?.(newSteps);
    };

    // 处理表单值变化
    const handleValuesChange = (changedValues: Record<string, any>) => {
        setFormValues(prev => ({ ...prev, ...changedValues }));
    };

    // 处理下一步
    const handleNext = () => {
        setCurrentStep(prev => prev + 1);
    };

    // 处理上一步
    const handlePrev = () => {
        setCurrentStep(prev => prev - 1);
    };

    // 处理添加步骤
    const handleAddStep = () => {
        const newStep: RouteStep = {
            id: `step-${Date.now()}`,
            title: `步骤 ${steps.length + 1}`,
            type: 'request',
            config: {},
            order: steps.length,
            enabled: true
        };

        updateSteps([...steps, newStep]);
    };

    // 步骤内容配置
    const stepComponents = [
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
                                <Input placeholder="请输入路由名称" disabled={readOnly} />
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
                                <Input placeholder="请输入路由路径，例如: /api/users" disabled={readOnly} />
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
                                <Select placeholder="请选择请求方法" disabled={readOnly}>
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
                                <Select placeholder="请选择响应类型" disabled={readOnly}>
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
                        <TextArea rows={4} placeholder="请输入路由描述信息" disabled={readOnly} />
                    </Form.Item>

                    <Form.Item
                        name="tags"
                        label="标签"
                    >
                        <Select mode="tags" placeholder="请输入标签，回车确认" disabled={readOnly} />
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
                            disabled={readOnly}
                            onChange={(checked) => {
                                handleValuesChange({ isPublic: checked });
                                if (checked) {
                                    handleValuesChange({ authType: 'none' });
                                }
                            }}
                        />
                    </Form.Item>

                    <Form.Item
                        name="authType"
                        label="认证方式"
                        rules={[{ required: true, message: '请选择认证方式' }]}
                    >
                        <Radio.Group disabled={formValues.isPublic || readOnly}>
                            <Radio value="none">无需认证</Radio>
                            <Radio value="apiKey">API密钥</Radio>
                            <Radio value="oauth">OAuth 2.0</Radio>
                            <Radio value="jwt">JWT令牌</Radio>
                        </Radio.Group>
                    </Form.Item>

                    {formValues.authType !== 'none' && (
                        <Form.Item
                            name="allowedRoles"
                            label="允许的角色"
                        >
                            <Select
                                mode="multiple"
                                placeholder="请选择允许访问的角色"
                                disabled={readOnly}
                            >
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
                        <Select mode="tags" placeholder="输入IP地址，回车确认" disabled={readOnly} />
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
                                <Switch
                                    checkedChildren="开启"
                                    unCheckedChildren="关闭"
                                    disabled={readOnly}
                                    onChange={(checked) => handleValuesChange({ cacheEnabled: checked })}
                                />
                            </Form.Item>
                        </Col>
                        <Col span={12}>
                            <Form.Item
                                name="cacheTTL"
                                label="缓存时间(秒)"
                            >
                                <InputNumber
                                    min={1}
                                    max={3600}
                                    disabled={!formValues.cacheEnabled || readOnly}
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
                        <InputNumber
                            min={1}
                            max={10000}
                            style={{ width: '100%' }}
                            disabled={readOnly}
                        />
                    </Form.Item>

                    <Divider orientation="left">安全设置</Divider>
                    <Form.Item
                        name="corsEnabled"
                        label="启用CORS"
                        valuePropName="checked"
                    >
                        <Switch
                            checkedChildren="开启"
                            unCheckedChildren="关闭"
                            disabled={readOnly}
                            onChange={(checked) => handleValuesChange({ corsEnabled: checked })}
                        />
                    </Form.Item>

                    <Form.Item
                        name="allowedOrigins"
                        label="允许的来源"
                    >
                        <Select
                            mode="tags"
                            placeholder="输入允许的域名，回车确认"
                            disabled={!formValues.corsEnabled || readOnly}
                        />
                    </Form.Item>

                    <Form.Item
                        name="securityLevel"
                        label="安全级别"
                    >
                        <Select placeholder="请选择安全级别" disabled={readOnly}>
                            <Option value="low">低(基本验证)</Option>
                            <Option value="medium">中(增加请求验证)</Option>
                            <Option value="high">高(严格安全控制)</Option>
                        </Select>
                    </Form.Item>
                </div>
            ),
        },
    ];

    // 步骤图标映射
    const iconMap = {
        '基本信息': <CodeOutlined />,
        '权限设置': <LockOutlined />,
        '高级配置': <SettingOutlined />
    };

    return (
        <div className="route-step-form">
            <Steps current={currentStep} style={{ marginBottom: 24 }}>
                {stepComponents.map((step) => (
                    <Step key={step.title} title={step.title} icon={step.icon} />
                ))}
            </Steps>

            <div className="step-content">
                <Card variant="borderless">
                    {stepComponents[currentStep].content}
                </Card>

                {!readOnly && (
                    <div style={{ marginTop: 24, textAlign: 'right' }}>
                        {currentStep > 0 && (
                            <Button style={{ marginRight: 8 }} onClick={handlePrev}>
                                上一步
                            </Button>
                        )}
                        {currentStep < stepComponents.length - 1 && (
                            <Button type="primary" onClick={handleNext}>
                                下一步
                            </Button>
                        )}
                        {currentStep === stepComponents.length - 1 && (
                            <Button
                                type="primary"
                                onClick={handleAddStep}
                            >
                                添加步骤
                            </Button>
                        )}
                    </div>
                )}
            </div>

            {steps.length > 0 && (
                <div className="route-steps-list" style={{ marginTop: 24 }}>
                    <Divider orientation="left">已配置步骤</Divider>
                    {steps.map((step, index) => (
                        <Card
                            key={step.id || index}
                            title={step.title}
                            style={{ marginBottom: 12 }}
                            variant="outlined"
                            extra={
                                !readOnly && (
                                    <Button
                                        size="small"
                                        danger
                                        onClick={() => {
                                            const newSteps = steps.filter((_, i) => i !== index);
                                            updateSteps(newSteps);
                                        }}
                                    >
                                        删除
                                    </Button>
                                )
                            }
                        >
                            <p>类型: {step.type}</p>
                            <p>顺序: {step.order}</p>
                            <p>状态: {step.enabled ? '启用' : '禁用'}</p>
                        </Card>
                    ))}
                </div>
            )}
        </div>
    );
};

export default RouteStepForm; 