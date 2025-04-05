import React, { useState, useEffect } from 'react';
import {
    Table, Button, Space, Tag, Modal, Form, Input,
    Select, Switch, message, Card, Typography, Popconfirm,
    Row, Col, Tooltip, Badge
} from 'antd';
import {
    PlusOutlined, DeleteOutlined, EditOutlined,
    LockOutlined, UserOutlined, ReloadOutlined,
    SearchOutlined, ExclamationCircleOutlined
} from '@ant-design/icons';
import type { TablePaginationConfig } from 'antd/es/table';
import type { FilterValue, SorterResult } from 'antd/es/table/interface';
import { UserRole } from '@/types/auth';

const { Title, Text } = Typography;
const { Option } = Select;

// 模拟用户数据
interface User {
    id: string;
    username: string;
    email: string;
    role: UserRole;
    avatar?: string;
    status: 'active' | 'inactive' | 'locked';
    lastLogin?: string;
    createdAt: string;
}

// 状态颜色映射
const statusColors = {
    active: 'success',
    inactive: 'default',
    locked: 'error'
};

// 角色中文名称映射
const roleLabels: Record<UserRole, string> = {
    [UserRole.ADMIN]: '管理员',
    [UserRole.OPERATOR]: '运营人员',
    [UserRole.USER]: '普通用户',
    [UserRole.GUEST]: '访客'
};

// 模拟API服务
const mockUserService = {
    getUsers: (page: number, pageSize: number): Promise<{ data: User[], total: number }> => {
        // 模拟数据，实际应从后端获取
        const mockUsers: User[] = Array(100).fill(0).map((_, index) => ({
            id: `user-${index + 1}`,
            username: `user${index + 1}`,
            email: `user${index + 1}@example.com`,
            role: index === 0
                ? UserRole.ADMIN
                : index < 5
                    ? UserRole.OPERATOR
                    : index < 20
                        ? UserRole.USER
                        : UserRole.GUEST,
            status: index % 10 === 0 ? 'locked' : index % 5 === 0 ? 'inactive' : 'active',
            lastLogin: index % 3 === 0 ? new Date(Date.now() - Math.random() * 1000 * 60 * 60 * 24 * 30).toISOString() : undefined,
            createdAt: new Date(Date.now() - Math.random() * 1000 * 60 * 60 * 24 * 90).toISOString()
        }));

        // 模拟分页
        const start = (page - 1) * pageSize;
        const end = start + pageSize;
        return Promise.resolve({
            data: mockUsers.slice(start, end),
            total: mockUsers.length
        });
    },

    addUser: (user: Omit<User, 'id' | 'createdAt'>): Promise<User> => {
        const newUser: User = {
            ...user,
            id: `user-${Date.now()}`,
            createdAt: new Date().toISOString()
        };
        return Promise.resolve(newUser);
    },

    updateUser: (id: string, user: Partial<User>): Promise<User> => {
        return Promise.resolve({
            id,
            username: user.username || 'updated-user',
            email: user.email || 'updated@example.com',
            role: user.role || UserRole.USER,
            status: user.status || 'active',
            createdAt: new Date().toISOString()
        });
    },

    deleteUser: (id: string): Promise<boolean> => {
        return Promise.resolve(true);
    },

    resetPassword: (id: string): Promise<{ tempPassword: string }> => {
        return Promise.resolve({ tempPassword: Math.random().toString(36).slice(2, 10) });
    }
};

// 用户管理页面组件
const UserManagementPage: React.FC = () => {
    const [users, setUsers] = useState<User[]>([]);
    const [loading, setLoading] = useState(false);
    const [total, setTotal] = useState(0);
    const [currentPage, setCurrentPage] = useState(1);
    const [pageSize, setPageSize] = useState(10);
    const [filterParams, setFilterParams] = useState({});
    const [sortParams, setSortParams] = useState<{ field: string; order: string } | null>(null);

    const [modalVisible, setModalVisible] = useState(false);
    const [modalTitle, setModalTitle] = useState('');
    const [editingUser, setEditingUser] = useState<User | null>(null);
    const [form] = Form.useForm();

    // 加载用户数据
    const loadUsers = async () => {
        setLoading(true);
        try {
            const { data, total } = await mockUserService.getUsers(currentPage, pageSize);
            setUsers(data);
            setTotal(total);
        } catch (error) {
            console.error('加载用户数据失败:', error);
            message.error('加载用户数据失败');
        } finally {
            setLoading(false);
        }
    };

    // 初始加载
    useEffect(() => {
        loadUsers();
    }, [currentPage, pageSize, filterParams, sortParams]);

    // 表格变化处理
    const handleTableChange = (
        pagination: TablePaginationConfig,
        filters: Record<string, FilterValue | null>,
        sorter: SorterResult<User> | SorterResult<User>[]
    ) => {
        setCurrentPage(pagination.current || 1);
        setPageSize(pagination.pageSize || 10);
        setFilterParams(filters);

        if (!Array.isArray(sorter) && sorter.field && sorter.order) {
            setSortParams({
                field: sorter.field as string,
                order: sorter.order === 'ascend' ? 'asc' : 'desc'
            });
        } else {
            setSortParams(null);
        }
    };

    // 打开创建用户模态框
    const showCreateModal = () => {
        setModalTitle('创建新用户');
        setEditingUser(null);
        form.resetFields();
        setModalVisible(true);
    };

    // 打开编辑用户模态框
    const showEditModal = (user: User) => {
        setModalTitle('编辑用户');
        setEditingUser(user);
        form.setFieldsValue({
            username: user.username,
            email: user.email,
            role: user.role,
            status: user.status === 'active'
        });
        setModalVisible(true);
    };

    // 提交表单
    const handleSubmit = async () => {
        try {
            const values = await form.validateFields();

            // 转换状态
            const userData = {
                ...values,
                status: values.status ? 'active' : 'inactive'
            };

            if (editingUser) {
                // 更新用户
                await mockUserService.updateUser(editingUser.id, userData);
                message.success('用户更新成功');
            } else {
                // 创建用户
                await mockUserService.addUser(userData);
                message.success('用户创建成功');
            }

            setModalVisible(false);
            loadUsers();
        } catch (error) {
            console.error('提交表单失败:', error);
        }
    };

    // 删除用户
    const handleDelete = async (id: string) => {
        try {
            await mockUserService.deleteUser(id);
            message.success('用户删除成功');
            loadUsers();
        } catch (error) {
            console.error('删除用户失败:', error);
            message.error('删除用户失败');
        }
    };

    // 重置密码
    const handleResetPassword = async (id: string) => {
        try {
            const { tempPassword } = await mockUserService.resetPassword(id);
            Modal.success({
                title: '密码重置成功',
                content: (
                    <div>
                        <p>已为该用户重置密码，临时密码为：</p>
                        <p style={{ fontWeight: 'bold', color: '#1890ff' }}>{tempPassword}</p>
                        <p>请通知用户尽快登录并修改此密码。</p>
                    </div>
                )
            });
        } catch (error) {
            console.error('重置密码失败:', error);
            message.error('重置密码失败');
        }
    };

    // 表格列定义
    const columns = [
        {
            title: '用户名',
            dataIndex: 'username',
            key: 'username',
            sorter: true,
            render: (text: string, record: User) => (
                <div style={{ display: 'flex', alignItems: 'center' }}>
                    {record.avatar ? (
                        <img
                            src={record.avatar}
                            alt={text}
                            style={{ width: 24, height: 24, borderRadius: 12, marginRight: 8 }}
                        />
                    ) : (
                        <UserOutlined style={{ marginRight: 8 }} />
                    )}
                    <span>{text}</span>
                </div>
            )
        },
        {
            title: '邮箱',
            dataIndex: 'email',
            key: 'email',
            sorter: true
        },
        {
            title: '角色',
            dataIndex: 'role',
            key: 'role',
            filters: Object.values(UserRole).map(role => ({ text: roleLabels[role], value: role })),
            render: (role: UserRole) => {
                const colors = {
                    [UserRole.ADMIN]: 'red',
                    [UserRole.OPERATOR]: 'orange',
                    [UserRole.USER]: 'blue',
                    [UserRole.GUEST]: 'default'
                };
                return <Tag color={colors[role]}>{roleLabels[role]}</Tag>;
            }
        },
        {
            title: '状态',
            dataIndex: 'status',
            key: 'status',
            filters: [
                { text: '活跃', value: 'active' },
                { text: '未激活', value: 'inactive' },
                { text: '已锁定', value: 'locked' }
            ],
            render: (status: string) => {
                const statusText = {
                    active: '活跃',
                    inactive: '未激活',
                    locked: '已锁定'
                };
                return (
                    <Badge
                        status={statusColors[status as keyof typeof statusColors] as any}
                        text={statusText[status as keyof typeof statusText]}
                    />
                );
            }
        },
        {
            title: '最近登录',
            dataIndex: 'lastLogin',
            key: 'lastLogin',
            sorter: true,
            render: (lastLogin?: string) => lastLogin
                ? new Date(lastLogin).toLocaleString()
                : <Text type="secondary">从未登录</Text>
        },
        {
            title: '创建时间',
            dataIndex: 'createdAt',
            key: 'createdAt',
            sorter: true,
            render: (createdAt: string) => new Date(createdAt).toLocaleString()
        },
        {
            title: '操作',
            key: 'action',
            render: (_: any, record: User) => (
                <Space size="small">
                    <Tooltip title="编辑用户">
                        <Button
                            type="text"
                            icon={<EditOutlined />}
                            onClick={() => showEditModal(record)}
                        />
                    </Tooltip>
                    <Tooltip title="重置密码">
                        <Button
                            type="text"
                            icon={<LockOutlined />}
                            onClick={() => handleResetPassword(record.id)}
                        />
                    </Tooltip>
                    <Tooltip title="删除用户">
                        <Popconfirm
                            title="确定要删除此用户吗？"
                            okText="确定"
                            cancelText="取消"
                            icon={<ExclamationCircleOutlined style={{ color: 'red' }} />}
                            onConfirm={() => handleDelete(record.id)}
                        >
                            <Button
                                type="text"
                                danger
                                icon={<DeleteOutlined />}
                            />
                        </Popconfirm>
                    </Tooltip>
                </Space>
            )
        }
    ];

    return (
        <div className="user-management-page">
            <div style={{ marginBottom: 16, display: 'flex', justifyContent: 'space-between' }}>
                <Title level={4}>用户管理</Title>
                <Space>
                    <Button
                        icon={<ReloadOutlined />}
                        onClick={loadUsers}
                    >
                        刷新
                    </Button>
                    <Button
                        type="primary"
                        icon={<PlusOutlined />}
                        onClick={showCreateModal}
                    >
                        创建用户
                    </Button>
                </Space>
            </div>

            <Card>
                <Table
                    columns={columns}
                    dataSource={users}
                    rowKey="id"
                    loading={loading}
                    pagination={{
                        current: currentPage,
                        pageSize,
                        total,
                        showSizeChanger: true,
                        showQuickJumper: true,
                        showTotal: (total) => `共 ${total} 条记录`
                    }}
                    onChange={handleTableChange}
                />
            </Card>

            <Modal
                title={modalTitle}
                open={modalVisible}
                onOk={handleSubmit}
                onCancel={() => setModalVisible(false)}
                maskClosable={false}
                destroyOnClose
            >
                <Form
                    form={form}
                    layout="vertical"
                    requiredMark="optional"
                >
                    <Form.Item
                        name="username"
                        label="用户名"
                        rules={[{ required: true, message: '请输入用户名' }]}
                    >
                        <Input prefix={<UserOutlined />} placeholder="请输入用户名" />
                    </Form.Item>

                    <Form.Item
                        name="email"
                        label="邮箱"
                        rules={[
                            { required: true, message: '请输入邮箱' },
                            { type: 'email', message: '请输入有效的邮箱' }
                        ]}
                    >
                        <Input placeholder="请输入邮箱" />
                    </Form.Item>

                    {!editingUser && (
                        <Form.Item
                            name="password"
                            label="密码"
                            rules={[
                                { required: true, message: '请输入密码' },
                                { min: 6, message: '密码长度至少为6位' }
                            ]}
                        >
                            <Input.Password prefix={<LockOutlined />} placeholder="请输入密码" />
                        </Form.Item>
                    )}

                    <Form.Item
                        name="role"
                        label="角色"
                        rules={[{ required: true, message: '请选择角色' }]}
                    >
                        <Select placeholder="请选择角色">
                            {Object.values(UserRole).map(role => (
                                <Option key={role} value={role}>{roleLabels[role]}</Option>
                            ))}
                        </Select>
                    </Form.Item>

                    <Form.Item
                        name="status"
                        label="状态"
                        valuePropName="checked"
                    >
                        <Switch
                            checkedChildren="活跃"
                            unCheckedChildren="未激活"
                            defaultChecked
                        />
                    </Form.Item>
                </Form>
            </Modal>
        </div>
    );
};

export default UserManagementPage; 