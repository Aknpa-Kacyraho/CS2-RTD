# 第七轮记录：CounterBeat 最小实现

日期：2026-12-03
原始回复：`round-7-response.md`

## GPT 决策

- **现在实现，不部署**。等待 CardChoice 上线没有新增信息；CounterBeat 与 CardChoice 改动面不同，可以独立开发/测试。
- 状态定义为：`IMPLEMENTED → COMPILED → UNIT TESTED → IN-GAME VALIDATION PENDING`。
- 减伤走 `DamageReductionManager`，不直接改 `info.Damage`。
- 按键用 `pressed.HasFlag(PlayerButtons.Use)`，不需要 previous-buttons。
- 不需要 `NeedsBackgroundTick`。
- 四状态时间戳；窗口超时不进冷却。
- `GuardianAngel` 暂不改动，专项验证。
- 专属 FX 非必需。

## 实现

| 文件 | 内容 |
|---|---|
| `RollTheDice.Configs/CounterBeatConfig.cs` | 新增配置：窗口 0.5s / 减伤 40% / 持续 0.6s / 冷却 8s |
| `RollTheDice/DicesConfig.cs` | 新增 `counter_beat` 属性 |
| `RollTheDice.Dices/CounterBeat.cs` | 新增 dice：受击开窗、按 E 注册减伤、时间戳冷却、清理 |
| `RollTheDice.Configs/RarityConfig.cs` | `CounterBeat` 登记为 rare |
| `lang/en.json` | name / other / player / status 文案 |
| `tests/RollTheDice.RegistryTests/Program.cs` | `ExpectedDiceCount` 171 → 172 |

## 关键实现

- 触发条件：`info.Damage > 0`、victim 是 holder、未处于 `Invulnerability`、attacker 是真人且敌方、排除投掷物/燃烧（`Inflictor.DesignerName` 含 grenade/molotov/inferno）。
- 受击时只设置 `WindowUntil = now + 0.5`，不改本次伤害。
- 窗口内按 E：`DamageReductionManager.Register(player, "CounterBeat", 0.4f, cap: 0.4f, durationSeconds: 0.6f)`，清窗口，设 `CooldownUntil = now + 8`。
- 窗口外/冷却中按 E：不触发、不消耗冷却。
- 死亡/断线/回合结束：`Remove` / `OnHolderRemoved` / `Reset` 清状态并 `UnregisterBySteamId`。
- 不使用后台 tick；所有判断基于 `Server.CurrentTime` 时间戳。

## 验证

- 构建：0 warning / 0 error。
- RegistryTests：79/79，`types=172 configs=172 enabled=172 incomplete=0`。
- ConfigTests：43/43。
- 未验证（必须游戏内）：0.5s 窗口手感、40% 减伤实际生效、E 键边沿、与 `GuardianAngel`/`Thorns`/`ReverseCausality` 的交互、死亡/换回合清理、冷却显示。

## 下一步

- 不部署正式服。
- 有条件启动 dedicated 测试服时，先 `!givedice CounterBeat` 验证单 dice，再测试与 `GuardianAngel` 同场。
- CardChoice 的部署/测试服验收仍未执行，等授权。
