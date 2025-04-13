import React, { useState, useEffect } from 'react';
import { Table, Button, Input, Space, Tag, Switch, Modal, message, Form, Select, Popconfirm, Card } from 'antd';
import { PlusOutlined, SearchOutlined, EditOutlined, DeleteOutlined, ExclamationCircleOutlined } from '@ant-design/icons';
import { getRoutes, deleteRoute, RouteDto, RouteQueryParams } from '@/services/routeService';
import { PaginatedData } from '@/services/api';
import RouteForm from './components/RouteForm';
import CustomPageHeader from '@/components/common/CustomPageHeader';

const { Option } = Select;

const RouteListPage: React.FC = () => {
    // 状态定义
    const [loading, setLoading] = useState<boolean>(false);
    const [routes, setRoutes] = useState<RouteDto[]>([]);
    const [pagination, setPagination] = useState({
        current: 1,
        pageSize: 10,
        total: 0
    });
    const [searchForm] = Form.useForm();
    const [selectedRowKeys, setSelectedRowKeys] = useState<string[]>([]);

    // 模态框状态
    const [modalVisible, setModalVisible] = useState<boolean>(false);
    const [currentRoute, setCurrentRoute] = useState<RouteDto | null>(null);
    const [modalType, setModalType] = useState<'create' | 'edit'>('create');

    // 首次加载和搜索条件变化时加载数据
    useEffect(() => {
        fetchRoutes({
            page: pagination.current,
            pageSize: pagination.pageSize
        });
    }, []);

    // 获取路由数据
    const fetchRoutes = async (params: RouteQueryParams) => {
        setLoading(true);
        try {
            const response = await getRoutes(params);
            setRoutes(response.items);
            setPagination({
                ...pagination,
                current: params.page || 1,
                total: response.total
            });
        } catch (error) {
            message.error('获取路由列表失败');
            console.error('获取路由列表失败:', error);
        } finally {
            setLoading(false);
        }
    };

    // 处理表格分页、排序、筛选变化
    const handleTableChange = (pagination: any, filters: any, sorter: any) => {
        const params: RouteQueryParams = {
            page: pagination.current,
            pageSize: pagination.pageSize
        };

        // 转换过滤器
        if (filters.responseType && filters.responseType.length > 0) {
            params.responseType = filters.responseType[0];
        }

        if (filters.isActive && filters.isActive.length > 0) {
            params.includeInactive = filters.isActive[0] === 'false';
        }

        fetchRoutes(params);
    };

    // 处理搜索
    const handleSearch = (values: any) => {
        const params: RouteQueryParams = {
            page: 1,
            pageSize: pagination.pageSize
        };

        if (values.name) {
            params.searchTerm = values.name;
        }

        if (values.path) {
            // 如果同时有name和path，合并搜索词
            params.searchTerm = params.searchTerm
                ? `${params.searchTerm} ${values.path}`
                : values.path;
        }

        if (values.responseType) {
            params.responseType = values.responseType;
        }

        if (values.isActive !== undefined) {
            params.includeInactive = values.isActive === 'false';
        }

        fetchRoutes(params);
    };

    // 重置搜索
    const handleReset = () => {
        searchForm.resetFields();
        fetchRoutes({
            page: 1,
            pageSize: pagination.pageSize
        });
    };

    // 添加路由
    const handleAdd = () => {
        setCurrentRoute(null);
        setModalType('create');
        setModalVisible(true);
    };

    // 编辑路由
    const handleEdit = (record: RouteDto) => {
        setCurrentRoute(record);
        setModalType('edit');
        setModalVisible(true);
    };

    // 删除路由
    const handleDelete = async (id: string) => {
        try {
            await deleteRoute(id);
            message.success('删除成功');
            fetchRoutes({
                page: pagination.current,
                pageSize: pagination.pageSize
            });
        } catch (error) {
            message.error('删除失败');
            console.error('删除路由失败:', error);
        }
    };

    // 批量删除
    const handleBatchDelete = () => {
        Modal.confirm({
            title: '确认删除',
            icon: <ExclamationCircleOutlined />,
            content: `确定要删除选中的 ${selectedRowKeys.length} 条数据吗？`,
            onOk: async () => {
                try {
                    // 串行删除所有选中的路由
                    for (const id of selectedRowKeys) {
                        await deleteRoute(id);
                    }
                    message.success('批量删除成功');
                    setSelectedRowKeys([]);
                    fetchRoutes({
                        page: pagination.current,
                        pageSize: pagination.pageSize
                    });
                } catch (error) {
                    message.error('批量删除失败');
                    console.error('批量删除路由失败:', error);
                }
            }
        });
    };

    // 处理表单提交成功
    const handleFormSuccess = () => {
        setModalVisible(false);
        fetchRoutes({
            page: pagination.current,
            pageSize: pagination.pageSize
        });
    };

    // 表格列定义
    const columns = [
        {
            title: '名称',
            dataIndex: 'name',
            key: 'name',
            sorter: true,
            ellipsis: true,
        },
        {
            title: '路径',
            dataIndex: 'path',
            key: 'path',
            ellipsis: true,
        },
        {
            title: '响应类型',
            dataIndex: 'responseType',
            key: 'responseType',
            render: (text: string) => {
                const colorMap: Record<string, string> = {
                    'Json': 'blue',
                    'Html': 'green',
                    'Text': 'gray',
                    'Xml': 'orange',
                    'Image': 'purple',
                    'Video': 'magenta',
                    'Audio': 'cyan',
                    'FileStream': 'geekblue',
                    'Redirect': 'red'
                };
                return <Tag color={colorMap[text] || 'default'}>{text}</Tag>;
            },
            filters: [
                { text: 'JSON', value: 'Json' },
                { text: 'HTML', value: 'Html' },
                { text: 'Text', value: 'Text' },
                { text: 'XML', value: 'Xml' },
                { text: 'Image', value: 'Image' },
                { text: 'Video', value: 'Video' },
                { text: 'Audio', value: 'Audio' },
                { text: 'FileStream', value: 'FileStream' },
                { text: 'Redirect', value: 'Redirect' }
            ],
        },
        {
            title: '目标类型',
            dataIndex: 'targetType',
            key: 'targetType',
            render: (text: string) => <Tag>{text}</Tag>,
        },
        {
            title: '随机返回',
            dataIndex: 'isRandom',
            key: 'isRandom',
            render: (isRandom: boolean) => (
                <Switch checked={isRandom} disabled />
            ),
        },
        {
            title: '状态',
            dataIndex: 'isActive',
            key: 'isActive',
            render: (isActive: boolean) => (
                <Switch checked={isActive} disabled />
            ),
            filters: [
                { text: '启用', value: true },
                { text: '禁用', value: false }
            ],
        },
        {
            title: '创建时间',
            dataIndex: 'createdAt',
            key: 'createdAt',
            sorter: true,
            render: (text: string) => new Date(text).toLocaleString(),
        },
        {
            title: '操作',
            key: 'action',
            render: (_: any, record: RouteDto) => (
                <Space>
                    <Button
                        type="primary"
                        icon={<EditOutlined />}
                        size="small"
                        onClick={() => handleEdit(record)}
                    >
                        编辑
                    </Button>
                    <Popconfirm
                        title="确定要删除这条路由吗？"
                        onConfirm={() => handleDelete(record.id)}
                        okText="确定"
                        cancelText="取消"
                    >
                        <Button
                            danger
                            icon={<DeleteOutlined />}
                            size="small"
                        >
                            删除
                        </Button>
                    </Popconfirm>
                </Space>
            ),
        },
    ];

    return (
        <div className="route-list-page">
            <CustomPageHeader
                title="路由管理"
                subTitle="创建和管理自定义路由"
            />

            <Card>
                {/* 搜索表单 */}
                <Form
                    form={searchForm}
                    layout="inline"
                    onFinish={handleSearch}
                    style={{ marginBottom: 16 }}
                >
                    <Form.Item name="name">
                        <Input placeholder="路由名称" prefix={<SearchOutlined />} allowClear />
                    </Form.Item>

                    <Form.Item name="path">
                        <Input placeholder="路由路径" allowClear />
                    </Form.Item>

                    <Form.Item name="responseType">
                        <Select placeholder="响应类型" style={{ width: 120 }} allowClear>
                            <Option value="Json">JSON</Option>
                            <Option value="Html">HTML</Option>
                            <Option value="Text">Text</Option>
                            <Option value="Xml">XML</Option>
                            <Option value="Image">Image</Option>
                            <Option value="Video">Video</Option>
                            <Option value="Audio">Audio</Option>
                            <Option value="FileStream">FileStream</Option>
                            <Option value="Redirect">Redirect</Option>
                        </Select>
                    </Form.Item>

                    <Form.Item name="isActive">
                        <Select placeholder="状态" style={{ width: 90 }} allowClear>
                            <Option value="true">启用</Option>
                            <Option value="false">禁用</Option>
                        </Select>
                    </Form.Item>

                    <Form.Item>
                        <Space>
                            <Button type="primary" htmlType="submit">
                                搜索
                            </Button>
                            <Button onClick={handleReset}>重置</Button>
                        </Space>
                    </Form.Item>
                </Form>

                {/* 操作按钮 */}
                <div style={{ marginBottom: 16 }}>
                    <Space>
                        <Button
                            type="primary"
                            icon={<PlusOutlined />}
                            onClick={handleAdd}
                        >
                            新建路由
                        </Button>
                        {selectedRowKeys.length > 0 && (
                            <Button
                                danger
                                onClick={handleBatchDelete}
                            >
                                批量删除
                            </Button>
                        )}
                    </Space>
                </div>

                {/* 路由列表 */}
                <Table
                    rowKey="id"
                    rowSelection={{
                        selectedRowKeys,
                        onChange: (keys) => setSelectedRowKeys(keys as string[])
                    }}
                    columns={columns}
                    dataSource={routes}
                    pagination={{
                        ...pagination,
                        showSizeChanger: true,
                        showQuickJumper: true,
                        showTotal: (total) => `共 ${total} 条`
                    }}
                    loading={loading}
                    onChange={handleTableChange}
                    scroll={{ x: 'max-content' }}
                />
            </Card>

            {/* 创建/编辑表单模态框 */}
            <Modal
                title={modalType === 'create' ? '创建路由' : '编辑路由'}
                open={modalVisible}
                onCancel={() => setModalVisible(false)}
                footer={null}
                width={900}
                destroyOnClose
            >
                <RouteForm
                    route={currentRoute}
                    type={modalType}
                    onSuccess={handleFormSuccess}
                    onCancel={() => setModalVisible(false)}
                />
            </Modal>
        </div>
    );
};

export default RouteListPage; 