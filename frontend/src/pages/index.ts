/*
 * @Author: Await
 * @Date: 2025-04-04 11:41:46
 * @LastEditors: Await
 * @LastEditTime: 2025-04-04 12:12:39
 * @Description: 请填写简介
 */
// Auth pages
export { default as Login } from './auth/Login';
export { default as Register } from './auth/Register';
export { default as OAuthCallback } from './auth/OAuthCallback';

// Error pages
export { default as NotFound } from './errors/NotFound';
export { default as Forbidden } from './errors/Forbidden';
export { default as Error403 } from './errors/403';

// Home pages
export { default as Home } from './home/Home';
export { default as FreeApiShowcase } from './home/FreeApiShowcase';
export { default as ApiDetail } from './home/ApiDetail';

// Admin pages
export { default as Dashboard } from './admin/Dashboard';
export { default as UserManagement } from './admin/UserManagement';
export { default as ContentManagement } from './admin/ContentManagement';
export { default as RouteManagement } from './admin/RouteManagement';
export { default as MediaManagement } from './admin/MediaManagement';
export { default as AccessControl } from './admin/AccessControl';
export { default as Settings } from './admin/Settings';
export { default as Analytics } from './admin/Analytics';
export { default as UserProfile } from './admin/UserProfile';

// Already existing subdirectories
export { default as UsageMonitorPage } from './monitor/UsageMonitorPage';
export { default as TestRoutePage } from './route/TestRoutePage';
export * from './MediaCategory';
