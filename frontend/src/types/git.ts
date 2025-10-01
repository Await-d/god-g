// Git认证类型枚举
export type GitAuthType = 'PersonalAccessToken' | 'SshKey' | 'GitHubApp';

// Git操作类型枚举
export type GitOperation = 'Clone' | 'Pull' | 'Push' | 'Fetch';

// Git权限枚举
export type GitPermission = 'Read' | 'Write' | 'Admin' | 'None';

// Git凭据接口
export interface GitCredential {
  id: string;
  userId: string;
  repositoryUrl?: string;
  authType: GitAuthType;
  description: string;
  scope?: string;
  isActive: boolean;
  usageCount: number;
  lastUsedAt?: string;
  createdAt: string;
  updatedAt?: string;
  expiresAt?: string;
  isExpiringSoon: boolean;
  remainingDays?: number;
}

// 创建Git凭据请求
export interface CreateGitCredentialRequest {
  repositoryUrl?: string;
  authType: GitAuthType;
  credentialData: string;
  description: string;
  expiresAt?: string;
  scope?: string;
}

// 更新Git凭据请求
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
  authTypeName?: string;
  scope?: string;
  expiresAt?: string;
  requiresRefresh: boolean;
  authenticatedAt: string;
}

// Git权限测试请求
export interface GitPermissionRequest {
  repositoryUrl: string;
  requiredPermissions: GitPermission;
  authType?: GitAuthType;
}

// Git权限测试结果
export interface GitPermissionResult {
  hasPermission: boolean;
  actualPermissions: GitPermission;
  errorMessage?: string;
}

// Git凭据统计信息
export interface GitCredentialStatistics {
  totalCount: number;
  activeCount: number;
  expiredCount: number;
  expiringSoonCount: number;
  lastUsedAt?: string;
  totalUsageCount: number;
  mostUsedAuthType?: GitAuthType;
}

// Git认证上下文
export interface GitAuthContext {
  userIdentifier?: string;
  authType: GitAuthType;
  scope?: string;
}

// Git配置请求
export interface GitConfigurationRequest {
  description: string;
  defaultAuthType: GitAuthType;
  autoCleanupEnabled?: boolean;
  cleanupIntervalDays?: number;
}

// Git配置响应
export interface GitConfigurationResponse {
  id: string;
  userId: string;
  description: string;
  defaultAuthType: GitAuthType;
  autoCleanupEnabled: boolean;
  cleanupIntervalDays: number;
  createdAt: string;
  updatedAt?: string;
}