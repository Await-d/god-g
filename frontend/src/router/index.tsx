import React from 'react';
import { BrowserRouter as Router } from 'react-router-dom';
import { ConfigProvider } from 'antd';
import zhCN from 'antd/lib/locale/zh_CN';
import App from '@/App';
import { AuthProvider } from '@/contexts/AuthContext';

const AppRouter: React.FC = () => {
    return (
        <ConfigProvider locale={zhCN}>
            <Router>
                <AuthProvider>
                    <App />
                </AuthProvider>
            </Router>
        </ConfigProvider>
    );
};

export default AppRouter; 