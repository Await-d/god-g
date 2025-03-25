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
    Spin
} from 'antd';
import {
    PlusOutlined,
    EditOutlined,
    DeleteOutlined,
    CopyOutlined,
    HistoryOutlined
} from '@ant-design/icons';
import routeService, { Route, RouteCreateData, RouteUpdateData, RouteVersion } from '../services/routeService';

const { Title } = Typography;
const { Option } = Select;
const { TabPane } = Tabs;

const RouteManagement: React.FC = () => {
    const [loading, setLoading] = useState(false);
    const [routes, setRoutes] = useState<Route[]>([]);
    const [visible, setVisible] = useState(false);
    const [editMode, setEditMode] = useState(false);
    const [currentRoute, setCurrentRoute] = useState<Route | null>(null);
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
                setRoutes(response.items || []);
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
            const versions = await routeService.getRouteVersions(routeId);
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
            render: (_: any, record: Route) => (
                <Space size="middle">
                    <Button
                        type="text"
                        icon={<EditOutlined />}
                        title="编辑"
                        onClick={() => handleEdit(record)}
                    />
                    <Button
                        type="text"
                        icon={<DeleteOutlined />}
                        title="删除"
                        onClick={() => handleDelete(record.id)}
                    />
                    <Button
                        type="text"
                        icon={<CopyOutlined />}
                        title="复制"
                        onClick={() => handleDuplicate(record.id)}
                    />
                    <Button
                        type="text"
                        icon={<HistoryOutlined />}
                        title="历史版本"
                        onClick={() => handleViewVersions(record.id)}
                    />
                </Space>
            ),
        },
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
                        onClick={() => handleRollback(record.routeId, record.version)}
                    >
                        回滚至此版本
                    </Button>
                </Space>
            ),
        },
    ];

    // 处理添加新路由
    const handleAdd = () => {
        setEditMode(false);
        setCurrentRoute(null);
        form.resetFields();
        setVisible(true);
    };

    // 处理编辑路由
    const handleEdit = (route: Route) => {
        setEditMode(true);
        setCurrentRoute(route);
        form.setFieldsValue({
            name: route.name,
            path: route.path,
            method: route.method,
            responseType: route.responseType,
            responseTemplate: route.responseTemplate || '',
            description: route.description || '',
        });
        setVisible(true);
    };

    // 处理删除路由
    const handleDelete = async (id: string) => {
        Modal.confirm({
            title: '确认删除',
            content: '确定要删除该路由吗？此操作不可恢复。',
            okText: '删除',
            okType: 'danger',
            cancelText: '取消',
            onOk: async () => {
                try {
                    const success = await routeService.deleteRoute(id);
                    if (success) {
                        message.success('路由删除成功');
                        loadRoutes();
                    } else {
                        message.error('路由删除失败');
                    }
                } catch (error) {
                    console.error('路由删除失败', error);
                    message.error('路由删除失败');
                }
            },
        });
    };

    // 处理复制路由
    const handleDuplicate = async (id: string) => {
        try {
            const newRoute = await routeService.duplicateRoute(id);
            if (newRoute) {
                message.success('路由复制成功');
                loadRoutes();
            } else {
                message.error('路由复制失败');
            }
        } catch (error) {
            console.error('路由复制失败', error);
            message.error('路由复制失败');
        }
    };

    // 处理查看版本历史
    const handleViewVersions = (id: string) => {
        loadVersions(id);
        setActiveTab('versions');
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
                    const result = await routeService.rollbackToVersion(routeId, version);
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
    const handleSubmit = () => {
        form.validateFields()
            .then(async values => {
                // 提交表单
                if (editMode && currentRoute) {
                    // 更新路由
                    const routeData: RouteUpdateData = {
                        name: values.name,
                        path: values.path,
                        method: values.method,
                        responseType: values.responseType,
                        responseTemplate: values.responseTemplate,
                        description: values.description,
                    };

                    try {
                        const updated = await routeService.updateRoute(currentRoute.id, routeData);
                        if (updated) {
                            message.success('路由更新成功');
                            loadRoutes();
                        } else {
                            message.error('路由更新失败');
                        }
                    } catch (error) {
                        console.error('路由更新失败', error);
                        message.error('路由更新失败');
                    }
                } else {
                    // 创建新路由
                    const routeData: RouteCreateData = {
                        name: values.name,
                        path: values.path,
                        method: values.method,
                        responseType: values.responseType,
                        responseTemplate: values.responseTemplate,
                        description: values.description,
                        isActive: true,
                    };

                    try {
                        const created = await routeService.createRoute(routeData);
                        if (created) {
                            message.success('路由创建成功');
                            loadRoutes();
                        } else {
                            message.error('路由创建失败');
                        }
                    } catch (error) {
                        console.error('路由创建失败', error);
                        message.error('路由创建失败');
                    }
                }

                // 关闭弹窗并重置表单
                setVisible(false);
                form.resetFields();
            })
            .catch(error => {
                console.error('表单验证失败', error);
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
                    <Spin spinning={loading}>
                        <Table
                            columns={columns}
                            dataSource={routes}
                            rowKey="id"
                        />
                    </Spin>
                </TabPane>
                <TabPane tab="版本历史" key="versions">
                    <Spin spinning={versionLoading}>
                        <Table
                            columns={versionColumns}
                            dataSource={routeVersions}
                            rowKey="id"
                        />
                    </Spin>
                </TabPane>
            </Tabs>

            <Modal
                title={editMode ? "编辑路由" : "添加新路由"}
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