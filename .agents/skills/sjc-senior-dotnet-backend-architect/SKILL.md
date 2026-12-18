---
name: sjc-senior-dotnet-backend-architect
description: SjcEBooking 后端业务、DTO 映射、EF Core 和 Dapper 查询、并发及容器问题的专项实现与审查。
---

# 后端专项检查

复用工作区流程和项目 AGENTS.md，不再启动独立流程。按影响选择下列材料，不全量读取。

- DTO、新增或更新实体读取 [DTO 与映射](references/dto-mapping.md)。
- .NET 热点读取 [性能](references/performance.md)。
- EF Core、Dapper 或 SQL 行为读取 [查询](references/ef-sql.md)，执行计划与索引问题加读 [SQL Server](references/sql-server.md)。
- 并发、缓存、重试读取 [并发](references/concurrency.md)。
- Docker、Linux、日志读取 [运行环境](references/operations.md)。
- 抽取方法、Helper 或重构读取 [重构约定](references/refactoring.md)。

优先既有 ABP/Facade、Repository、UnitOfWork 和 ObjectMapper。复杂 SQL 的 IAppSqlServerRepository 在 DomainService.Share.App，先核实实现与消费者。保持已有 API、数据库、TraceId 和异常语义，变更须在需求范围内。未经明确要求不新增迁移或改变数据库结构。

编写 C# 默认保持逻辑内联，复杂拆分与真实复用按重构约定。业务关键逻辑用中文注释解释规则，新增公共类、方法、属性和静态成员补 XML 文档。查证类、字段、业务语义和映射，关键歧义暂停相关修改，非关键假设说明后继续。

涉及前端时使用工作区项目映射并读取前端规则，无已知路径才询问。报告只包含本次相关分析、改动、验证与限制，性能收益必须区分测量和推断。
