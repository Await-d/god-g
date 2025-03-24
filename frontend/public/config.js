/*
 * @Author: Await
 * @Date: 2025-03-21 20:25:24
 * @LastEditors: Await
 * @LastEditTime: 2025-03-24 19:58:13
 * @Description: 请填写简介
 */
/**
 * GodApi前端配置文件
 * 打包后可直接修改此文件，无需重新构建应用
 */
window.GODAPI_CONFIG = {
    // API基础路径
    baseURL: 'http://localhost:8080/api/v1',

    // 请求超时时间(毫秒)
    timeout: 10000,

    // 上传文件大小限制(MB)
    uploadLimit: 50,

    // 是否显示接口调试信息
    showApiDebug: false,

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