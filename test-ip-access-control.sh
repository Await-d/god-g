#!/bin/bash

# IP访问控制中间件测试脚本
# 使用方法: ./test-ip-access-control.sh [API_BASE_URL]

API_BASE_URL=${1:-"http://localhost:5101"}
IP_CONTROL_API="$API_BASE_URL/api/ipaccesscontrol"

echo "🔒 IP访问控制中间件测试"
echo "API Base URL: $API_BASE_URL"
echo "=========================================="

# 颜色定义
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# 测试函数
test_api() {
    local description="$1"
    local method="$2"
    local url="$3"
    local data="$4"
    
    echo -e "${BLUE}测试: $description${NC}"
    
    if [ "$method" = "GET" ]; then
        response=$(curl -s -w "\n%{http_code}" "$url")
    else
        response=$(curl -s -w "\n%{http_code}" -X "$method" \
            -H "Content-Type: application/json" \
            -d "$data" \
            "$url")
    fi
    
    http_code=$(echo "$response" | tail -n1)
    body=$(echo "$response" | head -n -1)
    
    if [ "$http_code" -eq 200 ]; then
        echo -e "${GREEN}✅ 成功 (HTTP $http_code)${NC}"
        echo "$body" | python3 -m json.tool 2>/dev/null || echo "$body"
    else
        echo -e "${RED}❌ 失败 (HTTP $http_code)${NC}"
        echo "$body"
    fi
    
    echo ""
}

# 等待API服务启动
echo "⏳ 等待API服务启动..."
sleep 2

# 1. 测试当前IP状态
test_api "检查当前IP访问状态" \
    "GET" \
    "$IP_CONTROL_API/test"

# 2. 添加测试IP到白名单
TEST_IP="192.168.1.100"
test_api "添加IP到白名单" \
    "POST" \
    "$IP_CONTROL_API/whitelist" \
    "{\"ipAddress\":\"$TEST_IP\",\"reason\":\"测试白名单\",\"expiresAt\":null}"

# 3. 验证白名单IP状态
test_api "验证白名单状态" \
    "GET" \
    "$IP_CONTROL_API/test"

# 4. 添加测试IP到黑名单
BLOCK_IP="10.0.0.1"
test_api "添加IP到黑名单" \
    "POST" \
    "$IP_CONTROL_API/blacklist" \
    "{\"ipAddress\":\"$BLOCK_IP\",\"reason\":\"测试黑名单\",\"expiresAt\":null}"

# 5. 从白名单移除IP
test_api "从白名单移除IP" \
    "DELETE" \
    "$IP_CONTROL_API/whitelist/$TEST_IP"

# 6. 从黑名单移除IP
test_api "从黑名单移除IP" \
    "DELETE" \
    "$IP_CONTROL_API/blacklist/$BLOCK_IP"

# 7. 测试受保护的端点
echo -e "${YELLOW}📊 测试其他API端点访问控制...${NC}"

test_api "访问健康检查端点（应该被排除）" \
    "GET" \
    "$API_BASE_URL/health"

test_api "访问受保护的用户端点" \
    "GET" \
    "$API_BASE_URL/api/user"

echo "=========================================="
echo -e "${GREEN}🎉 IP访问控制测试完成！${NC}"
echo ""
echo "📝 测试说明："
echo "1. 白名单IP应该被允许访问"
echo "2. 黑名单IP应该被拒绝访问(403)"
echo "3. 排除路径(/health)应该绕过检查"
echo "4. 其他路径根据DefaultAllow配置决定"
echo ""
echo "📋 如需查看详细日志，请检查应用程序日志输出"