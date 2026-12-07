# Pope 神圣集结重做

日期：2026-12-03
状态：`IMPLEMENTED · COMPILED · UNIT TESTED · IN-GAME VALIDATION PENDING`

## 改动

`Pope` 保留全队 HP×2，新增团队防御主动技：

- 按 E 神圣集结；
- 500 范围内同队存活玩家（含自己）获得 5 秒 30% 减伤；
- 减伤走 `DamageReductionManager`，由主插件统一伤害入口应用；
- 冷却 20s；
- 没有队友时提示，不进入冷却；
- 死亡/断线/移除清理自己的 cooldown 与减伤 source。

## 配置

```json
"pope": {
  "enabled": true,
  "health_multiplier": 2,
  "aegis_radius": 500,
  "aegis_reduction": 0.3,
  "aegis_seconds": 5,
  "aegis_cooldown": 20
}
```

## 代码

| 文件 | 改动 |
|---|---|
| `RollTheDice.Dices/Pope.cs` | 新增 `OnPlayerButtonsChanged`、范围队友减伤、cooldown、清理 |
| `RollTheDice.Configs/PopeConfig.cs` | 新增 aegis 半径/减伤/持续/冷却 |
| `lang/en.json` | 更新描述，新增集结/无队友/冷却提示 |

## 验证

- 构建 0 warning / 0 error；
- RegistryTests 79/79；
- ConfigTests 43/43；
- lang JSON 解析通过。

## 游戏内待验证

- 500 范围内队友筛选；
- 减伤与 `Priest` combo、`Shield`、`GuardianAngel` 的叠加；
- 没有队友时不进冷却；
- 死亡/断线/回合结束的减伤清理；
- 是否需要视觉表现（当前只有文字）。
