# RollTheDice 接下来两周：执行清单

日期：2026-12-03
依据：第四轮 GPT 评审 `round-4-response.md` + 本地环境核对

## 原则

代码部署、功能启用、内容调整是三个风险窗口，不合并成一次上线：

1. D1-D2：只部署 DLL，`card_choice.enabled=false`。
2. D3-D7：CardChoice 小范围验证 → 全服。
3. D8-D12：软禁用分批。
4. D13-D14：CounterBeat 最小实现（不急着发布）。

## 新增 dice 的部署登记（CounterBeat）

`RollTheDice.json` 的 `dices` 是显式配置，新增 dice 必须补两处（源码里的默认 `DiceTier` 不会自动进已有配置文件）：

```json
"dices": {
  "counter_beat": { "enabled": true },
  "rarity": {
    "dice_tier": { "CounterBeat": "rare" }
  }
}
```

只加 `counter_beat` 而不加 `dice_tier`：Registry 会报 `CounterBeat has no rarity tier`，实际抽取档位回落到 common。

## D1：部署 DLL（CardChoice 关闭）**部署前备份**（工作区内）：

```powershell
$css = "D:\Soft\Steam\steamapps\common\Counter-Strike Global Offensive\game\csgo\addons\counterstrikesharp"
$backup = "D:\Works\CS2\备份\rtd_rollout_20261203"
New-Item -ItemType Directory -Force -Path $backup | Out-Null
Copy-Item "$css\plugins\RollTheDice\RollTheDice.dll" "$backup\RollTheDice.dll" -Force
Copy-Item "$css\plugins\RollTheDice\RollTheDice.deps.json" "$backup\RollTheDice.deps.json" -Force
Copy-Item "$css\configs\plugins\RollTheDice\RollTheDice.json" "$backup\RollTheDice.json" -Force
```

**构建**：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File "D:\Works\CS2\scripts\build-plugins.ps1" -Target RollTheDice
```

**部署**：只替换 `RollTheDice.dll` / `RollTheDice.deps.json`，不要带宿主 dll。目录名必须与 dll 名一致。

**生效**：`css_reload RollTheDice`。

**验收**：

- 服务端无启动异常；`!rtd_health` 显示 `dices=171`、`incomplete=0`、`strict=False`。
- 打一局：原有随机抽骰正常，`!rtd` / `!rtd status` / `!rtd list` 正常。
- 检查日志无 `DiceRegistry.Build error`、无 `Failed to create dice`。

**回滚**：恢复备份 dll + `css_reload RollTheDice`。

**注意**：`css_reload` 成功不等于生命周期验证完成。观察卸载/重载后是否重复注册、菜单是否残留、玩家已持有 dice 是否异常。

## D2：观察原有玩法

至少一个完整游戏时段，确认：

- 没有新增异常日志；
- 骰子抽取/效果/组合技正常；
- `!rtd_health` 的 `holders`、`timers` 正常。

## D3-D7：CardChoice 验证

**配置**（`$css\configs\plugins\RollTheDice\RollTheDice.json`，UTF-8 无 BOM）：

```json
"card_choice": {
  "enabled": true,
  "candidate_count": 3,
  "choice_seconds": 15,
  "auto_open": true,
  "reopen_with_command": true,
  "same_tier_candidates": true,
  "exclude_held": true,
  "reroll_per_round": 1,
  "pity_epic": 0,
  "pity_legendary": 0
}
```

保底第一版保持关闭；三选一 + 一次免费重抽。

**交互变化（2026-12-03 追加）**：

- `auto_open` 现在表示“服务器允许自动弹卡”，默认玩家**不会**自动收到菜单。
- 玩家输入 `!rtd card on` 后，后续回合自动弹卡；`!rtd card off` 关闭；`!rtd` 始终可手动打开。
- 这样不会每回合强制打断不想选卡的玩家。验证自动弹卡前先执行 `!rtd card on`。

**验证项**：

- 默认不自动弹；`!rtd` 手动打开；`!rtd card on` 后下一回合自动弹。
- 三个候选卡片显示；数字键选择；超时随机。
- 三张卡同稀有度、不重复。
- 已持有 dice 优先不出现；同档不足才出现 `[已持有]`。
- `!rtd` 重开面板；每回合一次重抽，重抽后候选换一组。
- 死亡/断线取消面板；下一回合重新生成。
- 与 MenuManagerCore / PlayerSettings 菜单共存，无输入冲突/残留。
- `!rtd status` 显示卡片模式状态。

**建议的临时观察方式**（不新增文件写入）：

- 用 `!rtd_health` 看 `cards=` 计数；
- 管理员记录每局候选是否重复、重抽次数、超时比例；
- 如果后续需要精确统计，再加结构化日志。

**回滚**：`card_choice.enabled=false`；必要时恢复备份配置并 `css_reload`。

## D8-D12：软禁用

**第一批**（D8）：

```json
"rarity": {
  "tier_weights": { "common": 70, "rare": 20, "epic": 6, "legendary": 2, "combo": 2 },
  "broadcast_legendary": true,
  "disabled_dice": ["InfoHole"],
  "dice_tier": { ... }
}
```

**第二批**（D10）：追加 `"PoisonBlade"`。

`GunHealer` 暂不禁用，保留重做空间。

**观察 3～4 个活跃时段**：

- 新抽取不再出现被禁用 dice；
- 已有实例正常结算；
- 候选池是否经常不足、补位是否增加；
- 玩家是否反馈内容变少；
- 无异常日志。

**回滚**：删除 `disabled_dice` 中的项，配置 reload/换图。

**永久删代码的条件**（至少两周）：

1. 没有玩家提出有价值的恢复理由；
2. 没有其他 dice/combo 依赖；
3. 没有地图配置引用；
4. 确认没有重做价值。

## D13-D14：CounterBeat 最小实现

第一版范围：

- 受击后获得短暂反制窗口（0.35s 左右）；
- 按 E 触发一次减伤/反击；
- 状态：未激活 / 可反制 / 已触发 / 冷却；
- 死亡、换回合、离线清状态；
- 成功/失败都有明确提示；
- 先只处理触发者自身，不做连续对抗。

登记清单：

```text
[ ] Dice class
[ ] Config class
[ ] DicesConfig property
[ ] Language entries
[ ] Rarity registration
[ ] Registry validation
[ ] Config tests
[ ] Registry tests
[ ] Build
```

验收：编译 + Registry 79/79 + Config 32/32；`!givedice CounterBeat` 能发放；真人测试输入窗口和冷却；不部署全服，先单机/测试服。

## 现在不要做

| 事项 | 原因 | 重启条件 |
|---|---|---|
| 生命周期大迁移 | 先上线验证 | 出现可复现的生命周期缺陷 |
| Combo 集中化 | 修改面大，与上线无关 | combo 维护成本成为明确瓶颈 |
| Listener 中央分发器 | 没有性能证据 | 出现重复注册/覆盖的真实问题 |
| 永久删除 dice | 软禁用已够用 | 两周观察 + 依赖检查完成 |
| 默认开启 pity | 会同时改变稀有度分布和选择体验 | 收集到足够玩家反馈/分布数据 |
| 同时做 CounterBeat 和 TwinSignal | 双人同步引入新状态组合 | CounterBeat 验证主动交互有效 |

## 我的补充

- **灰度方式**：当前没有 `test_steam_ids` 白名单。最稳的是先在单机/测试服开 `card_choice.enabled=true` 跑完整链路，再上正式服；不建议为了灰度临时改权限系统。
- **配置热加载**：`card_choice` / `disabled_dice` 都是新字段，`css_reload` 后确认配置真的生效；不确定时用换图或维护窗口完全重启。
- **玩家沟通**：卡片模式开启后 `!rtd` 不再随机抽，只重开面板；`!rtd auto` 会被禁用。提前在群里说明，避免玩家以为插件坏了。
- **日志**：先用 `!rtd_health` + 管理员记录，不新增文件写入；需要精确统计时再加结构化日志。
