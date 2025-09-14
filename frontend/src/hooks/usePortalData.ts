import { useState, useEffect, useCallback, useRef } from 'react';
import portalService from '../services/portalService';
import type { PortalStatistics, SystemHealthStatus, PublicAPI } from '../types/portal';

// 门户数据状态接口
interface PortalDataState {
  statistics: PortalStatistics | null;
  systemHealth: SystemHealthStatus | null;
  apis: PublicAPI[];
  loading: {
    statistics: boolean;
    systemHealth: boolean;
    apis: boolean;
  };
  error: {
    statistics: string | null;
    systemHealth: string | null;
    apis: string | null;
  };
  lastUpdated: {
    statistics: Date | null;
    systemHealth: Date | null;
    apis: Date | null;
  };
}

// 刷新选项接口
interface RefreshOptions {
  force?: boolean;
  dataTypes?: Array<'statistics' | 'systemHealth' | 'apis'>;
  silent?: boolean; // 静默刷新，不显示加载状态
}

// 自动刷新配置
interface AutoRefreshConfig {
  enabled: boolean;
  interval: number; // 毫秒
  onError?: (error: any) => void;
}

// 门户数据管理Hook
export const usePortalData = (autoRefreshConfig?: AutoRefreshConfig) => {
  const [state, setState] = useState<PortalDataState>({
    statistics: null,
    systemHealth: null,
    apis: [],
    loading: {
      statistics: false,
      systemHealth: false,
      apis: false,
    },
    error: {
      statistics: null,
      systemHealth: null,
      apis: null,
    },
    lastUpdated: {
      statistics: null,
      systemHealth: null,
      apis: null,
    },
  });

  const refreshTimeoutsRef = useRef<Map<string, NodeJS.Timeout>>(new Map());
  const mountedRef = useRef(true);

  // 清理定时器
  const clearTimeouts = useCallback(() => {
    refreshTimeoutsRef.current.forEach(timeout => clearTimeout(timeout));
    refreshTimeoutsRef.current.clear();
  }, []);

  // 设置加载状态
  const setLoading = useCallback((dataType: keyof PortalDataState['loading'], loading: boolean) => {
    if (!mountedRef.current) return;
    setState(prev => ({
      ...prev,
      loading: { ...prev.loading, [dataType]: loading },
    }));
  }, []);

  // 设置错误状态
  const setError = useCallback((dataType: keyof PortalDataState['error'], error: string | null) => {
    if (!mountedRef.current) return;
    setState(prev => ({
      ...prev,
      error: { ...prev.error, [dataType]: error },
    }));
  }, []);

  // 设置数据和更新时间
  const setData = useCallback(<T extends keyof PortalDataState>(
    dataType: T,
    data: PortalDataState[T]
  ) => {
    if (!mountedRef.current) return;
    const now = new Date();
    setState(prev => ({
      ...prev,
      [dataType]: data,
      lastUpdated: { ...prev.lastUpdated, [dataType as keyof PortalDataState['lastUpdated']]: now },
    }));
  }, []);

  // 加载统计数据
  const loadStatistics = useCallback(async (silent = false) => {
    try {
      if (!silent) setLoading('statistics', true);
      setError('statistics', null);

      const data = await portalService.getPortalStatistics();
      setData('statistics', data);
    } catch (error) {
      console.error('Failed to load portal statistics:', error);
      setError('statistics', '统计数据加载失败');
      if (autoRefreshConfig?.onError) {
        autoRefreshConfig.onError(error);
      }
    } finally {
      if (!silent) setLoading('statistics', false);
    }
  }, [setLoading, setError, setData, autoRefreshConfig]);

  // 加载系统健康状态
  const loadSystemHealth = useCallback(async (silent = false) => {
    try {
      if (!silent) setLoading('systemHealth', true);
      setError('systemHealth', null);

      const data = await portalService.getSystemHealth();
      setData('systemHealth', data);
    } catch (error) {
      console.error('Failed to load system health:', error);
      setError('systemHealth', '系统健康状态加载失败');
      if (autoRefreshConfig?.onError) {
        autoRefreshConfig.onError(error);
      }
    } finally {
      if (!silent) setLoading('systemHealth', false);
    }
  }, [setLoading, setError, setData, autoRefreshConfig]);

  // 加载API列表
  const loadApis = useCallback(async (silent = false) => {
    try {
      if (!silent) setLoading('apis', true);
      setError('apis', null);

      const data = await portalService.getAvailableAPIs();
      setData('apis', data);
    } catch (error) {
      console.error('Failed to load APIs:', error);
      setError('apis', 'API列表加载失败');
      if (autoRefreshConfig?.onError) {
        autoRefreshConfig.onError(error);
      }
    } finally {
      if (!silent) setLoading('apis', false);
    }
  }, [setLoading, setError, setData, autoRefreshConfig]);

  // 手动刷新数据
  const refreshData = useCallback(async (options: RefreshOptions = {}) => {
    const { force = false, dataTypes = ['statistics', 'systemHealth', 'apis'], silent = false } = options;

    if (force) {
      portalService.refreshData();
    }

    const promises = [];

    if (dataTypes.includes('statistics')) {
      promises.push(loadStatistics(silent));
    }

    if (dataTypes.includes('systemHealth')) {
      promises.push(loadSystemHealth(silent));
    }

    if (dataTypes.includes('apis')) {
      promises.push(loadApis(silent));
    }

    try {
      await Promise.all(promises);
    } catch (error) {
      console.error('Failed to refresh data:', error);
    }
  }, [loadStatistics, loadSystemHealth, loadApis]);

  // 设置自动刷新
  const setupAutoRefresh = useCallback(() => {
    if (!autoRefreshConfig?.enabled || !autoRefreshConfig.interval) return;

    clearTimeouts();

    // 为每种数据类型设置不同的刷新间隔
    const intervals = {
      statistics: autoRefreshConfig.interval, // 30秒
      systemHealth: autoRefreshConfig.interval * 10, // 5分钟
      apis: autoRefreshConfig.interval * 2, // 1分钟
    };

    Object.entries(intervals).forEach(([dataType, interval]) => {
      const refreshFunction = {
        statistics: () => loadStatistics(true),
        systemHealth: () => loadSystemHealth(true),
        apis: () => loadApis(true),
      }[dataType as keyof typeof intervals];

      if (refreshFunction) {
        const timeout = setInterval(refreshFunction, interval);
        refreshTimeoutsRef.current.set(dataType, timeout);
      }
    });
  }, [autoRefreshConfig, clearTimeouts, loadStatistics, loadSystemHealth, loadApis]);

  // 获取缓存信息
  const getCacheInfo = useCallback(() => {
    return portalService.getCacheInfo();
  }, []);

  // 检查数据新鲜度
  const isDataFresh = useCallback((dataType: keyof PortalDataState['lastUpdated'], maxAge = 60000) => {
    const lastUpdate = state.lastUpdated[dataType];
    if (!lastUpdate) return false;
    return Date.now() - lastUpdate.getTime() < maxAge;
  }, [state.lastUpdated]);

  // 初始化数据加载
  useEffect(() => {
    refreshData();
  }, []); // eslint-disable-line react-hooks/exhaustive-deps

  // 设置自动刷新
  useEffect(() => {
    setupAutoRefresh();
    return () => clearTimeouts();
  }, [setupAutoRefresh, clearTimeouts]);

  // 组件卸载时清理
  useEffect(() => {
    return () => {
      mountedRef.current = false;
      clearTimeouts();
    };
  }, [clearTimeouts]);

  return {
    // 数据状态
    data: {
      statistics: state.statistics,
      systemHealth: state.systemHealth,
      apis: state.apis,
    },

    // 加载状态
    loading: state.loading,

    // 错误状态
    error: state.error,

    // 最后更新时间
    lastUpdated: state.lastUpdated,

    // 操作方法
    refreshData,
    loadStatistics,
    loadSystemHealth,
    loadApis,
    getCacheInfo,
    isDataFresh,

    // 状态检查
    isLoading: Object.values(state.loading).some(Boolean),
    hasError: Object.values(state.error).some(Boolean),
    isEmpty: !state.statistics && !state.systemHealth && state.apis.length === 0,
  };
};

// 简化版本的Hook，只用于统计数据
export const usePortalStatistics = () => {
  const { data, loading, error, refreshData } = usePortalData({
    enabled: true,
    interval: 30000, // 30秒自动刷新
  });

  return {
    statistics: data.statistics,
    loading: loading.statistics,
    error: error.statistics,
    refresh: () => refreshData({ dataTypes: ['statistics'] }),
  };
};

// 简化版本的Hook，只用于API列表
export const usePortalApis = (enableAutoRefresh = true) => {
  const { data, loading, error, refreshData } = usePortalData({
    enabled: enableAutoRefresh,
    interval: 60000, // 1分钟自动刷新
  });

  return {
    apis: data.apis,
    loading: loading.apis,
    error: error.apis,
    refresh: () => refreshData({ dataTypes: ['apis'] }),
  };
};

export default usePortalData;