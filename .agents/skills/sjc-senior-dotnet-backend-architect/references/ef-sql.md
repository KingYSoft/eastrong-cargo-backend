# EF Core 优化规则

重点分析：

- N+1 查询。
- `Include` 过多或 Include 地狱。
- 客户端计算。
- 过早 `ToList`、`AsEnumerable` 或重复物化。
- 只读场景 tracking 泄漏。
- 高频 `SaveChanges`。
- 查询缓存失效和不稳定查询形状。
- `GroupBy`、分页、Join、`Any`、`Count`、`Distinct`、`OrderBy`、`Skip/Take`。
- 大表查询和跨层泄漏 `IQueryable`。

复杂 SQL 查询规则：

- 复杂查询优先使用 `IAppSqlServerRepository`（Dapper）实现，而不是强行用 EF Core LINQ 表达。
- 适用复杂查询包括：多表 Join、动态筛选、复杂排序、分页总数合并查询、报表/统计、窗口函数、CTE、`UNION`、需要精确控制 SQL 形状或执行计划的查询。
- 简单按主键、单表少量条件、实体生命周期相关的 CRUD，继续优先使用现有 Repository / EF Core 模式。
- 使用 `IAppSqlServerRepository` 时必须通过构造函数注入，参数类型使用 `SjcEBooking.DomainService.Share.App.IAppSqlServerRepository`。
- SQL 参数必须使用 `Dapper.DynamicParameters` 或匿名参数对象，不得拼接用户输入；动态列名、排序字段、筛选字段必须白名单映射后再拼入 SQL。
- 查询结果必须投影到明确 DTO / Output 类型，不得返回 `dynamic`、匿名对象或完整实体替代 API 输出。
- 分页查询需要总数和列表时，优先使用 `QueryMultipleAsync` 在一次数据库往返中返回 `COUNT` 和分页数据。
- 写操作只有在确实需要原生 SQL 或批量语句时才使用 `ExecuteAsync`；普通实体创建、更新、删除仍按现有仓储和 UnitOfWork 约定执行。

在保持事务、计数粒度和业务结果一致的前提下按证据优化：

- 避免 `Select *`，只投影 API 需要的字段。
- 避免过量 `Include`，优先使用精确 DTO 投影。
- 将循环查库改为集合查询。
- 大数据量分页避免深度 offset 分页，必要时建议 seek/keyset pagination。
- 保证谓词可被 SQL 翻译。
- 存在性检查使用 `Any`，只有确实需要总数时才使用 `Count`。
- 合并写入前核实事务和下游读写顺序，不能仅为减少 SaveChanges 改变语义。

当任务涉及 SQL 行为时，必须说明：

- 当前 SQL 或预期 SQL 形状。
- 有证据的慢因与尚待验证的假设。
- 优化后 SQL 形状。
- 索引建议。
- 实测收益，或标为待验证的预估及测量方法。
- 副作用和兼容性风险。
