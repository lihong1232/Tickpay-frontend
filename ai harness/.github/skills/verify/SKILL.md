---
name: verify
description: 运行 harness 验证并按完成标准收尾任务。用于“验证”“检查是否完成”“收尾任务”。
---

1. 执行 `pwsh harness/verify.ps1`（或 `powershell -File harness/verify.ps1`），可用 `-Target api|front-end` 缩小范围。
2. 失败则定位并修复后重跑；同一问题两次修复无效则停止并说明。
3. 通过后逐项核对 `harness/definition-of-done.md`。
4. 在对应 `task/T-xxx` 的“验证结果”写摘要，状态改为 `done`；若该需求所有任务完成，将需求置为 `done`。
