import api from './api';
import type {
  GitCredential,
  GitCredentialStatistics,
  CreateGitCredentialRequest,
  UpdateGitCredentialRequest,
  GitAuthRequest,
  GitAuthResult,
  GitPermissionRequest,
  GitPermissionResult,
} from '../types/git';

export class GitCredentialService {
  // 获取用户的Git凭据列表
  static async getCredentials(): Promise<GitCredential[]> {
    const response = await api.get('/api/git/credentials');
    return response.data;
  }

  // 获取特定Git凭据详情
  static async getCredential(id: string): Promise<GitCredential> {
    const response = await api.get(`/api/git/credentials/${id}`);
    return response.data;
  }

  // 创建新的Git凭据
  static async createCredential(request: CreateGitCredentialRequest): Promise<GitCredential> {
    const response = await api.post('/api/git/credentials', request);
    return response.data;
  }

  // 更新Git凭据
  static async updateCredential(id: string, request: UpdateGitCredentialRequest): Promise<GitCredential> {
    const response = await api.put(`/api/git/credentials/${id}`, request);
    return response.data;
  }

  // 删除Git凭据
  static async deleteCredential(id: string): Promise<void> {
    await api.delete(`/api/git/credentials/${id}`);
  }

  // 验证Git凭据
  static async validateCredential(id: string, repositoryUrl?: string): Promise<GitAuthResult> {
    const params = repositoryUrl ? { repositoryUrl } : {};
    const response = await api.post(`/api/GitAuth/validate/${id}`, null, { params });
    return response.data;
  }

  // 刷新凭据令牌
  static async refreshCredential(id: string): Promise<boolean> {
    const response = await api.post(`/api/GitAuth/refresh/${id}`);
    return response.data;
  }

  // 获取凭据统计信息
  static async getStatistics(): Promise<GitCredentialStatistics> {
    const response = await api.get('/api/GitAuth/statistics');
    return response.data;
  }

  // Git操作认证
  static async authenticate(request: GitAuthRequest): Promise<GitAuthResult> {
    const response = await api.post('/api/GitAuth/authenticate', request);
    return response.data;
  }

  // 测试仓库访问权限
  static async testRepositoryAccess(request: GitPermissionRequest): Promise<GitPermissionResult> {
    const response = await api.post('/api/GitAuth/test-access', request);
    return response.data;
  }

  // 清理过期凭据（管理员功能）
  static async cleanupExpiredCredentials(): Promise<number> {
    const response = await api.post('/api/GitAuth/cleanup-expired');
    return response.data;
  }
}

export default GitCredentialService;