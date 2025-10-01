import React, { useState } from 'react';
import {
  Card,
  Form,
  Input,
  Select,
  Button,
  Alert,
  Space,
  Divider,
  Result,
  Tag,
  Spin,
} from 'antd';
import {
  PlayCircleOutlined,
  CheckCircleOutlined,
  CloseCircleOutlined,
  SecurityScanOutlined,
  GithubOutlined,
} from '@ant-design/icons';
import { GitCredentialService } from '../../services/gitCredentialService';
import type { GitAuthRequest, GitPermissionRequest, GitOperation, GitPermission, GitAuthType } from '../../types/git';

const { Option } = Select;

interface GitAuthTestProps {
  style?: React.CSSProperties;
}

const GitAuthTest: React.FC<GitAuthTestProps> = ({ style }) => {
  const [authForm] = Form.useForm();
  const [permissionForm] = Form.useForm();
  const [authLoading, setAuthLoading] = useState(false);
  const [permissionLoading, setPermissionLoading] = useState(false);
  const [authResult, setAuthResult] = useState<any>(null);
  const [permissionResult, setPermissionResult] = useState<any>(null);

  // 测试Git认证
  const handleAuthTest = async (values: any) => {
    setAuthLoading(true);
    setAuthResult(null);

    try {
      const request: GitAuthRequest = {
        repositoryUrl: values.repositoryUrl,
        operation: values.operation,
        preferredAuthType: values.preferredAuthType,
      };

      const result = await GitCredentialService.authenticate(request);
      setAuthResult(result);
    } catch (error: any) {
      setAuthResult({
        isSuccess: false,
        errorMessage: error.message || '认证测试失败',
      });
    } finally {
      setAuthLoading(false);
    }
  };

  // 测试仓库权限
  const handlePermissionTest = async (values: any) => {
    setPermissionLoading(true);
    setPermissionResult(null);

    try {
      const request: GitPermissionRequest = {
        repositoryUrl: values.repositoryUrl,
        requiredPermissions: values.requiredPermissions,
        authType: values.authType,
      };

      const result = await GitCredentialService.testRepositoryAccess(request);
      setPermissionResult(result);
    } catch (error: any) {
      setPermissionResult({
        hasPermission: false,
        errorMessage: error.message || '权限测试失败',
      });
    } finally {
      setPermissionLoading(false);
    }
  };

  return (
    <div style={style}>
      <Card title="Git认证测试" bordered={false}>
        <Alert
          message="功能说明"
          description="使用此工具测试Git认证和仓库访问权限。请确保您已配置了相应的Git凭据。"
          type="info"
          style={{ marginBottom: 16 }}
          showIcon
        />

        {/* Git认证测试 */}
        <Card
          title={
            <Space>
              <SecurityScanOutlined />
              Git操作认证测试
            </Space>
          }
          size="small"
          style={{ marginBottom: 16 }}
        >
          <Form
            form={authForm}
            layout="vertical"
            onFinish={handleAuthTest}
          >
            <Form.Item
              label="仓库URL"
              name="repositoryUrl"
              rules={[
                { required: true, message: '请输入仓库URL' },
                { type: 'url', message: '请输入有效的URL地址' },
              ]}
            >
              <Input placeholder="https://github.com/user/repository.git" />
            </Form.Item>

            <Form.Item
              label="Git操作"
              name="operation"
              rules={[{ required: true, message: '请选择Git操作' }]}
            >
              <Select placeholder="选择要测试的Git操作">
                <Option value="Clone">Clone（克隆）</Option>
                <Option value="Pull">Pull（拉取）</Option>
                <Option value="Push">Push（推送）</Option>
                <Option value="Fetch">Fetch（获取）</Option>
              </Select>
            </Form.Item>

            <Form.Item
              label="首选认证类型（可选）"
              name="preferredAuthType"
            >
              <Select placeholder="选择首选的认证类型" allowClear>
                <Option value="PersonalAccessToken">Personal Access Token</Option>
                <Option value="SshKey">SSH密钥</Option>
                <Option value="GitHubApp">GitHub应用</Option>
              </Select>
            </Form.Item>

            <Form.Item>
              <Button
                type="primary"
                htmlType="submit"
                icon={<PlayCircleOutlined />}
                loading={authLoading}
                block
              >
                开始认证测试
              </Button>
            </Form.Item>
          </Form>

          {/* 认证结果显示 */}
          {authResult && (
            <Card size="small" style={{ backgroundColor: '#fafafa' }}>
              <Result
                status={authResult.isSuccess ? 'success' : 'error'}
                icon={
                  authLoading ? (
                    <Spin size="large" />
                  ) : authResult.isSuccess ? (
                    <CheckCircleOutlined style={{ color: '#52c41a' }} />
                  ) : (
                    <CloseCircleOutlined style={{ color: '#ff4d4f' }} />
                  )
                }
                title={authResult.isSuccess ? '认证成功' : '认证失败'}
                subTitle={
                  authResult.isSuccess
                    ? 'Git操作认证通过，可以执行相关操作'
                    : authResult.errorMessage
                }
                extra={
                  authResult.isSuccess && (
                    <Space direction="vertical">
                      {authResult.authType && (
                        <div>
                          <strong>认证类型：</strong>
                          <Tag color="blue">{authResult.authTypeName || authResult.authType}</Tag>
                        </div>
                      )}
                      {authResult.userIdentifier && (
                        <div>
                          <strong>用户标识：</strong>
                          <code>{authResult.userIdentifier}</code>
                        </div>
                      )}
                      {authResult.scope && (
                        <div>
                          <strong>权限范围：</strong>
                          <Tag>{authResult.scope}</Tag>
                        </div>
                      )}
                      {authResult.expiresAt && (
                        <div>
                          <strong>过期时间：</strong>
                          {new Date(authResult.expiresAt).toLocaleString()}
                        </div>
                      )}
                    </Space>
                  )
                }
              />
            </Card>
          )}
        </Card>

        <Divider />

        {/* 仓库权限测试 */}
        <Card
          title={
            <Space>
              <GithubOutlined />
              仓库权限测试
            </Space>
          }
          size="small"
        >
          <Form
            form={permissionForm}
            layout="vertical"
            onFinish={handlePermissionTest}
          >
            <Form.Item
              label="仓库URL"
              name="repositoryUrl"
              rules={[
                { required: true, message: '请输入仓库URL' },
                { type: 'url', message: '请输入有效的URL地址' },
              ]}
            >
              <Input placeholder="https://github.com/user/repository.git" />
            </Form.Item>

            <Form.Item
              label="所需权限"
              name="requiredPermissions"
              rules={[{ required: true, message: '请选择所需权限' }]}
            >
              <Select placeholder="选择要测试的权限级别">
                <Option value="Read">Read（只读）</Option>
                <Option value="Write">Write（读写）</Option>
                <Option value="Admin">Admin（管理员）</Option>
              </Select>
            </Form.Item>

            <Form.Item
              label="指定认证类型（可选）"
              name="authType"
            >
              <Select placeholder="选择特定的认证类型" allowClear>
                <Option value="PersonalAccessToken">Personal Access Token</Option>
                <Option value="SshKey">SSH密钥</Option>
                <Option value="GitHubApp">GitHub应用</Option>
              </Select>
            </Form.Item>

            <Form.Item>
              <Button
                type="primary"
                htmlType="submit"
                icon={<PlayCircleOutlined />}
                loading={permissionLoading}
                block
              >
                开始权限测试
              </Button>
            </Form.Item>
          </Form>

          {/* 权限测试结果显示 */}
          {permissionResult && (
            <Card size="small" style={{ backgroundColor: '#fafafa' }}>
              <Result
                status={permissionResult.hasPermission ? 'success' : 'warning'}
                icon={
                  permissionLoading ? (
                    <Spin size="large" />
                  ) : permissionResult.hasPermission ? (
                    <CheckCircleOutlined style={{ color: '#52c41a' }} />
                  ) : (
                    <CloseCircleOutlined style={{ color: '#faad14' }} />
                  )
                }
                title={permissionResult.hasPermission ? '权限验证通过' : '权限不足'}
                subTitle={
                  permissionResult.hasPermission
                    ? '拥有执行此操作的权限'
                    : permissionResult.errorMessage || '当前凭据权限不足'
                }
                extra={
                  <div>
                    <strong>实际权限：</strong>
                    <Tag color={permissionResult.hasPermission ? 'green' : 'orange'}>
                      {permissionResult.actualPermissions || 'None'}
                    </Tag>
                  </div>
                }
              />
            </Card>
          )}
        </Card>
      </Card>
    </div>
  );
};

export default GitAuthTest;