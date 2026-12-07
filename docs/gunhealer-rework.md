# GunHealer 团队医疗重做

日期：2026-12-03
状态：`IMPLEMENTED · COMPILED · UNIT TESTED · IN-GAME VALIDATION PENDING`

## 改动

`GunHealer` 从“命中敌人回 5 HP”的纯个人续航，改为可主动支援的团队医疗：

- 保留命中敌人自回血 `heal_per_hit`（默认 5 HP）。
- **按 E** 链接最近的受伤队友（必须同队、存活、HP 未满、在 `link_range` 内）。
- 链接持续 `link_seconds`（默认 10s）；期间命中敌人额外给队友 `link_heal_per_hit`（默认 8 HP）。
- 链接冷却 `link_cooldown`（默认 8s）。
- 目标死亡/断线/超出范围/链接过期时自动断开，并提示。
- `Remove` / `Reset` / `OnHolderRemoved` 清理链接状态。

## 配置

```json
"gun_healer": {
  "enabled": true,
  "heal_per_hit": 5,
  "link_heal_per_hit": 8,
  "link_range": 500,
  "link_seconds": 10,
  "link_cooldown": 8
}
```

## 代码

| 文件 | 改动 |
|---|---|
| `RollTheDice.Dices/GunHealer.cs` | 新增 `LinkState`、`OnPlayerButtonsChanged`、最近受伤队友查找、链接治疗/断开 |
| `RollTheDice.Configs/GunHealerConfig.cs` | 新增链接治疗量/范围/持续/冷却 |
| `lang/en.json` | 更新描述，新增 status / no_target / cooldown / link_broken |

## 验证

- 构建 0 warning / 0 error；
- RegistryTests 79/79；
- ConfigTests 43/43；
- lang JSON 解析通过。

## 游戏内待验证

- 按 E 选目标是否稳定（距离、队友列表、死亡过滤）；
- 链接期间命中敌人时队友实际回血；
- 目标死亡/断线/超范围/过期时链接是否断开且提示；
- 与 `Priest`（攻击队友治疗）、`Vampire`（吸血）同场时的体感区分；
- 医疗链接是否需要 CBeam 视觉表现（当前只有文字提示）。
