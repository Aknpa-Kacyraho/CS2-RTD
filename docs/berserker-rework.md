# Berserker 主动狂暴重做

日期：2026-12-03
状态：`IMPLEMENTED · COMPILED · UNIT TESTED · IN-GAME VALIDATION PENDING`

## 改动

`Berserker` 保留“血量越低伤害越高”，新增主动风险选择：

- 血量低于 `rage_health_threshold`（默认 50%）时，按 E 进入狂暴；
- 狂暴期间额外伤害 `rage_bonus`（默认 +50%），持续 `rage_seconds`（默认 5s）；
- 狂暴结束进入虚弱：伤害 `-weakness`（默认 -15%），持续 `weakness_seconds`（默认 3s）；
- 狂暴冷却 `rage_cooldown`（默认 15s）；
- 血量高于阈值时按 E 会提示无法进入；
- 死亡/断线/回合结束/移除取消狂暴计时器并清理 Rage/Weak source。

## 配置

```json
"berserker": {
  "enabled": true,
  "max_multiplier": 4,
  "rage_health_threshold": 0.5,
  "rage_bonus": 0.5,
  "rage_seconds": 5,
  "weakness": 0.15,
  "weakness_seconds": 3,
  "rage_cooldown": 15
}
```

## 代码

| 文件 | 改动 |
|---|---|
| `RollTheDice.Dices/Berserker.cs` | 新增 `OnPlayerButtonsChanged`、Rage/Weak source、ScopedTimer、清理 |
| `RollTheDice.Configs/BerserkerConfig.cs` | 新增阈值/狂暴加成/持续/虚弱/冷却 |
| `lang/en.json` | 更新描述，新增狂暴/虚弱/血量过高/冷却提示 |

## 验证

- 构建 0 warning / 0 error；
- RegistryTests 79/79；
- ConfigTests 43/43；
- lang JSON 解析通过。

## 游戏内待验证

- 低血量按 E 的触发/提示；
- 狂暴与被动残血增伤叠加后的实际伤害；
- 虚弱 negative damage source 是否被统一伤害入口正确处理；
- 死亡/断线/回合结束是否清理 Rage/Weak；
- 与 `DamageMultiplier`、`Adrenaline` combo 的叠加是否过强。
