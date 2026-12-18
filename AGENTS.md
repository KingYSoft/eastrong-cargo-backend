# eBooking 后端

先遵循全局 AGENTS.md。若父目录 AGENTS.md 的项目映射明确包含本仓库，读取 `../AGENTS.md` 及其按需引用，复用已加载内容。独立检出且无匹配父入口时，遵循全局及本文件，不套用其他工作区规则。专项技能只补专业检查，不重启工程流程。

解决方案为 `SjcEBooking.sln`，当前目标 net8.0。当前无 global.json，不声称固定 SDK 8.0.416，按实际 SDK 与项目兼容性验证。

`src/SjcEBooking.Web.Host` 为 API Host，Web.Core 为管线，Application 为服务与契约，DomainService 为领域和任务，DomainService.Share 为实体与仓储契约，SqlServer 为数据实现。保持现有项目引用方向，检查 csproj 后判断依赖，避免循环和上层反向依赖。生成工具在 tools/SjcEBooking.EntityGenerate。

`pwsh build.ps1` 构建，`-Configuration Release` 切换配置。`dotnet test test/SjcEBooking.Tests/SjcEBooking.Tests.csproj` 运行 xUnit，可用 --filter 定向验证，PR 前运行完整套件与构建。需要格式检查时使用 `dotnet format SjcEBooking.sln --verify-no-changes`。启动 API 或测试前核实配置和外部服务副作用。

C# 使用 4 空格，类型和公共成员 PascalCase，局部变量和参数 camelCase。沿用 Po、Migrations、Generates 等目录，测试使用 *Tests.cs、Shouldly 和 Facade.AspNetCore.TestBase。业务实现与专项分析按需读 [后端专项技能](.agents/skills/sjc-senior-dotnet-backend-architect/SKILL.md)。

本项目有独立 Git 历史。分支使用 fix/、feature/、refactor/ 等明确用途，提交采用类型前缀。PR 附受影响模块、测试证据、配置或结构变化。配置示例与文档应脱敏。

新增或改变必需配置时，同步脱敏配置示例与 README.md 或 docs/ 项目文档。
