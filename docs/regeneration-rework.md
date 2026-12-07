# Regeneration 主动治疗重做

日期：2026-12-03
状态：`IMPLEMENTED · COMPILED · UNIT TESTED · IN-GAME VALIDATION PENDING`

## 改动

`Regeneration` 保留脱战持续回血，新增主动治疗：

- 按 E 进入 2 秒引导；
- 移动（水平速度 > 100）、开火、受击会中断；
- 完成后治疗自己与 400 范围内同队存活队友，每次 25 HP；
- 冷却 12 秒；被打断只锁 2 秒，不吞满冷却；
- 与 `JumpHeal` 的“生命律动”combo 保留（脱战判定减半）。

## 配置

```json
"regeneration": {
  "enabled": true,
  "out_of_combat_seconds": 2,
  "heal_per_second": 6,
  "active_heal": 25,
  "active_radius": 400,
  "channel_seconds": 2,
  "active_cooldown": 12
}
```

## 代码

| 文件 | 改动 |
|---|---|
| `RollTheDice.Dices/Regeneration.cs` | 新增 `ChannelState`、`OnPlayerButtonsChanged`、引导/打断/范围治疗、清理 |
| `RollTheDice.Configs/RegenerationConfig.cs` | 新增 `active_heal` / `active_radius` / `channel_seconds` / `active_cooldown` |
| `lang/en.json` | 更新描述，新增 channel/complete/cancel/cooldown |

## 验证

- 构建 0 warning / 0 error；
- RegistryTests 79/79；
- ConfigTests 43/43；
- lang JSON 解析通过。

## 游戏内待验证

- 引导期间移动/开火/受击是否可靠打断；
- 范围治疗是否只作用于同队存活玩家；
- 与 GunHealer 的团队医疗定位是否区分得开；
- 脱战被动回血与主动引导是否会同时触发、是否过强；
- 引导提示是否刷屏。
