import React, { useState, useEffect } from 'react';
import {
  Card,
  Table,
  Button,
  Modal,
  Form,
  Input,
  Select,
  Space,
  Tag,
  message,
  Typography,
  Tooltip,
  Popconfirm,
  DatePicker,
} from 'antd';
import {
  PlusOutlined,
  EditOutlined,
  DeleteOutlined,
  SyncOutlined,
  EyeOutlined,
  KeyOutlined,
} from '@ant-design/icons';
import type { ColumnsType } from 'antd/es/table';
import dayjs from 'dayjs';

const { Title } = Typography;
const { TextArea } = Input;

// Git认证类型枚举
enum GitAuthType {
  PersonalAccessToken = 'PersonalAccessToken',
  SshKey = 'SshKey',
  GitHubApp = 'GitHubApp'
}

// Git凭据接口
interface GitCredential {
  id: string;
  repositoryUrl?: string;
  authType: GitAuthType;
  description: string;
  expiresAt?: string;
  isActive: boolean;
  lastUsedAt?: string;
  createdAt: string;
  usageCount: number;
  scope?: string;
  isExpiringSoon: boolean;
  remainingDays?: number;
}

// 凭据创建/编辑表单数据
interface GitCredentialFormData {
  repositoryUrl?: string;
  authType: GitAuthType;
  credentialData: string;
  description: string;
  expiresAt?: dayjs.Dayjs;
  scope?: string;
}

const GitCredentialManager: React.FC = () => {
  const [credentials, setCredentials] = useState<GitCredential[]>([]);
  const [loading, setLoading] = useState(false);
  const [modalVisible, setModalVisible] = useState(false);
  const [editingCredential, setEditingCredential] = useState<GitCredential | null>(null);
  const [form] = Form.useForm<GitCredentialFormData>();

  // 认证类型选项
  const authTypeOptions = [
    { label: 'Personal Access Token', value: GitAuthType.PersonalAccessToken },
    { label: 'SSH Key', value: GitAuthType.SshKey },
    { label: 'GitHub App', value: GitAuthType.GitHubApp },
  ];

  // 加载凭据列表
  const loadCredentials = async () => {
    try {
      setLoading(true);
      const response = await fetch('/api/git/credentials', {
        headers: {
          'Authorization': `Bearer ${localStorage.getItem('token')}`,
        },
      });

      if (!response.ok) {
        throw new Error('获取凭据列表失败');
      }

      const data = await response.json();
      setCredentials(data);
    } catch (error) {
      console.error('加载凭据失败:', error);
      message.error('加载凭据列表失败');
    } finally {
      setLoading(false);
    }
  };

  // 创建或更新凭据
  const handleSaveCredential = async (values: GitCredentialFormData) => {
    try {
      const payload = {
        ...values,
        expiresAt: values.expiresAt ? values.expiresAt.toISOString() : undefined,
      };

      const url = editingCredential
        ? `/api/git/credentials/${editingCredential.id}`
        : '/api/git/credentials';

      const method = editingCredential ? 'PUT' : 'POST';

      const response = await fetch(url, {
        method,
        headers: {
          'Content-Type': 'application/json',
          'Authorization': `Bearer ${localStorage.getItem('token')}`,
        },
        body: JSON.stringify(payload),
      });

      if (!response.ok) {
        throw new Error('保存凭据失败');
      }

      message.success(editingCredential ? '凭据更新成功' : '凭据创建成功');
      setModalVisible(false);
      setEditingCredential(null);
      form.resetFields();
      await loadCredentials();
    } catch (error) {
      console.error('保存凭据失败:', error);
      message.error('保存凭据失败');
    }
  };

  // 删除凭据
  const handleDeleteCredential = async (id: string) => {
    try {
      const response = await fetch(`/api/git/credentials/${id}`, {
        method: 'DELETE',
        headers: {
          'Authorization': `Bearer ${localStorage.getItem('token')}`,
        },
      });

      if (!response.ok) {
        throw new Error('删除凭据失败');
      }

      message.success('凭据删除成功');
      await loadCredentials();
    } catch (error) {
      console.error('删除凭据失败:', error);
      message.error('删除凭据失败');
    }
  };

  // 测试凭据
  const handleTestCredential = async (credential: GitCredential) => {
    try {
      setLoading(true);
      const response = await fetch(`/api/git/credentials/${credential.id}/test`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': `Bearer ${localStorage.getItem('token')}`,
        },
        body: JSON.stringify({
          repositoryUrl: credential.repositoryUrl || 'https://github.com/test/test',
        }),
      });

      const result = await response.json();

      if (result.isSuccess) {
        message.success('凭据验证成功');
      } else {
        message.error(`凭据验证失败: ${result.errorMessage}`);
      }
    } catch (error) {
      console.error('测试凭据失败:', error);
      message.error('测试凭据失败');
    } finally {
      setLoading(false);
    }
  };

  // 打开编辑模态框
  const handleEditCredential = (credential: GitCredential) => {
    setEditingCredential(credential);
    form.setFieldsValue({
      repositoryUrl: credential.repositoryUrl,
      authType: credential.authType,
      description: credential.description,
      expiresAt: credential.expiresAt ? dayjs(credential.expiresAt) : undefined,
      scope: credential.scope,
    });
    setModalVisible(true);
  };

  // 获取认证类型标签
  const getAuthTypeTag = (authType: GitAuthType) => {
    const colors = {
      [GitAuthType.PersonalAccessToken]: 'blue',
      [GitAuthType.SshKey]: 'green',
      [GitAuthType.GitHubApp]: 'purple',
    };

    return <Tag color={colors[authType]}>{authType}</Tag>;
  };

  // 获取状态标签
  const getStatusTag = (credential: GitCredential) => {
    if (!credential.isActive) {
      return <Tag color="default">已停用</Tag>;
    }

    if (credential.isExpiringSoon) {
      return <Tag color="orange">即将过期</Tag>;
    }

    return <Tag color="success">活跃</Tag>;
  };

  // 表格列定义
  const columns: ColumnsType<GitCredential> = [
    {
      title: '描述',
      dataIndex: 'description',
      key: 'description',
      render: (text: string, record: GitCredential) => (
        <div>
          <div style={{ fontWeight: 'bold' }}>{text}</div>
          {record.repositoryUrl && (
            <div style={{ fontSize: '12px', color: '#666' }}>
              {record.repositoryUrl}
            </div>
          )}
        </div>
      ),
    },
    {
      title: '认证类型',
      dataIndex: 'authType',
      key: 'authType',
      render: (authType: GitAuthType) => getAuthTypeTag(authType),
    },
    {
      title: '状态',
      key: 'status',
      render: (_, record: GitCredential) => getStatusTag(record),
    },
    {
      title: '使用次数',
      dataIndex: 'usageCount',
      key: 'usageCount',
      align: 'center',
    },
    {
      title: '过期时间',
      dataIndex: 'expiresAt',
      key: 'expiresAt',
      render: (expiresAt: string, record: GitCredential) => {
        if (!expiresAt) return '永不过期';

        const date = dayjs(expiresAt);
        const isExpired = date.isBefore(dayjs());

        return (
          <div>
            <div>{date.format('YYYY-MM-DD')}</div>
            {record.remainingDays !== undefined && (
              <div style={{
                fontSize: '12px',
                color: isExpired ? '#ff4d4f' : '#666'
              }}>
                {isExpired ? '已过期' : `${record.remainingDays}天后过期`}
              </div>
            )}
          </div>
        );
      },
    },
    {
      title: '最后使用',
      dataIndex: 'lastUsedAt',
      key: 'lastUsedAt',
      render: (lastUsedAt: string) =>
        lastUsedAt ? dayjs(lastUsedAt).format('YYYY-MM-DD HH:mm') : '未使用',
    },
    {
      title: '操作',
      key: 'actions',
      width: 200,
      render: (_, record: GitCredential) => (
        <Space size="small">
          <Tooltip title="测试凭据">
            <Button
              type="text"
              icon={<SyncOutlined />}
              size="small"
              onClick={() => handleTestCredential(record)}
            />
          </Tooltip>
          <Tooltip title="编辑">
            <Button
              type="text"
              icon={<EditOutlined />}
              size="small"
              onClick={() => handleEditCredential(record)}
            />
          </Tooltip>
          <Popconfirm
            title="确定删除此凭据吗？"
            onConfirm={() => handleDeleteCredential(record.id)}
            okText="确定"
            cancelText="取消"
          >
            <Tooltip title="删除">
              <Button
                type="text"
                icon={<DeleteOutlined />}
                size="small"
                danger
              />
            </Tooltip>
          </Popconfirm>
        </Space>
      ),
    },
  ];

  // 组件挂载时加载数据
  useEffect(() => {
    loadCredentials();
  }, []);

  return (
    <div style={{ padding: '24px' }}>
      <Card>
        <div style={{ marginBottom: '16px', display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <Title level={3} style={{ margin: 0 }}>
            <KeyOutlined /> Git 凭据管理
          </Title>
          <Button
            type="primary"
            icon={<PlusOutlined />}
            onClick={() => {
              setEditingCredential(null);
              form.resetFields();
              setModalVisible(true);
            }}
          >
            添加凭据
          </Button>
        </div>

        <Table
          columns={columns}
          dataSource={credentials}
          rowKey="id"
          loading={loading}
          pagination={{
            pageSize: 10,
            showSizeChanger: true,
            showQuickJumper: true,
            showTotal: (total) => `共 ${total} 条`,
          }}
        />
      </Card>

      <Modal
        title={editingCredential ? '编辑凭据' : '添加凭据'}
        open={modalVisible}
        onCancel={() => {
          setModalVisible(false);
          setEditingCredential(null);
          form.resetFields();
        }}
        footer={null}
        width={600}
      >
        <Form
          form={form}
          layout="vertical"
          onFinish={handleSaveCredential}
        >
          <Form.Item
            label="认证类型"
            name="authType"
            rules={[{ required: true, message: '请选择认证类型' }]}
          >
            <Select
              placeholder="选择认证类型"
              options={authTypeOptions}
            />
          </Form.Item>

          <Form.Item
            label="仓库URL"
            name="repositoryUrl"
            tooltip="留空表示全局凭据，适用于所有仓库"
          >
            <Input placeholder="例如: https://github.com/owner/repo（留空为全局）" />
          </Form.Item>

          <Form.Item
            label="凭据数据"
            name="credentialData"
            rules={[{ required: !editingCredential, message: '请输入凭据数据' }]}
            tooltip="Personal Access Token、SSH私钥内容或GitHub App配置"
          >
            <TextArea
              rows={4}
              placeholder="输入凭据数据（将被安全加密存储）"
              style={{ fontFamily: 'monospace' }}
            />
          </Form.Item>

          <Form.Item
            label="描述"
            name="description"
            rules={[{ required: true, message: '请输入描述' }]}
          >
            <Input placeholder="例如: GitHub个人访问令牌" />
          </Form.Item>

          <Form.Item
            label="过期时间"
            name="expiresAt"
          >
            <DatePicker
              style={{ width: '100%' }}
              placeholder="选择过期时间（留空表示永不过期）"
            />
          </Form.Item>

          <Form.Item
            label="权限范围"
            name="scope"
            tooltip="描述此凭据的访问权限范围"
          >
            <Input placeholder="例如: repo, user:email" />
          </Form.Item>

          <Form.Item style={{ marginBottom: 0 }}>
            <Space style={{ float: 'right' }}>
              <Button onClick={() => {
                setModalVisible(false);
                setEditingCredential(null);
                form.resetFields();
              }}>
                取消
              </Button>
              <Button type="primary" htmlType="submit">
                {editingCredential ? '更新' : '创建'}
              </Button>
            </Space>
          </Form.Item>
        </Form>
      </Modal>
    </div>
  );
};

export default GitCredentialManager;