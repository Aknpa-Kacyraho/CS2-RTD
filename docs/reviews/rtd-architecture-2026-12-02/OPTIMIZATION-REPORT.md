# RollTheDice 架构与内容优化报告

日期：2026-12-02
范围：`插件源文件/cs2-RollTheDice-main`（v1.4.20 工作区，含未提交的 CardChoice）
评审：本地代码审计 + 两轮 ChatGPT 网页独立评审（`packet-round1.md`、`round-1-response.md`、`round-2-response.md`）

## 1. 结论

- **不重构核心**。运行时（holder、ScopedTimer、伤害包装、回合清理）已经能承载 171 个 dice；全面重写的风险高于收益。
- **真正的债务是登记分散、生命周期清理分散、抽取规则不统一**，不是反射本身。
- **不需要把 171 个硬删到 100～150 个**。内容量是卖点；同机制不等于同体验。建议先软禁用 3～5 个真同质 dice，再重做 10 个"被动贴纸"，最终保留 166～168 个。
- **抽取方式需要改**：从"全池加权抽 1 个"改为"先定稀有度，再同档三选一"，并加已持有排除、每回合一次重抽、可选保底。这样最终稀有度分布仍是 70/20/6/2/2。
- 新增 dice 的门槛应该是"新动词/新决策"，不是"新数值"。

## 2. 已实施改动

### 2.1 死代码清理

`RollTheDice.Dices/DiceBlueprint.cs` 删除 4 个全仓无 override、无读取的虚属性：

- `RequiresDrawSimulation`
- `ExcludeFromReroll`
- `TeammateBonusDice`
- `TeammateBonusChance`

保留 `Weight`（无 tier 配置时的 fallback 仍会用到）。

### 2.2 可配置软禁用池

`RollTheDice.Configs/RarityConfig.cs` 新增：

```json
"disabled_dice": ["GunHealer", "InfoHole", "PoisonBlade"]
```

- 只影响随机池和选卡候选，不影响已经在场的 dice 实例。
- 全局生效；`MapConfigMerger` 会跳过 `rarity` 块，地图配置不覆盖它。
- 新增 `RollTheDice/RollTheDice.DicePool.cs` 集中判断，避免继续往反编译主文件塞逻辑。
- `GetDrawablePool` / `GetNormalPool` / `InitializeModules` 的池构建都走同一判断。

### 2.3 Registry 结构化与严格模式

`RollTheDice/DiceRegistry.cs`：

- `Issue` 增加 `DiceName` / `Kind`（`missing_config` / `missing_lang` / `missing_rarity` / `unknown_dice`）。
- 新增 `IncompleteDice` 集合，汇总缺 config / 名称 / 稀有度的 dice。
- `Summary` 增加 `incomplete=N`。
- fx 缺失仍只计数，不参与禁用（特效是可选资源）。

新增 `RollTheDice/RegistryConfig.cs`，接入 `PluginConfig.registry`：

```json
"registry": {
  "strict": false,
  "require_fx": false
}
```

- 默认 `false`，升级后行为完全不变。
- `strict=true` 时，`IncompleteDice` 中的 dice 会被移出抽取池，并在启动日志列出类名。
- `!rtd_health` 增加 `strict=` 状态和 `incomplete=` 计数。

### 2.4 CardChoice 规则统一

`RollTheDice/RollTheDice.CardChoice.cs` 重写抽取部分：

- 先按 `tier_weights` 抽稀有度，再在同档生成不重复候选；最终获得概率仍与 tier 权重一致。
- 已持有 dice 优先排除；同档不足时用同档已持有补位，菜单标注 `[已持有]`。
- 每回合一次免费重抽（可配置），重抽排除上一组候选。
- 可选保底：`pity_epic` / `pity_legendary` 默认 0（关闭）；按实际获得的 dice 计数，展示和重抽不计数。
- `same_tier_candidates=false` 可回退到旧的全池加权抽。
- `CardChoiceConfig` 新增 `same_tier_candidates`、`exclude_held`、`reroll_per_round`、`pity_epic`、`pity_legendary`。
- 新增 `card_choice.reroll` 文案。
- 2026-12-03 追加：默认**不自动弹卡**。`auto_open` 改为“服务器允许自动弹”，玩家用 `!rtd card on/off` 控制自己的偏好（`PlayerConfig.CardChoiceAutoOpen`，默认 false）；`!rtd` 始终可手动打开。避免每回合强制打断不想选卡的玩家。

## 3. 验证

```powershell
dotnet build RollTheDice.csproj -c Release
dotnet run --project tests/RollTheDice.RegistryTests -c Release
dotnet run --project tests/RollTheDice.ConfigTests -c Release
```

结果：构建 0 warning / 0 error；RegistryTests 79/79；ConfigTests 32/32。

RegistryTests 新增断言：`no incomplete dice`，以后新增 dice 漏登记会直接失败。

未验证：真实服务器上的卡片打开/重抽/保底触发、`!rtd_health` 输出。需要部署后跑一局确认。

## 4. 内容建议

### 4.1 建议软禁用 / 合并（3 个）

| 类名 | 处置 | 理由 |
|---|---|---|
| `GunHealer` | 软禁用，效果并入 `Vampire` | 都是"造成伤害回血"，GunHealer 没有独立决策 |
| `InfoHole` | 软禁用，效果并入 `RadarJammer` | 都是雷达干扰；InfoHole 常驻、RadarJammer 击杀触发 |
| `PoisonBlade` | 软禁用，效果并入 `Plague` | 都是持续伤害；Plague 已有传染机制 |

这三个先放 `disabled_dice`，观察一周再决定是否删代码。

### 4.2 不建议合并的"同机制"dice

GPT 第二轮为了凑 150 个，建议合并以下类名。我不同意，理由是玩家决策不同：

- `Respawn` / `InfiniteProliferation` / `DuskDawn` / `GuardianAngel`：确定性复活、次数复活、致命伤后回血、一次性抵挡，是四种不同的死亡节奏。
- `Bank` / `Capitalist`：团队经济 vs 个人经济。
- `DeagleKing` / `PistolMaster`：沙鹰专精 vs 全手枪。
- `Forsaken` / `Anatomist`：必爆头 vs 爆头增伤。
- `Wolf` / `WolfKing`：普通档狼群 vs 传说狼王；WolfKing 的 `SecondRoundRewardId` 已经指向 Wolf。
- `Ragnarok` / `NukeLeak` / `Cthulhu`：都是终局，但反制窗口和主题不同。
- `Frostmourne` / `DeathKnight`：普通档持刀防御 vs 史诗低血成长；可以共享底层减伤，但不应合并抽取结果。

### 4.3 被动贴纸重做候选（10 个，按优先级）

这些 dice 抽到后玩家不需要改变行为，只是数值变化。建议逐个改成"有触发条件/主动键/代价"：

1. `Pope`：按 E 给全队短时生命上限增益。
2. `RoyalBarrier`：按 E 展开短时护盾，结束后冷却。
3. `Paladin`：破甲后按 E 消耗层数换爆发。
4. `Regeneration`：脱战蓄能，按 E 一次性释放治疗。
5. `Wolf`：按 E 呼叫附近狼队友，短时协同加成。
6. `Giant`：蹲下蓄力，站起后短时强化但降低机动。
7. `IncreaseSpeed`：移动积累冲刺，按 E 消耗。
8. `Vampire`：连续命中叠吸血层，脱战清零。
9. `Berserker`：低血主动开启狂暴，结束后短暂虚弱。
10. `GunHealer`：若保留，改为连续命中叠层触发治疗；否则并入 Vampire。

## 5. 未做事项与原因

- **生命周期基类钩子**：GPT 建议的 `PlayerStateDice<TState>` 只能覆盖 `Dictionary<controller,T>`，而实际状态有 float/int/bool/HashSet/List/entity；迁移收益约 5～10 行/个，风险是改变清理时序。先加钩子不迁移旧 dice 的收益更低。暂缓，等下一次改具体 dice 时局部重写。
- **Combo 数据集中**：68 对硬编码 + dice 内 `HasPartner` 特判是双份真相，但把效果集中到一个 ComboManager 会制造 2000 行新文件。建议只把"配对/显示名/启用"集中，效果仍留在 dice 内。需要单独设计，未在本次改动。
- **Listener 中央分发器**：103 个 OnTick、53 个伤害钩子、55 个死亡 handler 看起来多，但没有性能证据。先测再改。
- **永久删除 dice**：不可逆产品决策，先软禁用 + 数据观察。

## 6. 下一步

1. 部署本次改动，用 `!rtd_health` 确认 `incomplete=0`、strict 状态符合预期。
2. 在服务器打开 `card_choice.enabled=true`，观察 3 选 1 的候选质量、重抽使用率、保底触发率。
3. 按 4.1 配置 `disabled_dice`，跑一周再看是否永久删代码。
4. 从 4.3 选 2～3 个重做，验证"主动化"是否真的提升体验。
5. 新 dice/combo 设计见下一轮 GPT 讨论记录（`round-3-*`）。
