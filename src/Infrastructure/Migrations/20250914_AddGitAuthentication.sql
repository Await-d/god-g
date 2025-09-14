-- Git认证功能数据库迁移脚本
-- 创建时间: 2025-09-14
-- 描述: 添加Git认证功能的数据库表结构

-- 创建Git凭据表
CREATE TABLE GitCredentials (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    UserId UNIQUEIDENTIFIER NOT NULL,
    RepositoryUrl NVARCHAR(500) NULL,
    AuthType NVARCHAR(50) NOT NULL,
    EncryptedCredentialData NVARCHAR(4000) NOT NULL, -- 加密存储的凭据数据
    Description NVARCHAR(200) NOT NULL,
    ExpiresAt DATETIME2 NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    LastUsedAt DATETIME2 NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL,
    UsageCount INT NOT NULL DEFAULT 0,
    Scope NVARCHAR(1000) NULL,

    -- 外键约束
    CONSTRAINT FK_GitCredentials_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,

    -- 检查约束
    CONSTRAINT CK_GitCredentials_AuthType CHECK (AuthType IN ('PersonalAccessToken', 'SshKey', 'GitHubApp')),
    CONSTRAINT CK_GitCredentials_UsageCount CHECK (UsageCount >= 0)
);

-- 创建Git认证配置表
CREATE TABLE GitAuthConfigurations (
    Id UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    UserId UNIQUEIDENTIFIER NOT NULL,
    PrimaryAuthType NVARCHAR(50) NOT NULL,
    FallbackAuthTypesJson NVARCHAR(1000) NOT NULL DEFAULT '[]',
    EnableAutoFallback BIT NOT NULL DEFAULT 1,
    MaxRetryAttempts INT NOT NULL DEFAULT 3,
    RetryIntervalSeconds INT NOT NULL DEFAULT 2,
    DefaultRepositoryPattern NVARCHAR(500) NULL,
    EnableCredentialCaching BIT NOT NULL DEFAULT 1,
    CredentialCacheExpiryMinutes INT NOT NULL DEFAULT 30,
    IsActive BIT NOT NULL DEFAULT 1,
    Description NVARCHAR(200) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL,
    LastUsedAt DATETIME2 NULL,
    AdvancedOptionsJson NVARCHAR(2000) NULL,

    -- 外键约束
    CONSTRAINT FK_GitAuthConfigurations_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,

    -- 检查约束
    CONSTRAINT CK_GitAuthConfigurations_PrimaryAuthType CHECK (PrimaryAuthType IN ('PersonalAccessToken', 'SshKey', 'GitHubApp')),
    CONSTRAINT CK_GitAuthConfigurations_MaxRetryAttempts CHECK (MaxRetryAttempts >= 0 AND MaxRetryAttempts <= 10),
    CONSTRAINT CK_GitAuthConfigurations_RetryIntervalSeconds CHECK (RetryIntervalSeconds >= 0 AND RetryIntervalSeconds <= 300),
    CONSTRAINT CK_GitAuthConfigurations_CredentialCacheExpiryMinutes CHECK (CredentialCacheExpiryMinutes > 0 AND CredentialCacheExpiryMinutes <= 1440)
);

-- 创建索引
-- GitCredentials表索引
CREATE INDEX IX_GitCredentials_UserId ON GitCredentials(UserId);
CREATE INDEX IX_GitCredentials_UserId_AuthType ON GitCredentials(UserId, AuthType);
CREATE INDEX IX_GitCredentials_UserId_RepositoryUrl ON GitCredentials(UserId, RepositoryUrl);
CREATE INDEX IX_GitCredentials_IsActive ON GitCredentials(IsActive);
CREATE INDEX IX_GitCredentials_ExpiresAt ON GitCredentials(ExpiresAt) WHERE ExpiresAt IS NOT NULL;
CREATE INDEX IX_GitCredentials_LastUsedAt ON GitCredentials(LastUsedAt);
CREATE INDEX IX_GitCredentials_CreatedAt ON GitCredentials(CreatedAt);
CREATE INDEX IX_GitCredentials_UserId_IsActive_AuthType ON GitCredentials(UserId, IsActive, AuthType);

-- GitAuthConfigurations表索引
CREATE INDEX IX_GitAuthConfigurations_UserId ON GitAuthConfigurations(UserId);
CREATE INDEX IX_GitAuthConfigurations_UserId_IsActive ON GitAuthConfigurations(UserId, IsActive);
CREATE INDEX IX_GitAuthConfigurations_PrimaryAuthType ON GitAuthConfigurations(PrimaryAuthType);
CREATE INDEX IX_GitAuthConfigurations_LastUsedAt ON GitAuthConfigurations(LastUsedAt);

-- 创建唯一约束：每个用户只能有一个活跃的Git认证配置
CREATE UNIQUE INDEX UX_GitAuthConfigurations_UserId_Active
ON GitAuthConfigurations(UserId, IsActive)
WHERE IsActive = 1;

-- 插入示例数据（可选）
-- INSERT INTO GitAuthConfigurations (UserId, PrimaryAuthType, Description)
-- SELECT Id, 'PersonalAccessToken', '默认PAT配置'
-- FROM Users
-- WHERE Id IN (SELECT TOP 1 Id FROM Users WHERE Username = 'admin');

PRINT 'Git认证功能数据库表创建完成';