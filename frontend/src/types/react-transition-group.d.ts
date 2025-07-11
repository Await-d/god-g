declare module 'react-transition-group' {
    import React from 'react';

    // CSSTransition
    export interface CSSTransitionProps {
        in?: boolean;
        mountOnEnter?: boolean;
        unmountOnExit?: boolean;
        appear?: boolean;
        enter?: boolean;
        exit?: boolean;
        timeout: number | { enter?: number; exit?: number; appear?: number };
        classNames: string | {
            appear?: string;
            appearActive?: string;
            appearDone?: string;
            enter?: string;
            enterActive?: string;
            enterDone?: string;
            exit?: string;
            exitActive?: string;
            exitDone?: string;
        };
        children: React.ReactNode | ((state: string) => React.ReactNode);
        nodeRef?: React.RefObject<any>;
        addEndListener?: (node: HTMLElement, done: () => void) => void;
        onEnter?: (node: HTMLElement, isAppearing: boolean) => void;
        onEntering?: (node: HTMLElement, isAppearing: boolean) => void;
        onEntered?: (node: HTMLElement, isAppearing: boolean) => void;
        onExit?: (node: HTMLElement) => void;
        onExiting?: (node: HTMLElement) => void;
        onExited?: (node: HTMLElement) => void;
    }

    // SwitchTransition
    export interface SwitchTransitionProps {
        mode?: 'out-in' | 'in-out';
        children: React.ReactElement;
    }

    // TransitionGroup
    export interface TransitionGroupProps {
        component?: React.ElementType | null;
        className?: string;
        children?: React.ReactNode;
    }

    export class CSSTransition extends React.Component<CSSTransitionProps> { }
    export class SwitchTransition extends React.Component<SwitchTransitionProps> { }
    export class TransitionGroup extends React.Component<TransitionGroupProps> { }
} 