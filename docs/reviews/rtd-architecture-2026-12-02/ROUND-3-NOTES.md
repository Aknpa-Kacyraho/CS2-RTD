# 第三轮讨论纪要：新 dice / combo / 主动化

日期：2026-12-02
原始回复：`round-3-response.md`（ChatGPT 网页，15K 字符）
输入：`review-packet-round3.md` + 171 dice 清单 + 68 combo

## GPT 的核心判断

171 个 dice 的问题不是"被动效果太多"，而是"抽到后没有获得新的决策空间"。下一轮内容应该让玩家获得新行为：改变移动方式、关注时机、和队友配合、利用地图环境、主动承担风险。

重要提醒：**不要要求每个 dice 都按 E**，否则会从"被动数值贴纸"变成"按 E 技能合集"。多样性应该来自不同的考验：反应、瞄准、移动、配合、资源管理、风险判断。

## 新 dice 候选（19 个，GPT 建议先做 15 个）

按"是否真正新增玩家动词"评估，不按 GPT 的原始顺序：

| 类名 | 中文名 | 玩家动作 | 我的评估 |
|---|---|---|---|
| `CounterBeat` | 反击窗口 | 受击后短窗按 E | **强推荐**：现有 171 个没有反应窗口机制，最像"新动词" |
| `TwinSignal` | 双人共鸣 | 和附近队友同时按 E | **强推荐**：现有 68 combo 都是"持有即生效"，没有同步操作 |
| `FieldMedic` | 急救员 | 靠近受伤队友按 E 转移生命 | **推荐**：Priest 是攻击队友治疗，这是主动献血，决策不同 |
| `SmokeBeacon` | 烟幕信标 | 投烟后按 E 变侦察 | 推荐，但依赖烟雾实体位置检测，风险中 |
| `SoundDecoy` | 声东击西 | 开火后转移再按 E | 推荐，低成本；与 DecoyDummy 实体诱饵不同 |
| `GapShooter` | 空隙射击 | 控制连射节奏，停火后窗口再开火 | 推荐，射击节奏是新维度；与 NoRecoil 的站定不同 |
| `MagazineTempo` | 弹匣节拍 | 规定射击—停火—换弹节奏 | 可选，与 LastStand/ResetOnReload 有交叉 |
| `OpeningHunter` | 破绽追击 | 敌人换弹时攻击 | 可选，需要确认 `EventWeaponReload` 能关联到具体玩家/武器 |
| `RadarSurveyor` | 雷达测绘 | 选时机按 E 扫描 | 可选，`UserMessage 208` 结构未完全验证，风险高 |
| `FieldAnchor` | 阵地锚点 | 选位置按 E 守点 | 可选，区域检测频率/性能风险；与 LaserCage/SigilDome 有交叉 |
| `FormationLeader` | 队形旗手 | 和队友保持队形 | 可选，多玩家位置/速度判定复杂 |
| `Crossfire` | 交叉火力 | 和队友短时攻击同一目标 | 可选，与 Combo/BoneMaggot 标记有交叉 |
| `BaitAndSwitch` | 诱敌换位 | 按 E 留分身再转移 | **不推荐**：ShadowWarrior 已有分身、DecoyDummy 已有假人；复用模型进 manifest 也有风险 |
| `LandingMaster` | 落点大师 | 跳跃落地时机 | **不推荐**：HighGravity 已有落地震波，Giant 重做也要用落地冲击 |
| `Backstep` | 反向突进 | 受击后撤再按 E 反冲 | **不推荐**：Afterimage 回溯、Skyline 飞行已覆盖位移 |
| `AirIntercept` | 空中截击 | 空中命中 | **不推荐**：Satellite 已有空中精准/滑翔 |
| `Blindside` | 盲区穿梭 | 被闪后位移 | **不推荐**：LongerFlashes 已给被闪后加速 |
| `FirelineObserver` | 火线观察员 | 燃烧区域附近侦察 | **不推荐**：燃烧区域位置检测不可靠，收益低 |
| `BattleCourier` | 战场信使 | 队友间接力 | **不推荐**：判定复杂，与 TwinSignal/Rally 重叠 |

结论：19 个里真正值得做的约 7 个，先做 3 个验证方向。

## 新 combo（20 条，全部使用现有 dice）

优先做"改变机制"而非"数值叠加"的前 8 条：

| A+B | Combo 名 | 效果 | 为什么不是数值叠加 |
|---|---|---|---|
| `RoyalBarrier+Shield` | 绝对防线 | 护盾破裂时释放冲击环推开敌人 | 防御状态转成反击事件 |
| `Pope+Rally` | 王之军阵 | 队友同时进入 Rally 范围触发全队生命共享脉冲 | 团队站位产生联动 |
| `Regeneration+Hermit` | 暗夜休养 | 隐匿且不攻击时强化恢复，开火退出 | 隐匿与脱战互相制约 |
| `IncreaseSpeed+Afterimage` | 疾风残影 | 达速度阈值留残影，按 E 回到最近残影 | 速度积累改变回溯玩法 |
| `Wolf+Rally` | 群狼阵型 | 多名狼骰持有者保持队形触发群体标记 | 数量条件转队形玩法 |
| `FogOfWar+Tactician` | 战场迷雾 | 迷雾中按 E 发动一次雷达扫描 | 主动选侦察时机 |
| `SmokeVision+ToxicSmoke` | 毒雾观测站 | 自己毒雾区域内敌人被标记 | 烟雾从伤害区变情报区 |
| `Evasion+IncreaseSpeed` | 幻影冲刺 | 闪避后下一次方向输入触发突进 | 闪避结果改变移动方式 |

其余 12 条（`Crouch+NoRecoil`、`LastStand+ResetOnReload`、`Empress+Bank`、`Emperor+Necromancer`、`FireLord+SlyFox`、`Thorns+ReverseCausality`、`SniperElite+Hermit`、`Satellite+HighGravity`、`JumpHeal+Skyline`、`Evasion+Amber`、`Prophet+GuardianAngel`、`PoisonBlade+Frostmourne`）见原文。GPT 自己认为 `Regeneration+Hermit`、`Crouch+NoRecoil`、`Evasion+Amber` 优先级最低。

## 主动化重做（10 个）

| 排名 | Dice | 新效果 | 是否值得 |
|---|---|---|---|
| 1 | `GunHealer` | 按 E 绑定最近队友，命中敌人时把部分治疗转给队友 | **强烈推荐**：个人回血变团队医疗，成本低 |
| 2 | `Regeneration` | 按 E 进入治疗姿态，蹲伏/不移动/不攻击引导后恢复 | **强烈推荐**：自动回血变主动选安全点 |
| 3 | `IncreaseSpeed` | 速度上限后按 E 方向突进，突进后清空积累 | **强烈推荐**：数值成长变移动操作 |
| 4 | `Wolf` | 按 E 狼嚎，附近狼骰队友响应后群体标记 | 推荐：队友数量从被动条件变主动组织 |
| 5 | `Giant` | 跳跃后选落点，落地冲击环暴露敌人 | 推荐：体型特色参与玩法 |
| 6 | `Berserker` | 按 E 主动狂暴，结束虚弱 | 推荐：风险由玩家控制 |
| 7 | `Vampire` | 吸血积累成资源，按 E 自愈或治疗队友 | 推荐：资源管理 |
| 8 | `Pope` | 按 E 神圣集结，附近队友有限保护 | 谨慎：原效果已很强 |
| 9 | `RoyalBarrier` | 按 E 阵地模式，面向攻击来源额外减伤 | 谨慎：可能影响正常移动 |
| 10 | `Paladin` | 破甲能量储存，按 E 释放守护领域 | 谨慎：防止与 Shield 重复 |

## 5 条设计门槛（建议写入 AGENTS/设计文档）

1. **必须有玩家主动行为**：如果玩家不知道抽到了这个 dice 也能照常玩并获得全部收益，就不合格。
2. **必须有决策窗口**：任何时候按 E 都一样，说明主动性不足。
3. **必须改变行为，不只是改变结果**：+20% 伤害、+15% 移速、每 10 秒自动触发都不合格。
4. **必须有反制或代价**：冷却、引导、资源、位置、失败惩罚、虚弱期、队友条件。
5. **必须产生可感知的玩法差异**：旁观者能通过行为判断两个玩家拿到的是不同 dice。

准入标准：新 dice 至少满足 1/2/3；强力 dice 还要满足 4/5。

## 技术可行性核对

以下是我对 GPT 方案的技术核验，需要在实现前确认：

- `EventWeaponReload`：代码里已有 4 个 dice 使用，但需要确认事件能否稳定关联到"换弹的玩家"和武器；`OpeningHunter` 依赖这个。
- `EventSmokegrenadeDetonate`：事件只有 userid，没有爆炸位置；`SmokeBeacon` 需要遍历 `C_SmokeGrenadeProjectile` 或记录投掷物位置，现有 `SmokeBomb`/`ToxicSmoke` 的做法要复用/验证。
- `EventPlayerBlind`：现有 `LongerFlashes` 已用，参数可靠性有先例；`Blindside` 的位移判定还需要方向/速度状态。
- `UserMessage 208`：现有代码只做雷达干扰，不能假设可以任意写雷达标记；`RadarSurveyor` 风险最高。
- `CDynamicProp` 复用玩家模型：模型必须在 map manifest；`BaitAndSwitch` 不能用任意模型，暂缓。
- `CBeam` 数量：`FieldAnchor`/`FormationLeader` 长期存在的光束要分帧拆除，避免同帧批量删除。
- `OnPlayerButtonsChanged`：按下/释放边沿可用（Crouch/Afterimage 已用），长按需要自己记录时间，引擎不提供长按事件。
- `MoveLockManager`：不要为了"阵地模式"锁死玩家移动；用 `VelocityModifier` 或减速更安全。

## 我的建议：先做 3 个，不是 5 个

1. **GunHealer 主动化**（低成本，验证"个人回血 → 团队医疗"）
2. **CounterBeat**（反应窗口，最像新动词）
3. **TwinSignal**（双人同步，现有 combo 体系没有的交互）

理由：
- 三个分别覆盖"资源分配 / 反应 / 协作"三种新动词，能验证方向。
- `Regeneration` 重做虽然简单，但与 GunHealer 都是治疗，先做 GunHealer 更有差异。
- `SmokeBeacon` 依赖烟雾位置检测，风险高于收益，放到第二批。

## 不采纳 GPT 的部分

- 19 个新 dice 里 8 个与现有机制重叠（分身、位移、空中、被闪、落地冲击），不建议做。
- 20 条 combo 里 12 条是"两个效果同时生效"的弱 combo，优先做前 8 条。
- GPT 建议"先做 5 个"包含 SmokeBeacon；我把它降到第二批，换成成本更低的 GunHealer + CounterBeat + TwinSignal。
