import dayjs from 'dayjs';

/**
 * 格式化日期时间
 * @param date - 日期字符串或Date对象
 * @param format - 格式化模式
 * @returns 格式化后的日期时间字符串
 */
export const formatDateTime = (date: string | Date, format: string = 'YYYY-MM-DD HH:mm:ss'): string => {
    if (!date) return '';
    return dayjs(date).format(format);
};

/**
 * 格式化日期
 * @param date - 日期字符串或Date对象
 * @param format - 格式化模式
 * @returns 格式化后的日期字符串
 */
export const formatDate = (date: string | Date, format: string = 'YYYY-MM-DD'): string => {
    if (!date) return '';
    return dayjs(date).format(format);
};

/**
 * 格式化文件大小
 * @param bytes - 字节数
 * @param decimals - 小数位数
 * @returns 格式化后的文件大小字符串
 */
export const formatFileSize = (bytes: number, decimals: number = 2): string => {
    if (bytes === 0) return '0 Bytes';

    const k = 1024;
    const dm = decimals < 0 ? 0 : decimals;
    const sizes = ['Bytes', 'KB', 'MB', 'GB', 'TB', 'PB', 'EB', 'ZB', 'YB'];

    const i = Math.floor(Math.log(bytes) / Math.log(k));

    return parseFloat((bytes / Math.pow(k, i)).toFixed(dm)) + ' ' + sizes[i];
};

/**
 * 字节大小格式化函数（formatFileSize的别名）
 * @param bytes 字节数
 * @param decimals 小数位数
 * @returns 格式化后的字符串
 */
export const formatBytes = formatFileSize;

/**
 * 截断字符串
 * @param str - 原字符串
 * @param maxLength - 最大长度
 * @param suffix - 后缀
 * @returns 截断后的字符串
 */
export const truncateString = (str: string, maxLength: number = 50, suffix: string = '...'): string => {
    if (!str) return '';
    if (str.length <= maxLength) return str;

    return str.substring(0, maxLength) + suffix;
};

/**
 * 格式化百分比
 * @param value - 小数值
 * @param decimals - 小数位数
 * @returns 格式化后的百分比
 */
export const formatPercent = (value: number, decimals: number = 2): string => {
    return (value * 100).toFixed(decimals) + '%';
};

/**
 * 格式化数字
 * @param value - 数字
 * @param options - 格式化选项，可以使用Intl.NumberFormat选项或指定简单选项
 * @returns 格式化后的数字
 */
export const formatNumber = (
    value: number,
    options?: Intl.NumberFormatOptions | { useGrouping?: boolean, maximumFractionDigits?: number }
): string => {
    // 简单千分位分隔
    if (options && 'useGrouping' in options && options.useGrouping === false) {
        return value.toString();
    }

    // 使用Intl.NumberFormat进行更复杂的格式化
    const defaultOptions: Intl.NumberFormatOptions = { maximumFractionDigits: 2 };
    return new Intl.NumberFormat('zh-CN', options || defaultOptions).format(value);
};

/**
 * 格式化JSON字符串
 * @param jsonString - JSON字符串
 * @returns 格式化后的JSON字符串
 */
export const formatJson = (jsonString: string): string => {
    try {
        const obj = JSON.parse(jsonString);
        return JSON.stringify(obj, null, 2);
    } catch (e) {
        return jsonString;
    }
}; 