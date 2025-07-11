#!/usr/bin/env node

// 用于修复TypeScript未使用导入的脚本
const fs = require('fs');
const path = require('path');

// 需要修复的文件和对应的未使用导入
const filesToFix = {
  'src/components/config/ThirdPartyAuthConfig.tsx': ['Tabs'],
  'src/pages/admin/Analytics.tsx': ['LineChartOutlined', 'UserOutlined'],
  'src/pages/admin/ContentManagement.tsx': ['DatePicker', 'Spin', 'SearchOutlined'],
  'src/pages/admin/Dashboard.tsx': ['CloudOutlined', 'ClockCircleOutlined'],
  'src/pages/admin/MediaManagement.tsx': ['useState'],
  'src/pages/admin/RouteManagement.tsx': ['Spin'],
  'src/pages/admin/UserManagement.tsx': ['Switch'],
  'src/pages/admin/UserProfile.tsx': ['useState', 'Space'],
  'src/pages/auth/Login.tsx': [],
  'src/pages/config/ApiSettingsPage.tsx': ['Tooltip', 'Tag', 'QuestionCircleOutlined'],
  'src/pages/config/ConfigLayout.tsx': ['Space'],
  'src/pages/config/NotificationSettingsPage.tsx': ['Switch', 'Option'],
  'src/pages/config/SecuritySettingsPage.tsx': ['Tooltip', 'List', 'SafetyOutlined'],
  'src/pages/config/StorageManagementPage.tsx': ['Tooltip'],
  'src/pages/config/SystemSettingsPage.tsx': ['Tooltip', 'InfoCircleOutlined'],
  'src/pages/config/ThirdPartyAuthPage.tsx': ['Card', 'Text'],
  'src/pages/config/UserManagementPage.tsx': ['SearchOutlined', 'UserCreateParams', 'UserUpdateParams'],
  'src/pages/home/FreeApiShowcase.tsx': ['Row', 'Col', 'Space', 'Text'],
  'src/pages/home/Home.tsx': ['Avatar', 'SettingOutlined', 'Text'],
  'src/pages/route/components/MediaFileSelector.tsx': ['Select'],
  'src/pages/route/components/RouteFormModal.tsx': ['Space', 'RouteParameter', 'MediaFileSelector'],
  'src/services/analyticsService.ts': ['ApiResponse'],
  'src/services/mediaService.ts': ['patch', 'ApiResponse']
};

function removeUnusedImports(filePath, unusedImports) {
  const fullPath = path.join(process.cwd(), 'frontend', filePath);
  
  if (!fs.existsSync(fullPath)) {
    console.log(`File not found: ${fullPath}`);
    return;
  }
  
  let content = fs.readFileSync(fullPath, 'utf8');
  
  unusedImports.forEach(importName => {
    // Remove from import statements
    content = content.replace(new RegExp(`,\\s*${importName}`, 'g'), '');
    content = content.replace(new RegExp(`${importName}\\s*,`, 'g'), '');
    content = content.replace(new RegExp(`{\\s*${importName}\\s*}`, 'g'), '{}');
    content = content.replace(new RegExp(`import\\s+${importName}\\s+from`, 'g'), 'import {} from');
  });
  
  // Clean up empty import statements
  content = content.replace(/import\s*{\s*}\s*from\s*[^;]+;?\n?/g, '');
  content = content.replace(/,\s*}/g, ' }');
  content = content.replace(/{\s*,/g, '{');
  
  fs.writeFileSync(fullPath, content);
  console.log(`Fixed ${filePath} - removed: ${unusedImports.join(', ')}`);
}

// Process all files
Object.entries(filesToFix).forEach(([filePath, unusedImports]) => {
  if (unusedImports.length > 0) {
    removeUnusedImports(filePath, unusedImports);
  }
});

console.log('Import cleanup completed!');