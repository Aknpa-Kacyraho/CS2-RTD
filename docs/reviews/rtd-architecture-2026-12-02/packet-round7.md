# 第七轮：是否现在实现 CounterBeat，以及最小实现方案

## 现状

- CardChoice 的 C 方案（默认不自动弹卡 + `!rtd card on/off`）已实现，Step 1 兼容性测试完成：ConfigTests 43/43、RegistryTests 79/79、构建 0/0。
- 仍未部署，正式服是 12-01 旧 DLL。
- 用户已经连续多次要求“讨论接下来怎么做”，但未授权部署。继续等上线没有新信息，所以考虑先做不依赖部署的内容：CounterBeat。
- 你在第五轮给过参数：0.5s 触发窗口、40% 减伤、0.6s 持续、8s 冷却、纯防御不做反伤、窗口外按 E 不消耗冷却。第六轮说 CounterBeat 暂缓，等 CardChoice 上线稳定。

## 本地代码事实（请据此修正设计）

- 伤害统一入口 `OnPlayerTakeDamagePreCentral`：先 `Invulnerability`（置 0），再 attacker 的 `DamageBonusManager`，再 victim 的 `DamageReductionManager`（`info.Damage *= 1 - reduction`），最后 `DiceEffects`。
- `DamageReductionManager.Register(player, source, percentage, cap, durationSeconds)` 只是注册到 `StackingBonusManager`，由统一入口应用；不直接改 `info.Damage`。
- `GuardianAngel` 自己直接改 `info.Damage` 并返回 `Handled`；`Thorns`/`ReverseCausality` 也各自注册伤害钩子。各 dice 钩子的执行顺序取决于初始化顺序，不是固定优先级。
- `OnPlayerButtonsChanged(player, pressed, released)`：现有 `Afterimage`/`Countdown`/`Excalibur` 用 `pressed.HasFlag(PlayerButtons.Use)` 判断按下，`released` 判断松开；没有额外的 previous-buttons 记录。
- `info.Inflictor?.Value.DesignerName` 可用于判断投掷物：`hegrenade_projectile`、`molotov_projectile`、`flashbang_projectile`、`smokegrenade_projectile`、`decoy_projectile`；燃烧区域是 `inferno`。
- `DiceBlueprint.NeedsBackgroundTick` 默认 false；现有 dice 用时间戳惰性判断，不需要后台 tick。

## 问题

1. **现在实现 CounterBeat 是否合理**？只代码 + 编译 + 测试，不部署。还是坚持等 CardChoice 上线后再做？
2. **减伤实现**：用 `DamageReductionManager.Register(player, "CounterBeat", 0.40f, cap: 0.40f, durationSeconds: 0.6f)`，还是在 `OnPlayerTakeDamagePre` 里直接改 `info.Damage`？前者会被统一入口应用，后者可能与统一入口/其它 dice 重复。请给明确选择。
3. **触发窗口**：在 `OnPlayerTakeDamagePre` 中看到有效敌方真人伤害时设置 `WindowUntil = now + 0.5`；需要排除：
   - BOT / HLTV / 队友 / 自己；
   - `Invulnerability.IsInvulnerable(victim)`；
   - `info.Damage <= 0`；
   - 投掷物/燃烧（用 `Inflictor.DesignerName`）。
   这些排除条件够不够？有没有遗漏？
4. **按键**：用 `pressed.HasFlag(PlayerButtons.Use)` 是否就是可靠的上升沿？如果玩家一直按住 E，`OnPlayerButtonsChanged` 会重复触发吗？需不需要自己记录 previous buttons？
5. **状态机**：`Idle -> WindowOpen(0.5s) -> Active(0.6s) -> Cooldown(8s) -> Idle`；窗口超时不进冷却；死亡/换回合/断线清状态；冷却不跨回合。是否同意？
6. **减伤与 GuardianAngel 的交互**：如果同一次致命伤害同时触发 GuardianAngel 和 CounterBeat，哪个优先？CounterBeat 的减伤会不会让 GuardianAngel 的“致命判定”失效？
7. **登记与测试**：新增 dice 需要 Dice 类 / Config 类 / `DicesConfig` 属性 / lang / rarity / RegistryTests 的 `ExpectedDiceCount` 171→172。还有没有容易漏的？`DiceFxTable` 缺 fx 只计数，是否可以不配专属粒子？

## 输出要求

- 给“现在做 / 不做”的明确决策。
- 给最终参数表和状态机。
- 给一个最小文件清单（新增/修改哪些文件）。
- 明确哪些风险必须在游戏内验证，不能靠单测。
- 不要建议部署正式服。
