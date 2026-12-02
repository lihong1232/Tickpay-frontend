# 开发工作流

```mermaid
flowchart LR
  D[demand ready] --> S[demand-to-task 拆分]
  S --> T[task todo]
  T --> C[更新 docs/api-contract.md]
  C --> B[后端实现]
  B --> F[前端实现]
  F --> V[harness/verify.ps1]
  V -->|失败| B
  V -->|通过| Done[task done]
```

## 阶段规则

1. **拆分**：每个任务含目标、范围、验收标准；任务间用 `depends_on` 表达顺序。
2. **契约先行**：接口变化先写入 `docs/api-contract.md`（路径、方法、参数、返回 `ApiResult<T>`）。
3. **后端**：Controller → Service(+接口) → Repository(+接口) → `DIConfig.cs` 注册。
4. **前端**：类型 → API 封装 → hooks → 组件/页面。
5. **验证**：运行 `harness/verify.ps1`；失败则修复，同一问题两次修复失败则停下并说明阻塞。
6. **收尾**：回填任务“验证结果”，更新状态。

## 阻塞处理

任务状态置为 `blocked`，在任务文件末尾写明原因与需要的人工决策。
