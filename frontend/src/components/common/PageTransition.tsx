import React, { useRef } from 'react';
import { useLocation } from 'react-router-dom';
import { CSSTransition, SwitchTransition } from 'react-transition-group';
import '@/styles/components/page-transitions.css';

interface PageTransitionProps {
    children: React.ReactNode;
    classNames?: string;
    timeout?: number;
}

/**
 * 页面过渡动画组件
 * 使用React Router v6和React Transition Group实现路由切换动画
 */
const PageTransition: React.FC<PageTransitionProps> = ({
    children,
    classNames = 'fade',
    timeout = 300
}) => {
    const location = useLocation();
    const nodeRef = useRef(null);

    return (
        <SwitchTransition mode="out-in">
            <CSSTransition
                key={location.pathname}
                timeout={timeout}
                classNames={classNames}
                unmountOnExit
                nodeRef={nodeRef}
            >
                <div className="page-container" ref={nodeRef}>
                    {children}
                </div>
            </CSSTransition>
        </SwitchTransition>
    );
};

export default PageTransition; 