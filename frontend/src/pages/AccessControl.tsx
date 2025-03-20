import React, { useState } from 'react';
import {
    Typography,
    Button,
    Table,
    Space,
    Tag,
    Modal,
    Form,
    Input,
    Select,
    DatePicker,
    InputNumber,
    Tabs,
    Badge,
    Tooltip
} from 'antd';
import {
    PlusOutlined,
    EditOutlined,
    DeleteOutlined,
    KeyOutlined,
    EyeOutlined,
    HistoryOutlined,
    StopOutlined
} from '@ant-design/icons';
import dayjs from 'dayjs';

const { Title } = Typography;
const { Option } = Select;
const { TabPane } = Tabs;
const { RangePicker } = DatePicker;

interface TokenData {
    key: string;
    name: string;
    token: string;
    expiresAt: string;
    maxRequests: number;
    currentRequests: number;
    status: string;
    lastAccess: string;
}

const AccessControl: React.FC = () => {
    const [visible, setVisible] = useState(false);
    const [form] = Form.useForm();
    const [activeTab, setActiveTab] = useState('tokens');

    // 模拟数据
    const tokensData: TokenData[] = [
        {
            key: '1',
            name: '产品团队API令牌',
            token: 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...',
            expiresAt: '2023-12-31',
            maxRequests: 10000,
            currentRequests: 2543,
            status: 'active',
            lastAccess: '2023-03-15 14:32:45'
        },
        {
            key: '2',
            name: '移动端应用令牌',
            token: 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...',
            expiresAt: '2023-10-15',
            maxRequests: 50000,
            currentRequests: 12478,
            status: 'active',
            lastAccess: '2023-03-15 12:18:30'
        },
        {
            key: '3',
            name: '测试环境令牌',
            token: 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...',
            expiresAt: '2023-06-30',
            maxRequests: 5000,
            currentRequests: 3210,
            status: 'active',
            lastAccess: '2023-03-14 18:45:12'
        },
        {
            key: '4',
            name: '旧系统集成令牌',
            token: 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...',
            expiresAt: '2022-12-31',
            maxRequests: 20000,
            currentRequests: 18754,
            status: 'expired',
            lastAccess: '2022-12-30 23:59:59'
        },
    ];

    const columns = [
        {
            title: '令牌名称',
            dataIndex: 'name',
            key: 'name',
        },
        {
            title: 'API令牌',
            dataIndex: 'token',
            key: 'token',
            render: (token: string) => (
                <Tooltip title={token}>
                    <span>{token.substring(0, 20)}...</span>
                </Tooltip>
            ),
        },
        {
            title: '过期时间',
            dataIndex: 'expiresAt',
            key: 'expiresAt',
        },
        {
            title: '使用情况',
            key: 'usage',
            render: (_, record: TokenData) => (
                <span>{record.currentRequests} / {record.maxRequests}</span>
            ),
        },
        {
            title: '状态',
            dataIndex: 'status',
            key: 'status',
            render: (status: string) => {
                let color = 'green';
                let text = '激活';
                if (status === 'expired') {
                    color = 'red';
                    text = '已过期';
                } else if (status === 'suspended') {
                    color = 'orange';
                    text = '已暂停';
                }
                return <Badge status={status === 'active' ? 'success' : status === 'expired' ? 'error' : 'warning'} text={text} />;
            },
        },
        {
            title: '最后访问',
            dataIndex: 'lastAccess',
            key: 'lastAccess',
        },
        {
            title: '操作',
            key: 'action',
            render: (_: any, record: TokenData) => (
                <Space size="middle">
                    <Button type="text" icon={<EditOutlined />} title="编辑" />
                    <Button type="text" icon={<DeleteOutlined />} title="删除" />
                    {record.status === 'active' ? (
                        <Button type="text" icon={<StopOutlined />} title="暂停" />
                    ) : (
                        <Button type="text" icon={<KeyOutlined />} title="激活" />
                    )}
                    <Button type="text" icon={<EyeOutlined />} title="查看权限" />
                    <Button type="text" icon={<HistoryOutlined />} title="访问记录" />
                </Space>
            ),
        },
    ];

    const handleAdd = () => {
        setVisible(true);
    };

    const handleCancel = () => {
        setVisible(false);
        form.resetFields();
    };

    const handleSubmit = () => {
        form.validateFields()
            .then(values => {
                console.log('提交的表单数据: ', values);
                setVisible(false);
                form.resetFields();
            })
            .catch(info => {
                console.log('验证失败: ', info);
            });
    };

    return (
        <div>
            <Title level={2}>访问控制</Title>

            <Tabs activeKey={activeTab} onChange={setActiveTab}>
                <TabPane tab="API令牌" key="tokens">
                    <div style={{ marginBottom: 16 }}>
                        <Button type="primary" icon={<PlusOutlined />} onClick={handleAdd}>
                            创建令牌
                        </Button>
                    </div>
                    <Table columns={columns} dataSource={tokensData} />
                </TabPane>
                <TabPane tab="权限配置" key="permissions">
                    <p>权限配置管理</p>
                </TabPane>
                <TabPane tab="访问限制" key="limits">
                    <p>访问限制规则</p>
                </TabPane>
            </Tabs>

            <Modal
                title="创建API令牌"
                open={visible}
                onOk={handleSubmit}
                onCancel={handleCancel}
                width={600}
            >
                <Form
                    form={form}
                    layout="vertical"
                >
                    <Form.Item
                        name="name"
                        label="令牌名称"
                        rules={[{ required: true, message: '请输入令牌名称!' }]}
                    >
                        <Input placeholder="例如：移动端应用令牌" />
                    </Form.Item>

                    <Form.Item
                        name="description"
                        label="描述"
                    >
                        <Input.TextArea rows={2} placeholder="为令牌添加描述信息" />
                    </Form.Item>

                    <Form.Item
                        name="expiration"
                        label="过期时间"
                        rules={[{ required: true, message: '请选择过期时间!' }]}
                    >
                        <DatePicker
                            placeholder="选择过期时间"
                            style={{ width: '100%' }}
                            disabledDate={(current) => current && current < dayjs().endOf('day')}
                        />
                    </Form.Item>

                    <Form.Item
                        name="maxRequests"
                        label="每日最大请求数"
                        rules={[{ required: true, message: '请输入每日最大请求数!' }]}
                    >
                        <InputNumber min={1} placeholder="例如：10000" style={{ width: '100%' }} />
                    </Form.Item>

                    <Form.Item
                        name="routePermissions"
                        label="路由权限"
                        rules={[{ required: true, message: '请选择至少一个路由权限!' }]}
                    >
                        <Select
                            mode="multiple"
                            placeholder="选择可访问的路由"
                            optionLabelProp="label"
                        >
                            <Option value="/api/images/random" label="随机图片">
                                GET /api/images/random
                            </Option>
                            <Option value="/api/videos/daily" label="每日视频">
                                GET /api/videos/daily
                            </Option>
                            <Option value="/api/quotes/random" label="随机名言">
                                GET /api/quotes/random
                            </Option>
                            <Option value="/api/images/upload" label="上传图片">
                                POST /api/images/upload
                            </Option>
                        </Select>
                    </Form.Item>
                </Form>
            </Modal>
        </div>
    );
};

export default AccessControl; 