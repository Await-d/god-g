/**
 * 日期格式化
 * @param date 日期字符串、时间戳或Date对象
 * @param format 格式化模式，默认为 'YYYY-MM-DD HH:mm:ss'
 * @returns 格式化后的日期字符串
 */
export const formatDate = (
    date: string | number | Date,
    format: string = 'YYYY-MM-DD HH:mm:ss'
): string => {
    const d = new Date(date);

    if (isNaN(d.getTime())) {
        return '--';
    }

    const year = d.getFullYear();
    const month = (d.getMonth() + 1).toString().padStart(2, '0');
    const day = d.getDate().toString().padStart(2, '0');
    const hours = d.getHours().toString().padStart(2, '0');
    const minutes = d.getMinutes().toString().padStart(2, '0');
    const seconds = d.getSeconds().toString().padStart(2, '0');

    return format
        .replace('YYYY', year.toString())
        .replace('MM', month)
        .replace('DD', day)
        .replace('HH', hours)
        .replace('mm', minutes)
        .replace('ss', seconds);
};

/**
 * 文件大小格式化
 * @param bytes 文件大小（字节）
 * @param decimals 小数位数，默认为 2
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
 * 数字千分位格式化
 * @param num 数字
 * @returns 格式化后的字符串
 */
export const formatNumber = (num: number): string => {
    return num.toString().replace(/(\d)(?=(\d{3})+(?!\d))/g, '$1,');
};

/**
 * 金额格式化
 * @param amount 金额
 * @param currency 货币符号，默认为 '¥'
 * @param decimals 小数位数，默认为 2
 * @returns 格式化后的金额字符串
 */
export const formatAmount = (
    amount: number,
    currency: string = '¥',
    decimals: number = 2
): string => {
    const formattedNumber = amount.toFixed(decimals);
    return `${currency} ${formatNumber(Number(formattedNumber))}`;
};

/**
 * 文本截断
 * @param text 原始文本
 * @param maxLength 最大长度
 * @param suffix 后缀，默认为 '...'
 * @returns 截断后的文本
 */
export const truncateText = (
    text: string,
    maxLength: number,
    suffix: string = '...'
): string => {
    if (!text || text.length <= maxLength) {
        return text;
    }
    return text.substring(0, maxLength) + suffix;
};

/**
 * URL格式化，确保以/开头
 * @param url URL
 * @returns 格式化后的URL
 */
export const formatUrl = (url: string): string => {
    if (!url) return '';
    return url.startsWith('/') ? url : `/${url}`;
};

/**
 * 百分比格式化
 * @param value 值
 * @param total 总量
 * @param decimals 小数位数，默认为 2
 * @returns 格式化后的百分比字符串
 */
export const formatPercent = (
    value: number,
    total: number,
    decimals: number = 2
): string => {
    if (total === 0) return '0%';
    const percent = (value / total) * 100;
    return percent.toFixed(decimals) + '%';
};

/**
 * 时间间隔格式化
 * @param seconds 秒数
 * @returns 格式化后的时间间隔
 */
export const formatDuration = (seconds: number): string => {
    if (seconds < 60) {
        return `${seconds}秒`;
    }

    const minutes = Math.floor(seconds / 60);
    if (minutes < 60) {
        return `${minutes}分钟${seconds % 60 ? `${seconds % 60}秒` : ''}`;
    }

    const hours = Math.floor(minutes / 60);
    if (hours < 24) {
        return `${hours}小时${minutes % 60 ? `${minutes % 60}分钟` : ''}`;
    }

    const days = Math.floor(hours / 24);
    return `${days}天${hours % 24 ? `${hours % 24}小时` : ''}`;
}; 