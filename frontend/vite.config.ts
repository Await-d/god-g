/*
 * @Author: Await
 * @Date: 2025-03-20 20:43:06
 * @LastEditors: Await
 * @LastEditTime: 2025-03-21 20:05:29
 * @Description: 请填写简介
 */
/// <reference types="vitest" />
import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';
import path from 'path';

// https://vitejs.dev/config/
export default defineConfig({
    plugins: [react()],
    test: {
        environment: 'jsdom',
        setupFiles: ['src/setupTests.ts'],
        globals: true,
    },
    resolve: {
        alias: {
            '@': path.resolve(__dirname, './src'),
        },
    },
    // server: {
    //     port: 3000,
    //     proxy: {
    //         '/api': {
    //             target: 'http://localhost:5101',
    //             changeOrigin: true,
    //         },
    //     },
    // },
    build: {
        outDir: 'dist',
        sourcemap: true,
        rollupOptions: {
            output: {
                manualChunks: {
                    'react-vendor': ['react', 'react-dom'],
                    'antd-vendor': ['antd', '@ant-design/icons'],
                },
            },
        },
    },
    css: {
        preprocessorOptions: {
            less: {
                javascriptEnabled: true,
                modifyVars: {
                    '@primary-color': '#1890ff',
                },
            },
        },
    },
}); 