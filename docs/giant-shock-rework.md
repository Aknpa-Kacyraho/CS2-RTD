# Giant 落地震波重做

日期：2026-12-03
状态：`IMPLEMENTED · COMPILED · UNIT TESTED · IN-GAME VALIDATION PENDING`

## 改动

`Giant` 保留体型极大化 + HP×4，新增落地震波：

- 记录下落最大速度；从空中落地且下落速度 ≥ `shock_min_fall_speed`（默认 600）时触发；
- 以落点为中心 `shock_radius`（默认 400）内敌人受到 `shock_damage`（默认 30）伤害；
- 震屏 `Effects.Shake`；
- 死亡/断线/回合结束清理下落状态。

## 配置

```json
"giant": {
  "enabled": true,
  "size_scale": 4,
  "health_multiplier": 4,
  "shock_min_fall_speed": 600,
  "shock_radius": 400,
  "shock_damage": 30
}
```

## 代码

| 文件 | 改动 |
|---|---|
| `RollTheDice.Dices/Giant.cs` | 新增 `OnTick` 落地检测、`DoShock`、下落状态清理 |
| `RollTheDice.Configs/GiantConfig.cs` | 新增震波速度/半径/伤害 |
| `lang/en.json` | 更新描述，新增落地震波提示 |

## 验证

- 构建 0 warning / 0 error；
- RegistryTests 79/79；
- ConfigTests 43/43；
- lang JSON 解析通过。

## 游戏内待验证

- `Flags & 1` 的落地判定是否稳定（跳跃/台阶/传送）；
- 下落速度阈值 600 是否合适；
- 震波伤害是否与 `HighGravity` 的落地震波重叠/过强；
- 直接扣血 vs `CommitSuicide` 的击杀归属；
- 巨大体型 + 震波是否造成地图碰撞/视角问题。
