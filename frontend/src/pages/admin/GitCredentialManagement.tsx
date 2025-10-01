import React, { useState, useEffect } from 'react';
import {
  Card,
  Table,
  Button,
  Space,
  Modal,
  Form,
  Input,
  Select,
  message,
  Popconfirm,
  Tag,
  Tooltip,
  Row,
  Col,
  Statistic,
  DatePicker,
} from 'antd';
import {
  PlusOutlined,
  EditOutlined,
  DeleteOutlined,
  KeyOutlined,
  GithubOutlined,
  SafetyCertificateOutlined,
  EyeOutlined,
  ReloadOutlined,
  ExclamationCircleOutlined,
  CheckCircleOutlined,
  ClockCircleOutlined,
} from '@ant-design/icons';
import dayjs from 'dayjs';
import { GitCredentialService } from '../../services/gitCredentialService';
import type { GitCredential, GitAuthType, CreateGitCredentialRequest } from '../../types/git';

const { Option } = Select;
const { TextArea } = Input;

interface GitCredentialManagementProps {}

const GitCredentialManagement: React.FC<GitCredentialManagementProps> = () => {
  const [credentials, setCredentials] = useState<GitCredential[]>([]);
  const [loading, setLoading] = useState(false);
  const [modalVisible, setModalVisible] = useState(false);
  const [editingCredential, setEditingCredential] = useState<GitCredential | null>(null);
  const [form] = Form.useForm();
  const [statistics, setStatistics] = useState<any>(null);
  const [refreshingCredential, setRefreshingCredential] = useState<string | null>(null);

  // 加载凭据列表
  const loadCredentials = async () => {
    setLoading(true);
    try {
      const data = await GitCredentialService.getCredentials();
      setCredentials(data);
    } catch (error) {
      console.error('Failed to load credentials:', error);
      message.error('加载Git凭据失败');
    } finally {
      setLoading(false);
    }
  };

  // 加载统计信息
  const loadStatistics = async () => {
    try {
      const stats = await GitCredentialService.getStatistics();
      setStatistics(stats);
    } catch (error) {
      console.error('Failed to load statistics:', error);
    }
  };

  useEffect(() => {
    loadCredentials();
    loadStatistics();
  }, []);

  // 创建或更新凭据
  const handleSubmit = async (values: any) => {
    try {
      const request: CreateGitCredentialRequest = {
        repositoryUrl: values.repositoryUrl || null,
        authType: values.authType,
        credentialData: values.credentialData,
        description: values.description,
        expiresAt: values.expiresAt ? dayjs(values.expiresAt).toISOString() : null,
        scope: values.scope || null,
      };

      if (editingCredential) {
        await GitCredentialService.updateCredential(editingCredential.id, request);
        message.success('Git凭据更新成功');
      } else {
        await GitCredentialService.createCredential(request);
        message.success('Git凭据创建成功');
      }

      setModalVisible(false);
      form.resetFields();
      setEditingCredential(null);
      loadCredentials();
      loadStatistics();
    } catch (error) {
      console.error('Failed to save credential:', error);
      message.error('保存Git凭据失败');
    }
  };

  // 删除凭据
  const handleDelete = async (id: string) => {
    try {
      await GitCredentialService.deleteCredential(id);
      message.success('Git凭据删除成功');
      loadCredentials();
      loadStatistics();
    } catch (error) {
      console.error('Failed to delete credential:', error);
      message.error('删除Git凭据失败');
    }
  };

  // 刷新凭据令牌
  const handleRefresh = async (id: string) => {
    setRefreshingCredential(id);
    try {
      const result = await GitCredentialService.refreshCredential(id);
      if (result) {
        message.success('凭据令牌刷新成功');
        loadCredentials();
      } else {
        message.warning('凭据令牌无需刷新或刷新失败');
      }
    } catch (error) {
      console.error('Failed to refresh credential:', error);
      message.error('刷新凭据令牌失败');
    } finally {
      setRefreshingCredential(null);
    }
  };

  // 验证凭据
  const handleValidate = async (id: string, repositoryUrl?: string) => {
    try {
      const result = await GitCredentialService.validateCredential(id, repositoryUrl);
      if (result.isSuccess) {
        message.success('凭据验证成功');
      } else {
        message.error(`凭据验证失败: ${result.errorMessage}`);
      }
    } catch (error) {
      console.error('Failed to validate credential:', error);
      message.error('验证凭据失败');
    }
  };

  // 打开编辑模态框
  const handleEdit = (credential: GitCredential) => {
    setEditingCredential(credential);
    form.setFieldsValue({
      repositoryUrl: credential.repositoryUrl,
      authType: credential.authType,
      description: credential.description,
      scope: credential.scope,
      expiresAt: credential.expiresAt ? dayjs(credential.expiresAt) : null,
    });
    setModalVisible(true);
  };

  // 打开新建模态框
  const handleCreate = () => {
    setEditingCredential(null);
    form.resetFields();
    setModalVisible(true);
  };

  // 获取认证类型图标
  const getAuthTypeIcon = (authType: GitAuthType) => {
    switch (authType) {
      case 'PersonalAccessToken':
        return <KeyOutlined />;
      case 'SshKey':
        return <SafetyCertificateOutlined />;
      case 'GitHubApp':
        return <GithubOutlined />;
      default:
        return <KeyOutlined />;
    }
  };

  // 获取认证类型标签颜色
  const getAuthTypeColor = (authType: GitAuthType) => {
    switch (authType) {
      case 'PersonalAccessToken':
        return 'blue';
      case 'SshKey':
        return 'green';
      case 'GitHubApp':
        return 'purple';
      default:
        return 'default';
    }
  };

  // 获取认证类型显示名称
  const getAuthTypeName = (authType: GitAuthType) => {
    switch (authType) {
      case 'PersonalAccessToken':
        return 'Personal Access Token';
      case 'SshKey':
        return 'SSH密钥';
      case 'GitHubApp':
        return 'GitHub应用';
      default:
        return authType;
    }
  };

  // 表格列定义
  const columns = [
    {
      title: '描述',
      dataIndex: 'description',
      key: 'description',
      ellipsis: true,
    },
    {
      title: '认证类型',
      dataIndex: 'authType',
      key: 'authType',
      render: (authType: GitAuthType) => (
        <Tag color={getAuthTypeColor(authType)} icon={getAuthTypeIcon(authType)}>
          {getAuthTypeName(authType)}
        </Tag>
      ),
    },
    {
      title: '仓库URL',
      dataIndex: 'repositoryUrl',
      key: 'repositoryUrl',
      ellipsis: true,
      render: (url: string) => url || <Tag color="default">全局</Tag>,
    },
    {
      title: '状态',
      key: 'status',
      render: (record: GitCredential) => {
        if (!record.isActive) {
          return <Tag color="red">已停用</Tag>;
        }
        if (record.isExpiringSoon) {
          return <Tag color="orange" icon={<ClockCircleOutlined />}>即将过期</Tag>;
        }
        return <Tag color="green" icon={<CheckCircleOutlined />}>活跃</Tag>;
      },
    },
    {
      title: '使用次数',
      dataIndex: 'usageCount',
      key: 'usageCount',
      align: 'center' as const,
    },
    {
      title: '最后使用',
      dataIndex: 'lastUsedAt',
      key: 'lastUsedAt',
      render: (date: string) => date ? dayjs(date).format('YYYY-MM-DD HH:mm') : '-',
    },
    {
      title: '过期时间',
      dataIndex: 'expiresAt',
      key: 'expiresAt',
      render: (date: string, record: GitCredential) => {
        if (!date) return '-';
        const expireDate = dayjs(date);
        const isExpired = expireDate.isBefore(dayjs());
        const isExpiringSoon = expireDate.isBefore(dayjs().add(7, 'days'));

        return (
          <Tooltip title={expireDate.format('YYYY-MM-DD HH:mm:ss')}>
            <span style={{ color: isExpired ? '#ff4d4f' : isExpiringSoon ? '#faad14' : undefined }}>
              {expireDate.format('YYYY-MM-DD')}
            </span>
          </Tooltip>
        );
      },
    },
    {
      title: '操作',
      key: 'actions',
      width: 200,
      render: (record: GitCredential) => (
        <Space>
          <Tooltip title="编辑">
            <Button
              type="text"
              size="small"
              icon={<EditOutlined />}
              onClick={() => handleEdit(record)}
            />
          </Tooltip>
          <Tooltip title="验证">
            <Button
              type="text"
              size="small"
              icon={<EyeOutlined />}
              onClick={() => handleValidate(record.id, record.repositoryUrl)}
            />
          </Tooltip>
          {record.authType === 'PersonalAccessToken' && (
            <Tooltip title="刷新令牌">
              <Button
                type="text"
                size="small"
                icon={<ReloadOutlined />}
                loading={refreshingCredential === record.id}
                onClick={() => handleRefresh(record.id)}
              />
            </Tooltip>
          )}
          <Popconfirm
            title="确定要删除这个Git凭据吗？"
            onConfirm={() => handleDelete(record.id)}
            okText="删除"
            cancelText="取消"
            okType="danger"
          >
            <Tooltip title="删除">
              <Button
                type="text"
                size="small"
                danger
                icon={<DeleteOutlined />}
              />
            </Tooltip>
          </Popconfirm>
        </Space>
      ),
    },
  ];

  return (
    <div style={{ padding: '24px' }}>
      <div style={{ marginBottom: '24px' }}>
        <h1>Git凭据管理</h1>
        <p>管理您的Git认证凭据，支持Personal Access Token、SSH密钥和GitHub应用等多种认证方式。</p>
      </div>

      {/* 统计信息 */}
      {statistics && (
        <Row gutter={16} style={{ marginBottom: '24px' }}>
          <Col span={6}>
            <Card>
              <Statistic
                title="总凭据数"
                value={statistics.totalCount}
                prefix={<KeyOutlined />}
              />
            </Card>
          </Col>
          <Col span={6}>
            <Card>
              <Statistic
                title="活跃凭据"
                value={statistics.activeCount}
                prefix={<CheckCircleOutlined />}
                valueStyle={{ color: '#3f8600' }}
              />
            </Card>
          </Col>
          <Col span={6}>
            <Card>
              <Statistic
                title="即将过期"
                value={statistics.expiringSoonCount}
                prefix={<ClockCircleOutlined />}
                valueStyle={{ color: '#faad14' }}
              />
            </Card>
          </Col>
          <Col span={6}>
            <Card>
              <Statistic
                title="已过期"
                value={statistics.expiredCount}
                prefix={<ExclamationCircleOutlined />}
                valueStyle={{ color: '#cf1322' }}
              />
            </Card>
          </Col>
        </Row>
      )}

      {/* 凭据列表 */}
      <Card
        title="Git凭据列表"
        extra={
          <Button
            type="primary"
            icon={<PlusOutlined />}
            onClick={handleCreate}
          >
            新建凭据
          </Button>
        }
      >
        <Table
          columns={columns}
          dataSource={credentials}
          rowKey="id"
          loading={loading}
          pagination={{
            total: credentials.length,
            pageSize: 10,
            showSizeChanger: true,
            showQuickJumper: true,
            showTotal: (total) => `共 ${total} 条记录`,
          }}
        />
      </Card>

      {/* 创建/编辑模态框 */}
      <Modal
        title={editingCredential ? '编辑Git凭据' : '创建Git凭据'}
        open={modalVisible}
        onCancel={() => {
          setModalVisible(false);
          form.resetFields();
          setEditingCredential(null);
        }}
        onOk={() => form.submit()}
        width={600}
        destroyOnClose
      >
        <Form
          form={form}
          layout="vertical"
          onFinish={handleSubmit}
        >
          <Form.Item
            label="描述"
            name="description"
            rules={[{ required: true, message: '请输入凭据描述' }]}
          >
            <Input placeholder="请输入凭据描述" />
          </Form.Item>

          <Form.Item
            label="认证类型"
            name="authType"
            rules={[{ required: true, message: '请选择认证类型' }]}
          >
            <Select placeholder="请选择认证类型">
              <Option value="PersonalAccessToken">
                <KeyOutlined style={{ marginRight: 8 }} />
                Personal Access Token
              </Option>
              <Option value="SshKey">
                <SafetyCertificateOutlined style={{ marginRight: 8 }} />
                SSH密钥
              </Option>
              <Option value="GitHubApp">
                <GithubOutlined style={{ marginRight: 8 }} />
                GitHub应用
              </Option>
            </Select>
          </Form.Item>

          <Form.Item
            label="凭据数据"
            name="credentialData"
            rules={[{ required: true, message: '请输入凭据数据' }]}
          >
            <TextArea
              rows={4}
              placeholder="请输入凭据数据（如Personal Access Token、SSH私钥等）"
            />
          </Form.Item>

          <Form.Item
            label="仓库URL（可选）"
            name="repositoryUrl"
            rules={[
              {
                type: 'url',
                message: '请输入有效的URL地址',
              },
            ]}
          >
            <Input placeholder="留空表示全局凭据，否则仅对指定仓库生效" />
          </Form.Item>

          <Form.Item
            label="权限范围（可选）"
            name="scope"
          >
            <Input placeholder="请输入权限范围" />
          </Form.Item>

          <Form.Item
            label="过期时间（可选）"
            name="expiresAt"
          >
            <DatePicker
              showTime
              style={{ width: '100%' }}
              placeholder="选择过期时间"
            />
          </Form.Item>
        </Form>
      </Modal>
    </div>
  );
};

export default GitCredentialManagement;