/*
 * @Author: Await
 * @Date: 2025-04-02 20:28:35
 * @LastEditors: Await
 * @LastEditTime: 2025-04-02 20:37:37
 * @Description: 请填写简介
 */
import React from 'react';
import { Button, Result } from 'antd';
import { useNavigate } from 'react-router-dom';
import './403.css';

const Forbidden: React.FC = () => {
    const navigate = useNavigate();

    return (
        <div className="forbidden-container">
            <Result
                status="403"
                title="访问被拒绝"
                subTitle="抱歉，您没有权限访问此页面"
                className="forbidden-result"
                extra={
                    <div className="forbidden-buttons">
                        <Button
                            type="primary"
                            size="large"
                            onClick={() => navigate('/')}
                            className="home-button"
                        >
                            返回首页
                        </Button>
                        <Button
                            size="large"
                            onClick={() => navigate(-1)}
                            className="back-button"
                        >
                            返回上一页
                        </Button>
                    </div>
                }
            />
            <div className="forbidden-animation">
                <div className="lock-icon">
                    <div className="lock-body"></div>
                    <div className="lock-hook"></div>
                </div>
            </div>
        </div>
    );
};

export default Forbidden; 