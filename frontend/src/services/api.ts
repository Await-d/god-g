import axios, { AxiosRequestConfig, AxiosResponse, AxiosError } from 'axios';
import { useUserStore } from '@/store/useUserStore';

// 统一响应接口
export interface ApiResponse<T = any> {
    success: boolean;
    code: number;
    message: string;
    data: T;
    timestamp?: string;
    path?: string;
}

// 分页数据接口
export interface PaginatedData<T> {
    items: T[];
    total: number;
    page: number;
    pageSize: number;
    totalPages: number;
}

// 设置API基础URL
export const setApiBaseUrl = (baseURL: string): void => {
    if (!baseURL) {
        console.warn('尝试设置空的baseURL，已忽略');
        return;
    }

    console.log('设置API基础URL:', baseURL);
    api.defaults.baseURL = baseURL;
};

// 获取全局配置
const getConfig = () => {
    const config = (window as any).GODAPI_CONFIG;
    console.log('获取配置:', config);

    // 如果配置不存在，使用默认值
    if (!config) {
        console.warn('GODAPI_CONFIG未找到，使用默认配置');
        return {
            baseURL: '/api',
            timeout: 10000,
            showApiDebug: true,
            uploadLimit: 50,
            enableEncryption: false,
            defaultPageSize: 10,
            maxCachePage: 5,
            enableAPICache: true,
            apiCacheExpire: 300
        };
    }

    return config;
};

// 等待配置加载完成的函数
const waitForConfig = async (maxRetries = 10, interval = 300): Promise<boolean> => {
    let retries = 0;

    while (retries < maxRetries && !(window as any).GODAPI_CONFIG) {
        console.log(`等待配置加载... (${retries + 1}/${maxRetries})`);
        await new Promise(resolve => setTimeout(resolve, interval));
        retries++;
    }

    return !!(window as any).GODAPI_CONFIG;
};

// 创建axios实例
const createApiInstance = async () => {
    // 先等待配置加载
    await waitForConfig();

    // 获取配置创建实例
    const config = getConfig();
    console.log('创建API实例，使用配置:', config);

    return axios.create({
        baseURL: config.baseURL,
        timeout: config.timeout,
        headers: {
            'Content-Type': 'application/json',
        },
    });
};

// 初始化一个axios实例
const api = axios.create({
    baseURL: '/api', // 默认值，稍后会更新
    timeout: 60000, // 默认60秒超时
});

// 启用全局调试
const setupDebugInterceptors = () => {
    const config = getConfig();
    if (config.showApiDebug) {
        console.log('启用全局API调试');

        axios.interceptors.request.use(request => {
            console.log('全局axios请求:', request);
            return request;
        });

        axios.interceptors.response.use(response => {
            console.log('全局axios响应:', response);
            return response;
        }, error => {
            console.error('全局axios错误:', error);
            return Promise.reject(error);
        });
    }
};

// 在初始化后调用
(async () => {
    try {
        const instance = await createApiInstance();
        // 将创建的实例属性复制到api对象
        Object.assign(api.defaults, instance.defaults);
        console.log('API实例已更新:', api.defaults);

        // 设置调试拦截器
        setupDebugInterceptors();
    } catch (err) {
        console.error('初始化API实例失败:', err);
    }
})();

// 缓存相关
const CACHE_PREFIX = 'godapi_cache_';

interface CacheItem<T> {
    data: T;
    expire: number;
}

/**
 * 生成缓存键
 */
const generateCacheKey = (url: string, params?: Record<string, any>): string => {
    if (!params) return url;
    return `${url}:${JSON.stringify(params)}`;
};

/**
 * 设置缓存
 */
const setCache = <T>(key: string, data: T): void => {
    if (!getConfig().enableAPICache) return;

    const cacheKey = CACHE_PREFIX + key;
    const expire = Date.now() + getConfig().apiCacheExpire * 1000;
    const cacheItem: CacheItem<T> = { data, expire };

    localStorage.setItem(cacheKey, JSON.stringify(cacheItem));
};

/**
 * 获取缓存
 */
const getCache = <T>(key: string): T | null => {
    if (!getConfig().enableAPICache) return null;

    const cacheKey = CACHE_PREFIX + key;
    const cacheItemStr = localStorage.getItem(cacheKey);

    if (!cacheItemStr) return null;

    try {
        const cacheItem: CacheItem<T> = JSON.parse(cacheItemStr);

        // 检查是否过期
        if (Date.now() > cacheItem.expire) {
            localStorage.removeItem(cacheKey);
            return null;
        }

        return cacheItem.data;
    } catch (e) {
        localStorage.removeItem(cacheKey);
        return null;
    }
};

/**
 * 删除缓存
 */
const removeCache = (key: string): void => {
    const cacheKey = CACHE_PREFIX + key;
    localStorage.removeItem(cacheKey);
};

/**
 * 清除所有缓存
 */
export const clearAllCache = (): void => {
    const keys = Object.keys(localStorage);

    for (const key of keys) {
        if (key.startsWith(CACHE_PREFIX)) {
            localStorage.removeItem(key);
        }
    }
};

// 清理过期缓存
const cleanExpiredCache = (): void => {
    if (!getConfig().enableAPICache) return;

    const keys = Object.keys(localStorage);
    const now = Date.now();

    for (const key of keys) {
        if (key.startsWith(CACHE_PREFIX)) {
            try {
                const cacheItemStr = localStorage.getItem(key);
                if (!cacheItemStr) continue;

                const cacheItem: CacheItem<unknown> = JSON.parse(cacheItemStr);
                if (now > cacheItem.expire) {
                    localStorage.removeItem(key);
                }
            } catch (e) {
                localStorage.removeItem(key);
            }
        }
    }
};

// 定期清理过期缓存
setInterval(cleanExpiredCache, 60 * 60 * 1000); // 每小时清理一次

// 请求拦截器
api.interceptors.request.use(
    (config) => {
        // 获取token
        const { token } = useUserStore.getState();
        if (token) {
            config.headers['Authorization'] = `Bearer ${token}`;
        }

        // 仅在开发环境或开启API调试时显示调试信息
        if (getConfig().showApiDebug) {
            console.log('API请求:', {
                url: config.url,
                method: config.method,
                data: config.data,
                params: config.params
            });
        }

        return config;
    },
    (error) => {
        console.error('请求拦截错误:', error);
        return Promise.reject(error);
    }
);

// 处理响应数据的函数
const handleResponseData = (response: AxiosResponse): any => {
    // 仅在开发环境或开启API调试时显示调试信息
    if (getConfig().showApiDebug) {
        console.log('API响应:', response.data);
    }

    // 确保response.data存在
    if (!response.data) {
        console.error('响应数据为空');
        return Promise.reject(new Error('响应数据为空'));
    }

    const data = response.data;

    // 适配不同格式的API响应
    // 有些API可能直接返回数据而不是包装在success/code结构中
    if (data.hasOwnProperty('success') && data.hasOwnProperty('code')) {
        // 标准格式响应
        if (!data.success || (data.code !== 0 && data.code !== 200)) {
            const error = new Error(data.message || '请求失败') as any;
            error.code = data.code;
            error.data = data.data;
            if (getConfig().showApiDebug) {
                console.error('API请求失败:', error);
            }
            return Promise.reject(error);
        }
        return data;
    } else {
        // 非标准格式，直接返回
        return { success: true, code: 200, data: data, message: 'OK' };
    }
};

// 响应拦截器
api.interceptors.response.use(handleResponseData, (error: AxiosError) => {
    let message = '网络错误';

    if (error.response) {
        const status = error.response.status;

        // 处理常见HTTP状态码
        switch (status) {
            case 400:
                message = '请求错误';

                // 保留原始错误响应，让业务代码处理验证错误
                if (error.response.data) {
                    const customError = new Error(message) as any;
                    customError.response = error.response;
                    return Promise.reject(customError);
                }
                break;
            case 401:
                message = '未授权，请重新登录';
                // 登录状态失效，清除用户状态
                useUserStore.getState().logout();
                break;
            case 403:
                message = '拒绝访问';
                break;
            case 404:
                message = '请求地址不存在';
                break;
            case 500:
                message = '服务器错误';
                break;
            default:
                message = `请求失败(${status})`;
        }
    } else if (error.message && error.message.includes('timeout')) {
        message = '请求超时';
    }

    // 显示错误信息
    console.error(message, error);

    // 确保错误对象中包含response属性
    const enhancedError = new Error(message) as any;
    if (error.response) {
        enhancedError.response = error.response;
    }

    return Promise.reject(enhancedError);
});

// 定义请求超时常量
export const REQUEST_TIMEOUTS = {
    DEFAULT: 60000, // 60秒
    UPLOAD: 300000, // 5分钟
    DOWNLOAD: 300000, // 5分钟
    LONG_RUNNING: 600000 // 10分钟
};

/**
 * GET请求
 */
export const get = <T>(
    url: string,
    params?: Record<string, any>,
    config?: AxiosRequestConfig
): Promise<T> => {
    return api.get(url, { params, ...config })
        .then((res) => (res as unknown as ApiResponse<T>).data);
};

/**
 * POST请求
 */
export const post = <T>(
    url: string,
    data?: Record<string, any>,
    config?: AxiosRequestConfig
): Promise<T> => {
    return api.post(url, data, config)
        .then((res) => (res as unknown as ApiResponse<T>).data);
};

/**
 * PUT请求
 */
export const put = <T>(
    url: string,
    data?: Record<string, any>,
    config?: AxiosRequestConfig
): Promise<T> => {
    return api.put(url, data, config)
        .then((res) => (res as unknown as ApiResponse<T>).data);
};

/**
 * DELETE请求
 */
export const del = <T>(
    url: string,
    params?: Record<string, any>,
    config?: AxiosRequestConfig
): Promise<T> => {
    return api.delete(url, { params, ...config })
        .then((res) => (res as unknown as ApiResponse<T>).data);
};

/**
 * PATCH请求
 */
export const patch = <T>(
    url: string,
    data?: Record<string, any>,
    config?: AxiosRequestConfig
): Promise<T> => {
    return api.patch(url, data, config)
        .then((res) => (res as unknown as ApiResponse<T>).data);
};

/**
 * 带缓存的GET请求
 */
export const getWithCache = async <T>(
    url: string,
    params?: Record<string, any>,
    useCache = true,
    forceUpdate = false,
    config?: AxiosRequestConfig
): Promise<T | null> => {
    // 生成缓存键
    const cacheKey = generateCacheKey(url, params);

    // 如果使用缓存且不强制更新，先查找缓存
    if (useCache && !forceUpdate) {
        const cachedData = getCache<ApiResponse<T>>(cacheKey);
        if (cachedData) {
            return Promise.resolve(cachedData.data);
        }
    }

    // 没有缓存或需要强制更新，发起请求
    try {
        const response = await api.get(url, { params, ...config });
        const apiResponse = response as unknown as ApiResponse<T>;

        // 如果使用缓存，将结果缓存起来
        if (useCache) {
            setCache<ApiResponse<T>>(cacheKey, apiResponse);
        }

        return apiResponse.data;
    } catch (error) {
        return null;
    }
};

/**
 * 清除特定请求的缓存
 */
export const clearRequestCache = (url: string, params?: Record<string, any>): void => {
    const cacheKey = generateCacheKey(url, params);
    removeCache(cacheKey);
};

/**
 * 带缓存管理的POST请求
 */
export const postWithCacheManager = async <T>(
    url: string,
    data?: Record<string, any>,
    clearCacheUrl?: string,
    config?: AxiosRequestConfig
): Promise<T | null> => {
    try {
        const response = await api.post(url, data, config);
        const apiResponse = response as unknown as ApiResponse<T>;

        // 如果指定了需要清除缓存的URL，则清除该URL的所有缓存
        if (clearCacheUrl) {
            const cacheKey = generateCacheKey(clearCacheUrl);
            removeCache(cacheKey);
        }

        return apiResponse.data;
    } catch (error) {
        return null;
    }
};

/**
 * 带缓存管理的PUT请求
 */
export const putWithCacheManager = async <T>(
    url: string,
    data?: Record<string, any>,
    clearCacheUrl?: string,
    config?: AxiosRequestConfig
): Promise<T | null> => {
    try {
        const response = await api.put(url, data, config);
        const apiResponse = response as unknown as ApiResponse<T>;

        if (clearCacheUrl) {
            const cacheKey = generateCacheKey(clearCacheUrl);
            removeCache(cacheKey);
        }

        return apiResponse.data;
    } catch (error) {
        return null;
    }
};

/**
 * 带缓存管理的DELETE请求
 */
export const delWithCacheManager = async <T>(
    url: string,
    params?: Record<string, any>,
    clearCacheUrl?: string,
    config?: AxiosRequestConfig
): Promise<T | null> => {
    try {
        const response = await api.delete(url, { params, ...config });
        const apiResponse = response as unknown as ApiResponse<T>;

        if (clearCacheUrl) {
            const cacheKey = generateCacheKey(clearCacheUrl);
            removeCache(cacheKey);
        }

        return apiResponse.data;
    } catch (error) {
        return null;
    }
};

export default api; 