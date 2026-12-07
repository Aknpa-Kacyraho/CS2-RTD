1. 171 → 150：按类名给出最终处置

先明确：这是按现有技能描述做的内容裁剪提案，不是根据选取率、胜率或源码重复度得出的事实。目标是合并退出 21 个类，保留 150 个。合并指玩家最终只看到一个骰子，原类名不再独立抽取。

处置

	

类名

	

合并目标 / 理由




合并成一个 dice

	

GunHealer

	

→ Vampire：命中回血并入伤害吸血




合并成一个 dice

	

InfoHole

	

→ RadarJammer：统一雷达干扰骰




合并成一个 dice

	

PoisonBlade

	

→ Plague：统一持续伤害与传染




合并成一个 dice

	

DeathKnightComplete

	

→ DeathKnight：保留完全体作为组合解锁形态




合并成一个 dice

	

Frostmourne

	

→ DeathKnight：持刀回血与减伤并入形态升级




合并成一个 dice

	

RoyalBarrier

	

→ Shield：统一护盾型防御骰




合并成一个 dice

	

Paladin

	

→ Shield：破甲成长作为升级分支




合并成一个 dice

	

Adrenaline

	

→ Jester：低血量触发的爆发效果并入




合并成一个 dice

	

Karma

	

→ Jester：移速、回血与击杀后效果合并为分支




合并成一个 dice

	

Wolf

	

→ WolfKing：狼系成长合并




合并成一个 dice

	

FrontlineBeast

	

→ WolfKing：击杀后恢复与突进作为升级




合并成一个 dice

	

SpeedOnKill

	

→ WolfKing：击杀移速奖励并入狼系




合并成一个 dice

	

Respawn

	

→ GuardianAngel：统一一次性死亡保护




合并成一个 dice

	

InfiniteProliferation

	

→ GuardianAngel：多次保护作为升级形态




合并成一个 dice

	

DuskDawn

	

→ GuardianAngel：致命伤害后的恢复作为强化分支




合并成一个 dice

	

DivineResurrection

	

→ Emperor：统一队伍复活体系




合并成一个 dice

	

Bank

	

→ Capitalist：团队收入并入个人经济骰的团队分支




合并成一个 dice

	

Forsaken

	

→ Anatomist：统一爆头收益




合并成一个 dice

	

DeagleKing

	

→ PistolMaster：沙鹰作为手枪专精分支




合并成一个 dice

	

Ragnarok

	

→ NukeLeak：统一限时审判类效果




合并成一个 dice

	

NukeLeak

	

→ Cthulhu：全场倒计时终结效果并入终局骰




保留不动

	

其余 150 个

	

暂不合并或删除

数量核算：171 − 21 = 150。这里的合并会改变原有稀有度与组合关系，不能直接删类名后上线；特别是 Combo / Legendary 的合并目标必须保留原有解锁条件。

**我需要修正第一轮的判断：**150 是一个可执行的裁剪目标，不是已经证明的最佳规模。上面部分合并（例如 Ragnarok / NukeLeak）只在允许保留独立触发形态、视觉表现和稀有度的前提下成立；如果合并后只是把两个旧效果硬塞进同一个骰子，反而会让骰子更难理解。

2. 按玩家动词聚类：被动贴纸优先级

按描述，以下骰子不要求玩家形成明显的新操作习惯，优先级由“行为改变少、效果直接加数值”排序。

优先级

	

类名

	

最低成本主动化




1

	

Pope

	

按 E 给全队短时生命上限增益




2

	

RoyalBarrier

	

按 E 展开短时护盾，结束后进入冷却




3

	

Paladin

	

破甲后按 E 消耗层数换取爆发




4

	

GunHealer

	

连续命中叠层，达到阈值触发治疗




5

	

Regeneration

	

脱战蓄能，按 E 一次性释放治疗




6

	

Wolf

	

按 E 呼叫附近狼队友，获得短时协同加成




7

	

Giant

	

蹲下蓄力，站起后短时强化但降低机动性




8

	

IncreaseSpeed

	

连续移动积累冲刺，按 E 消耗冲刺值




9

	

Vampire

	

连续命中叠吸血层数，脱离战斗后清零




10

	

Berserker

	

低血量时主动开启狂暴，结束后短暂虚弱

其他明显偏被动的还有：God、RoyalBarrier、Shield、Pope、Cthulhu、Fibonacci、IronHead、GunGod、Goddess、Prophet、Evolution、Overheat、Karma、Adrenaline。

不要把所有被动骰都改成按 E。 Crouch、NoRecoil、SniperElite、DamageMultiplier 已经要求玩家改变姿态或射击节奏；它们不是贴纸。Anatomist、Forsaken 则属于瞄准行为强化，虽然不一定有主动键，也不应简单归为无行为变化。

3. 同档三选一：仍推荐，但不做强制 1 强 / 1 中 / 1 弱

我仍推荐“先定 tier，再同档三选一”。但不推荐第一版就做 1 强 / 1 中 / 1 弱：强度分很难客观标定，而且强度不等于适配场景。

建议：

先按玩家实战表现给每个骰子打 power_band：低 / 中 / 高；不是用它改变稀有度。

默认候选从同档随机抽 3 个；如果三个全是高强度或全是低强度，可重抽一次，避免极端组合。

玩家最终自选，平衡责任放在同档内强度拉平；不要让候选算法长期掩盖弱骰子。

多骰模式不排除与已持有骰子有 combo 的候选。否则会主动降低玩家获得组合技的概率。应提高 combo 组合的可见性，而不是暗中操纵抽取。

排除已持有的非叠加骰；可叠加骰明确 maxStacks。候选不足时宁可少给选项，也不要悄悄跨档补位。

保底按实际获得的骰子计数，不按展示过的候选计数。Epic 10 / Legendary 35 可以作为测试起点，但要记录实际触发频率，再决定是否开启默认值。

4. 生命周期最小基类：一个 StatefulDice

只引入一个 StatefulDice，内部按玩家持有一个 HolderState：

HolderState 提供 Get<T>(key) / Set<T>(key)，可存 float、int、bool、HashSet、List、实体引用及 nextTick。

基类统一处理持有者加入、移除、回合重置、销毁；子类只注册自己需要的清理动作。

清理动作通过 RegisterCleanup(Action) 注册；移除玩家时统一执行，不要求每个骰子重写五个生命周期方法。

OnTick 仍由骰子自己实现；状态袋只统一保存 nextTick，不改中央调度。

迁移收益只能估算，未看源码不能给精确行数：

类

	

预期减少

	

是否值得




Bank

	

5～10 行

	

值得，玩家状态和清理较简单




Gaia

	

5～8 行

	

值得，主要是计时和成长状态




JumpHeal

	

3～6 行

	

边际收益，单独迁移不划算




Capitalist

	

5～10 行

	

值得，收入计时与上限状态可统一

迁移顺序：Bank → Capitalist → Gaia；JumpHeal 等碰到维护需求再迁。 不要为了证明基类有用而迁移简单骰子。

5. P0 方案审阅

项目

	

风险

	

决策

	

具体意见




A. Registry 严格模式

	

中

	

先做

	

默认只报告，不默认禁用。缺失 fx 不应一律禁用；它可能只是可选资源。!rtd_health 只展示当前状态，不做运行时修复。




B. CardChoice 规则

	

高

	

拆开后做

	

同档三选一、排除已持有、免费重抽可以先做；候选不足时自动金币 / 随机 buff 转化会改变经济和平衡，应后做。保底默认关闭合理。




C. 生命周期钩子

	

中高

	

后做

	

一次性改基类和四个骰子会同时改变清理时序。先加钩子但不迁移旧骰；先迁 Bank，经过回合、断线、重置验证后再扩展。




D. 死代码清理

	

低

	

先做，但拆提交

	

删除无引用属性前先全仓搜索读写和反射访问；Weight fallback 必须确认 tier 模式与非 tier 模式都无调用。不要与 Registry 一起混成一个大提交。

我会调整你的实际执行顺序

D：死代码清理——独立提交，确认无引用再删。

A：Registry 检查器——先只报告，增加可读的缺失清单；lang 要区分 name / player 两类键，fx 标记为可选或必需。

B：CardChoice 核心规则——同档三选一、排除已持有、每回合一次免费重抽；暂不做重复转化。

C：生命周期——先加兼容钩子，单独迁移 Bank 验证，再迁其他骰子。

最需要防的回归不是三选一算法，而是“严格模式禁用骰子”改变现有玩家的抽取池和稀有度概率。 缺失资源检查与禁用策略必须分开发布、分开验证。