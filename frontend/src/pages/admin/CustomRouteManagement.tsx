import React, { useState, useEffect } from 'react';
import {
    Button,
    Table,
    Space,
    Modal,
    Form,
    Input,
    Switch,
    message,
    Card,
    Typography,
    Popconfirm,
    Tag
} from 'antd';
import {
    PlusOutlined,
    EditOutlined,
    DeleteOutlined,
    LinkOutlined,
    ExclamationCircleOutlined
} from '@ant-design/icons';
import routeService, { CustomRoute, RouteParams } from '../../services/routeService';
import dayjs from 'dayjs';

const { Title } = Typography;

const CustomRouteManagement: React.FC = () => {
    const [routes, setRoutes] = useState<CustomRoute[]>([]);
    const [loading, setLoading] = useState(false);
    const [modalVisible, setModalVisible] = useState(false);
    const [currentRoute, setCurrentRoute] = useState<CustomRoute | null>(null);
    const [form] = Form.useForm();

    // 获取路由列表
    const fetchRoutes = async () => {
        try {
            setLoading(true);
            const response = await routeService.getAllRoutes();
            setRoutes(response);
        } catch (error) {
            console.error('获取路由列表失败', error);
            message.error('获取路由列表失败');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchRoutes();
    }, []);

    // 打开新增路由模态框
    const showAddModal = () => {
        setCurrentRoute(null);
        form.resetFields();
        setModalVisible(true);
    };

    // 打开编辑路由模态框
    const showEditModal = (route: CustomRoute) => {
        setCurrentRoute(route);
        form.setFieldsValue({
            path: route.path,
            targetUrl: route.targetUrl,
            isActive: route.isActive
        });
        setModalVisible(true);
    };

    // 处理模态框确认
    const handleModalOk = async () => {
        try {
            const values = await form.validateFields();

            if (currentRoute) {
                // 更新现有路由
                await routeService.updateRoute(currentRoute.id, values);
                message.success('路由更新成功');
            } else {
                // 创建新路由
                await routeService.createRoute(values);
                message.success('路由创建成功');
            }

            setModalVisible(false);
            fetchRoutes(); // 重新加载路由列表
        } catch (error) {
            console.error('表单提交失败', error);
        }
    };

    // 处理删除路由
    const handleDelete = async (id: string) => {
        try {
            await routeService.deleteRoute(id);
            message.success('路由删除成功');
            fetchRoutes(); // 重新加载路由列表
        } catch (error) {
            console.error('删除路由失败', error);
            message.error('删除路由失败');
        }
    };

    // 表格列定义
    const columns = [
        {
            title: '路径',
            dataIndex: 'path',
            key: 'path',
            render: (text: string) => (
                <span>
                    <LinkOutlined style={{ marginRight: 8 }} />
                    {text}
                </span>
            )
        },
        {
            title: '目标URL',
            dataIndex: 'targetUrl',
            key: 'targetUrl',
            ellipsis: true
        },
        {
            title: '状态',
            dataIndex: 'isActive',
            key: 'isActive',
            render: (isActive: boolean) => (
                isActive ? (
                    <Tag color="success">启用</Tag>
                ) : (
                    <Tag color="error">禁用</Tag>
                )
            )
        },
        {
            title: '访问次数',
            dataIndex: 'visitsCount',
            key: 'visitsCount',
            sorter: (a: CustomRoute, b: CustomRoute) => a.visitsCount - b.visitsCount
        },
        {
            title: '最后访问时间',
            dataIndex: 'lastVisitedAt',
            key: 'lastVisitedAt',
            render: (text: string) => text ? dayjs(text).format('YYYY-MM-DD HH:mm:ss') : '从未访问',
            sorter: (a: CustomRoute, b: CustomRoute) => {
                if (!a.lastVisitedAt) return -1;
                if (!b.lastVisitedAt) return 1;
                return dayjs(a.lastVisitedAt).unix() - dayjs(b.lastVisitedAt).unix();
            }
        },
        {
            title: '创建时间',
            dataIndex: 'createdAt',
            key: 'createdAt',
            render: (text: string) => dayjs(text).format('YYYY-MM-DD HH:mm:ss'),
            sorter: (a: CustomRoute, b: CustomRoute) => dayjs(a.createdAt).unix() - dayjs(b.createdAt).unix()
        },
        {
            title: '操作',
            key: 'action',
            render: (_: any, record: CustomRoute) => (
                <Space size="small">
                    <Button
                        type="text"
                        icon={<EditOutlined />}
                        onClick={() => showEditModal(record)}
                    >
                        编辑
                    </Button>
                    <Popconfirm
                        title="确定要删除这个路由吗？"
                        onConfirm={() => handleDelete(record.id)}
                        okText="确定"
                        cancelText="取消"
                        icon={<ExclamationCircleOutlined style={{ color: 'red' }} />}
                    >
                        <Button
                            type="text"
                            danger
                            icon={<DeleteOutlined />}
                        >
                            删除
                        </Button>
                    </Popconfirm>
                </Space>
            )
        }
    ];

    return (
        <div>
            <Card variant="borderless">
                <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: 16 }}>
                    <Title level={2}>路由管理</Title>
                    <Button
                        type="primary"
                        icon={<PlusOutlined />}
                        onClick={showAddModal}
                    >
                        添加路由
                    </Button>
                </div>

                <Table
                    columns={columns}
                    dataSource={routes}
                    rowKey="id"
                    loading={loading}
                    pagination={{ pageSize: 10 }}
                />

                <Modal
                    title={currentRoute ? '编辑路由' : '添加路由'}
                    open={modalVisible}
                    onOk={handleModalOk}
                    onCancel={() => setModalVisible(false)}
                    destroyOnClose
                >
                    <Form
                        form={form}
                        layout="vertical"
                    >
                        <Form.Item
                            name="path"
                            label="路由路径"
                            rules={[
                                { required: true, message: '请输入路由路径' },
                                {
                                    pattern: /^\/[a-zA-Z0-9\-_]*$/,
                                    message: '路径必须以/开头，只能包含字母、数字、连字符和下划线'
                                }
                            ]}
                        >
                            <Input placeholder="example-path" addonBefore="/" />
                        </Form.Item>

                        <Form.Item
                            name="targetUrl"
                            label="目标URL"
                            rules={[
                                { required: true, message: '请输入目标URL' },
                                {
                                    pattern: /^(https?:\/\/|\/)/,
                                    message: '目标URL必须是以http://、https://开头的完整URL或以/开头的相对路径'
                                }
                            ]}
                        >
                            <Input placeholder="https://example.com/target-page" />
                        </Form.Item>

                        <Form.Item
                            name="isActive"
                            label="状态"
                            valuePropName="checked"
                            initialValue={true}
                        >
                            <Switch checkedChildren="启用" unCheckedChildren="禁用" />
                        </Form.Item>
                    </Form>
                </Modal>
            </Card>
        </div>
    );
};

export default CustomRouteManagement; 