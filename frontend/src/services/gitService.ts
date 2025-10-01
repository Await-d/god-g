import { message } from 'antd';

// Git认证类型
export enum GitAuthType {
  PersonalAccessToken = 'PersonalAccessToken',
  SshKey = 'SshKey',
  GitHubApp = 'GitHubApp'
}

// Git操作类型
export enum GitOperation {
  Clone = 'Clone',
  Pull = 'Pull',
  Push = 'Push',
  Fetch = 'Fetch'
}

// Git权限
export enum GitPermission {
  Read = 1,
  Write = 2,
  Admin = 4
}

// Git凭据接口
export interface GitCredential {
  id: string;
  userId: string;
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

// 创建凭据请求
export interface CreateGitCredentialRequest {
  repositoryUrl?: string;
  authType: GitAuthType;
  credentialData: string;
  description: string;
  expiresAt?: string;
  scope?: string;
}

// 更新凭据请求
export interface UpdateGitCredentialRequest {
  credentialData?: string;
  description?: string;
  expiresAt?: string;
  scope?: string;
}

// Git认证请求
export interface GitAuthRequest {
  repositoryUrl: string;
  operation: GitOperation;
  preferredAuthType?: GitAuthType;
}

// Git认证结果
export interface GitAuthResult {
  isSuccess: boolean;
  errorMessage?: string;
  userIdentifier?: string;
  authType?: GitAuthType;
  scope?: string;
  expiresAt?: string;
  requiresRefresh: boolean;
}

// Git权限测试请求
export interface GitPermissionTestRequest {
  repositoryUrl: string;
  requiredPermissions: GitPermission;
  authType?: GitAuthType;
}

// Git权限结果
export interface GitPermissionResult {
  hasPermission: boolean;
  actualPermissions: GitPermission;
  errorMessage?: string;
}

// Git凭据统计
export interface GitCredentialStatistics {
  totalCount: number;
  activeCount: number;
  expiredCount: number;
  expiringSoonCount: number;
  lastUsedAt?: string;
  totalUsageCount: number;
  mostUsedAuthType?: GitAuthType;
}

// API基础配置
const API_BASE = '/api/git';

// 获取认证头
const getAuthHeaders = () => {
  const token = localStorage.getItem('token');
  return {
    'Content-Type': 'application/json',
    'Authorization': `Bearer ${token}`,
  };
};

// 处理API响应
const handleResponse = async (response: Response) => {
  if (!response.ok) {
    const error = await response.json().catch(() => ({ message: '请求失败' }));
    throw new Error(error.message || `HTTP ${response.status}`);
  }
  return response.json();
};

// Git服务类
export class GitService {
  // 获取用户凭据列表
  static async getCredentials(): Promise<GitCredential[]> {
    try {
      const response = await fetch(`${API_BASE}/credentials`, {
        headers: getAuthHeaders(),
      });
      return handleResponse(response);
    } catch (error) {
      console.error('获取凭据列表失败:', error);
      message.error('获取凭据列表失败');
      return [];
    }
  }

  // 创建凭据
  static async createCredential(data: CreateGitCredentialRequest): Promise<GitCredential> {
    const response = await fetch(`${API_BASE}/credentials`, {
      method: 'POST',
      headers: getAuthHeaders(),
      body: JSON.stringify(data),
    });
    return handleResponse(response);
  }

  // 更新凭据
  static async updateCredential(id: string, data: UpdateGitCredentialRequest): Promise<GitCredential> {
    const response = await fetch(`${API_BASE}/credentials/${id}`, {
      method: 'PUT',
      headers: getAuthHeaders(),
      body: JSON.stringify(data),
    });
    return handleResponse(response);
  }

  // 删除凭据
  static async deleteCredential(id: string): Promise<void> {
    const response = await fetch(`${API_BASE}/credentials/${id}`, {
      method: 'DELETE',
      headers: getAuthHeaders(),
    });
    await handleResponse(response);
  }

  // Git认证
  static async authenticate(data: GitAuthRequest): Promise<GitAuthResult> {
    const response = await fetch(`${API_BASE}/authenticate`, {
      method: 'POST',
      headers: getAuthHeaders(),
      body: JSON.stringify(data),
    });
    return handleResponse(response);
  }

  // 测试仓库访问
  static async testAccess(data: GitPermissionTestRequest): Promise<GitPermissionResult> {
    const response = await fetch(`${API_BASE}/test-access`, {
      method: 'POST',
      headers: getAuthHeaders(),
      body: JSON.stringify(data),
    });
    return handleResponse(response);
  }

  // 验证凭据
  static async validateCredential(id: string, repositoryUrl?: string): Promise<GitAuthResult> {
    const params = new URLSearchParams();
    if (repositoryUrl) {
      params.append('repositoryUrl', repositoryUrl);
    }

    const response = await fetch(`${API_BASE}/validate/${id}?${params}`, {
      method: 'POST',
      headers: getAuthHeaders(),
    });
    return handleResponse(response);
  }

  // 刷新凭据令牌
  static async refreshToken(id: string): Promise<boolean> {
    const response = await fetch(`${API_BASE}/refresh/${id}`, {
      method: 'POST',
      headers: getAuthHeaders(),
    });
    return handleResponse(response);
  }

  // 获取凭据统计
  static async getStatistics(): Promise<GitCredentialStatistics> {
    const response = await fetch(`${API_BASE}/statistics`, {
      headers: getAuthHeaders(),
    });
    return handleResponse(response);
  }

  // 清理过期凭据（管理员功能）
  static async cleanupExpired(): Promise<number> {
    const response = await fetch(`${API_BASE}/cleanup-expired`, {
      method: 'POST',
      headers: getAuthHeaders(),
    });
    return handleResponse(response);
  }

  // 获取认证类型显示名
  static getAuthTypeLabel(authType: GitAuthType): string {
    const labels = {
      [GitAuthType.PersonalAccessToken]: 'Personal Access Token',
      [GitAuthType.SshKey]: 'SSH Key',
      [GitAuthType.GitHubApp]: 'GitHub App',
    };
    return labels[authType];
  }

  // 获取操作类型显示名
  static getOperationLabel(operation: GitOperation): string {
    const labels = {
      [GitOperation.Clone]: '克隆',
      [GitOperation.Pull]: '拉取',
      [GitOperation.Push]: '推送',
      [GitOperation.Fetch]: '获取',
    };
    return labels[operation];
  }

  // 检查权限
  static hasPermission(actualPermissions: GitPermission, requiredPermission: GitPermission): boolean {
    return (actualPermissions & requiredPermission) === requiredPermission;
  }

  // 格式化权限列表
  static formatPermissions(permissions: GitPermission): string[] {
    const result: string[] = [];
    if (this.hasPermission(permissions, GitPermission.Read)) {
      result.push('读取');
    }
    if (this.hasPermission(permissions, GitPermission.Write)) {
      result.push('写入');
    }
    if (this.hasPermission(permissions, GitPermission.Admin)) {
      result.push('管理');
    }
    return result;
  }
}

export default GitService;