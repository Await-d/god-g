import React, { useState } from 'react';
import {
    Typography,
    Form,
    Input,
    Button,
    Switch,
    InputNumber,
    Select,
    Tabs,
    Divider,
    Card,
    Row,
    Col,
    Alert,
    Space,
    Radio,
    Table
} from 'antd';
import {
    SaveOutlined,
    CloudServerOutlined,
    MailOutlined,
    ApiOutlined,
    WarningOutlined,
    LockOutlined
} from '@ant-design/icons';

const { Title } = Typography;
const { Option } = Select;
const { TabPane } = Tabs;
const { TextArea } = Input;

interface SystemTheme {
    key: string;
    name: string;
    primaryColor: string;
    status: string;
}

const Settings: React.FC = () => {
    const [generalForm] = Form.useForm();
    const [securityForm] = Form.useForm();
    const [activeTab, setActiveTab] = useState('general');

    // 模拟数据
    const themesData: SystemTheme[] = [
        {
            key: '1',
            name: '默认主题',
            primaryColor: '#1890ff',
            status: 'active',
        },
        {
            key: '2',
            name: '暗色主题',
            primaryColor: '#001529',
            status: 'inactive',
        },
        {
            key: '3',
            name: '绿色主题',
            primaryColor: '#52c41a',
            status: 'inactive',
        },
    ];

    const themeColumns = [
        {
            title: '主题名称',
            dataIndex: 'name',
            key: 'name',
        },
        {
            title: '主色调',
            dataIndex: 'primaryColor',
            key: 'primaryColor',
            render: (color: string) => (
                <div style={{ display: 'flex', alignItems: 'center' }}>
                    <div style={{ width: 20, height: 20, background: color, marginRight: 8, borderRadius: 4 }} />
                    {color}
                </div>
            ),
        },
        {
            title: '状态',
            dataIndex: 'status',
            key: 'status',
            render: (status: string) => (
                status === 'active' ? '激活' : '未激活'
            ),
        },
        {
            title: '操作',
            key: 'action',
            render: (_: any, record: SystemTheme) => (
                <Button type="link" disabled={record.status === 'active'}>
                    {record.status === 'active' ? '当前使用' : '应用主题'}
                </Button>
            ),
        },
    ];

    const handleGeneralSubmit = (values: any) => {
        console.log('提交的一般设置: ', values);
    };

    const handleSecuritySubmit = (values: any) => {
        console.log('提交的安全设置: ', values);
    };

    return (
        <div>
            <Title level={2}>系统设置</Title>

            <Tabs activeKey={activeTab} onChange={setActiveTab}>
                <TabPane tab="一般设置" key="general">
                    <Form
                        form={generalForm}
                        layout="vertical"
                        onFinish={handleGeneralSubmit}
                        initialValues={{
                            siteName: 'GodApi管理系统',
                            siteDescription: '灵活的动态API管理平台',
                            apiBasePath: '/api',
                            pageSize: 20,
                            enableCache: true,
                            cacheExpiration: 60,
                            dateFormat: 'YYYY-MM-DD',
                            timeFormat: 'HH:mm:ss'
                        }}
                    >
                        <Card title="站点信息" style={{ marginBottom: 16 }}>
                            <Row gutter={16}>
                                <Col span={12}>
                                    <Form.Item
                                        name="siteName"
                                        label="站点名称"
                                        rules={[{ required: true, message: '请输入站点名称!' }]}
                                    >
                                        <Input placeholder="输入站点名称" />
                                    </Form.Item>
                                </Col>
                                <Col span={12}>
                                    <Form.Item
                                        name="siteDescription"
                                        label="站点描述"
                                    >
                                        <Input placeholder="输入站点描述" />
                                    </Form.Item>
                                </Col>
                            </Row>

                            <Form.Item
                                name="apiBasePath"
                                label="API基础路径"
                                rules={[{ required: true, message: '请输入API基础路径!' }]}
                            >
                                <Input placeholder="例如: /api" addonBefore="https://yourdomain.com" />
                            </Form.Item>
                        </Card>

                        <Card title="界面设置" style={{ marginBottom: 16 }}>
                            <Form.Item
                                name="pageSize"
                                label="默认分页大小"
                                rules={[{ required: true, message: '请输入默认分页大小!' }]}
                            >
                                <InputNumber min={10} max={100} style={{ width: 200 }} />
                            </Form.Item>

                            <Row gutter={16}>
                                <Col span={12}>
                                    <Form.Item
                                        name="dateFormat"
                                        label="日期格式"
                                        rules={[{ required: true, message: '请选择日期格式!' }]}
                                    >
                                        <Select placeholder="选择日期格式">
                                            <Option value="YYYY-MM-DD">YYYY-MM-DD</Option>
                                            <Option value="DD/MM/YYYY">DD/MM/YYYY</Option>
                                            <Option value="MM/DD/YYYY">MM/DD/YYYY</Option>
                                        </Select>
                                    </Form.Item>
                                </Col>
                                <Col span={12}>
                                    <Form.Item
                                        name="timeFormat"
                                        label="时间格式"
                                        rules={[{ required: true, message: '请选择时间格式!' }]}
                                    >
                                        <Select placeholder="选择时间格式">
                                            <Option value="HH:mm:ss">24小时制 (HH:mm:ss)</Option>
                                            <Option value="hh:mm:ss a">12小时制 (hh:mm:ss a)</Option>
                                        </Select>
                                    </Form.Item>
                                </Col>
                            </Row>

                            <Divider>主题设置</Divider>

                            <Table
                                columns={themeColumns}
                                dataSource={themesData}
                                pagination={false}
                                style={{ marginBottom: 16 }}
                            />

                            <Button type="dashed" block style={{ marginTop: 16 }}>
                                添加新主题
                            </Button>
                        </Card>

                        <Card title="缓存设置">
                            <Form.Item
                                name="enableCache"
                                label="启用缓存"
                                valuePropName="checked"
                            >
                                <Switch />
                            </Form.Item>

                            <Form.Item
                                name="cacheExpiration"
                                label="缓存过期时间(分钟)"
                                rules={[{ required: true, message: '请输入缓存过期时间!' }]}
                            >
                                <InputNumber min={1} max={1440} style={{ width: 200 }} />
                            </Form.Item>
                        </Card>

                        <div style={{ marginTop: 16, textAlign: 'right' }}>
                            <Button type="primary" htmlType="submit" icon={<SaveOutlined />}>
                                保存设置
                            </Button>
                        </div>
                    </Form>
                </TabPane>

                <TabPane tab="安全设置" key="security">
                    <Form
                        form={securityForm}
                        layout="vertical"
                        onFinish={handleSecuritySubmit}
                        initialValues={{
                            maxLoginAttempts: 5,
                            lockoutDuration: 30,
                            tokenExpiration: 24,
                            passwordPolicy: 'medium',
                            requireCaptcha: true,
                            rateLimitRequests: 100,
                            rateLimitPeriod: 60,
                            allowCors: true
                        }}
                    >
                        <Alert
                            message="安全提示"
                            description="以下安全设置对系统安全性至关重要，请谨慎修改。"
                            type="warning"
                            showIcon
                            icon={<WarningOutlined />}
                            style={{ marginBottom: 16 }}
                        />

                        <Card title="身份验证设置" style={{ marginBottom: 16 }}>
                            <Row gutter={16}>
                                <Col span={12}>
                                    <Form.Item
                                        name="maxLoginAttempts"
                                        label="最大登录尝试次数"
                                        rules={[{ required: true, message: '请输入最大登录尝试次数!' }]}
                                    >
                                        <InputNumber min={1} max={10} style={{ width: '100%' }} />
                                    </Form.Item>
                                </Col>
                                <Col span={12}>
                                    <Form.Item
                                        name="lockoutDuration"
                                        label="账户锁定时长(分钟)"
                                        rules={[{ required: true, message: '请输入账户锁定时长!' }]}
                                    >
                                        <InputNumber min={5} max={1440} style={{ width: '100%' }} />
                                    </Form.Item>
                                </Col>
                            </Row>

                            <Form.Item
                                name="tokenExpiration"
                                label="令牌过期时间(小时)"
                                rules={[{ required: true, message: '请输入令牌过期时间!' }]}
                            >
                                <InputNumber min={1} max={720} style={{ width: 200 }} />
                            </Form.Item>

                            <Form.Item
                                name="passwordPolicy"
                                label="密码策略"
                                rules={[{ required: true, message: '请选择密码策略!' }]}
                            >
                                <Radio.Group>
                                    <Space direction="vertical">
                                        <Radio value="low">低 (仅字母和数字，至少8位)</Radio>
                                        <Radio value="medium">中 (字母、数字和特殊字符，至少8位)</Radio>
                                        <Radio value="high">高 (大小写字母、数字和特殊字符，至少12位)</Radio>
                                    </Space>
                                </Radio.Group>
                            </Form.Item>

                            <Form.Item
                                name="requireCaptcha"
                                label="登录需要验证码"
                                valuePropName="checked"
                            >
                                <Switch />
                            </Form.Item>
                        </Card>

                        <Card title="API安全设置">
                            <Row gutter={16}>
                                <Col span={12}>
                                    <Form.Item
                                        name="rateLimitRequests"
                                        label="速率限制请求数"
                                        rules={[{ required: true, message: '请输入速率限制请求数!' }]}
                                    >
                                        <InputNumber min={10} max={10000} style={{ width: '100%' }} />
                                    </Form.Item>
                                </Col>
                                <Col span={12}>
                                    <Form.Item
                                        name="rateLimitPeriod"
                                        label="速率限制周期(秒)"
                                        rules={[{ required: true, message: '请输入速率限制周期!' }]}
                                    >
                                        <InputNumber min={10} max={3600} style={{ width: '100%' }} />
                                    </Form.Item>
                                </Col>
                            </Row>

                            <Form.Item
                                name="allowCors"
                                label="允许跨域请求(CORS)"
                                valuePropName="checked"
                            >
                                <Switch />
                            </Form.Item>

                            <Form.Item
                                name="allowedOrigins"
                                label="允许的来源"
                                dependencies={['allowCors']}
                            >
                                <TextArea
                                    rows={4}
                                    placeholder="每行输入一个允许的域名，例如: https://example.com"
                                    disabled={!securityForm.getFieldValue('allowCors')}
                                />
                            </Form.Item>
                        </Card>

                        <div style={{ marginTop: 16, textAlign: 'right' }}>
                            <Button type="primary" htmlType="submit" icon={<LockOutlined />}>
                                保存安全设置
                            </Button>
                        </div>
                    </Form>
                </TabPane>

                <TabPane tab="系统集成" key="integrations">
                    <p>系统集成配置</p>
                </TabPane>

                <TabPane tab="备份与恢复" key="backup">
                    <p>备份与恢复功能</p>
                </TabPane>
            </Tabs>
        </div>
    );
};

export default Settings; 