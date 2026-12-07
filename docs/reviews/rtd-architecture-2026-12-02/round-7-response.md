第七轮评审：CounterBeat 是否现在实现
建议：现在实现，暂不部署

我的明确建议是：现在可以开始 CounterBeat 的最小实现，但严格限定为代码、编译、单元测试，不进入正式服部署，也不把它与 CardChoice 的生产验收绑定。

这次应该调整第六轮的决定。

原因有三个：

等待 CardChoice 上线已经没有新增信息。 目前 C 方案已经完成，ConfigTests 43/43、RegistryTests 79/79，构建通过。继续等待并不会提高 CounterBeat 的设计质量。

CounterBeat 与 CardChoice 的主要改动面不同。 前者是伤害钩子、玩家状态和按键处理，后者是选择 UI 和配置开关。可以独立开发、独立测试。

现在实现不等于现在发布。 可以先完成代码审查和自动化验证，将游戏内验证留到下一次有条件启动测试服时进行。

但我建议把 CounterBeat 定义为：

IMPLEMENTED → COMPILED → UNIT TESTED → IN-GAME VALIDATION PENDING

不要提前标记为 Feature Complete。

1. 减伤实现：明确选择 DamageReductionManager
选择方案 A
C#
DamageReductionManager.Register(
    player,
    "CounterBeat",
    0.40f,
    cap: 0.40f,
    durationSeconds: 0.6f
);

不建议在 CounterBeat 自己的 OnPlayerTakeDamagePre 中直接修改 info.Damage。

理由：

已有统一伤害入口负责应用减伤。

DamageReductionManager 能参与现有统一叠加机制。

避免 CounterBeat 自己维护另一套伤害计算逻辑。

更容易统一处理其他减伤 Dice 的叠加上限。

尤其要注意：注册减伤不代表当前这次伤害已经被减免。

如果 CounterBeat 在伤害钩子里注册减伤，而统一入口已经执行过减伤阶段，那么这次伤害不会自动重新经过该阶段。

因此，必须确认触发窗口的伤害钩子是在统一入口执行完成之后，还是之前。

我的建议是：

受到有效攻击时，只开启反击窗口。

玩家按 E 后，注册 0.6 秒减伤。

减伤从后续伤害事件开始生效。

不对已经发生的攻击追溯减伤。

这样可以避免同一事件重复修改伤害。

2. 触发窗口：排除条件基本充分，但需要补充检查

你的排除条件方向正确。

建议把有效伤害定义为：

条件

	

是否允许触发




攻击者为敌方真人

	

是




攻击者为 BOT

	

否




攻击者为 HLTV

	

否




队友伤害

	

否




自伤

	

否




无敌状态

	

否




info.Damage <= 0

	

否




手雷等投掷物

	

否




inferno 燃烧区域

	

否

还需要补充以下检查。

A. 攻击者有效性

不要只检查 attacker 不为空。

还要确认：

attacker 对应有效玩家实体；

attacker 没有断线；

attacker 与 victim 都是有效的游戏玩家；

两人处于可参与游戏的状态。

B. 伤害来源分类

你提供的 DesignerName 列表可以覆盖已知投掷物，但不要将它当成完整的伤害来源分类。

特别需要注意：

燃烧区域的伤害可能来自 inferno，而不一定保留原始 molotov projectile。

世界伤害、地图伤害、坠落伤害不应该自动成为反应窗口。

某些环境伤害可能没有正常 attacker。

建议将其抽象成一个小型判断函数：

C#
IsEligibleCounterBeatDamage(...)

而不是在主钩子里散落多组字符串判断。

C. 无敌状态检查

Invulnerability.IsInvulnerable(victim) 应保留。

此外，最好确认伤害事件中是否有其他 Dice 在 CounterBeat 之前已经将伤害置零。

你给出的统一入口顺序是先 Invulnerability，再 DamageBonus、DamageReduction，最后 DiceEffects。因此如果 CounterBeat 的触发钩子独立于统一入口，还需要特别注意钩子顺序造成的误判。

我的建议是：只把最终确实有效、实际扣血的敌方真人攻击作为触发依据。若当前 API 无法在钩子阶段可靠判断最终伤害，就先采用可验证的保守判断，不要声称已经过滤所有无效伤害。

3. 按键：使用 pressed，不额外维护 previous buttons
建议：直接使用 pressed.HasFlag
C#
if (pressed.HasFlag(PlayerButtons.Use))
{
    TryActivateCounterBeat(player);
}

这里需要区分两个概念：

pressed：本次按钮变化中按下的按钮。

当前按钮状态：玩家现在是否仍然按着 E。

按照 OnPlayerButtonsChanged(player, pressed, released) 的事件语义，pressed 表示按下事件，而不是持续按住的状态。

因此，同一次长按不应该每帧重复产生按下事件。

不建议额外记录 previous-buttons。

原因：

现有 Afterimage、Countdown、Excalibur 已采用相同模式。

自己维护 previous-buttons 会引入玩家断线、死亡、回合重置时的状态同步问题。

如果 API 已经提供按下和松开事件，没有必要重复实现上升沿检测。

但有一个必须验证的地方：在游戏内持续按住 E，确认只激活一次；松开再按，才产生第二次按下事件。

如果实际 API 行为与上述语义不一致，再考虑自己维护按键状态。

4. 状态机：同意，建议明确冷却起算时间

最终状态机：

Idle

等待有效敌方伤害

有效伤害，开启 0.5 秒窗口

WindowOpen

0.5 秒

等待玩家按 E

窗口内按 E，成功激活

Active

0.6 秒

注册 40% 减伤

持续时间结束

Cooldown

8 秒

不允许再次激活

冷却结束

Idle

我建议明确采用以下时间定义：

WindowUntil = now + 0.5s

ActiveUntil = now + 0.6s

CooldownUntil = ActiveUntil + 8s

即冷却从 Active 结束后开始计算，总激活周期约 8.6 秒。

窗口超时不进入冷却。

状态切换使用时间戳惰性判断，不需要 NeedsBackgroundTick = true。

状态清理

事件

	

处理




玩家死亡

	

清除窗口、激活状态和减伤注册




玩家断线

	

清除全部状态和注册




回合结束

	

清除全部状态和注册




新回合开始

	

初始化 Idle




窗口自然超时

	

返回 Idle




激活结束

	

进入 Cooldown




冷却结束

	

返回 Idle

这里特别提醒：清理状态不能只清理 CounterBeat 自己的字段。

还要确保 DamageReductionManager 中对应的 "CounterBeat" 来源被移除，或者已有 duration 机制能可靠保证它不会跨死亡、重生或回合残留。

不要假设时间戳过期就等于注册记录已经清理。

5. GuardianAngel：这是本次实现最重要的兼容性风险
需要专项验证

你提供的代码事实表明：

GuardianAngel 自己修改 info.Damage。

GuardianAngel 返回 Handled。

CounterBeat 通过统一入口注册减伤。

不同 Dice 的钩子顺序取决于初始化顺序。

所以不能简单宣称两者一定兼容。

两种可能

情况 A：CounterBeat 减伤先执行

假设原始伤害 100，CounterBeat 减伤 40%。

GuardianAngel 看到的伤害可能是 60。

如果 GuardianAngel 根据最终伤害判断是否致命，那么原本会致命的攻击可能不再触发 GuardianAngel。

这不一定是错误：实际受到的伤害已经不致命。

情况 B：GuardianAngel 先执行

GuardianAngel 可能直接判定原始伤害致命，触发保护并返回 Handled。

此时 CounterBeat 的减伤可能没有机会应用。

我的设计决策

第一版不改 GuardianAngel，不改统一伤害管线，也不新增 CounterBeat 专用伤害钩子。

明确采用：

CounterBeat 只负责注册减伤，GuardianAngel 继续按照现有实现工作。

但是必须记录一个兼容性问题：

CounterBeat 与 GuardianAngel 的同时触发结果尚未确定，取决于现有伤害钩子的执行顺序和 Handled 语义。

游戏内至少测试：

CounterBeat 激活期间受到普通致命攻击。

CounterBeat 激活期间受到 GuardianAngel 可以拯救的致命攻击。

GuardianAngel 已经触发后，CounterBeat 是否还会产生额外效果。

如果发现两者行为不一致，不要在 CounterBeat 里堆叠特殊判断。应该另行评估是否需要统一伤害优先级。

6. 最终参数表

参数

	

最终值

	

说明




TriggerWindow

	

0.5s

	

有效伤害后开放




DamageReduction

	

40%

	

激活期间减伤




ReductionCap

	

40%

	

最大减伤上限




ActiveDuration

	

0.6s

	

激活持续时间




Cooldown

	

8s

	

Active 结束后开始




Reflection

	

0%

	

不反伤




BackgroundTick

	

false

	

时间戳惰性判断




ActivationKey

	

E

	

PlayerButtons.Use




Out-of-window input

	

Ignore

	

不消耗冷却

设计原则：这是一个短窗口防御反应 Dice，而不是持续防御 Dice。

不增加反伤、连击奖励、额外触发次数或后台计时机制。先把最基本的反应机制做可靠。

7. 最小文件清单

建议只改必要文件，不借机重构伤害系统。

文件/模块

	

操作

	

内容




CounterBeatDice.cs

	

新增

	

状态机、按键激活、时间戳判断




CounterBeatConfig.cs

	

新增

	

参数配置及默认值




DicesConfig.cs

	

修改

	

添加 CounterBeat 配置属性




Dice Registry 注册文件

	

修改

	

注册新 Dice




Dice rarity 配置

	

修改

	

设置稀有度




lang/*.json 或对应语言文件

	

修改

	

名称、描述、提示文本




RegistryTests

	

修改

	

ExpectedDiceCount：171 → 172




ConfigTests

	

修改

	

默认配置、边界值、反序列化测试




CounterBeat 专项测试

	

新增

	

状态转换、窗口、冷却、清理

另外检查：

Dice 注册名称与配置名称一致。

所有支持的语言都有对应文本。

配置缺失时能够使用默认值。

配置异常时有合理的验证或回退。

玩家断线清理不会留下减伤注册。

回合重置不会让旧窗口继续生效。

减伤来源名称不会与其他 Dice 冲突。

DiceFxTable 是否必须配置？

不必须。

如果 DiceFxTable 的缺失只影响特效映射计数，不影响 Dice 注册、执行和配置，那么第一版可以不添加专属粒子。

CounterBeat 是防御反应机制，没有必要为了视觉效果额外增加粒子依赖。

不过要检查 Dice 选择界面是否会因为缺少 FX 映射产生错误。如果只是没有专属特效，可以接受。

8. 哪些测试可以自动化？
可以通过单元测试完成

测试

	

预期




初始状态

	

Idle




有效敌方伤害

	

WindowOpen




窗口超时

	

Idle




窗口内按 E

	

Active




窗口外按 E

	

不激活




Active 超时

	

Cooldown




冷却结束

	

Idle




冷却内再次按 E

	

不激活




伤害过滤

	

BOT、队友、自伤等不触发




玩家死亡

	

清除状态




玩家断线

	

清除状态




回合切换

	

不保留旧状态




配置加载

	

默认参数正确




Registry

	

172 个 Dice 正确注册

我特别建议将状态机逻辑尽量做成可测试的纯逻辑，不要让测试必须启动 CS2 才能检查时间戳转换。

必须在游戏内验证
不能用单测代替

测试

	

为什么




E 按键长按

	

验证实际事件是否只触发一次




E 松开再按

	

验证第二次按下事件




0.5 秒窗口

	

验证实际服务器 tick 下的响应




0.6 秒减伤

	

验证实际生效时间




40% 减伤

	

验证真实伤害结果




投掷物过滤

	

验证实际 Inflictor DesignerName




inferno 过滤

	

验证燃烧伤害来源




GuardianAngel

	

验证两个 Dice 的实际执行顺序




死亡重生

	

验证减伤是否残留




回合切换

	

验证冷却和窗口清理




断线重连

	

验证玩家状态清理

特别注意 0.5 秒和 0.6 秒都比较短。服务器 tick、事件调度以及客户端按键传递可能影响实际体验，不能只看代码中的时间戳。

9. 推荐执行顺序

我建议按下面的顺序推进：

Step 1：确认减伤管理器清理接口

检查 DamageReductionManager 是否能按 player + source 移除注册，确认 duration 到期后的行为。

Step 2：实现 CounterBeat 状态机

先实现纯状态逻辑和时间戳，不接入游戏钩子。

Step 3：接入伤害与按键事件

只负责开启窗口和响应 E，不直接修改 info.Damage。

Step 4：完成注册和配置

增加 Dice、Config、语言、稀有度和 Registry。

Step 5：自动化验证

ConfigTests、RegistryTests、CounterBeatTests、完整构建。

Step 6：代码审查

重点检查伤害钩子顺序、注册清理、死亡重生和 GuardianAngel 兼容性。

Step 7：等待游戏内验收条件

将未验证的项目明确记录为 Pending，不部署正式服。

最终决策

问题

	

决策




现在是否实现

	

是




是否等待 CardChoice 上线

	

否




是否部署正式服

	

否




减伤实现

	

DamageReductionManager




按键检测

	

pressed.HasFlag(PlayerButtons.Use)




后台 Tick

	

不需要




状态机

	

四状态时间戳方案




GuardianAngel

	

暂不改动，专项验证




专属 FX

	

非必需




最终验收

	

必须经过游戏内测试

我认为这轮最重要的技术决策不是 40% 还是 50% 减伤，而是坚持让 CounterBeat 只负责状态和减伤注册，不再创建一条独立的伤害修改路径。

这样它的实现范围足够小，也不会因为一个新 Dice 就把现有伤害系统变成多套互相竞争的逻辑。

下一轮可以直接进入 Step 1：先审查 DamageReductionManager 的注册、过期和移除语义，再确定 CounterBeat 的具体类结构。