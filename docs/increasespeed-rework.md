# IncreaseSpeed 冲刺重做

日期：2026-12-03
状态：`IMPLEMENTED · COMPILED · UNIT TESTED · IN-GAME VALIDATION PENDING`

## 改动

`IncreaseSpeed` 保留原来的“持续移动积累移速”，新增主动冲刺：

- 累计移速加成达到 `dash_threshold`（默认 0.25）后，按 E 可消耗 `dash_cost` 冲刺；
- 冲刺期间额外 `dash_bonus`（默认 0.8）移速，持续 `dash_seconds`（默认 0.35s）；
- 冲刺冷却 `dash_cooldown`（默认 3s）；
- 必须正在移动（水平速度 > 30）才能冲刺；
- 受击仍会清空积累并移除冲刺加成；
- 每 tick 同步 `VelocityModifier`，保证临时冲刺 source 到期后回落。

## 配置

```json
"increase_speed": {
  "enabled": true,
  "max_bonus": 0.5,
  "gain_per_second": 0.1,
  "dash_threshold": 0.25,
  "dash_cost": 0.25,
  "dash_bonus": 0.8,
  "dash_seconds": 0.35,
  "dash_cooldown": 3
}
```

## 代码

| 文件 | 改动 |
|---|---|
| `RollTheDice.Dices/IncreaseSpeed.cs` | 新增 `OnPlayerButtonsChanged`、冲刺状态/冷却、临时 Speed source、清理 |
| `RollTheDice.Configs/IncreaseSpeedConfig.cs` | 新增冲刺阈值/消耗/加成/持续/冷却 |
| `lang/en.json` | 更新描述，新增冲刺/不足/需移动/冷却提示 |

## 验证

- 构建 0 warning / 0 error；
- RegistryTests 79/79；
- ConfigTests 43/43；
- lang JSON 解析通过。

## 游戏内待验证

- 冲刺是否真的产生可感知的位移（当前只放大 `VelocityModifier`，不直接改 `AbsVelocity`）；
- 与 `Karma`、`Overheat`、`SpeedOnKill`、`Combo` 等 Speed source 叠加后的实际上限；
- 冲刺期间受击/死亡/断线/回合结束是否正确清理；
- `WriteSpeed` 每 tick 写入对其它移速 dice 是否有回弹/抖动。
