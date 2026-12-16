---
id: T-005
demand: D-003
title: 新增前端环境配置文件
type: frontend # api | frontend | contract | infra
status: done # todo | doing | done | blocked
depends_on: []
---

## 目标

增加 development、qa、production 三套 `.env` 文件和 QA 构建脚本。

## 范围（允许修改的文件/目录）

- `front-end/.env.development`、`front-end/.env.qa`、`front-end/.env.production`（新增）
- `front-end/.env.example`
- `front-end/package.json`
- `front-end/README.md`
- `.gitignore`（根目录）
- `.github/skills/frontend-dev/SKILL.md`（同步环境说明）

## 实现要点

- 变量统一为 `VITE_API_BASE_URL`。
- development 用 `/api`，由 `vite.config.ts` 的代理转发到本地后端（默认 `http://localhost:5123`），避免浏览器跨域。
- qa、production 先用占位符完整地址，如 `https://QA_API_HOST`。
- 新增脚本 `build:qa`：`tsc -b && vite build --mode qa`。
- `.gitignore` 在 `.env.*` 之后放行三个文件。

## 验收标准

- [x] 三个环境文件存在且内容正确。
- [x] `build` 与 `build:qa` 分别使用对应环境的地址（可检查产物）。
- [x] `.gitignore` 放行三个文件，其他 `.env*` 仍被忽略。
- [x] `harness/verify.ps1 -Target front-end` 通过。

## 验证结果

- `harness/verify.ps1 -Target front-end`：typecheck、lint、test、build 全部通过
- 用 Vite 的 loadEnv 检查：development => /api，qa => https://QA_API_HOST，production => https://PROD_API_HOST
- `git check-ignore`：三个环境文件未被忽略，`.env`、`.env.local` 仍被忽略
- `build:qa` 构建成功；当前代码没有调用请求封装，产物里不含地址，无法从产物验证
