# 完成标准（Definition of Done）

任务置为 `done` 前必须全部满足：

- [ ] 任务“验收标准”逐项满足
- [ ] 只修改了任务“范围”内的文件
- [ ] `harness/verify.ps1` 通过（后端编译；前端类型检查、lint、测试，若已存在）
- [ ] 接口变更已同步 `docs/api-contract.md`
- [ ] 新增 Service/Repository 已在 `DIConfig.cs` 注册
- [ ] 无硬编码密钥、无调试代码、无未使用的导入
- [ ] 用户输入已校验；SQL 使用参数化
- [ ] 任务文件“验证结果”已填写
