# 第八轮记录：172 Dice 阶段的收敛决策

日期：2026-12-03
原始回复：`round-8-response.md`

## GPT 总判断

- 当前瓶颈已从“架构能力”转向“内容质量、实际使用率、线上稳定性”。
- 下一阶段目标：`172 Dice → 生产验收 → 重复度收敛 → 150～160 个高质量内容 → 再考虑扩充`。
- 不建议继续无目标地增加 Dice 数量。

## 架构

| 项目 | 优先级 | 决策 |
|---|---|---|
| 线上部署与异常诊断 | P0 | 必须做 |
| Dice 重复度审计 | P0 | 必须做 |
| 生命周期基类钩子 | P1 | 不全量迁移；先选 5 个代表类试点（Drone/Afterimage/ShadowWarrior/MagneticPulse/CounterBeat） |
| Combo 双份真相 | P1 | 先做一致性审计；新增 10 条 combo 或出现实际 Bug 再建单一数据源 |
| Listener 中央分发器 | P2 | 不做，等性能证据 |
| 反编译源码恢复 | P2 | 按需恢复，设停止线 |
| 多骰模式抽取验证 | P1 | 测试服验证 |

## 抽取

- 同档三选一、排除已持有、同档补位、一次重抽、保底默认关闭：全部保留。
- Ban、权重：暂不做。
- 多骰模式：已持有的单个 Dice 不再出现；**不要为了凑 combo 排除组合伙伴**；一个 combo 每回合最多激活一次；同一 Dice 多个 combo 需要明确优先级。
- 默认不自动弹卡有使用率风险，建议首次进服一次性提示 `!rtd` / `!rtd card on`。
- 保底等正式服运行两周、有分布数据后，先只开 `pity_epic`；`pity_legendary` 更谨慎。

## 重复度与删减

GPT 给出 10 个重复簇（持续回血、击杀回血、额外生命/防御、移速成长、复活、信息干扰、持续毒伤、黑洞/吸引、冻结/减速、死亡触发）。

处置：

- `InfoHole`：建议软禁用（与 Jammer/RadarJammer 重叠）。
- `PoisonBlade`：建议软禁用（与 Plague 重叠）。
- `GunHealer`：保留并重做为团队医疗（按 E 绑定受伤队友，命中敌人把部分治疗转给队友）。
- 第一轮软禁用 2～5 个、重做 3～5 个、确认同质后合并 3～6 个；长期目标 150～160，不硬删。

## 本地核对：combo 依赖

我对 172 个 dice 和 68 条 combo 做了脚本审计：

- 68 条 combo 无自配对、无重复 pair、无未知 dice（Registry 之前也通过）。
- **66 个 dice 没有参与任何 combo**，包括 `GunHealer`、`InfoHole`、`CounterBeat`、`Rally`、`Synced`、`NoExplosives`、`LastStand` 等。
- `PoisonBlade` **有 combo**：现有 `IceBeam+PoisonBlade = 霜毒双刃`。
- 因此 **`PoisonBlade` 不能直接软禁用**，否则 `霜毒双刃` 失效；需要先决定是否移除/重做该 combo，或把 PoisonBlade 保留到 combo 重做后再禁用。
- `InfoHole` 无 combo，软禁用安全。
- `GunHealer` 无 combo，重做不影响 combo。

这是对 GPT 第八轮建议的修正：它只按主题重叠判断 PoisonBlade，没有核对 combo 依赖。

## 新 dice（10 个候选）

`AmmoPact`、`CrossLoad`、`TacticalUndo`、`EchoMark`、`BreakPoint`、`WeaponPawn`、`DesperateDeal`、`FallbackPlan`、`Opportunist`、`CounterWindow`。

GPT 建议第一批：`CrossLoad`、`EchoMark`、`FallbackPlan`。
`CounterWindow` 与 `CounterBeat` 机制相似，暂缓。

我的补充：
- `AmmoPact` / `CrossLoad` 涉及武器实体、弹药同步、换枪竞态，风险高于 GPT 的“独立”评估；可放第二批。
- `TacticalUndo` 的“撤销状态”需要严格白名单，风险高，暂缓。
- `EchoMark`、`FallbackPlan` 最稳，适合先做。

## 新 combo（10 条候选）

`Afterimage+Skyline`、`SmokeVision+SmokeBomb`、`MagneticPulse+RepulsionField`、`Crouch+NoRecoil`、`GuardianAngel+Payback`、`Synced+ResetOnReload`、`Heaven+Satellite`、`DecoyDummy+ShadowWarrior`、`Rally+Priest`、`Disarm+ReturnToSender`。

GPT 推荐先验证：`MagneticPulse+RepulsionField`、`Afterimage+Skyline`、`DecoyDummy+ShadowWarrior`。

注意：`Crouch+NoRecoil` 在 GPT 第三轮曾被它自己列为“低优先级”，这里又出现；采用前先查重。以上 10 条必须与现有 68 条逐对比较后再进代码。

## 下一步

1. P0：测试服部署 CardChoice + CounterBeat；重复度审计；备份/回滚。
2. P1：68 条 combo 一致性审计；GunHealer 团队医疗重做；生命周期 5 个代表类试点；多骰模式规则。
3. P2：Listener 中央分发器、全量生命周期迁移、永久删大量 dice、复杂权重/Ban/保底、继续盲目扩数量。

正式服部署、启用 CardChoice/CounterBeat、改稀有度、永久删 dice、改已有 combo 效果，都必须等用户授权。
