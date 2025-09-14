import '@testing-library/jest-dom';

// Setup for vitest with jsdom environment
Object.defineProperty(window, 'matchMedia', {
  writable: true,
  value: vi.fn().mockImplementation(query => ({
    matches: false,
    media: query,
    onchange: null,
    addListener: vi.fn(), // deprecated
    removeListener: vi.fn(), // deprecated
    addEventListener: vi.fn(),
    removeEventListener: vi.fn(),
    dispatchEvent: vi.fn(),
  })),
});

// Mock IntersectionObserver
global.IntersectionObserver = vi.fn().mockImplementation(() => ({
  observe: vi.fn(),
  unobserve: vi.fn(),
  disconnect: vi.fn(),
}));

// Mock ResizeObserver
global.ResizeObserver = vi.fn().mockImplementation(() => ({
  observe: vi.fn(),
  unobserve: vi.fn(),
  disconnect: vi.fn(),
}));

// Mock fetch for API calls
global.fetch = vi.fn();

// Mock performance API for PerformanceMonitor
Object.defineProperty(window, 'performance', {
  writable: true,
  value: {
    navigation: {
      domContentLoadedEventEnd: 100,
      domContentLoadedEventStart: 50,
      loadEventEnd: 200,
      loadEventStart: 150,
    },
    timing: {
      domContentLoadedEventEnd: 100,
      domContentLoadedEventStart: 50,
      loadEventEnd: 200,
      loadEventStart: 150,
      navigationStart: 0,
    },
    getEntriesByType: vi.fn().mockImplementation((type) => {
      if (type === 'navigation') {
        return [{
          domContentLoadedEventEnd: 100,
          domContentLoadedEventStart: 50,
          loadEventEnd: 200,
          loadEventStart: 150,
          name: 'navigation',
          entryType: 'navigation',
        }];
      }
      if (type === 'paint') {
        return [
          {
            name: 'first-contentful-paint',
            startTime: 80,
            entryType: 'paint',
          }
        ];
      }
      return [];
    }),
    mark: vi.fn(),
    measure: vi.fn(),
    now: vi.fn().mockReturnValue(100),
  },
});

// Suppress React Router future flag warnings in tests
const originalConsoleWarn = console.warn;
console.warn = (...args) => {
  const message = args[0];
  if (typeof message === 'string' && message.includes('React Router Future Flag Warning')) {
    return;
  }
  originalConsoleWarn(...args);
};