/*
 * @Author: Await
 * @Date: 2025-03-20 19:03:42
 * @LastEditors: Await
 * @LastEditTime: 2025-04-02 21:01:52
 * @Description: 请填写简介
 */
import React, { useEffect, useState } from 'react';
import { Result, Button } from 'antd';
import { ArrowLeftOutlined, HomeOutlined } from '@ant-design/icons';
import { useNavigate } from 'react-router-dom';
import './NotFound.css';

const NotFound: React.FC = () => {
    const navigate = useNavigate();
    const [stars, setStars] = useState<Array<{ id: number; style: React.CSSProperties }>>([]);
    const [meteorVisible, setMeteorVisible] = useState(false);

    useEffect(() => {
        const starsCount = Math.floor(Math.random() * 20) + 30;
        const newStars = [];

        for (let i = 0; i < starsCount; i++) {
            newStars.push({
                id: i,
                style: {
                    left: `${Math.random() * 100}%`,
                    top: `${Math.random() * 100}%`,
                    animationDelay: `${Math.random() * 3}s`,
                    animationDuration: `${Math.random() * 2 + 2}s`,
                },
            });
        }

        setStars(newStars);

        // 随机触发流星效果
        const meteorInterval = setInterval(() => {
            setMeteorVisible(true);
            setTimeout(() => {
                setMeteorVisible(false);
            }, 4000);
        }, 8000);

        return () => clearInterval(meteorInterval);
    }, []);

    const handleAstronautClick = () => {
        // 点击宇航员时播放动画效果
        const astronaut = document.querySelector('.astronaut') as HTMLElement;
        if (astronaut) {
            astronaut.style.transform = 'scale(1.3) rotate(20deg) translateY(-30px)';
            setTimeout(() => {
                astronaut.style.transform = '';
            }, 1000);
        }
    };

    return (
        <div className="not-found-container">
            <div className="not-found-animation">
                <div className="stars">
                    {stars.map((star) => (
                        <div key={star.id} className="star" style={star.style}></div>
                    ))}
                </div>
                {meteorVisible && (
                    <div
                        className="meteor"
                        style={{
                            left: `${Math.random() * 80}%`,
                            top: `${Math.random() * 30}%`,
                            animationDelay: `${Math.random() * 0.5}s`,
                        }}
                    ></div>
                )}
                <div className="planet"></div>
                <div className="astronaut" onClick={handleAstronautClick}>
                    <div className="astronaut-head">
                        <div className="astronaut-visor"></div>
                    </div>
                    <div className="astronaut-body"></div>
                    <div className="astronaut-arm left"></div>
                    <div className="astronaut-arm right"></div>
                    <div className="astronaut-leg left"></div>
                    <div className="astronaut-leg right"></div>
                </div>
            </div>
            <div className="not-found-content">
                <Result
                    className="not-found-result"
                    status="404"
                    title="404"
                    subTitle="抱歉，您访问的页面不存在"
                    extra={
                        <div className="not-found-buttons">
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
                        迷失在太空？点击宇航员可以获得帮助！
                    </span>
                </div>
            </div>
        </div>
    );
};

export default NotFound; 