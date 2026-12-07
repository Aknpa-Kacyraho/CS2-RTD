# Wolf 狼嚎重做

日期：2026-12-03
状态：`IMPLEMENTED · COMPILED · UNIT TESTED · IN-GAME VALIDATION PENDING`

## 改动

`Wolf` 保留“按狼队友数量获得 HP/甲/伤害/移速”，新增团队主动技：

- 按 E 发出狼嚎；
- 只统计 600 范围内、同队、存活的 Wolf 持有者（包括自己）；
- 至少 2 只狼才能生效；
- 响应者获得 4 秒 +20% 伤害、+20% 移速；
- 狼嚎冷却 20s；
- 死亡/断线/回合结束/移除清理 `WolfHowl` source 和冷却。

## 配置

```json
"wolf": {
  "enabled": true,
  "hp_per_wolf": 30,
  "armor_per_wolf": 30,
  "damage_per_wolf": 0.1,
  "speed_per_wolf": 0.1,
  "bonus_delay": 5,
  "howl_radius": 600,
  "howl_damage": 0.2,
  "howl_speed": 0.2,
  "howl_seconds": 4,
  "howl_cooldown": 20
}
```

## 代码

| 文件 | 改动 |
|---|---|
| `RollTheDice.Dices/Wolf.cs` | 新增 `OnPlayerButtonsChanged`、狼嚎范围/人数判定、`WolfHowl` buff、清理 |
| `RollTheDice.Configs/WolfConfig.cs` | 新增 howl 半径/伤害/移速/持续/冷却 |
| `lang/en.json` | 更新描述，新增狼嚎/响应/无狼群/冷却提示 |

## 验证

- 构建 0 warning / 0 error；
- RegistryTests 79/79；
- ConfigTests 43/43；
- lang JSON 解析通过。

## 游戏内待验证

- 狼嚎范围/同队/存活过滤；
- 至少 2 只狼的判定；
- `WolfHowl` 与 `Wolf` 被动、`WolfKing` combo 的叠加；
- 狼嚎期间死亡/断线/回合结束的清理；
- 是否需要音效/光环表现（当前只有文字）。
