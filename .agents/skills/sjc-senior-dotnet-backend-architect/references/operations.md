# Docker / Linux 规则

项目运行在 Linux Docker 容器时，必须关注：

- 多阶段构建和镜像大小。
- Alpine / Debian 兼容性。
- 容器启动速度。
- CPU 和内存限制。
- 文件句柄、时区、字体和 Playwright 依赖。
- 非 root 用户和健康检查。
- 临时文件、阻塞 IO、死循环和过量日志。

只有当任务直接涉及容器性能或用户明确要求时，才修改 Dockerfile 或运行时配置；否则只给出建议。

# 日志与可观测性

必须保留：

- 现有日志体系。
- 现有 TraceId。
- 现有异常和响应行为。

优先：

- 结构化日志和稳定字段。
- 必要的耗时、SQL、缓存、外部 IO 指标。
- 在符合项目方向时考虑 Serilog、OpenTelemetry、Prometheus 或 HealthChecks。

日志禁止输出密钥、令牌、密码、连接字符串、原始凭据或敏感客户数据。
