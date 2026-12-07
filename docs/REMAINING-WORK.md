# RollTheDice 收尾清单

日期：2026-12-07
状态：`CODE/DOCS/DEPLOY FINALIZING · LIVE VALIDATION PENDING`

## 本轮收尾目标

把代码、配置、文档层面能完成的项目全部完成；需要真人客户端/多人对局的项目单独列出，不冒充完成。

## 已完成的代码批次

| 批次 | 内容 | 版本 |
|---|---|---|
| 架构/抽取 | Registry、CardChoice 三选一、`!rtd combo`、MVP、软/硬保底 | 1.5.0 / 1.6.0 |
| 可点击卡片 | PanoramaManager + 工坊 UI addon 3849987613 + CenterHtml 回退 | 1.5.0 |
| Phoenix/HighGravity | `DiceDamage` 统一入口、world damage、每回合一次 | 1.5.0 |
| Dice 质量批次 0 | `InfiniteAmmo` | 1.5.0 |
| Dice 质量批次 1 | `Capitalist`、`JumpHeal`、`PistolMaster`、`PoisonBlade` | 1.6.1 |
| Dice 质量批次 2 | `Thorns`、`Frostmourne`、`Echo` | 1.6.2 |
| Dice 质量批次 3 | `Prophet`（多段防护）、`NoExplosives`（主动力场）、`Jammer`（主动窗口） | 1.7.0 |
| Dice 质量批次 4 | `Lucky`、`Lottery`、`IronHead`、`Bank` | 1.7.1 |

## 本轮收尾完成

- [x] `Prophet`：0.25 秒抵挡冷却，避免霰弹枪/多段伤害一发消耗多层。
- [x] `NoExplosives`：被动 200 范围 + 主动 E 3 秒 500 范围，CD 20s。
- [x] `Jammer`：移除永久 HUD 屏蔽；被动移速 +10%；主动 E 3 秒范围干扰，CD 20s。
- [x] `Lucky`：幸运币按 E 兑现。
- [x] `Lottery`：按 E 押注/击杀返奖。
- [x] `IronHead`：爆头减伤 + 身体变脆取舍。
- [x] `Bank`：按 E 主动资助 + 利息。
- [x] 构建、Registry、Config、lang 重复键、dedicated 加载。
- [x] 部署 DLL/lang/config。
- [x] GitHub 提交 + tag。

## 必须真人验证（无法由代码完成）

| 项目 | 验证方式 |
|---|---|
| 可点击卡片 | 订阅工坊 3849987613，`!rtd cardhud`，点击 */
| MAM 自动下发 | dedicated + 新客户端连接，确认 addon 下载 |
| 双人卡片隔离 | A/B 同时打开，文本/显隐互不影响 |
| Phoenix 免死 | 枪械/爆炸/摔落/世界伤害各一次 |
| HighGravity 摔落免疫 | 高处落地不掉血、震波触发 |
| MVP 额外骰子 | 拿到 MVP，下回合确认多 1 个 |
| Wolf opt-in | A 开 `!rtd pack on`，B 狼嚎，确认只影响 A |
| 保底体感 | 连续多局统计 legendary/combo 出现频率 |
| Dice 质量批次 1/2/3 | 每个 dice 至少触发/结束/死亡清理各一次 |

## 已评估、无需继续改的项

- `Fool`：已有连续 3 次未命中后必中 + 无敌，保留。
- `SniperElite`：开镜蓄力本身有取舍，保留。
- `DeagleKing`：沙鹰爆头回血，保留。
- `RadarJammer`：击杀触发，有交互，保留。
- `InfoHole`：默认软禁用，保留。
- 其他纯数值 dice：已通过 Registry 审计，不再逐个加主动技。

## 回滚

- 配置：`D:\Works\CS2\备份\rtd_deploy_20261207\RollTheDice.json`
- DLL：`D:\Works\CS2\备份\rtd_deploy_20261203\`
- 源码：git tag `v1.6.2` / `v1.7.0`
