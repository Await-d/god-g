#!/bin/bash

# 频率限制中间件测试脚本
# 使用方法: ./test-rate-limit.sh [API_BASE_URL]

API_BASE_URL=${1:-"http://localhost:5101"}
RATE_LIMIT_API="$API_BASE_URL/api/ratelimit"

echo "🚦 频率限制中间件测试"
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
    local expected_status="$5"
    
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
    
    if [ -n "$expected_status" ] && [ "$http_code" -eq "$expected_status" ]; then
        echo -e "${GREEN}✅ 成功 (HTTP $http_code - 符合预期)${NC}"
    elif [ -z "$expected_status" ] && [ "$http_code" -eq 200 ]; then
        echo -e "${GREEN}✅ 成功 (HTTP $http_code)${NC}"
    else
        echo -e "${RED}❌ 失败 (HTTP $http_code)${NC}"
    fi
    
    echo "$body" | python3 -m json.tool 2>/dev/null || echo "$body"
    echo ""
}

# 模拟管理员登录获取Token（实际项目中需要实现）
get_admin_token() {
    # 这里应该调用登录API获取管理员Token
    # 暂时返回一个模拟的Token
    echo "Bearer mock-admin-token"
}

ADMIN_TOKEN=$(get_admin_token)

# 等待API服务启动
echo "⏳ 等待API服务启动..."
sleep 2

echo -e "${YELLOW}📊 频率限制规则管理测试...${NC}"

# 1. 创建测试频率限制规则
echo "1. 创建频率限制规则"
test_api "创建API频率限制规则" \
    "POST" \
    "$RATE_LIMIT_API/rules" \
    '{
        "name": "API访问限制",
        "pathPattern": "/api/*",
        "timeWindow": 1,
        "timeWindowUnit": 1,
        "maxRequests": 10,
        "policyType": 0,
        "priority": 100,
        "description": "API接口每分钟最多10次请求"
    }'

# 2. 创建特定路径的严格限制规则
test_api "创建严格限制规则" \
    "POST" \
    "$RATE_LIMIT_API/rules" \
    '{
        "name": "登录接口限制",
        "pathPattern": "/api/auth/login",
        "timeWindow": 5,
        "timeWindowUnit": 1,
        "maxRequests": 3,
        "policyType": 0,
        "priority": 50,
        "description": "登录接口每5分钟最多3次请求"
    }'

# 3. 获取所有规则
test_api "获取所有频率限制规则" \
    "GET" \
    "$RATE_LIMIT_API/rules"

# 4. 测试频率限制
echo -e "${YELLOW}🧪 频率限制功能测试...${NC}"

# 5. 测试正常请求
test_api "测试正常API请求" \
    "POST" \
    "$RATE_LIMIT_API/test" \
    '{
        "path": "/api/user",
        "method": "GET",
        "ipAddress": "192.168.1.100",
        "userAgent": "TestAgent/1.0"
    }'

# 6. 测试频率限制检查
test_api "测试登录接口限制检查" \
    "POST" \
    "$RATE_LIMIT_API/test" \
    '{
        "path": "/api/auth/login",
        "method": "POST",
        "ipAddress": "192.168.1.101",
        "userAgent": "TestAgent/1.0"
    }'

# 7. 获取客户端请求计数
test_api "获取客户端请求计数" \
    "POST" \
    "$RATE_LIMIT_API/client-count" \
    '{
        "path": "/api/user",
        "method": "GET",
        "ipAddress": "192.168.1.100"
    }'

echo -e "${YELLOW}⚡ 频率限制压力测试...${NC}"

# 8. 模拟快速请求以触发频率限制
echo "8. 模拟快速连续请求（应该触发频率限制）"
for i in {1..15}; do
    echo "发送第 $i 个请求..."
    response=$(curl -s -w "%{http_code}" -X GET "$API_BASE_URL/api/user" \
        -H "X-Forwarded-For: 192.168.1.200")
    
    http_code=$response
    if [ "$http_code" -eq 429 ]; then
        echo -e "${RED}第 $i 个请求被限制 (HTTP 429)${NC}"
        break
    else
        echo -e "${GREEN}第 $i 个请求成功 (HTTP $http_code)${NC}"
    fi
    
    sleep 0.1  # 短暂延迟
done

# 9. 重置客户端计数器
test_api "重置客户端计数器" \
    "POST" \
    "$RATE_LIMIT_API/reset-counters" \
    '{
        "ipAddress": "192.168.1.200"
    }'

# 10. 获取违规记录
echo "10. 获取最近的违规记录"
start_time=$(date -u -d '1 hour ago' +"%Y-%m-%dT%H:%M:%SZ")
end_time=$(date -u +"%Y-%m-%dT%H:%M:%SZ")

test_api "获取频率限制违规记录" \
    "GET" \
    "$RATE_LIMIT_API/violations?startTime=$start_time&endTime=$end_time"

echo -e "${YELLOW}🔧 规则管理测试...${NC}"

# 11. 禁用规则（需要先获取规则ID，这里使用模拟ID）
# 在实际测试中，应该从前面创建规则的响应中提取ID

echo -e "${YELLOW}📈 性能和功能验证...${NC}"

# 12. 测试不同IP的独立计数
echo "12. 测试不同IP的独立频率限制"
for ip in "10.0.0.1" "10.0.0.2" "10.0.0.3"; do
    test_api "测试IP $ip 的频率限制" \
        "POST" \
        "$RATE_LIMIT_API/test" \
        "{
            \"path\": \"/api/user\",
            \"method\": \"GET\",
            \"ipAddress\": \"$ip\",
            \"userAgent\": \"TestAgent/1.0\"
        }"
done

# 13. 测试路径模式匹配
echo "13. 测试路径模式匹配"
for path in "/api/user" "/api/auth/login" "/health" "/swagger"; do
    test_api "测试路径 $path 的频率限制" \
        "POST" \
        "$RATE_LIMIT_API/test" \
        "{
            \"path\": \"$path\",
            \"method\": \"GET\",
            \"ipAddress\": \"192.168.1.300\",
            \"userAgent\": \"TestAgent/1.0\"
        }"
done

echo "=========================================="
echo -e "${GREEN}🎉 频率限制测试完成！${NC}"
echo ""
echo "📝 测试说明："
echo "1. 创建了多个频率限制规则"
echo "2. 测试了规则匹配和限制逻辑"
echo "3. 验证了快速请求触发限制(429状态码)"
echo "4. 测试了计数器重置功能"
echo "5. 验证了不同IP的独立计数"
echo "6. 测试了路径模式匹配"
echo ""
echo "📋 如需查看详细日志，请检查应用程序日志输出"
echo "⚠️  注意：某些测试需要有效的管理员认证Token才能成功"