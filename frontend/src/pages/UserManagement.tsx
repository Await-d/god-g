import React, { useState, useEffect } from 'react';
import {
    Table, Button, Input, Space, Modal, Form, Select, Switch, message,
    Popconfirm, Tag, Avatar, Typography, Row, Col, Card, Divider, Tooltip
} from 'antd';
import {
    UserOutlined, PlusOutlined, EditOutlined, DeleteOutlined, SearchOutlined,
    LockOutlined, PoweroffOutlined, CopyOutlined, ExclamationCircleOutlined
} from '@ant-design/icons';
import userService, { User, UserCreateParams, UserUpdateParams } from '@/services/userService';
import { formatDateTime } from '@/utils/format';

const { Title, Text } = Typography;
const { Option } = Select;

const UserManagement: React.FC = () => {
    // 状态定义
    const [users, setUsers] = useState<User[]>([]);
    const [total, setTotal] = useState<number>(0);
    const [loading, setLoading] = useState<boolean>(false);
    const [pageIndex, setPageIndex] = useState<number>(1);
    const [pageSize, setPageSize] = useState<number>(10);
    const [searchText, setSearchText] = useState<string>('');
    const [roleFilter, setRoleFilter] = useState<string | undefined>(undefined);
    const [statusFilter, setStatusFilter] = useState<'active' | 'inactive' | undefined>(undefined);

    const [modalVisible, setModalVisible] = useState<boolean>(false);
    const [modalTitle, setModalTitle] = useState<string>('');
    const [currentUser, setCurrentUser] = useState<User | null>(null);
    const [resetModalVisible, setResetModalVisible] = useState<boolean>(false);
    const [resetPassword, setResetPassword] = useState<string>('');

    const [form] = Form.useForm();

    // 加载用户列表
    const loadUsers = async () => {
        try {
            setLoading(true);
            const response = await userService.getUsers({
                pageIndex,
                pageSize,
                search: searchText || undefined,
                role: roleFilter,
                status: statusFilter
            });

            if (response) {
                setUsers(response.items);
                setTotal(response.totalCount);
            } else {
                setUsers([]);
                setTotal(0);
                message.error('获取用户数据失败');
            }
        } catch (error) {
            message.error('加载用户列表失败');
            console.error('加载用户列表失败:', error);
        } finally {
            setLoading(false);
        }
    };

    // 首次加载和依赖变化时重新加载
    useEffect(() => {
        loadUsers();
    }, [pageIndex, pageSize, searchText, roleFilter, statusFilter]);

    // 表格列定义
    const columns = [
        {
            title: '用户名',
            dataIndex: 'username',
            key: 'username',
            render: (text: string, record: User) => (
                <Space>
                    <Avatar
                        icon={<UserOutlined />}
                        src={record.avatar}
                        style={{ backgroundColor: !record.avatar ? '#1890ff' : undefined }}
                    />
                    <Text>{text}</Text>
                </Space>
            )
        },
        {
            title: '邮箱',
            dataIndex: 'email',
            key: 'email',
        },
        {
            title: '角色',
            dataIndex: 'role',
            key: 'role',
            render: (role: string) => {
                const colorMap: Record<string, string> = {
                    admin: 'red',
                    operator: 'blue',
                    user: 'green',
                    guest: 'orange'
                };
                return <Tag color={colorMap[role] || 'default'}>{role}</Tag>;
            }
        },
        {
            title: '状态',
            dataIndex: 'status',
            key: 'status',
            render: (status: 'active' | 'inactive') => (
                status === 'active' ?
                    <Tag color="green">启用</Tag> :
                    <Tag color="red">禁用</Tag>
            )
        },
        {
            title: '创建时间',
            dataIndex: 'createdAt',
            key: 'createdAt',
            render: (text: string) => formatDateTime(text)
        },
        {
            title: '最后登录',
            dataIndex: 'lastLogin',
            key: 'lastLogin',
            render: (text: string) => text ? formatDateTime(text) : '-'
        },
        {
            title: '操作',
            key: 'action',
            render: (_: any, record: User) => (
                <Space size="small">
                    <Tooltip title="编辑用户">
                        <Button
                            icon={<EditOutlined />}
                            onClick={() => handleEdit(record)}
                            type="link"
                        />
                    </Tooltip>
                    <Tooltip title="重置密码">
                        <Button
                            icon={<LockOutlined />}
                            onClick={() => handleResetPasswordClick(record.id)}
                            type="link"
                        />
                    </Tooltip>
                    <Tooltip title={record.status === 'active' ? '禁用用户' : '启用用户'}>
                        <Button
                            icon={<PoweroffOutlined />}
                            onClick={() => handleToggleStatus(record.id, record.status)}
                            type="link"
                            danger={record.status === 'active'}
                        />
                    </Tooltip>
                    <Tooltip title="删除用户">
                        <Popconfirm
                            title="确定要删除此用户吗？"
                            description="此操作不可恢复，用户所有数据将被删除。"
                            icon={<ExclamationCircleOutlined style={{ color: 'red' }} />}
                            onConfirm={() => handleDelete(record.id)}
                            okText="确定"
                            cancelText="取消"
                            okButtonProps={{ danger: true }}
                        >
                            <Button
                                icon={<DeleteOutlined />}
                                type="link"
                                danger
                            />
                        </Popconfirm>
                    </Tooltip>
                </Space>
            )
        }
    ];

    // 处理新建
    const handleCreate = () => {
        setModalTitle('创建用户');
        setCurrentUser(null);
        form.resetFields();
        form.setFieldsValue({
            status: 'active',
            role: 'user'
        });
        setModalVisible(true);
    };

    // 处理编辑
    const handleEdit = (user: User) => {
        setModalTitle('编辑用户');
        setCurrentUser(user);
        form.setFieldsValue({
            username: user.username,
            email: user.email,
            role: user.role,
            status: user.status
        });
        setModalVisible(true);
    };

    // 处理重置密码
    const handleResetPasswordClick = async (id: string) => {
        try {
            const response = await userService.resetPassword(id);
            if (response && response.password) {
                setResetPassword(response.password);
                setResetModalVisible(true);
            }
        } catch (error) {
            message.error('重置密码失败');
            console.error('重置密码失败:', error);
        }
    };

    // 复制密码到剪贴板
    const handleCopyPassword = () => {
        navigator.clipboard.writeText(resetPassword)
            .then(() => {
                message.success('密码已复制到剪贴板');
            })
            .catch(() => {
                message.error('复制失败，请手动复制');
            });
    };

    // 处理状态切换
    const handleToggleStatus = async (id: string, currentStatus: 'active' | 'inactive') => {
        const newStatus = currentStatus === 'active' ? 'inactive' : 'active';
        try {
            await userService.updateUserStatus(id, newStatus);
            message.success(`用户已${newStatus === 'active' ? '启用' : '禁用'}`);
            loadUsers();
        } catch (error) {
            message.error('更新用户状态失败');
            console.error('更新用户状态失败:', error);
        }
    };

    // 处理删除
    const handleDelete = async (id: string) => {
        try {
            await userService.deleteUser(id);
            message.success('用户已删除');
            loadUsers();
        } catch (error) {
            message.error('删除用户失败');
            console.error('删除用户失败:', error);
        }
    };

    // 处理保存
    const handleSave = async () => {
        try {
            const values = await form.validateFields();
            if (currentUser) {
                // 更新
                const updateData: UserUpdateParams = {
                    username: values.username,
                    email: values.email,
                    role: values.role,
                    status: values.status
                };

                // 如果提供了新密码，则更新密码
                if (values.password) {
                    updateData.password = values.password;
                }

                await userService.updateUser(currentUser.id, updateData);
                message.success('用户更新成功');
            } else {
                // 创建
                const createData: UserCreateParams = {
                    username: values.username,
                    email: values.email,
                    password: values.password,
                    role: values.role
                };

                await userService.createUser(createData);
                message.success('用户创建成功');
            }
            setModalVisible(false);
            loadUsers();
        } catch (error) {
            message.error('操作失败');
            console.error('操作失败:', error);
        }
    };

    // 处理搜索
    const handleSearch = (value: string) => {
        setSearchText(value);
        setPageIndex(1);
    };

    // 处理角色筛选
    const handleRoleFilterChange = (value: string) => {
        setRoleFilter(value === 'all' ? undefined : value);
        setPageIndex(1);
    };

    // 处理状态筛选
    const handleStatusFilterChange = (value: string) => {
        setStatusFilter(value === 'all' ? undefined : value as 'active' | 'inactive');
        setPageIndex(1);
    };

    return (
        <div className="user-management">
            <Title level={2}>用户管理</Title>
            <Divider />

            {/* 搜索和筛选 */}
            <Row gutter={16} style={{ marginBottom: 16 }}>
                <Col span={8}>
                    <Input.Search
                        placeholder="搜索用户名或邮箱"
                        onSearch={handleSearch}
                        enterButton
                    />
                </Col>
                <Col span={4}>
                    <Select
                        placeholder="角色筛选"
                        style={{ width: '100%' }}
                        defaultValue="all"
                        onChange={handleRoleFilterChange}
                    >
                        <Option value="all">全部角色</Option>
                        <Option value="admin">管理员</Option>
                        <Option value="operator">操作员</Option>
                        <Option value="user">普通用户</Option>
                        <Option value="guest">访客</Option>
                    </Select>
                </Col>
                <Col span={4}>
                    <Select
                        placeholder="状态筛选"
                        style={{ width: '100%' }}
                        defaultValue="all"
                        onChange={handleStatusFilterChange}
                    >
                        <Option value="all">全部状态</Option>
                        <Option value="active">启用</Option>
                        <Option value="inactive">禁用</Option>
                    </Select>
                </Col>
                <Col span={8} style={{ textAlign: 'right' }}>
                    <Button
                        type="primary"
                        icon={<PlusOutlined />}
                        onClick={handleCreate}
                    >
                        新建用户
                    </Button>
                </Col>
            </Row>

            {/* 用户列表 */}
            <Table
                columns={columns}
                dataSource={users}
                rowKey="id"
                loading={loading}
                pagination={{
                    current: pageIndex,
                    pageSize: pageSize,
                    total: total,
                    showSizeChanger: true,
                    showQuickJumper: true,
                    showTotal: (total) => `共 ${total} 条记录`,
                    onChange: (page, pageSize) => {
                        setPageIndex(page);
                        setPageSize(pageSize);
                    },
                }}
            />

            {/* 创建/编辑表单 */}
            <Modal
                title={modalTitle}
                open={modalVisible}
                onOk={handleSave}
                onCancel={() => setModalVisible(false)}
                width={600}
                destroyOnClose
            >
                <Form
                    form={form}
                    layout="vertical"
                >
                    <Form.Item
                        name="username"
                        label="用户名"
                        rules={[{ required: true, message: '请输入用户名' }]}
                    >
                        <Input placeholder="请输入用户名" />
                    </Form.Item>
                    <Form.Item
                        name="email"
                        label="邮箱"
                        rules={[
                            { required: true, message: '请输入邮箱' },
                            { type: 'email', message: '请输入有效的邮箱地址' }
                        ]}
                    >
                        <Input placeholder="请输入邮箱" />
                    </Form.Item>
                    <Form.Item
                        name="password"
                        label="密码"
                        rules={[
                            { required: !currentUser, message: '请输入密码' },
                            { min: 6, message: '密码长度不能少于6个字符' }
                        ]}
                    >
                        <Input.Password
                            placeholder={currentUser ? "不修改请留空" : "请输入密码"}
                        />
                    </Form.Item>
                    <Form.Item
                        name="role"
                        label="角色"
                        rules={[{ required: true, message: '请选择角色' }]}
                    >
                        <Select placeholder="请选择角色">
                            <Option value="admin">管理员</Option>
                            <Option value="operator">操作员</Option>
                            <Option value="user">普通用户</Option>
                            <Option value="guest">访客</Option>
                        </Select>
                    </Form.Item>
                    {currentUser && (
                        <Form.Item
                            name="status"
                            label="状态"
                            valuePropName="checked"
                        >
                            <Switch
                                checkedChildren="启用"
                                unCheckedChildren="禁用"
                                defaultChecked={currentUser?.status === 'active'}
                            />
                        </Form.Item>
                    )}
                </Form>
            </Modal>

            {/* 密码重置结果弹窗 */}
            <Modal
                title="密码重置成功"
                open={resetModalVisible}
                onCancel={() => setResetModalVisible(false)}
                footer={[
                    <Button key="copy" type="primary" icon={<CopyOutlined />} onClick={handleCopyPassword}>
                        复制密码
                    </Button>,
                    <Button key="close" onClick={() => setResetModalVisible(false)}>
                        关闭
                    </Button>,
                ]}
            >
                <div style={{ textAlign: 'center', padding: '20px 0' }}>
                    <LockOutlined style={{ fontSize: '48px', color: '#52c41a', marginBottom: '16px' }} />
                    <p>用户密码已成功重置为：</p>
                    <Card>
                        <Text strong copyable>{resetPassword}</Text>
                    </Card>
                    <p style={{ marginTop: '16px', color: '#faad14' }}>
                        <ExclamationCircleOutlined /> 请记得将此密码安全地传达给用户
                    </p>
                </div>
            </Modal>
        </div>
    );
};

export default UserManagement; 