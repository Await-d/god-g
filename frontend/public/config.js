/*
 * @Author: Await
 * @Date: 2025-03-21 20:25:24
 * @LastEditors: Await
 * @LastEditTime: 2025-04-04 10:20:54
 * @Description: 请填写简介
 */
/**
 * GodApi前端配置文件
 * 打包后可直接修改此文件，无需重新构建应用
 */
console.log('正在加载config.js文件...');

window.GODAPI_CONFIG = {
    // API基础路径 - 直接使用后端地址，配合后端CORS
    baseURL: 'http://localhost:5101/api',

    // 开启API调试
    showApiDebug: true,

    // 请求超时时间(毫秒)
    timeout: 10000,

    // 上传文件大小限制(MB)
    uploadLimit: 50,

    // 是否启用请求加密
    enableEncryption: false,

    // 默认分页大小
    defaultPageSize: 10,

    // 最大缓存页数
    maxCachePage: 5,

    // 是否使用本地存储缓存接口数据
    enableAPICache: true,

    // 接口数据缓存过期时间(秒)
    apiCacheExpire: 300
};

console.log('config.js加载完成，GODAPI_CONFIG已设置:', window.GODAPI_CONFIG);