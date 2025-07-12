#!/bin/bash

# 简单的构建测试脚本
echo "=== 开始测试后端构建 ==="

# 使用Docker测试构建（仅构建阶段）
echo "正在测试Docker构建..."

# 尝试构建到backend阶段
if docker build --target build-backend -t test-build-backend . 2>&1 | tee build.log; then
    echo "✅ 后端构建成功！"
    echo "构建日志已保存到 build.log"
    exit 0
else
    echo "❌ 后端构建失败！"
    echo "错误信息："
    tail -20 build.log
    exit 1
fi