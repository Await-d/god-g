/*
 * @Author: Await
 * @Date: 2025-04-04 22:04:09
 * @LastEditors: Await
 * @LastEditTime: 2025-04-05 11:13:32
 * @Description: 请填写简介
 */
import React from 'react';
import { Card, Typography, Divider, Alert } from 'antd';
import ThirdPartyAuthConfig from '../../components/config/ThirdPartyAuthConfig';

const { Text } = Typography;

const ThirdPartyAuthPage: React.FC = () => {
    return (
        <div className="third-party-auth-page">
            <Alert
                message="配置说明"
                description="请在下方配置第三方认证提供商的客户端ID和回调URL。添加后，用户可以使用这些第三方账号登录系统。"
                type="info"
                showIcon
                style={{ marginBottom: 16 }}
            />

            <Divider />

            <ThirdPartyAuthConfig />
        </div>
    );
};

export default ThirdPartyAuthPage; 