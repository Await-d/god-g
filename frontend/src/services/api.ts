import axios, { AxiosRequestConfig } from 'axios';

// 创建axios实例
const api = axios.create({
    baseURL: '/api',
    timeout: 10000,
    headers: {
        'Content-Type': 'application/json',
    },
});

// 请求拦截器
api.interceptors.request.use(
    (config) => {
        // 获取存储的token
        const token = localStorage.getItem('token');
        if (token) {
            config.headers.Authorization = `Bearer ${token}`;
        }
        return config;
    },
    (error) => {
        return Promise.reject(error);
    }
);

// 响应拦截器
api.interceptors.response.use(
    (response) => {
        return response.data;
    },
    (error) => {
        if (error.response) {
            const { status } = error.response;

            // 处理401未授权错误
            if (status === 401) {
                localStorage.removeItem('token');
                window.location.href = '/login';
            }

            // 处理403权限错误
            if (status === 403) {
                console.error('没有权限执行此操作');
            }

            // 处理500服务器错误
            if (status >= 500) {
                console.error('服务器错误，请稍后再试');
            }
        }

        return Promise.reject(error);
    }
);

export default api; 