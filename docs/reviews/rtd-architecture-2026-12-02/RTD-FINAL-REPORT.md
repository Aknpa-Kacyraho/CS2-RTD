# RollTheDice 最终评审报告

日期：2026-12-03
仓库：`插件源文件/cs2-RollTheDice-main`（本地领先 GitHub `Aknpa-Kacyraho/CS2-RTD` 的上游状态）
评审：本地代码审计 + 九轮 ChatGPT 网页评审（记录在 `docs/reviews/rtd-architecture-2026-12-02/`）

## 一、结论摘要

1. **架构不需要推倒重来**。运行时已经能承载 173 个 dice；Registry、CardChoice、软禁用、CounterBeat、EchoMark 已落地。剩余的是 P1/P2 维护项，不是阻塞项。
2. **抽取方式已经改变并且够用**。从“全池随机抽 1 个”改为“先定稀有度，再同档三选一”；默认不自动弹卡，玩家用 `!rtd card on` 主动开启；每回合一次免费重抽；保底默认关闭。
3. **重复度存在，但不需要硬删 173 个**。真正建议第一轮软禁用的只有 `InfoHole`；`PoisonBlade` 因 `IceBeam+PoisonBlade` combo 依赖，不能直接禁；`GunHealer` 保留重做。
4. **长期目标 150～160 个高质量抽取内容**，不是硬性数量 KPI；不为了凑数删除有独立机制的 dice。
5. **新内容优先做“新动词”而不是新数值**。CounterBeat、EchoMark 已实现；下一批建议 `FallbackPlan`、`CrossLoad`；新 combo 先验证 3 条。

## 二、已完成（代码 + 测试）

| 改动 | 文件 | 状态 |
|---|---|---|
| 删除 4 个无引用虚属性 | `DiceBlueprint.cs` | 已完成 |
| `rarity.disabled_dice` 软禁用 | `RarityConfig.cs`、`RollTheDice.DicePool.cs` | 已完成 |
| Registry 结构化 + `registry.strict` | `DiceRegistry.cs`、`RegistryConfig.cs` | 已完成 |
| CardChoice 同档三选一 + 排除已持有 + 重抽 + 保底 | `RollTheDice.CardChoice.cs`、`CardChoiceConfig.cs` | 已完成 |
| 默认不自动弹卡 + `!rtd card on/off` | `PlayerConfig.cs`、`RollTheDice.cs`、`Help.cs` | 已完成 |
| `CounterBeat` 新 dice | `CounterBeat.cs`、`CounterBeatConfig.cs`、`DicesConfig.cs`、`RarityConfig.cs` | 已完成 |
| `EchoMark` 新 dice | `EchoMark.cs`、`EchoMarkConfig.cs`、`DicesConfig.cs`、`RarityConfig.cs` | 已完成 |
| 兼容性/登记测试 | `RegistryTests`、`ConfigTests` | 79/79、43/43 |

构建：0 warning / 0 error。
未部署：正式服仍是 12-01 旧 DLL；部署配置未修改。

## 三、架构：还需要什么

| 项目 | 优先级 | 结论 |
|---|---|---|
| 部署与异常诊断 | P0 | 下一步必须做 |
| Dice 重复度审计 | P0 | 已交付 `DICE-AUDIT.md`、`COMBO-AUDIT.md` |
| 生命周期基类 | P1 | 不全量迁移；先选 Drone/Afterimage/ShadowWarrior/MagneticPulse/CounterBeat 试点 |
| Combo 双份真相 | P1 | 已做一致性审计（0 自配对/0 重复/0 未知）；暂不重写数据层 |
| Listener 中央分发器 | P2 | 不做，等性能证据 |
| 反编译源码 | P2 | 按需局部恢复，不全量重写 |
| 多骰模式规则 | P1 | 已持有单个 dice 不出现；不要排除 combo 伙伴；一个 combo 每回合最多一次 |

## 四、抽取方式

保留：

- 先按 `tier_weights` 定稀有度，再同档三选一（最终获得概率仍是 70/20/6/2/2）。
- 排除已持有；同档不足用已持有补位并标注。
- 每回合一次免费重抽。
- `pity_epic` / `pity_legendary` 默认 0。

暂不做：

- 玩家自定义 Ban。
- 复杂权重系统。
- 默认全服自动弹卡（会打扰不想选卡的玩家）。

待观察：

- 默认不自动弹卡的使用率；建议首次进服一次性提示 `!rtd` / `!rtd card on`。
- 正式服跑两周后再考虑只开 `pity_epic`。

## 五、重复度与删减

审计数据：

- 173 个 dice，68 条 combo。
- 66 个 dice 不参与任何 combo（不等于该删）。
- 68 条 combo：无自配对、无重复配对、无未知 dice、无同名 combo。

处置：

| Dice | 处置 | 理由 |
|---|---|---|
| `InfoHole` | 软禁用候选 | 无 combo；与 `Jammer`/`RadarJammer` 信息干扰重叠 |
| `PoisonBlade` | 待定 | 有 `IceBeam+PoisonBlade = 霜毒双刃`；先处理 combo 再禁用 |
| `GunHealer` | 保留重做 | 无 combo；个人回血太像吸血，改为团队医疗 |

建议第一轮只软禁用 `InfoHole`（已写入 `RarityConfig.DisabledDice` 默认值，可逆）：

```json
"rarity": {
  "disabled_dice": ["InfoHole"]
}
```

长期 150～160 是内容质量目标；不硬删、不为了凑数删有独立机制的 dice。

## 六、新 dice / combo

已实现：`CounterBeat`（受击 0.5s 内按 E，0.6s 40% 减伤，8s 冷却，纯防御）、`EchoMark`（伤害后按 E 标记，记录 5s 内伤害并反馈）。

下一批候选（未实现）：

| 批次 | Dice | 说明 |
|---|---|---|
| 第一批 | `EchoMark`、`FallbackPlan`、`CrossLoad` | `EchoMark` 伤害记录标记；`FallbackPlan` 预设备用武器；`CrossLoad` 队友弹药转移 |
| 第二批 | `AmmoPact`、`BreakPoint`、`Opportunist` | 涉及武器/弹药/换弹状态 |
| 第三批 | `TacticalUndo`、`WeaponPawn`、`DesperateDeal` | 生命周期/状态一致性复杂 |
| 暂缓 | `CounterWindow` | 与 CounterBeat 机制相似 |

新 combo 先验证 3 条：

1. `MagneticPulse+RepulsionField` = 磁暴核心
2. `Afterimage+Skyline` = 时空漫游
3. `DecoyDummy+ShadowWarrior` = 双重幻象

其余 7 条必须与现有 68 条逐对比较后再进入代码。

## 七、未完成 / 待授权

必须等用户授权：

- 部署正式服 DLL / 重启正式服。
- 修改正式服配置（`card_choice.enabled`、`disabled_dice`、`dice_tier` 的 CounterBeat）。
- 启用 CardChoice / CounterBeat。
- 修改 dice 稀有度。
- 永久删除 dice。
- 修改已有 combo 效果。

可以不做授权、但尚未执行：

- `GunHealer` 团队医疗重做。
- 第一批 3 个新 dice。
- 3 条新 combo 的实现与游戏内验证。
- 生命周期 5 个代表类试点。

## 八、文档索引

- `DICE-AUDIT.md`：173 dice 逐行审计。
- `COMBO-AUDIT.md`：68 条配对与依赖。
- `OPTIMIZATION-REPORT.md`：已实施优化清单。
- `ROLLOUT-CHECKLIST.md`：部署/验证/回滚步骤。
- `ROUND-3-NOTES.md` ~ `ROUND-9-NOTES.md`：各轮 GPT 讨论纪要。
- `round-*-response.md`：原始回复。

## 九、最终判断

现在最值得投入的不是把 173 个 dice 做成 200 个，而是：

```text
173 dice → 生产验收 → 重复度收敛 → 150～160 个高质量内容 → 再考虑扩充
```

代码测试通过不等于线上验收通过；正式服仍是 12-01 旧 DLL。下一步只有两个选项：

1. 授权测试服/正式服部署，先验证 CardChoice + CounterBeat；
2. 指定一个内容方向（`GunHealer` 重做 / 第一批新 dice / 3 条新 combo），我继续实现，不部署。

在没有新授权或新选择的情况下，重复问“接下来怎么做”不会产生新的工程信息。
