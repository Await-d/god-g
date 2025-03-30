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

// 获取全局配置
const getConfig = () => {
    return (window as any).GODAPI_CONFIG || {
        baseURL: '/api/v1',
        timeout: 10000,
    };
};

// 创建axios实例
const api = axios.create({
    baseURL: getConfig().baseURL,
    timeout: getConfig().timeout,
    headers: {
        'Content-Type': 'application/json',
    },
});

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

        // 调试信息
        if (getConfig().showApiDebug) {
            console.log('API请求:', config);
        }

        return config;
    },
    (error) => {
        return Promise.reject(error);
    }
);

// 处理响应数据的函数
const handleResponseData = (response: AxiosResponse): any => {
    const data = response.data as ApiResponse;

    // 调试信息
    if (getConfig().showApiDebug) {
        console.log('API响应:', data);
    }

    // 判断服务端返回状态
    if (!data.success || data.code !== 0) {
        const error = new Error(data.message || '请求失败') as any;
        error.code = data.code;
        error.data = data.data;
        return Promise.reject(error);
    }

    return data;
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

    return Promise.reject(error);
});

/**
 * GET请求
 */
export const get = <T>(
    url: string,
    params?: Record<string, any>,
    config?: AxiosRequestConfig
): Promise<T | null> => {
    return api.get(url, { params, ...config })
        .then((res) => (res as unknown as ApiResponse<T>).data)
        .catch(() => null);
};

/**
 * POST请求
 */
export const post = <T>(
    url: string,
    data?: Record<string, any>,
    config?: AxiosRequestConfig
): Promise<T | null> => {
    return api.post(url, data, config)
        .then((res) => (res as unknown as ApiResponse<T>).data)
        .catch(() => null);
};

/**
 * PUT请求
 */
export const put = <T>(
    url: string,
    data?: Record<string, any>,
    config?: AxiosRequestConfig
): Promise<T | null> => {
    return api.put(url, data, config)
        .then((res) => (res as unknown as ApiResponse<T>).data)
        .catch(() => null);
};

/**
 * DELETE请求
 */
export const del = <T>(
    url: string,
    params?: Record<string, any>,
    config?: AxiosRequestConfig
): Promise<T | null> => {
    return api.delete(url, { params, ...config })
        .then((res) => (res as unknown as ApiResponse<T>).data)
        .catch(() => null);
};

/**
 * PATCH请求
 */
export const patch = <T>(
    url: string,
    data?: Record<string, any>,
    config?: AxiosRequestConfig
): Promise<T | null> => {
    return api.patch(url, data, config)
        .then((res) => (res as unknown as ApiResponse<T>).data)
        .catch(() => null);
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