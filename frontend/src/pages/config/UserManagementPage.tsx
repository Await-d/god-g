import React, { useState, useEffect, useTransition } from 'react';
import {
    Table, Button, Space, Tag, Modal, Form, Input,
    Select, Switch, message, Card, Typography, Popconfirm,
    Row, Col, Tooltip, Badge
} from 'antd';
import {
    PlusOutlined, DeleteOutlined, EditOutlined,
    LockOutlined, UserOutlined, ReloadOutlined,
    SearchOutlined, ExclamationCircleOutlined,
    CrownOutlined, UnlockOutlined, StopOutlined
} from '@ant-design/icons';
import type { TablePaginationConfig } from 'antd/es/table';
import type { FilterValue, SorterResult } from 'antd/es/table/interface';
import { UserRole, VipPlanType, VipPlanNames } from '@/types/auth';
import userService, { User, UserCreateParams, UserUpdateParams } from '@/services/userService';

const { Title, Text } = Typography;
const { Option } = Select;

// 状态颜色映射
const statusColors = {
    active: 'success',
    inactive: 'default',
    locked: 'error'
};

// 角色中文名称映射
const roleLabels: Record<UserRole, string> = {
    [UserRole.ADMIN]: '管理员',
    [UserRole.USER]: '普通用户',
    [UserRole.GUEST]: '访客'
};

// VIP等级颜色映射
const vipPlanColors: Record<VipPlanType, string> = {
    [VipPlanType.NONE]: 'default',
    [VipPlanType.BASIC]: 'blue',
    [VipPlanType.STANDARD]: 'green',
    [VipPlanType.PREMIUM]: 'purple',
    [VipPlanType.ULTIMATE]: 'gold'
};

// 用户管理页面组件
const UserManagementPage: React.FC = () => {
    const [users, setUsers] = useState<User[]>([]);
    const [loading, setLoading] = useState(false);
    const [total, setTotal] = useState(0);
    const [currentPage, setCurrentPage] = useState(1);
    const [pageSize, setPageSize] = useState(10);
    const [filterParams, setFilterParams] = useState<any>({});
    const [sortParams, setSortParams] = useState<{ field: string; order: string } | null>(null);

    const [modalVisible, setModalVisible] = useState(false);
    const [modalTitle, setModalTitle] = useState('');
    const [editingUser, setEditingUser] = useState<User | null>(null);
    const [form] = Form.useForm();

    // 添加过渡状态以支持React 19的Actions特性
    const [isPending, startTransition] = useTransition();

    // 加载用户数据
    const loadUsers = async () => {
        setLoading(true);
        try {
            const params = {
                pageIndex: currentPage,
                pageSize,
                ...filterParams,
                ...(sortParams ? { sortField: sortParams.field, sortOrder: sortParams.order } : {})
            };

            const response = await userService.getUsers(params);
            setUsers(response.items);
            setTotal(response.totalCount);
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

        // 构建过滤参数
        const filterObj: any = {};
        if (filters.role && filters.role.length) {
            filterObj.role = filters.role[0];
        }
        if (filters.status && filters.status.length) {
            filterObj.status = filters.status[0];
        }
        if (filters.vipPlan && filters.vipPlan.length) {
            filterObj.vipPlan = filters.vipPlan[0];
        }
        setFilterParams(filterObj);

        // 构建排序参数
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
        // 设置默认值
        form.setFieldsValue({
            role: UserRole.USER,
            vipPlan: VipPlanType.NONE,
            status: true
        });
        setModalVisible(true);
    };

    // 打开编辑用户模态框
    const showEditModal = (user: User) => {
        setModalTitle('编辑用户');
        form.resetFields(); // 先重置表单
        setEditingUser(user);
        setModalVisible(true);
    };

    // 提交表单 - 使用React 19的Actions特性
    const handleSubmit = () => {
        setLoading(true);
        form.validateFields()
            .then(values => {
                // 转换状态和确保vipPlan是正确的类型
                const userData = {
                    ...values,
                    vipPlan: Number(values.vipPlan), // 确保vipPlan是数字类型
                    status: values.status ? 'active' : 'inactive'
                };

                if (editingUser) {
                    // 更新用户
                    return userService.updateUser(editingUser.id, userData)
                        .then(() => {
                            message.success('用户更新成功');
                            setModalVisible(false);
                            loadUsers();
                        });
                } else {
                    // 创建用户
                    return userService.createUser(userData)
                        .then(() => {
                            message.success('用户创建成功');
                            setModalVisible(false);
                            loadUsers();
                        });
                }
            })
            .catch(error => {
                console.error('提交表单失败:', error);
            })
            .finally(() => {
                setLoading(false);
            });
    };

    // 删除用户
    const handleDelete = (id: string) => {
        setLoading(true);
        userService.deleteUser(id)
            .then(() => {
                message.success('用户删除成功');
                loadUsers();
            })
            .catch(error => {
                console.error('删除用户失败:', error);
                message.error('删除用户失败');
            })
            .finally(() => {
                setLoading(false);
            });
    };

    // 重置密码
    const handleResetPassword = (id: string) => {
        setLoading(true);
        userService.resetPassword(id)
            .then(({ password }) => {
                Modal.success({
                    title: '密码重置成功',
                    content: (
                        <div>
                            <p>已为该用户重置密码，临时密码为：</p>
                            <p style={{ fontWeight: 'bold', color: '#1890ff' }}>{password}</p>
                            <p>请通知用户尽快登录并修改此密码。</p>
                        </div>
                    )
                });
            })
            .catch(error => {
                console.error('重置密码失败:', error);
                message.error('重置密码失败');
            })
            .finally(() => {
                setLoading(false);
            });
    };

    // 锁定用户
    const handleLockUser = (id: string) => {
        Modal.confirm({
            title: '锁定用户',
            icon: <ExclamationCircleOutlined style={{ color: 'orange' }} />,
            content: (
                <Form>
                    <Form.Item
                        label="锁定原因"
                        name="reason"
                        rules={[{ required: true, message: '请输入锁定原因' }]}
                    >
                        <Input placeholder="请输入锁定用户的原因" />
                    </Form.Item>
                </Form>
            ),
            okText: '确认锁定',
            cancelText: '取消',
            onOk: async (close) => {
                const form = document.querySelector('.ant-modal-content form') as HTMLFormElement;
                const formData = new FormData(form);
                const reason = formData.get('reason') as string;

                if (!reason) {
                    message.error('请输入锁定原因');
                    return false;
                }

                try {
                    setLoading(true);
                    await userService.updateUserStatus(id, 'locked');
                    message.success('用户已被锁定');
                    loadUsers();
                    close();
                } catch (error) {
                    console.error('锁定用户失败:', error);
                    message.error('锁定用户失败');
                } finally {
                    setLoading(false);
                }
            }
        });
    };

    // 解锁用户
    const handleUnlockUser = (id: string) => {
        try {
            setLoading(true);
            userService.updateUserStatus(id, 'active')
                .then(() => {
                    message.success('用户已被解锁');
                    loadUsers();
                })
                .catch((error) => {
                    console.error('解锁用户失败:', error);
                    message.error('解锁用户失败');
                })
                .finally(() => {
                    setLoading(false);
                });
        } catch (error) {
            console.error('解锁用户失败:', error);
            message.error('解锁用户失败');
            setLoading(false);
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
                    [UserRole.USER]: 'blue',
                    [UserRole.GUEST]: 'default'
                };
                return <Tag color={colors[role]}>{roleLabels[role]}</Tag>;
            }
        },
        {
            title: 'VIP等级',
            dataIndex: 'vipPlan',
            key: 'vipPlan',
            filters: Object.values(VipPlanType).map(plan => ({
                text: VipPlanNames[plan as VipPlanType],
                value: plan
            })),
            render: (vipPlan: VipPlanType) => {
                if (vipPlan === VipPlanType.NONE) {
                    return <Text type="secondary">非会员</Text>;
                }
                return (
                    <Tag color={vipPlanColors[vipPlan]} icon={<CrownOutlined />}>
                        {VipPlanNames[vipPlan]}
                    </Tag>
                );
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

                    {record.status === 'active' ? (
                        <Tooltip title="锁定用户">
                            <Button
                                type="text"
                                icon={<StopOutlined />}
                                onClick={() => handleLockUser(record.id)}
                            />
                        </Tooltip>
                    ) : record.status === 'locked' ? (
                        <Tooltip title="解锁用户">
                            <Button
                                type="text"
                                icon={<UnlockOutlined />}
                                onClick={() => handleUnlockUser(record.id)}
                            />
                        </Tooltip>
                    ) : null}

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
                confirmLoading={isPending}
                forceRender
            >
                <Form
                    form={form}
                    layout="vertical"
                    requiredMark="optional"
                    preserve={true}
                    initialValues={editingUser ? {
                        username: editingUser.username,
                        email: editingUser.email,
                        role: editingUser.role,
                        vipPlan: Number(editingUser.vipPlan), // 确保vipPlan是数字类型
                        status: editingUser.status === 'active'
                    } : {
                        role: UserRole.USER,
                        vipPlan: VipPlanType.NONE,
                        status: true
                    }}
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

                    <Row gutter={16}>
                        <Col span={12}>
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
                        </Col>
                        <Col span={12}>
                            <Form.Item
                                name="vipPlan"
                                label="VIP等级"
                                rules={[{ required: true, message: '请选择VIP等级' }]}
                            >
                                <Select placeholder="请选择VIP等级">
                                    {Object.values(VipPlanType).map(plan => (
                                        <Option key={plan} value={plan}>
                                            <Space>
                                                {plan !== VipPlanType.NONE && <CrownOutlined />}
                                                {VipPlanNames[plan as VipPlanType]}
                                            </Space>
                                        </Option>
                                    ))}
                                </Select>
                            </Form.Item>
                        </Col>
                    </Row>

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