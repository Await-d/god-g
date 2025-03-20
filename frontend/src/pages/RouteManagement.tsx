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
    Tabs
} from 'antd';
import {
    PlusOutlined,
    EditOutlined,
    DeleteOutlined,
    CopyOutlined,
    HistoryOutlined
} from '@ant-design/icons';

const { Title } = Typography;
const { Option } = Select;
const { TabPane } = Tabs;

interface RouteData {
    key: string;
    name: string;
    path: string;
    method: string;
    responseType: string;
    isActive: boolean;
}

const RouteManagement: React.FC = () => {
    const [visible, setVisible] = useState(false);
    const [form] = Form.useForm();
    const [activeTab, setActiveTab] = useState('list');

    // 模拟数据
    const routesData: RouteData[] = [
        {
            key: '1',
            name: '随机图片',
            path: '/api/images/random',
            method: 'GET',
            responseType: 'Image',
            isActive: true,
        },
        {
            key: '2',
            name: '每日视频',
            path: '/api/videos/daily',
            method: 'GET',
            responseType: 'Video',
            isActive: true,
        },
        {
            key: '3',
            name: '随机名言',
            path: '/api/quotes/random',
            method: 'GET',
            responseType: 'JSON',
            isActive: false,
        },
        {
            key: '4',
            name: '上传图片',
            path: '/api/images/upload',
            method: 'POST',
            responseType: 'JSON',
            isActive: true,
        },
    ];

    const columns = [
        {
            title: '名称',
            dataIndex: 'name',
            key: 'name',
        },
        {
            title: '路径',
            dataIndex: 'path',
            key: 'path',
        },
        {
            title: '方法',
            dataIndex: 'method',
            key: 'method',
            render: (method: string) => {
                let color = 'green';
                if (method === 'POST') color = 'blue';
                if (method === 'PUT') color = 'orange';
                if (method === 'DELETE') color = 'red';
                return <Tag color={color}>{method}</Tag>;
            },
        },
        {
            title: '响应类型',
            dataIndex: 'responseType',
            key: 'responseType',
        },
        {
            title: '状态',
            dataIndex: 'isActive',
            key: 'isActive',
            render: (isActive: boolean) => (
                isActive ? <Tag color="green">激活</Tag> : <Tag color="red">禁用</Tag>
            ),
        },
        {
            title: '操作',
            key: 'action',
            render: (_: any, record: RouteData) => (
                <Space size="middle">
                    <Button type="text" icon={<EditOutlined />} title="编辑" />
                    <Button type="text" icon={<DeleteOutlined />} title="删除" />
                    <Button type="text" icon={<CopyOutlined />} title="复制" />
                    <Button type="text" icon={<HistoryOutlined />} title="历史版本" />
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
            <Title level={2}>路由管理</Title>

            <Tabs activeKey={activeTab} onChange={setActiveTab}>
                <TabPane tab="路由列表" key="list">
                    <div style={{ marginBottom: 16 }}>
                        <Button type="primary" icon={<PlusOutlined />} onClick={handleAdd}>
                            添加路由
                        </Button>
                    </div>
                    <Table columns={columns} dataSource={routesData} />
                </TabPane>
                <TabPane tab="路由规则" key="rules">
                    <p>路由规则配置</p>
                </TabPane>
                <TabPane tab="版本历史" key="versions">
                    <p>版本历史记录</p>
                </TabPane>
            </Tabs>

            <Modal
                title="添加新路由"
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
                        label="路由名称"
                        rules={[{ required: true, message: '请输入路由名称!' }]}
                    >
                        <Input placeholder="例如：随机图片API" />
                    </Form.Item>

                    <Form.Item
                        name="path"
                        label="路径"
                        rules={[{ required: true, message: '请输入路由路径!' }]}
                    >
                        <Input placeholder="例如：/api/images/random" />
                    </Form.Item>

                    <Form.Item
                        name="method"
                        label="HTTP方法"
                        rules={[{ required: true, message: '请选择HTTP方法!' }]}
                    >
                        <Select placeholder="请选择HTTP方法">
                            <Option value="GET">GET</Option>
                            <Option value="POST">POST</Option>
                            <Option value="PUT">PUT</Option>
                            <Option value="DELETE">DELETE</Option>
                        </Select>
                    </Form.Item>

                    <Form.Item
                        name="responseType"
                        label="响应类型"
                        rules={[{ required: true, message: '请选择响应类型!' }]}
                    >
                        <Select placeholder="请选择响应类型">
                            <Option value="JSON">JSON</Option>
                            <Option value="XML">XML</Option>
                            <Option value="Text">Text</Option>
                            <Option value="HTML">HTML</Option>
                            <Option value="Image">Image</Option>
                            <Option value="Video">Video</Option>
                            <Option value="Audio">Audio</Option>
                        </Select>
                    </Form.Item>

                    <Form.Item
                        name="responseTemplate"
                        label="响应模板"
                        rules={[{ required: true, message: '请输入响应模板!' }]}
                    >
                        <Input.TextArea rows={4} placeholder="输入JSON、XML或其他格式的响应模板" />
                    </Form.Item>

                    <Form.Item
                        name="description"
                        label="描述"
                    >
                        <Input.TextArea rows={2} placeholder="为路由添加描述信息" />
                    </Form.Item>
                </Form>
            </Modal>
        </div>
    );
};

export default RouteManagement; 