/*
 * @Author: Await
 * @Date: 2025-04-02 20:46:28
 * @LastEditors: Await
 * @LastEditTime: 2025-04-02 21:04:44
 * @Description: 请填写简介
 */
import React, { useEffect, useState } from 'react';
import { Result, Button } from 'antd';
import { ArrowLeftOutlined, HomeOutlined } from '@ant-design/icons';
import { useNavigate } from 'react-router-dom';
import './Forbidden.css';

const Forbidden: React.FC = () => {
    const navigate = useNavigate();
    const [warning, setWarning] = useState<Array<{ id: number; style: React.CSSProperties }>>([]);
    const [lockShake, setLockShake] = useState(false);

    useEffect(() => {
        // 创建警告标志
        const warningCount = Math.floor(Math.random() * 5) + 5;
        const newWarning = [];

        for (let i = 0; i < warningCount; i++) {
            newWarning.push({
                id: i,
                style: {
                    left: `${Math.random() * 80 + 10}%`,
                    top: `${Math.random() * 80 + 10}%`,
                    transform: `rotate(${Math.random() * 20 - 10}deg)`,
                    opacity: Math.random() * 0.4 + 0.6,
                    animationDelay: `${Math.random() * 2}s`,
                },
            });
        }

        setWarning(newWarning);

        // 定时触发锁抖动效果
        const shakeInterval = setInterval(() => {
            setLockShake(true);
            setTimeout(() => {
                setLockShake(false);
            }, 500);
        }, 5000);

        return () => clearInterval(shakeInterval);
    }, []);

    const handleLockClick = () => {
        // 点击锁时触发抖动效果
        setLockShake(true);
        setTimeout(() => {
            setLockShake(false);
        }, 500);
    };

    return (
        <div className="forbidden-container">
            <div className="forbidden-animation">
                {warning.map((item) => (
                    <div key={item.id} className="warning-sign" style={item.style}></div>
                ))}
                <div className={`lock ${lockShake ? 'shake' : ''}`} onClick={handleLockClick}>
                    <div className="lock-body"></div>
                    <div className="lock-shackle"></div>
                </div>
                <div className="barrier-tape left"></div>
                <div className="barrier-tape right"></div>
            </div>
            <div className="forbidden-content">
                <Result
                    className="forbidden-result"
                    status="403"
                    title="403"
                    subTitle="抱歉，您没有权限访问此页面"
                    extra={
                        <div className="forbidden-buttons">
                            <Button
                                type="primary"
                                icon={<HomeOutlined />}
                                className="home-button"
                                onClick={() => navigate('/')}
                            >
                                返回门户页
                            </Button>
                            <Button
                                icon={<ArrowLeftOutlined />}
                                className="back-button"
                                onClick={() => navigate(-1)}
                            >
                                返回上页
                            </Button>
                        </div>
                    }
                />
                <div style={{ textAlign: 'center', marginTop: 20, color: 'rgba(0,0,0,0.45)' }}>
                    <span style={{ fontSize: 14 }}>
                        需要授权？请联系系统管理员
                    </span>
                </div>
            </div>
        </div>
    );
};

export default Forbidden; 