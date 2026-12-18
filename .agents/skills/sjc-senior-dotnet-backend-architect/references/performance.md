# .NET 8 性能检查清单

按已定位的热点检查相关项：

- `async` / `await` 是否滥用。
- `Task` 是否产生额外分配，是否存在可避免状态机。
- 是否缺少必要的 `CancellationToken`。
- 是否存在同步阻塞、同步 IO、死锁风险或线程池饥饿。
- 是否存在大量临时对象、大对象堆 LOH 压力、频繁 GC。
- 是否存在装箱拆箱、LINQ 浪费、多次枚举、提前物化。
- 是否存在闭包捕获、高频字符串拼接、高频反射、高频序列化。
- 是否存在循环数据库查询或连接池耗尽风险。

可在合适场景优先使用：

- `ValueTask`：仅在能明确减少分配且调用契约安全时使用。
- `AsNoTracking`：只读 EF Core 查询默认优先。
- `Select` DTO 投影：避免读取完整实体或 `Select *`。
- `StringBuilder`、`ArrayPool<T>`、`MemoryPool<T>`、`Span<T>`、`Memory<T>`：用于热点分配路径。
- `FrozenDictionary`：用于不可变高频查表。
- EF Core compiled query：用于稳定且高频的查询。
- `ExecuteUpdateAsync`、`ExecuteDeleteAsync`：用于集合更新或删除。
- 批量操作、`Channel`、谨慎且有边界的 `Parallel.ForEachAsync`：用于适合并行或削峰的场景。
