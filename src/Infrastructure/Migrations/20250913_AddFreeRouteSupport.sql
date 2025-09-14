-- ================================================================
-- Migration: Add Free Route Support
-- Date: 2025-09-13
-- Description: 添加免费路由功能支持，包括配额管理和使用记录表
-- ================================================================

-- 1. 为CustomRoute表添加IsFreeRoute字段
ALTER TABLE CustomRoutes ADD COLUMN IsFreeRoute INTEGER NOT NULL DEFAULT 0;

-- 2. 创建FreeRouteQuotas表
CREATE TABLE IF NOT EXISTS FreeRouteQuotas (
    Id TEXT NOT NULL PRIMARY KEY,
    RouteId TEXT NOT NULL,
    DailyLimit INTEGER NOT NULL DEFAULT 1000,
    WeeklyLimit INTEGER NOT NULL DEFAULT 7000,
    MonthlyLimit INTEGER NOT NULL DEFAULT 30000,
    IpDailyLimit INTEGER NOT NULL DEFAULT 100,
    RequireAuth INTEGER NOT NULL DEFAULT 0,
    IsActive INTEGER NOT NULL DEFAULT 1,
    CreatedAt TEXT NOT NULL,
    UpdatedAt TEXT NOT NULL,
    CreatedBy TEXT,
    UpdatedBy TEXT,
    IsDeleted INTEGER NOT NULL DEFAULT 0,
    DeletedAt TEXT,
    DeletedBy TEXT,
    FOREIGN KEY (RouteId) REFERENCES CustomRoutes(Id) ON DELETE CASCADE
);

-- 3. 创建FreeRouteUsages表
CREATE TABLE IF NOT EXISTS FreeRouteUsages (
    Id TEXT NOT NULL PRIMARY KEY,
    RouteId TEXT NOT NULL,
    IpAddress TEXT NOT NULL,
    UserId TEXT,
    AccessTime TEXT NOT NULL,
    RequestPath TEXT NOT NULL,
    RequestMethod TEXT NOT NULL,
    ResponseStatusCode INTEGER NOT NULL,
    ResponseTime INTEGER NOT NULL,
    UserAgent TEXT,
    RequestId TEXT,
    SessionId TEXT,
    Referer TEXT,
    CreatedAt TEXT NOT NULL,
    UpdatedAt TEXT NOT NULL,
    CreatedBy TEXT,
    UpdatedBy TEXT,
    IsDeleted INTEGER NOT NULL DEFAULT 0,
    DeletedAt TEXT,
    DeletedBy TEXT,
    FOREIGN KEY (RouteId) REFERENCES CustomRoutes(Id) ON DELETE CASCADE,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE SET NULL
);

-- 4. 创建索引以优化查询性能

-- FreeRouteQuotas表索引
CREATE INDEX IF NOT EXISTS IX_FreeRouteQuotas_RouteId ON FreeRouteQuotas(RouteId);
CREATE INDEX IF NOT EXISTS IX_FreeRouteQuotas_IsActive ON FreeRouteQuotas(IsActive);
CREATE INDEX IF NOT EXISTS IX_FreeRouteQuotas_IsDeleted ON FreeRouteQuotas(IsDeleted);

-- FreeRouteUsages表索引
CREATE INDEX IF NOT EXISTS IX_FreeRouteUsages_RouteId ON FreeRouteUsages(RouteId);
CREATE INDEX IF NOT EXISTS IX_FreeRouteUsages_IpAddress ON FreeRouteUsages(IpAddress);
CREATE INDEX IF NOT EXISTS IX_FreeRouteUsages_UserId ON FreeRouteUsages(UserId);
CREATE INDEX IF NOT EXISTS IX_FreeRouteUsages_AccessTime ON FreeRouteUsages(AccessTime);
CREATE INDEX IF NOT EXISTS IX_FreeRouteUsages_RouteId_IpAddress_AccessTime ON FreeRouteUsages(RouteId, IpAddress, AccessTime);
CREATE INDEX IF NOT EXISTS IX_FreeRouteUsages_ResponseStatusCode ON FreeRouteUsages(ResponseStatusCode);
CREATE INDEX IF NOT EXISTS IX_FreeRouteUsages_IsDeleted ON FreeRouteUsages(IsDeleted);

-- CustomRoutes表新字段索引
CREATE INDEX IF NOT EXISTS IX_CustomRoutes_IsFreeRoute ON CustomRoutes(IsFreeRoute);

-- 5. 插入一些示例数据（可选，仅用于测试）
-- 这里可以添加一些初始的免费路由配额配置

-- 迁移完成
-- ================================================================