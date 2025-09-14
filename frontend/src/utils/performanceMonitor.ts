// 性能监控工具
interface PerformanceMetric {
  name: string;
  startTime: number;
  endTime?: number;
  duration?: number;
  metadata?: Record<string, any>;
}

interface PerformanceReport {
  page: string;
  loadTime: number;
  apiCalls: Array<{
    endpoint: string;
    duration: number;
    success: boolean;
    cacheHit?: boolean;
  }>;
  renderTime: number;
  memoryUsage?: number;
  timestamp: string;
}

class PerformanceMonitor {
  private metrics: Map<string, PerformanceMetric> = new Map();
  private reports: PerformanceReport[] = [];
  private maxReports = 100; // 最多保存100个报告

  /**
   * 开始计时
   */
  startTimer(name: string, metadata?: Record<string, any>): void {
    this.metrics.set(name, {
      name,
      startTime: performance.now(),
      metadata,
    });
  }

  /**
   * 结束计时
   */
  endTimer(name: string): number | null {
    const metric = this.metrics.get(name);
    if (!metric) {
      console.warn(`Performance timer "${name}" not found`);
      return null;
    }

    const endTime = performance.now();
    const duration = endTime - metric.startTime;

    metric.endTime = endTime;
    metric.duration = duration;

    return duration;
  }

  /**
   * 记录API调用性能
   */
  recordApiCall(endpoint: string, duration: number, success: boolean, cacheHit?: boolean): void {
    const metric: PerformanceMetric = {
      name: `api_${endpoint}`,
      startTime: performance.now() - duration,
      endTime: performance.now(),
      duration,
      metadata: {
        endpoint,
        success,
        cacheHit,
      },
    };

    this.metrics.set(metric.name, metric);
  }

  /**
   * 测量组件渲染时间
   */
  measureRender<T>(componentName: string, renderFn: () => T): T {
    this.startTimer(`render_${componentName}`);
    const result = renderFn();
    this.endTimer(`render_${componentName}`);
    return result;
  }

  /**
   * 测量异步函数执行时间
   */
  async measureAsync<T>(name: string, fn: () => Promise<T>): Promise<T> {
    this.startTimer(name);
    try {
      const result = await fn();
      this.endTimer(name);
      return result;
    } catch (error) {
      this.endTimer(name);
      throw error;
    }
  }

  /**
   * 获取页面加载性能数据
   */
  getPageLoadMetrics(): {
    domContentLoaded: number;
    firstContentfulPaint?: number;
    largestContentfulPaint?: number;
  } | null {
    if (!window.performance) return null;

    const navigation = performance.getEntriesByType('navigation')[0] as PerformanceNavigationTiming;
    const paint = performance.getEntriesByType('paint');

    const metrics = {
      domContentLoaded: navigation.domContentLoadedEventEnd - navigation.domContentLoadedEventStart,
    };

    const fcp = paint.find(p => p.name === 'first-contentful-paint');
    if (fcp) {
      (metrics as any).firstContentfulPaint = fcp.startTime;
    }

    // LCP需要使用Observer，这里简化处理
    return metrics;
  }

  /**
   * 获取内存使用情况
   */
  getMemoryUsage(): number | null {
    if ('memory' in performance) {
      return (performance as any).memory.usedJSHeapSize;
    }
    return null;
  }

  /**
   * 生成性能报告
   */
  generateReport(page: string): PerformanceReport {
    const pageLoadMetrics = this.getPageLoadMetrics();
    const memoryUsage = this.getMemoryUsage();

    // 收集API调用指标
    const apiCalls: PerformanceReport['apiCalls'] = [];
    this.metrics.forEach(metric => {
      if (metric.name.startsWith('api_') && metric.duration) {
        apiCalls.push({
          endpoint: metric.metadata?.endpoint || metric.name,
          duration: metric.duration,
          success: metric.metadata?.success ?? true,
          cacheHit: metric.metadata?.cacheHit,
        });
      }
    });

    // 计算渲染时间
    let totalRenderTime = 0;
    this.metrics.forEach(metric => {
      if (metric.name.startsWith('render_') && metric.duration) {
        totalRenderTime += metric.duration;
      }
    });

    const report: PerformanceReport = {
      page,
      loadTime: pageLoadMetrics?.domContentLoaded || 0,
      apiCalls,
      renderTime: totalRenderTime,
      memoryUsage: memoryUsage || undefined,
      timestamp: new Date().toISOString(),
    };

    // 保存报告
    this.reports.push(report);
    if (this.reports.length > this.maxReports) {
      this.reports.shift();
    }

    return report;
  }

  /**
   * 获取性能统计
   */
  getPerformanceStats(): {
    avgLoadTime: number;
    avgApiResponseTime: number;
    cacheHitRate: number;
    slowApiCalls: Array<{ endpoint: string; avgDuration: number }>;
  } {
    if (this.reports.length === 0) {
      return {
        avgLoadTime: 0,
        avgApiResponseTime: 0,
        cacheHitRate: 0,
        slowApiCalls: [],
      };
    }

    const totalLoadTime = this.reports.reduce((sum, report) => sum + report.loadTime, 0);
    const avgLoadTime = totalLoadTime / this.reports.length;

    // API性能统计
    const allApiCalls = this.reports.flatMap(report => report.apiCalls);
    const avgApiResponseTime = allApiCalls.length > 0
      ? allApiCalls.reduce((sum, call) => sum + call.duration, 0) / allApiCalls.length
      : 0;

    // 缓存命中率
    const cacheAwareCalls = allApiCalls.filter(call => call.cacheHit !== undefined);
    const cacheHits = cacheAwareCalls.filter(call => call.cacheHit).length;
    const cacheHitRate = cacheAwareCalls.length > 0 ? cacheHits / cacheAwareCalls.length : 0;

    // 慢API调用
    const apiDurations = new Map<string, number[]>();
    allApiCalls.forEach(call => {
      if (!apiDurations.has(call.endpoint)) {
        apiDurations.set(call.endpoint, []);
      }
      apiDurations.get(call.endpoint)!.push(call.duration);
    });

    const slowApiCalls = Array.from(apiDurations.entries())
      .map(([endpoint, durations]) => ({
        endpoint,
        avgDuration: durations.reduce((sum, d) => sum + d, 0) / durations.length,
      }))
      .filter(api => api.avgDuration > 500) // 超过500ms认为是慢调用
      .sort((a, b) => b.avgDuration - a.avgDuration)
      .slice(0, 5); // 取前5个最慢的

    return {
      avgLoadTime,
      avgApiResponseTime,
      cacheHitRate,
      slowApiCalls,
    };
  }

  /**
   * 检查性能指标是否达标
   */
  checkPerformanceThresholds(): {
    passed: boolean;
    issues: string[];
  } {
    const stats = this.getPerformanceStats();
    const issues: string[] = [];

    // 检查页面加载时间 (< 2秒)
    if (stats.avgLoadTime > 2000) {
      issues.push(`页面加载时间过长: ${stats.avgLoadTime.toFixed(0)}ms (阈值: 2000ms)`);
    }

    // 检查API响应时间 (< 500ms)
    if (stats.avgApiResponseTime > 500) {
      issues.push(`API平均响应时间过长: ${stats.avgApiResponseTime.toFixed(0)}ms (阈值: 500ms)`);
    }

    // 检查缓存命中率 (> 60%)
    if (stats.cacheHitRate < 0.6 && stats.cacheHitRate > 0) {
      issues.push(`缓存命中率较低: ${(stats.cacheHitRate * 100).toFixed(1)}% (阈值: 60%)`);
    }

    return {
      passed: issues.length === 0,
      issues,
    };
  }

  /**
   * 清理性能数据
   */
  clear(): void {
    this.metrics.clear();
    this.reports.length = 0;
  }

  /**
   * 获取最近的报告
   */
  getRecentReports(count = 10): PerformanceReport[] {
    return this.reports.slice(-count);
  }

  /**
   * 导出性能数据用于分析
   */
  exportData(): {
    metrics: Array<PerformanceMetric>;
    reports: PerformanceReport[];
    stats: ReturnType<typeof this.getPerformanceStats>;
  } {
    return {
      metrics: Array.from(this.metrics.values()),
      reports: this.reports,
      stats: this.getPerformanceStats(),
    };
  }
}

// 创建全局实例
export const performanceMonitor = new PerformanceMonitor();

// React Hook for performance monitoring
export function usePerformanceMonitor() {
  return {
    startTimer: (name: string, metadata?: Record<string, any>) =>
      performanceMonitor.startTimer(name, metadata),

    endTimer: (name: string) => performanceMonitor.endTimer(name),

    measureAsync: <T>(name: string, fn: () => Promise<T>) =>
      performanceMonitor.measureAsync(name, fn),

    recordApiCall: (endpoint: string, duration: number, success: boolean, cacheHit?: boolean) =>
      performanceMonitor.recordApiCall(endpoint, duration, success, cacheHit),

    generateReport: (page: string) => performanceMonitor.generateReport(page),

    getStats: () => performanceMonitor.getPerformanceStats(),

    checkThresholds: () => performanceMonitor.checkPerformanceThresholds(),
  };
}

// 自动性能监控装饰器（用于Service类）
export function withPerformanceMonitoring<T extends (...args: any[]) => Promise<any>>(
  target: T,
  methodName: string
): T {
  return (async (...args: any[]) => {
    return performanceMonitor.measureAsync(`${methodName}_${Date.now()}`, () => target(...args));
  }) as T;
}

export default performanceMonitor;