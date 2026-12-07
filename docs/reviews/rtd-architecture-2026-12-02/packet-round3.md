# 第三轮：基于现有 CS2/CSS API 的新 dice、combo 与主动化重做

你是 CS2 娱乐服的内容设计师 + CounterStrikeSharp 实现者。前两轮已经确定：不重构核心，只做 Registry 审计、CardChoice 同档三选一、可配置软禁用池。这轮只谈内容，不要再建议改架构。

## 0. 现状更新

- 171 个 dice，68 条 combo；四档稀有度（common 68 / rare 59 / epic 26 / legendary 12）+ combo 档 6。
- 已实现：CardChoice 三选一（先定稀有度再同档抽候选、排除已持有、每回合一次重抽、可选保底）。
- 已实现：`disabled_dice` 配置软禁用；`registry.strict` 可选禁用登记不完整的 dice。
- 已实现：死代码清理。
- 内容问题：大量 dice 是"被动数值贴纸"（抽到后不需要改变行为）；新增内容容易继续造同质 dice。

## 1. 已在本插件中验证的 API 能力

CS2 1.42 / CounterStrikeSharp 1.0.381 / .NET 10。以下都是代码里已经用过的，不是理论能力：

**事件与钩子**
- `OnPlayerTakeDamagePre`（53 个 dice 已用）、`EventPlayerHurt`、`EventPlayerDeath`、`EventWeaponFire`、`EventWeaponReload`、`EventPlayerBlind`、`EventMolotovDetonate`、`EventSmokegrenadeDetonate`。
- `OnPlayerButtonsChanged`：E（Use）、Duck、Jump、Attack、Attack2、Reload、WASD。
- 回合：`EventRoundStart`、`EventRoundFreezeEnd`、`EventRoundEnd`、`OnMapStart`。

**实体与表现**
- `CBeam`：直线、光柱、环、法阵、穹顶、翅膀、轨道炮、冲击环。已有 `BeamFx`、`SigilDome`、`SigilShapes`、`MagicCircle`、`MagicSigil`、`MagicTower`、`SkySigilField`、`WingFx`、`RailgunRig`、`ExcaliburSword`、`ExpandingBeamColumn`、`ShockRingFx`。
- `CParticleSystem` / `CEnvParticleGlow`：位置/附着、半径缩放、alpha 缩放、生命周期。
- `CDynamicProp`：玩家模型、分身、假人、道具；`Teleport`、`SetModel`、`SetParent`。
- `Explosion`、`Shake`、`SoundEvent`、`SetAlpha`、`GlowUtil` 发光代理。

**玩家状态**
- Health / MaxHealth / Armor / LifeState / VelocityModifier / MoveType（通过 `MoveLockManager`）/ 重力 / 玩家名字前缀（TAB）。
- `UserMessage 208`（雷达）已在雷达干扰类 dice 使用。
- `CenterHtmlMenu`（CardChoice）、`PrintToChat` / `PrintToCenter`。

**硬限制**
- 不能动态创建 `point_script`；模型/粒子必须在 map manifest；同帧批量建删实体会崩；刀不能 `Kill`/`Remove`/`SetModel`；BOT 不走 WeaponPaints；粒子必须预缓存；CBeam 拆除要分帧。
- 不能假设玩家订阅了额外 addon；新模型/新粒子如果不进当前 addon 就等于不可用。

## 2. 现有内容

- 附件 1：171 个 dice 的完整清单（按稀有度，含一句话效果）。
- 附件 2：68 条 combo 的配对与显示名。

## 3. 需要你回答

### Q1 新 dice（15 个）

基于上面的 API，列出 15 个"现有 171 个没有覆盖"的新 dice。每个必须写：

- 中文名 + `ClassName`
- **玩家每回合要做的不同动作**（瞄准/走位/按 E/听声/看雷达/经济/团队配合/时机判断），不能是"被动数值"
- 效果（一句话）
- 实现要点（用哪些 API/Utils；是否需要新粒子/模型）
- 风险（性能/平衡/实现难度）
- 建议稀有度

禁止：纯数值 buff、纯 DoT、纯"每 N 秒自动触发"、需要新模型但无法打包的方案。如果某个想法必须新模型，标"不可行"并换一个。

### Q2 新 combo（20 条）

每条写：`A+B`、combo 名、效果、**为什么不是数值叠加**、实现落点（在哪个 dice 内特判，或共享哪个管理器）。优先用现有 dice 组合，不要新增 dice 才能成立。

### Q3 主动化重做（10 个）

给 10 个现有 dice 的重做方案：现效果 → 新效果、玩家动作、实现要点、是否值得。按投入产出排序。可以反驳我下面的清单：

`Pope`、`RoyalBarrier`、`Paladin`、`Regeneration`、`Wolf`、`Giant`、`IncreaseSpeed`、`Vampire`、`Berserker`、`GunHealer`。

### Q4 被低估的 API（5 个）

列出 5 个"现有代码没用足、但能做出新玩法"的 API/技巧，每个给一个具体 dice 例子。不要泛泛而谈"粒子很强大"。

### Q5 设计门槛（5 条）

给 5 条硬规则，用来拒绝"又一个数值皮肤"。每条要能在一分钟内判断一个提案是否合格。

### Q6 先做哪 5 个

按"实现成本 / 玩家感知 / 与现有内容差异"排序，给理由。

## 4. 输出要求

- 表格优先，不要长文。
- 新 dice 15 个必须全部给类名。
- 如果想法需要新模型/新粒子且无法打包，直接标"不可行"。
- 不要建议改核心架构；这轮只谈内容。
- 不要重复现有 171 个 dice 的效果。
