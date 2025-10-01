# Tasks Document

## 第一阶段：基础结构建立

- [x] 1. 创建中文文档主目录结构
  - File: docs-cn/README.md, docs-cn/ 目录结构
  - 创建 docs-cn 目录和所有子目录结构
  - 建立文档导航索引和目录结构
  - Purpose: 建立完整的中文文档目录框架
  - _Leverage: 现有 docs/ 目录结构, CLAUDE.md 英文文档_
  - _Requirements: 1.1, 2.1_
  - _Prompt: Role: 技术文档架构师，专精于文档结构设计和信息架构 | Task: 创建完整的中文技术文档目录结构，建立从概览到详细实现的层次化组织方式，参考现有英文文档和docs目录 | Restrictions: 必须保持与代码结构的一致性，不能与现有文档冲突，确保目录层次清晰 | Success: 目录结构完整且逻辑清晰，支持快速导航，与项目架构匹配_

- [x] 2. 创建主入口文档 README-CN.md
  - File: README-CN.md
  - 创建项目的中文主入口文档，提供项目概览和导航
  - 整合技术栈介绍、快速开始和文档导航
  - Purpose: 为新开发者提供中文项目入门指导
  - _Leverage: 现有 CLAUDE.md, package.json, appsettings.json_
  - _Requirements: 1.1, 1.3_
  - _Prompt: Role: 技术写作专家，专精于用户导向的技术文档写作 | Task: 创建项目中文主入口文档，提供项目概述、技术栈介绍和快速开始指导，基于现有英文文档进行本土化改写 | Restrictions: 必须使用标准中文技术术语，内容要准确反映项目现状，避免过度技术化的表达 | Success: 文档内容准确完整，中文表达流畅自然，为新开发者提供清晰的入门路径_

## 第二阶段：项目概述文档

- [x] 3. 编写项目介绍文档
  - File: docs-cn/01-项目概述/项目介绍.md
  - 详细介绍项目背景、目标、核心功能和业务价值
  - 面向不同角色提供项目理解指导
  - Purpose: 帮助团队成员理解项目的业务意义和技术价值
  - _Leverage: 产品愿景文档, 现有项目描述_
  - _Requirements: 1.1, 5.1_
  - _Prompt: Role: 产品技术专家，具备业务理解和技术表达能力 | Task: 编写全面的项目介绍文档，说明项目背景、目标、核心功能，面向不同技术角色提供理解指导 | Restrictions: 必须准确反映项目定位，避免营销化语言，保持技术文档的客观性 | Success: 内容全面准确，层次清晰，不同角色都能快速理解项目价值_

- [x] 4. 编写技术栈概览文档
  - File: docs-cn/01-项目概述/技术栈概览.md
  - 详细介绍前后端技术栈选择和版本信息
  - 说明技术选型的原因和优势
  - Purpose: 为开发者提供技术栈的全面理解
  - _Leverage: package.json, *.csproj 文件, CLAUDE.md 技术栈部分_
  - _Requirements: 1.1, 5.2_
  - _Prompt: Role: 技术架构师，专精于技术栈选型和架构设计 | Task: 编写技术栈概览文档，详细说明前后端技术选择、版本信息和选型理由，基于项目实际配置文件 | Restrictions: 必须与项目实际配置保持一致，不能包含未使用的技术，版本信息要准确 | Success: 技术信息准确完整，选型理由充分，为技术决策提供依据_

- [x] 5. 编写团队角色文档
  - File: docs-cn/01-项目概述/团队角色.md
  - 定义不同角色的职责和协作方式
  - 提供角色相关的文档导航
  - Purpose: 明确团队协作模式和职责划分
  - _Leverage: 需求文档中的用户角色定义_
  - _Requirements: 1.1, 1.2_
  - _Prompt: Role: 项目管理专家，专精于团队协作和角色定义 | Task: 编写团队角色文档，明确不同技术角色的职责、协作方式和相关文档导航 | Restrictions: 必须基于实际团队结构，避免理论化的角色定义，确保可操作性 | Success: 角色定义清晰明确，协作方式可操作，文档导航有针对性_

## 第三阶段：快速入门指导

- [x] 6. 编写环境搭建指南
  - File: docs-cn/02-快速入门/环境搭建.md
  - 提供详细的开发环境搭建步骤和依赖安装
  - 包含不同平台（Windows/macOS/Linux）的配置说明
  - Purpose: 确保所有开发者能够快速搭建一致的开发环境
  - _Leverage: CLAUDE.md 开发命令部分, package.json, Dockerfile_
  - _Requirements: 2.1, 2.2_
  - _Prompt: Role: DevOps工程师，专精于环境配置和部署自动化 | Task: 编写详细的开发环境搭建指南，包含跨平台配置说明和依赖安装步骤，基于项目实际配置 | Restrictions: 必须经过实际验证，确保步骤的正确性，考虑不同平台差异 | Success: 环境搭建成功率高，步骤清晰可执行，支持多平台配置_

- [x] 7. 编写项目启动指南
  - File: docs-cn/02-快速入门/项目启动.md
  - 提供前后端分离启动的详细步骤
  - 包含常见启动问题的排查方法
  - Purpose: 帮助开发者快速启动项目并进行开发调试
  - _Leverage: CLAUDE.md 命令部分, npm scripts, dotnet 命令_
  - _Requirements: 2.1, 2.2_
  - _Prompt: Role: 全栈开发工程师，专精于项目配置和调试 | Task: 编写项目启动指南，提供前后端分离开发的启动步骤和调试方法 | Restrictions: 必须包含实际可执行的命令，考虑开发和生产环境差异 | Success: 启动步骤清晰有效，调试方法实用，问题排查全面_

- [x] 8. 编写开发工具配置指南
  - File: docs-cn/02-快速入门/开发工具.md
  - 推荐开发工具和插件配置
  - 提供 VS Code、Docker 等工具的配置模板
  - Purpose: 统一开发工具配置，提升开发效率
  - _Leverage: .vscode 配置, Docker 配置, 开发环境最佳实践_
  - _Requirements: 2.2_
  - _Prompt: Role: 开发效率专家，专精于开发工具优化和配置管理 | Task: 编写开发工具配置指南，推荐工具选择和提供配置模板，基于项目实际开发需求 | Restrictions: 必须基于实际使用经验，避免推荐过多工具，确保配置的实用性 | Success: 工具配置有效提升开发效率，配置模板易于应用，推荐合理实用_

## 第四阶段：技术架构文档

- [x] 9. 编写 DDD 架构设计文档
  - File: docs-cn/03-技术架构/DDD架构设计.md
  - 详细说明领域驱动设计的四层架构
  - 解释各层职责和交互关系
  - Purpose: 帮助开发者理解项目的架构设计原则
  - _Leverage: CLAUDE.md 架构部分, 项目源码结构, docs/层级规范.md_
  - _Requirements: 3.1, 5.1_
  - _Prompt: Role: 软件架构师，专精于DDD设计和架构模式 | Task: 编写DDD架构设计文档，详细说明四层架构的设计原理、层次职责和交互关系 | Restrictions: 必须与项目实际架构一致，避免纯理论说明，结合具体代码示例 | Success: 架构说明清晰准确，理论与实践结合，为架构决策提供指导_

- [x] 10. 编写前端架构文档
  - File: docs-cn/03-技术架构/前端架构.md
  - 说明 React + TypeScript 架构设计
  - 介绍状态管理、路由、组件设计模式
  - Purpose: 指导前端开发的架构实践
  - _Leverage: frontend/ 源码结构, package.json, 组件设计_
  - _Requirements: 3.2, 5.2_
  - _Prompt: Role: 前端架构师，专精于React架构和TypeScript设计 | Task: 编写前端架构文档，说明React+TypeScript架构设计、状态管理和组件模式 | Restrictions: 必须反映项目实际前端架构，结合具体组件示例，避免通用架构说明 | Success: 前端架构清晰易懂，设计模式可实践，为前端开发提供指导_

- [x] 11. 编写后端架构文档
  - File: docs-cn/03-技术架构/后端架构.md
  - 详细说明 .NET Core Web API 架构
  - 介绍依赖注入、中间件、服务层设计
  - Purpose: 指导后端开发的架构实践
  - _Leverage: src/ 源码结构, appsettings.json, 服务设计_
  - _Requirements: 3.3, 5.3_
  - _Prompt: Role: 后端架构师，专精于.NET Core架构和API设计 | Task: 编写后端架构文档，说明.NET Core Web API架构、依赖注入和服务层设计 | Restrictions: 必须基于项目实际后端架构，包含具体代码示例，避免框架通用说明 | Success: 后端架构说明准确，设计模式实用，为后端开发提供清晰指导_

- [x] 12. 编写数据库设计文档
  - File: docs-cn/03-技术架构/数据库设计.md
  - 说明多数据库支持和 EF Core 设计
  - 介绍实体设计、迁移管理
  - Purpose: 指导数据库相关的开发工作
  - _Leverage: Entity 配置文件, appsettings.json 数据库配置_
  - _Requirements: 4.1, 4.2_
  - _Prompt: Role: 数据库架构师，专精于EF Core和数据库设计 | Task: 编写数据库设计文档，说明多数据库支持、EF Core配置和实体设计模式 | Restrictions: 必须基于项目实际数据库配置，包含实体示例，避免ORM通用教程 | Success: 数据库设计清晰完整，配置方法准确，为数据层开发提供指导_

## 第五阶段：开发规范文档

- [x] 13. 编写编码规范文档
  - File: docs-cn/04-开发规范/编码规范.md
  - 整合 C# 和 TypeScript 编码规范
  - 提供具体的代码示例和反例
  - Purpose: 确保代码质量和团队编码一致性
  - _Leverage: CLAUDE.md 编码规范部分, 项目现有代码模式_
  - _Requirements: 3.1, 3.2_
  - _Prompt: Role: 代码质量专家，专精于编码规范和最佳实践 | Task: 编写综合编码规范文档，整合C#和TypeScript规范，提供具体代码示例 | Restrictions: 必须基于项目实际代码风格，避免过于严格的规范，确保实用性 | Success: 规范清晰可执行，示例代码准确，能有效指导日常编码_

- [x] 14. 编写命名约定文档
  - File: docs-cn/04-开发规范/命名约定.md
  - 详细说明文件、类、变量等命名规则
  - 提供各种场景的命名示例
  - Purpose: 统一项目中的命名风格
  - _Leverage: CLAUDE.md 命名规范部分, 项目代码命名模式_
  - _Requirements: 3.1, 3.2_
  - _Prompt: Role: 代码规范专家，专精于命名约定和代码可读性 | Task: 编写命名约定文档，详细说明各种元素的命名规则和示例 | Restrictions: 必须与项目现有命名保持一致，避免引入新的命名冲突 | Success: 命名规则清晰明确，示例丰富实用，能指导一致的命名实践_

- [x] 15. 编写文件组织规范
  - File: docs-cn/04-开发规范/文件组织.md
  - 说明项目文件和目录组织原则
  - 提供新增功能的文件创建指导
  - Purpose: 维护项目结构的一致性
  - _Leverage: 项目目录结构, CLAUDE.md 架构部分_
  - _Requirements: 6.1, 6.2_
  - _Prompt: Role: 项目结构专家，专精于代码组织和架构管理 | Task: 编写文件组织规范，说明项目结构原则和新功能创建指导 | Restrictions: 必须基于现有项目结构，避免破坏性的组织变更 | Success: 组织原则清晰合理，创建指导具体可操作，维护结构一致性_

- [x] 16. 编写代码审查规范
  - File: docs-cn/04-开发规范/代码审查.md
  - 制定代码审查流程和检查要点
  - 提供审查模板和质量标准
  - Purpose: 建立有效的代码质量控制机制
  - _Leverage: Git 工作流, 质量保证最佳实践_
  - _Requirements: 3.3, 5.5_
  - _Prompt: Role: 质量管理专家，专精于代码审查和质量控制 | Task: 编写代码审查规范，制定审查流程、检查要点和质量标准 | Restrictions: 必须考虑团队实际情况，避免过于复杂的审查流程 | Success: 审查流程高效可执行，质量标准明确合理，能有效提升代码质量_

## 第六阶段：实用指导文档

- [x] 17. 编写前端开发指南
  - File: docs-cn/05-前端开发/React开发指南.md
  - 提供 React 组件开发的具体指导
  - 包含 Hook 使用、性能优化等实践
  - Purpose: 指导前端开发的日常工作
  - _Leverage: frontend/src 组件代码, React 最佳实践_
  - _Requirements: 1.1, 1.3_
  - _Prompt: Role: 资深前端开发工程师，专精于React开发和组件设计 | Task: 编写React开发指南，提供组件开发、Hook使用和性能优化的实践指导 | Restrictions: 必须基于项目实际React版本和使用模式，避免过于高级的概念 | Success: 指导内容实用有效，示例代码可直接应用，能提升前端开发效率_

- [x] 18. 编写后端开发指南  
  - File: docs-cn/06-后端开发/.NET Core指南.md
  - 提供 .NET Core 开发的具体指导
  - 包含控制器、服务、仓储的开发模式
  - Purpose: 指导后端开发的日常工作
  - _Leverage: src/ 后端代码, .NET Core 最佳实践_
  - _Requirements: 1.1, 1.4_
  - _Prompt: Role: 资深后端开发工程师，专精于.NET Core开发和DDD实践 | Task: 编写.NET Core开发指南，提供控制器、服务、仓储的开发模式指导 | Restrictions: 必须基于项目实际.NET版本和架构模式，结合DDD实践 | Success: 指导内容准确实用，开发模式可直接应用，能提升后端开发效率_

## 第七阶段：部署运维文档

- [x] 19. 编写 Docker 部署指南
  - File: docs-cn/08-部署运维/Docker部署.md  
  - 基于现有 Dockerfile 提供部署指导
  - 包含开发和生产环境的部署差异
  - Purpose: 指导项目的容器化部署
  - _Leverage: Dockerfile, deploy-guide.md, docker-compose 配置_
  - _Requirements: 4.1, 4.2_
  - _Prompt: Role: DevOps工程师，专精于Docker容器化和部署自动化 | Task: 编写Docker部署指南，基于现有配置提供开发和生产环境部署指导 | Restrictions: 必须基于项目实际Docker配置，确保部署步骤的正确性 | Success: 部署指导准确有效，环境差异说明清楚，能成功实现容器化部署_

- [x] 20. 编写工作流程文档
  - File: docs-cn/09-工作流程/开发流程.md
  - 整合开发、测试、部署的完整工作流
  - 提供团队协作的流程指导
  - Purpose: 规范团队的工作流程和协作方式
  - _Leverage: Git 工作流, CI/CD 配置, 团队协作经验_
  - _Requirements: 5.4, 5.5_
  - _Prompt: Role: 项目管理专家，专精于敏捷开发和团队协作 | Task: 编写开发流程文档，整合开发、测试、部署的完整工作流程 | Restrictions: 必须基于实际团队规模和能力，避免过于复杂的流程设计 | Success: 工作流程清晰高效，协作方式明确可行，能提升团队整体效率_

## 第八阶段：质量保证和维护

- [x] 21. 创建文档检查和验证脚本
  - File: scripts/docs-check.sh, package.json scripts 配置
  - 创建链接检查、格式验证等自动化脚本
  - 集成到项目的CI/CD流程
  - Purpose: 确保文档质量和链接有效性
  - _Leverage: npm scripts, markdown-lint, 自动化测试工具_
  - _Requirements: 所有非功能性需求_
  - _Prompt: Role: 质量保证工程师，专精于文档质量控制和自动化测试 | Task: 创建文档检查和验证脚本，包含链接检查、格式验证等自动化功能 | Restrictions: 必须集成到现有构建流程，不能影响项目构建性能 | Success: 检查脚本有效可靠，能自动发现文档问题，集成到CI/CD流程_

- [x] 22. 完善文档导航和索引
  - File: docs-cn/README.md 更新, 各级目录 README.md
  - 完善所有文档的导航链接和交叉引用
  - 创建快速索引和搜索指导
  - Purpose: 提升文档的可用性和查找效率
  - _Leverage: 已创建的所有文档, 目录结构_
  - _Requirements: 所有可用性需求_
  - _Prompt: Role: 信息架构师，专精于文档导航和用户体验 | Task: 完善文档导航系统，创建清晰的链接结构和快速索引 | Restrictions: 必须保持导航的一致性，避免死链接和循环引用 | Success: 文档导航清晰有效，查找效率高，用户体验良好_

- [x] 23. 文档最终审查和优化
  - File: 所有 docs-cn/ 目录下的文档
  - 进行全面的内容审查和语言优化
  - 确保技术准确性和中文表达质量
  - Purpose: 确保文档质量达到发布标准
  - _Leverage: 项目实际代码和配置, 中文技术写作标准_
  - _Requirements: 所有需求_
  - _Prompt: Role: 技术写作专家，专精于中文技术文档编辑和质量控制 | Task: 对所有文档进行最终审查和优化，确保技术准确性和语言质量 | Restrictions: 必须保持内容的技术准确性，避免过度编辑影响技术含义 | Success: 文档内容准确完整，中文表达规范流畅，达到发布质量标准_