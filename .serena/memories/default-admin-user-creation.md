# 默认管理员用户创建

## 问题描述
用户登录失败，错误："用户名或密码错误"。原因是数据库中没有默认的管理员用户。

## 解决方案
修改数据库初始化逻辑，在应用启动时创建默认的管理员用户。

### 修改的文件
`src/Infrastructure/Extensions/DatabaseExtensions.cs`

### 关键修改
1. **启用种子数据**：取消注释 `SeedData(dbContext, services);`

2. **实现种子数据逻辑**：
   ```csharp
   private static void SeedDefaultAdminUser(GodApiDbContext dbContext, IServiceProvider services)
   {
       // 检查是否已存在管理员用户
       if (dbContext.Users.Any(u => u.Username == "admin"))
       {
           return; // 已存在，跳过
       }

       // 创建管理员角色和用户
       var adminRole = new Role("admin", "系统管理员", true);
       var adminUser = new User("admin", "admin@example.com", passwordHash, new[] { adminRole });
       
       dbContext.Roles.Add(adminRole);
       dbContext.Users.Add(adminUser);
       dbContext.SaveChanges();
   }
   ```

3. **密码哈希实现**：
   ```csharp
   private static string HashPassword(string password)
   {
       // 使用固定盐值和PBKDF2算法
       byte[] salt = Convert.FromBase64String("c2VlZGRhdGE="); // "seeddata"
       string hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(...));
       return $"PBKDF2:10000:{Convert.ToBase64String(salt)}:{hashed}";
   }
   ```

### 默认管理员账户
- **用户名**: `admin`
- **密码**: `admin123`
- **邮箱**: `admin@example.com`
- **角色**: `admin` (系统管理员)

### 安全特性
- 只有在数据库中不存在 `admin` 用户时才会创建
- 使用与生产环境相同的PBKDF2密码哈希算法
- 管理员角色标记为系统角色 (`IsSystem = true`)

### 应用启动时的执行
应用启动时会自动：
1. 创建数据库（如果不存在）
2. 检查是否存在管理员用户
3. 如果不存在，创建默认管理员账户
4. 记录日志：已创建默认管理员用户