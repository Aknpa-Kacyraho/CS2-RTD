# 新 Combo：时空漫游（Afterimage + Skyline）

日期：2026-12-03
状态：`IMPLEMENTED · COMPILED · UNIT TESTED · IN-GAME VALIDATION PENDING`

## 行为

- 当玩家（或其队友）持有 `Skyline` 时，`Afterimage` 的时空回溯成功后：
  - 给回溯者一次 **2 秒飞行**（`MoveLockManager` 的 `MOVETYPE_NOCLIP`，scope `Skyline`）；
  - 聊天播报 `时空漫游：回溯后获得 2 秒飞行！`；
  - 同时按 `Skyline` 的冷却记录，避免 combo 被无限触发；
  - 如果同时有 `NoRecoil`，沿用 Skyline 的零后坐逻辑。

## 代码

| 文件 | 改动 |
|---|---|
| `RollTheDice.Dices/Afterimage.cs` | 回溯成功后检测 `DiceSynergy.HasPartner(player, "Skyline")`，调用 `Skyline.StartComboFlight` |
| `RollTheDice.Dices/Skyline.cs` | 新增 `StartComboFlight` / `NeedsBackgroundTick`；`Reset` 按 `_flightEndTime` 清理非持有者的 combo 飞行 |
| `RollTheDice.Utils/DiceSynergy.cs` | 新增 `Afterimage + Skyline = 时空漫游`（68 → 69） |
| `tests/RollTheDice.RegistryTests/Program.cs` | combo 断言 68 → 69 |

## 为什么不是数值叠加

- 不是给移速/伤害加百分比，而是把“回溯”与“飞行”串成一次位置操作链；
- combo 飞行不要求回溯者本人持有 Skyline（队友持有即可），是团队协作型触发；
- 失败/重复触发受 Skyline 冷却和 `_flightEndTime` 保护。

## 验证

- 构建 0 warning / 0 error；
- RegistryTests 79/79（`types=173 configs=173 enabled=173 combos=69 incomplete=0`）；
- ConfigTests 43/43。

## 游戏内待验证

- 回溯后飞行 2 秒的手感；
- 飞行结束/死亡/断线/回合结束是否恢复 `MOVETYPE_WALK`；
- 队友持有 Skyline、自己持有 Afterimage 的跨玩家触发；
- 与 `NoRecoil` combo 的叠加；
- combo 播报是否重复/刷屏。
