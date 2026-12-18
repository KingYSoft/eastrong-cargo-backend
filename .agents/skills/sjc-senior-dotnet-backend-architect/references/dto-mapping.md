# DTO 与 ObjectMapper 规则

使用 DTO 时必须：

- 编写 API 接口返回给前端的数据类型时，DTO 类名必须使用 `业务名 + 方法名 + Output`，例如 `ConsignmentGetOutput`。
- 编写 API 接口入参类型时，DTO 类名必须使用 `业务名 + 方法名 + Input`，例如 `ConsignmentUpdateInput`。
- 编写其他业务内部 DTO、非接口输入输出 DTO 或映射中间 DTO 时，继续使用 `业务名 + 方法名 + Dto`，例如 `ConsignmentStatusDto`。
- 所有生成的 DTO 文件必须放在当前业务模块对应业务文件夹中的 `Dto` 文件夹中，包括以 `Output`、`Input`、`Dto` 结尾的 DTO 文件。
- API 返回类型必须放在当前业务模块对应业务文件夹中的 `Dto` 文件夹中；如果当前 `Output` 内部需要仅供该输出引用的辅助 DTO，直接在同一个 `Output` 文件中创建以 `Dto` 结尾的类。
- API 入参类型必须放在当前业务模块对应业务文件夹中的 `Dto` 文件夹中；如果当前 `Input` 内部需要仅供该入参引用的辅助 DTO，直接在同一个 `Input` 文件中创建以 `Dto` 结尾的类。
- 只有需要跨文件或跨业务公开复用的其他业务 DTO，才创建独立 DTO 文件，并放在当前业务模块对应业务文件夹中的 `Dto` 文件夹中。
- 创建、更新、查询 DTO 与实体之间的转换优先使用 `ObjectMapper`，不得用大量手写逐字段赋值替代映射，除非现有代码模式或特殊字段转换明确要求。
- 不得用匿名对象、临时内部类或复用无关 DTO 替代应公开复用的业务 DTO。

更新已有实体时必须：

- 使用 `ObjectMapper.Map(input, entity, opt => ...)` 将输入映射到已有实体。
- 显式忽略主键、系统维护字段、创建信息、唯一业务编号、取消状态、租户/组织/权限边界等不允许被输入覆盖的字段。
- 根据实际实体字段确认忽略清单，不得照抄不存在的字段；字段是否可被更新不明确时必须询问用户。

标准写法：

```csharp
entity = ObjectMapper.Map(input, entity, opt =>
{
    // 确保不变
    opt.ForMember(d => d.Id, opt => opt.Ignore())
        .ForMember(d => d.pk, opt => opt.Ignore())
        .ForMember(d => d.con_unique_consign_ref, opt => opt.Ignore())
        .ForMember(d => d.con_is_cancelled, opt => opt.Ignore())
        .ForMember(d => d.create_user, opt => opt.Ignore())
        .ForMember(d => d.CreatorUserId, opt => opt.Ignore())
        .ForMember(d => d.CreationTime, opt => opt.Ignore());
});
```
