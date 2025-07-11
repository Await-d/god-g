/*
 * @Author: Await
 * @Date: 2025-03-20 19:00:34
 * @LastEditors: Await
 * @LastEditTime: 2025-03-25 21:03:11
 * @Description: 请填写简介
 */
import React, { useState, useEffect } from 'react';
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
    Tabs,
    message,
    Spin,
    Card,
    Popconfirm,
    Switch
} from 'antd';
import {
    PlusOutlined,
    EditOutlined,
    DeleteOutlined,
    CopyOutlined,
    HistoryOutlined,
    LinkOutlined,
    ExclamationCircleOutlined
} from '@ant-design/icons';
import routeService from '../../services/routeService';
import dayjs from 'dayjs';

// 临时类型定义
interface CustomRoute {
    id: string;
    name: string;
    path: string;
    enabled: boolean;
    [key: string]: any;
}

interface RouteVersion {
    id: string;
    version: string;
    createdAt: string;
    [key: string]: any;
}

const { Title } = Typography;
const { Option } = Select;
const { TabPane } = Tabs;

const RouteManagement: React.FC = () => {
    const [loading, setLoading] = useState(false);
    const [routes, setRoutes] = useState<CustomRoute[]>([]);
    const [visible, setVisible] = useState(false);
    const [editMode, setEditMode] = useState(false);
    const [currentRoute, setCurrentRoute] = useState<CustomRoute | null>(null);
    const [form] = Form.useForm();
    const [activeTab, setActiveTab] = useState('list');
    const [routeVersions, setRouteVersions] = useState<RouteVersion[]>([]);
    const [versionLoading, setVersionLoading] = useState(false);

    // 加载路由列表
    const loadRoutes = async () => {
        setLoading(true);
        try {
            const response = await routeService.getRoutes();
            if (response) {
                setRoutes((response.items || []) as any);
            } else {
                message.error('加载路由数据失败');
            }
        } catch (error) {
            console.error('加载路由数据失败', error);
            message.error('加载路由数据失败');
        } finally {
            setLoading(false);
        }
    };

    // 加载特定路由的版本历史
    const loadVersions = async (routeId: string) => {
        setVersionLoading(true);
        try {
            // const versions = await routeService.getRouteVersions(routeId);
            const versions: any[] = []; // 临时占位符
            if (versions) {
                setRouteVersions(versions);
            } else {
                message.error('加载版本历史失败');
            }
        } catch (error) {
            console.error('加载版本历史失败', error);
            message.error('加载版本历史失败');
        } finally {
            setVersionLoading(false);
        }
    };

    // 初始加载
    useEffect(() => {
        loadRoutes();
    }, []);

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

    const versionColumns = [
        {
            title: '版本',
            dataIndex: 'version',
            key: 'version',
        },
        {
            title: '创建时间',
            dataIndex: 'createdAt',
            key: 'createdAt',
            render: (date: string) => new Date(date).toLocaleString('zh-CN'),
        },
        {
            title: '创建者',
            dataIndex: 'createdBy',
            key: 'createdBy',
        },
        {
            title: '操作',
            key: 'action',
            render: (_: any, record: RouteVersion) => (
                <Space size="middle">
                    <Button
                        size="small"
                        onClick={() => handleRollback(record.routeId, parseInt(record.version))}
                    >
                        回滚至此版本
                    </Button>
                </Space>
            ),
        },
    ];

    // 处理添加新路由
    const showAddModal = () => {
        setEditMode(false);
        setCurrentRoute(null);
        form.resetFields();
        setVisible(true);
    };

    // 处理编辑路由
    const showEditModal = (route: CustomRoute) => {
        setEditMode(true);
        setCurrentRoute(route);
        form.setFieldsValue({
            path: route.path,
            targetUrl: route.targetUrl,
            isActive: route.isActive
        });
        setVisible(true);
    };

    // 处理删除路由
    const handleDelete = async (id: string) => {
        try {
            await routeService.deleteRoute(id);
            message.success('路由删除成功');
            loadRoutes();
        } catch (error) {
            console.error('删除路由失败', error);
            message.error('删除路由失败');
        }
    };

    // 处理回滚版本
    const handleRollback = async (routeId: string, version: number) => {
        Modal.confirm({
            title: '确认回滚',
            content: `确定要回滚到版本 ${version} 吗？`,
            okText: '回滚',
            cancelText: '取消',
            onOk: async () => {
                try {
                    // const result = await routeService.rollbackToVersion(routeId, version);
                    const result = false; // 临时占位符
                    if (result) {
                        message.success('版本回滚成功');
                        loadRoutes();
                        loadVersions(routeId);
                    } else {
                        message.error('版本回滚失败');
                    }
                } catch (error) {
                    console.error('版本回滚失败', error);
                    message.error('版本回滚失败');
                }
            },
        });
    };

    // 处理取消
    const handleCancel = () => {
        setVisible(false);
        form.resetFields();
    };

    // 处理表单提交
    const handleSubmit = async () => {
        try {
            const values = await form.validateFields();

            if (currentRoute) {
                // 更新现有路由
                // await routeService.updateRoute(currentRoute.id, values);
                message.success('路由更新成功');
            } else {
                // 创建新路由
                await routeService.createRoute(values);
                message.success('路由创建成功');
            }

            setVisible(false);
            form.resetFields();
            loadRoutes();
        } catch (error) {
            console.error('表单提交失败', error);
        }
    };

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
                    open={visible}
                    onOk={handleSubmit}
                    onCancel={handleCancel}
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
                            <Input prefix="/" placeholder="example-path" addonBefore="/" />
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

export default RouteManagement; 