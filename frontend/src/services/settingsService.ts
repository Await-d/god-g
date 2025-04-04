import { get, post, put } from './api';

export interface GeneralSettings {
    siteName: string;
    siteDescription: string;
    apiBasePath: string;
    pageSize: number;
    dateFormat: string;
    timeFormat: string;
    enableCache: boolean;
    cacheExpiration: number;
}

export interface SecuritySettings {
    maxLoginAttempts: number;
    lockoutDuration: number;
    tokenExpiration: number;
    passwordPolicy: string;
    requireCaptcha: boolean;
    twoFactorEnabled: boolean;
    allowedOrigins: string[];
    rateLimitPerMinute: number;
}

export interface Theme {
    id: string;
    name: string;
    primaryColor: string;
    secondaryColor: string;
    backgroundColor: string;
    textColor: string;
    isActive: boolean;
}

export interface SmtpSettings {
    server: string;
    port: number;
    username: string;
    password: string;
    useSSL: boolean;
    fromEmail: string;
    fromName: string;
}

export interface BackupSettings {
    autoBackupEnabled: boolean;
    backupFrequency: string;
    maxBackupCount: number;
    backupPath: string;
    includeMedia: boolean;
}

const settingsService = {
    // 获取一般设置
    getGeneralSettings: async (): Promise<GeneralSettings | null> => {
        return get<GeneralSettings>('/api/settings/general');
    },

    // 更新一般设置
    updateGeneralSettings: async (settings: GeneralSettings): Promise<GeneralSettings | null> => {
        return put<GeneralSettings>('/api/settings/general', settings);
    },

    // 获取安全设置
    getSecuritySettings: async (): Promise<SecuritySettings | null> => {
        return get<SecuritySettings>('/api/settings/security');
    },

    // 更新安全设置
    updateSecuritySettings: async (settings: SecuritySettings): Promise<SecuritySettings | null> => {
        return put<SecuritySettings>('/api/settings/security', settings);
    },

    // 获取主题列表
    getThemes: async (): Promise<Theme[] | null> => {
        return get<Theme[]>('/api/settings/themes');
    },

    // 获取当前主题
    getCurrentTheme: async (): Promise<Theme | null> => {
        return get<Theme>('/api/settings/themes/current');
    },

    // 创建新主题
    createTheme: async (theme: Omit<Theme, 'id' | 'isActive'>): Promise<Theme | null> => {
        return post<Theme>('/api/settings/themes', theme);
    },

    // 更新主题
    updateTheme: async (id: string, theme: Partial<Omit<Theme, 'id' | 'isActive'>>): Promise<Theme | null> => {
        return put<Theme>(`/api/settings/themes/${id}`, theme);
    },

    // 设置活动主题
    setActiveTheme: async (id: string): Promise<Theme | null> => {
        return put<Theme>(`/api/settings/themes/${id}/activate`, {});
    },

    // 获取SMTP设置
    getSmtpSettings: async (): Promise<SmtpSettings | null> => {
        return get<SmtpSettings>('/api/settings/smtp');
    },

    // 更新SMTP设置
    updateSmtpSettings: async (settings: SmtpSettings): Promise<SmtpSettings | null> => {
        return put<SmtpSettings>('/api/settings/smtp', settings);
    },

    // 测试SMTP连接
    testSmtpConnection: async (settings: SmtpSettings): Promise<boolean | null> => {
        return post<boolean>('/api/settings/smtp/test', settings);
    },

    // 获取备份设置
    getBackupSettings: async (): Promise<BackupSettings | null> => {
        return get<BackupSettings>('/api/settings/backup');
    },

    // 更新备份设置
    updateBackupSettings: async (settings: BackupSettings): Promise<BackupSettings | null> => {
        return put<BackupSettings>('/api/settings/backup', settings);
    },

    // 立即创建备份
    createBackupNow: async (): Promise<{ id: string, filename: string, size: number, createdAt: string } | null> => {
        return post<{ id: string, filename: string, size: number, createdAt: string }>('/api/settings/backup/create', {});
    },

    // 重置所有设置为默认值
    resetToDefaults: async (settingType: 'general' | 'security' | 'all'): Promise<boolean | null> => {
        return post<boolean>('/api/settings/reset', { settingType });
    }
};

export default settingsService; 