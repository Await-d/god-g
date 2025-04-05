/**
 * 这个脚本用于清理Vite/Webpack的缓存，解决模块导入问题
 * 使用方法:
 * 1. 保存这个文件为reset-module-cache.js
 * 2. 在命令行中执行: node reset-module-cache.js
 * 3. 然后重启开发服务器
 */

const fs = require('fs');
const path = require('path');

// 定义要清理的缓存目录
const cacheDirs = [
    // Vite 缓存目录
    path.join(process.cwd(), 'node_modules/.vite'),
    // 其他可能的缓存目录
    path.join(process.cwd(), '.cache'),
    path.join(process.cwd(), 'dist'),
    path.join(process.cwd(), '.temp')
];

// 尝试清理目录
cacheDirs.forEach(dir => {
    try {
        if (fs.existsSync(dir)) {
            console.log(`清理缓存目录: ${dir}`);
            fs.rmSync(dir, {
                recursive: true,
                force: true
            });
            console.log(`成功删除 ${dir}`);
        }
    } catch (error) {
        console.error(`清理 ${dir} 时出错:`, error.message);
    }
});

console.log('\n缓存清理完成。');
console.log('现在请执行以下步骤:');
console.log('1. 停止当前的开发服务器 (如果正在运行)');
console.log('2. 执行 npm install (或 yarn)');
console.log('3. 重启开发服务器 (npm run dev 或 yarn dev)');
console.log('\n如果问题仍然存在，可能需要检查项目的构建配置。');