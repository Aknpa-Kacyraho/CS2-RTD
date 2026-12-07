RollTheDice 第三轮：内容设计评审与重做方案

先给出本轮的核心判断：

171 个 dice 的问题已经不只是被动效果太多，而是玩家抽到骰子后，很多时候没有获得新的决策空间。

下一轮内容不应该继续追求增加多少伤害、多少血量、多少减伤，而应该让玩家获得新的行为：

抽到骰子后，改变自己的移动方式。

抽到骰子后，开始关注某个时机。

抽到骰子后，需要和队友配合。

抽到骰子后，需要利用地图环境。

抽到骰子后，需要主动承担风险。

我检查了附件中的 171 个 dice 和 68 条 combo。下面会把现有机制作为排除依据，不把改名、改数值、改触发频率算作新内容。现有内容的具体覆盖范围以两份清单为准。
rtd-dice-inventory(1).md
 
rtd-combos.txt

另外，所有新方案遵循一个约束：

不依赖玩家额外订阅的 Workshop 资源，不新增必须打包的模型或粒子。

优先使用已经存在的 BeamFx、ShockRingFx、MagicCircle、GlowUtil、SoundEvent 等。

Q1. 新增 15 个 dice

我将它们分成五类，避免 15 个骰子最终变成 15 种伤害触发器。

A. 时机判断类

中文名

	

ClassName

	

玩家每回合需要做的动作

	

效果




反击窗口

	

CounterBeat

	

受击后迅速按 E

	

受击后短时间内成功反制，可抵消下一次攻击的一部分伤害，并产生反击提示




空隙射击

	

GapShooter

	

控制连续射击节奏

	

连续射击后主动停火，在指定窗口内重新开火，可获得一次穿透护盾的特殊命中




破绽追击

	

OpeningHunter

	

观察敌人换弹时机

	

敌人换弹时攻击该敌人，可短暂标记其位置，并获得一次额外的战术收益




落点大师

	

LandingMaster

	

控制跳跃和落地时机

	

在有效落地区间完成跳跃，可在落点生成冲击环，暴露附近敌人

实现说明：

CounterBeat：OnPlayerTakeDamagePre + OnPlayerButtonsChanged，记录受击时间和 E 的按下边沿。

GapShooter：EventWeaponFire + EventWeaponReload，维护短时间射击状态。

OpeningHunter：EventWeaponReload 记录敌人换弹状态，结合伤害事件判断是否在窗口内命中。

LandingMaster：Jump 状态 + Velocity.Z + 落地状态检测；使用已有 ShockRingFx。

注意： OpeningHunter 需要确认现有换弹事件能否可靠关联到具体玩家和武器；不能把敌人的换弹状态简单等同于玩家自己的换弹状态。

B. 地图与环境类

中文名

	

ClassName

	

玩家每回合需要做的动作

	

效果




烟幕信标

	

SmokeBeacon

	

投掷烟雾后按 E

	

将烟雾位置转化为短暂侦察信标，帮助队友发现附近敌人




火线观察员

	

FirelineObserver

	

利用燃烧区域进行站位

	

在燃烧弹爆炸区域附近观察并主动触发侦察脉冲，暴露区域内敌人




阵地锚点

	

FieldAnchor

	

选择位置按 E，并守住阵地

	

在当前位置建立短暂法阵，敌人进入区域后被标记，离开区域则解除




声东击西

	

SoundDecoy

	

开火后转移位置，再按 E

	

在原位置播放枪声提示，制造声音诱饵，干扰敌人判断

实现说明：

SmokeBeacon：EventSmokegrenadeDetonate + CBeam + GlowUtil。不需要新粒子。

FirelineObserver：EventMolotovDetonate + 已有位置记录和敌人位置检测。

FieldAnchor：CBeam + CEnvParticleGlow，通过现有范围检测处理进入和离开。

SoundDecoy：SoundEvent，记录开火位置，按 E 后在旧位置播放已有声音事件。

这里有一个重要边界：烟雾和燃烧区域的空间检测不能只靠爆炸事件本身，需要结合已经存在的实体位置、玩家位置检测。没有可靠位置检测时，不能宣称完成了区域识别。

C. 团队配合类

中文名

	

ClassName

	

玩家每回合需要做的动作

	

效果




双人共鸣

	

TwinSignal

	

和附近队友在短时间内同时按 E

	

两人完成同步后产生共鸣脉冲，短暂暴露附近敌人




交叉火力

	

Crossfire

	

和队友在短时间内攻击同一敌人

	

两人连续命中同一目标时建立交叉锁定，队友可以看到目标标记




急救员

	

FieldMedic

	

靠近受伤队友按 E

	

将自己的部分生命转移给最近的受伤队友




队形旗手

	

FormationLeader

	

与队友保持队形并同步移动

	

队友在有效队形中共同移动时生成保护信号，队形被打散则失效

实现说明：

TwinSignal：OnPlayerButtonsChanged + 玩家位置 + ShockRingFx。

Crossfire：EventPlayerHurt，记录目标及时间戳，判断不同队友是否命中同一目标。

FieldMedic：E 按键 + 最近队友距离 + Health API。

FormationLeader：玩家位置、Velocity、队伍关系、CBeam。

其中 FieldMedic 尤其值得做：它不是 Priest 的简单加强。

Priest 是攻击队友治疗，而 FieldMedic 是主动选择救援对象，需要承担走位和操作成本。

D. 移动技巧类

中文名

	

ClassName

	

玩家每回合需要做的动作

	

效果




诱敌换位

	

BaitAndSwitch

	

按 E 留下诱饵，再迅速转移

	

在原位置留下自己的动态分身，吸引敌人注意，分身消失前不会造成伤害




反向突进

	

Backstep

	

受到攻击后向后移动并按 E

	

成功完成后撤距离要求，获得一次向前的短距离反冲位移




空中截击

	

AirIntercept

	

跳跃至空中后主动开火

	

在有效空中状态命中敌人时，生成短暂的空中锁定效果




盲区穿梭

	

Blindside

	

利用闪光致盲窗口进行移动

	

自己被闪后，在规定时间内完成位移，可短暂隐藏移动轨迹并标记最近敌人

实现说明：

BaitAndSwitch：CDynamicProp + SetModel + Teleport + SetAlpha。复用当前玩家模型，不需要新模型。

Backstep：OnPlayerTakeDamagePre + WASD + Velocity。

AirIntercept：Jump 状态 + EventWeaponFire + OnPlayerTakeDamagePre。

Blindside：EventPlayerBlind + WASD + VelocityModifier。

Blindside 与 LongerFlashes 的区别是：后者奖励被闪后的状态，前者要求玩家利用致盲窗口完成实际移动。

E. 观察与资源管理类

中文名

	

ClassName

	

玩家每回合需要做的动作

	

效果




弹匣节拍

	

MagazineTempo

	

控制开火次数，并在指定窗口换弹

	

完成规定的射击—停火—换弹节奏后，下一次开火产生短暂侦察标记




雷达测绘

	

RadarSurveyor

	

选择时机按 E 扫描

	

对附近敌人进行一次局部侦察，将结果短暂显示给队友




战场信使

	

BattleCourier

	

在不同队友之间主动移动并按 E 接力

	

连续完成队友间的信号接力后，生成一次全队短时侦察效果

实现说明：

MagazineTempo：EventWeaponFire + EventWeaponReload + OnPlayerButtonsChanged。

RadarSurveyor：UserMessage 208 + 已有雷达处理逻辑。具体雷达消息结构沿用当前已经验证的实现，不假设任意雷达标记格式。

BattleCourier：E 按键 + 队友距离 + 时间窗口 + SoundEvent。

新 dice 的风险和稀有度建议

以下是建议的初始配置，并非最终平衡数据。

ClassName

	

稀有度

	

性能风险

	

实现难度

	

主要风险




CounterBeat

	

rare

	

低

	

中

	

反制窗口太宽会变成被动无敌




GapShooter

	

rare

	

低

	

中

	

与现有射击增伤类产生交叉




OpeningHunter

	

epic

	

低

	

中

	

换弹状态同步准确性




LandingMaster

	

rare

	

低

	

中

	

落地检测误判




SmokeBeacon

	

epic

	

中

	

中

	

区域检测和标记过强




FirelineObserver

	

rare

	

低

	

中

	

燃烧区域状态清理




FieldAnchor

	

epic

	

中

	

中

	

区域检测频率




SoundDecoy

	

rare

	

低

	

低

	

声音位置与实际位置不符




TwinSignal

	

epic

	

低

	

中

	

多人同时触发的边界情况




Crossfire

	

epic

	

低

	

中

	

多人攻击归属判断




FieldMedic

	

rare

	

低

	

低

	

自身牺牲与治疗量平衡




FormationLeader

	

epic

	

中

	

中

	

多玩家队形判断




BaitAndSwitch

	

epic

	

中

	

中

	

动态实体生命周期




Backstep

	

rare

	

低

	

中

	

速度叠加与地图碰撞




AirIntercept

	

rare

	

低

	

低

	

空中状态判断




Blindside

	

rare

	

低

	

低

	

与闪光类效果重叠




MagazineTempo

	

common

	

低

	

低

	

节奏判定过于宽松




RadarSurveyor

	

epic

	

低

	

中

	

雷达消息兼容性




BattleCourier

	

legendary

	

低

	

中

	

多人接力判定

上表实际列出了 19 个候选，而不是要求一次全部开发。正式新增 15 个时，我建议优先保留：

CounterBeat

SmokeBeacon

TwinSignal

Crossfire

FieldMedic

FieldAnchor

BaitAndSwitch

LandingMaster

SoundDecoy

FormationLeader

Backstep

OpeningHunter

Blindside

MagazineTempo

RadarSurveyor

暂缓 GapShooter、FirelineObserver、AirIntercept、BattleCourier，因为它们的差异性或玩家感知收益相对较低。

不可行项： 本轮没有必须依赖新模型或新粒子的方案。所有表现均可用现有实体、光束、发光和声音实现。若实际 manifest 不包含分身所需的可用玩家模型，则 BaitAndSwitch 应暂缓，而不是假装可以直接创建任意模型。

Q2. 新增 20 条 combo

原则：combo 必须产生新的行为或机制交互，而不是 A 的数值加上 B 的数值。

以下全部使用现有 dice，不需要先实现 Q1 的新骰子。

#

	

A+B

	

Combo 名

	

特殊效果

	

为什么不是数值叠加

	

实现落点




1

	

RoyalBarrier+Shield

	

绝对防线

	

护盾破裂时释放冲击环，短暂推开附近敌人

	

防御状态转化为反击事件

	

Shield 破盾回调




2

	

Pope+Rally

	

王之军阵

	

附近队友同时进入 Rally 范围时，触发一次全队生命共享脉冲

	

团队站位产生联动

	

Rally 范围检测




3

	

Regeneration+Hermit

	

暗夜休养

	

保持隐匿且不攻击时，进入强化恢复状态；开火立即退出

	

隐匿与脱战行为互相制约

	

Hermit 状态管理




4

	

IncreaseSpeed+Afterimage

	

疾风残影

	

达到速度阈值后留下残影，按 E 回到最近一次有效残影

	

速度积累改变回溯玩法

	

Afterimage




5

	

Wolf+Rally

	

群狼阵型

	

多名狼骰持有者保持队形时触发群体嚎叫，短暂标记附近敌人

	

数量条件转化为团队队形玩法

	

Wolf




6

	

FogOfWar+Tactician

	

战场迷雾

	

迷雾中按 E 发动一次短暂雷达扫描，而非持续暴露敌人

	

玩家主动选择侦察时机

	

Tactician




7

	

SmokeVision+ToxicSmoke

	

毒雾观测站

	

自己的毒雾区域内敌人被标记，队友可以识别目标

	

烟雾从伤害区域变成团队情报区域

	

ToxicSmoke




8

	

Evasion+IncreaseSpeed

	

幻影冲刺

	

成功闪避后，下一次方向输入可触发短距离突进

	

闪避结果改变移动方式

	

Evasion




9

	

Crouch+NoRecoil

	

战术架枪

	

蹲伏后完成稳定射击节奏，可生成短暂的射击位置标记

	

需要主动架枪，而不是单纯叠加精准

	

NoRecoil




10

	

LastStand+ResetOnReload

	

最后一轮

	

弹匣最后一发命中后，下一次换弹触发一次特殊补弹窗口

	

将最后一发与换弹动作串成操作循环

	

ResetOnReload




11

	

Empress+Bank

	

国库救援

	

银行收入进入女皇救援进度，达到条件后由持有者选择救援对象

	

经济收益转换成主动团队决策

	

Empress




12

	

Emperor+Necromancer

	

不灭王朝

	

队友死亡时优先触发一次指定位置救援，超出范围则保留复活机会

	

两种复活机制形成优先级选择

	

Emperor




13

	

FireLord+SlyFox

	

延迟焚城

	

燃烧弹可以被延迟引爆，爆炸前出现明显预警

	

改变投掷物的时机和区域控制

	

SlyFox




14

	

Thorns+ReverseCausality

	

因果荆棘

	

延迟伤害期间，受到的有效伤害会记录反击对象，结算时统一反弹

	

延迟伤害改变反击结算时机

	

ReverseCausality




15

	

SniperElite+Hermit

	

暗影狙击

	

隐匿状态下完成持续开镜，第一次命中会留下短暂定位标记

	

需要隐藏、瞄准、选择开火时机

	

SniperElite




16

	

Satellite+HighGravity

	

天坠

	

在低重力状态积累滞空，主动落地时触发更强的冲击波

	

将空中移动转化为落地时机玩法

	

HighGravity




17

	

JumpHeal+Skyline

	

云端回响

	

飞行期间完成有效跳跃，落地时触发一次队友治疗脉冲

	

飞行和落地形成完整操作链

	

Skyline




18

	

Evasion+Amber

	

冰镜反击

	

成功触发闪避后，短暂冻结最近的攻击者

	

将闪避结果转化为控制效果

	

Evasion




19

	

Prophet+GuardianAngel

	

命运守护

	

预知层数可以主动消耗，用来指定下一次致命伤害的保护窗口

	

从被动保护变成资源管理

	

Prophet




20

	

PoisonBlade+Frostmourne

	

寒霜葬刃

	

持刀攻击积累寒霜印记，主动按 E 消耗印记，短暂冻结被标记目标

	

毒刃和冰霜变成印记积累与释放机制

	

PoisonBlade

Combo 实现注意事项

这里有三个值得特别强调的设计。

1. Pope+Rally 不要再做全队 HP 乘法。

Pope 已经是全队 HP 增幅，Rally 已经有团队范围收益。继续乘算只会让它们成为数值叠加。

新的价值应该是：

队友集合。

进入有效范围。

触发一次团队事件。

让其他玩家感受到 combo 的存在。

2. Empress+Bank 应该让经济成为资源，而不是再增加收入倍率。

当前 Bank、Empress、Capitalist、Miser、LoanShark 已经覆盖了大量经济数值玩法。

因此 combo 应该改变钱的用途，而不是再造一个收入翻倍。

3. Prophet+GuardianAngel 可以成为高质量 combo。

原本两个骰子都属于自动保护。

组合后改为：

Prophet 负责积累预知资源。

GuardianAngel 负责保护机制。

玩家决定什么时候消耗资源。

这是真正的玩法改变。

不建议立即制作的 combo

20 条中，我认为优先级最低的是：

Regeneration+Hermit：与现有脱战恢复机制相近。

Crouch+NoRecoil：玩家容易感觉只是已有功能同时生效。

Evasion+Amber：如果冰冻只是在闪避后自动触发，主动性不足。

可以先保留设计，不必急着进入 Registry。

Q3. 现有 10 个 dice 主动化重做

这里我不认为清单里的十个骰子都值得重做。

其中有些骰子已经具备很强的身份，只是缺少主动决策；另一些骰子的问题是设计本身太单一。

我的原则是：保留原来的核心身份，增加一个玩家可以掌握的主动机制，而不是完全替换。

10 个骰子重做表

排名

	

Dice

	

现效果

	

新效果

	

玩家动作




1

	

GunHealer

	

命中回血 5 HP

	

按 E 选择最近队友进入医疗链接，命中敌人时将部分治疗转移给队友

	

主动靠近队友并选择治疗窗口




2

	

Regeneration

	

脱战 2 秒后每秒回血 6 HP

	

按 E 进入治疗姿态，保持蹲伏、不移动、不攻击完成引导，随后触发恢复

	

主动选择安全地点和治疗时机




3

	

IncreaseSpeed

	

持续移动增加移速，受击清零

	

达到速度上限后按 E 释放一次方向突进，突进后速度重新积累

	

规划路线、保存速度、选择突进时机




4

	

Wolf

	

按狼队友数量获得属性加成

	

按 E 发出狼嚎，附近狼骰持有者响应后触发一次群体狩猎标记

	

观察队友位置，主动组织进攻




5

	

Giant

	

体型极大化、HP×4

	

跳跃后主动选择落地时机，落地触发冲击环并短暂暴露敌人

	

利用跳跃寻找合适落点




6

	

Berserker

	

HP 越低伤害越高，最高 +300%

	

按 E 主动进入狂暴状态，短时间锁定攻击目标；结束后进入虚弱期

	

决定什么时候承担风险




7

	

Vampire

	

造成伤害吸血，低血量吸血翻倍

	

按 E 将近期吸血积累转化为一次队友治疗或自身紧急恢复

	

管理血液资源，选择救援或自保




8

	

Pope

	

全队 HP×2

	

按 E 发布一次神圣集结，附近队友短暂获得保护；需要队友响应才能发挥完整效果

	

选择全队集结时机




9

	

RoyalBarrier

	

高 HP、高甲、移速×0.55

	

按 E 进入防御阵地，朝向攻击来源时获得额外防护；移动会取消阵地状态

	

选择防守位置和朝向




10

	

Paladin

	

额外护甲，破甲后获得移速和 HP

	

将破甲产生的能量储存起来，按 E 释放一次短时守护领域

	

控制破甲时机并主动释放能量

逐个实现建议
1. GunHealer：从个人回血变成团队医疗
最值得重做

建议保留原有命中回血作为基础能力。

新增：

按 E 绑定最近的受伤队友。

持续攻击敌人。

将一部分命中回血转移给绑定队友。

队友距离超出范围，医疗链接断开。

实现：

OnPlayerButtonsChanged

EventPlayerHurt

Health

玩家位置检测

CBeam 表现医疗链接

不需要新模型和粒子。

价值：原本的个人生存骰子变成团队辅助骰子。

2. Regeneration：从自动回血变成主动治疗

建议保留原来的脱战恢复作为基础。

新增 E 治疗姿态：

蹲下进入引导。

移动或开火取消引导。

引导完成产生一次治疗。

周围队友也能获得少量治疗。

实现：

OnPlayerButtonsChanged

EventWeaponFire

EventPlayerHurt

Health

MoveLockManager 不必使用，避免不必要地锁死玩家移动。

价值：让玩家必须主动寻找安全空间，而不是单纯躲起来等待回血。

3. IncreaseSpeed：从线性成长变成速度管理

现有疾风步的问题是：玩家只要一直移动，收益就会自动增加。

新增：

保留速度积累。

达到上限后解锁 E。

按 E 沿当前移动方向突进。

突进后速度归零或部分清除。

受到攻击时仍然清空积累。

实现：

OnPlayerButtonsChanged

Velocity

VelocityModifier

SetAlpha 或现有 BeamFx 表现冲刺轨迹。

注意：需要使用现有移动状态和碰撞检测，不能让突进直接穿墙。

4. Wolf：从队友数量加成变成团队协调

现有效果有一个问题：队友数量是被动条件。

新增：

按 E 发出狼嚎。

周围拥有 Wolf 的队友可以响应。

响应人数达到门槛后，产生群体狩猎标记。

没有队友响应则不产生完整效果。

实现：

OnPlayerButtonsChanged

EventPlayerHurt

玩家距离检测

SoundEvent

GlowUtil

不要增加狼模型。现有狼王、狼骰子的视觉表现可以保留。

5. Giant：让巨大体型真正参与战斗行为

现有 Giant 的体型和 HP 已经足够形成鲜明身份。

不建议继续增加 HP。

新增：

跳跃。

选择落点。

落地触发冲击环。

冲击环内敌人被短暂标记。

实现：

Jump 状态

Velocity.Z

ShockRingFx

GlowUtil

风险：巨大体型本身可能造成地图碰撞和视角问题，不能让主动化进一步恶化这些问题。

6. Berserker：从低血量被动增伤变成风险选择

现有低血量增伤已经很有辨识度。

建议：

按 E 开启狂暴。

狂暴期间锁定短暂输出窗口。

狂暴结束进入虚弱期，不能无限连续开启。

血量越低，狂暴持续时间可以越短。

实现：

OnPlayerButtonsChanged

Health

Damage

VelocityModifier

SoundEvent

不要让狂暴继续叠加额外的大量伤害，否则会与现有 DamageMultiplier、Combo、Overheat 形成数值膨胀。

7. Vampire：从吸血转化为生命资源分配

建议新增吸血储备机制。

造成伤害积累血液。

按 E 选择自我恢复或最近队友治疗。

治疗需要消耗储备。

储备有上限。

实现：

OnPlayerTakeDamagePre

EventPlayerHurt

Health

CBeam

这让 Vampire 从纯输出续航转化为具有团队决策的骰子。

8. Pope：从全队 HP 放大变成团队保护

Pope 不需要删除原效果。

新增：

按 E 发动神圣集结。

附近队友进入领域获得一次有限保护。

队友离开领域，保护不再刷新。

冷却结束后可以重新集结。

实现：

OnPlayerButtonsChanged

Health

Armor

CBeam

CEnvParticleGlow

注意不能直接复制 GuardianAngel 的自动致命伤害抵挡。可以考虑使用有限次数的伤害削减或护盾。

9. RoyalBarrier：从慢速肉盾变成阵地型角色

新增：

按 E 开启阵地模式。

玩家不能快速移动。

面向攻击来源时获得额外减伤。

转身和移动需要重新调整防守位置。

实现：

OnPlayerButtonsChanged

OnPlayerTakeDamagePre

MoveLockManager 或 VelocityModifier

GlowUtil

注意：不要做真正的实体墙。现有 API 清单没有提供可靠的自定义碰撞墙实现依据。

10. Paladin：从破甲成长变成护盾资源管理

建议保留破甲成长。

新增：

每次破甲记录守护能量。

按 E 消耗能量。

周围队友短暂获得保护。

能量不足时无法启动。

实现：

OnPlayerTakeDamagePre

Armor

Health

CBeam

GlowUtil

这样 Paladin 的破甲不再只是一个成长触发器，而是可以主动管理的资源。

重做优先级结论

Dice

	

是否值得

	

理由




GunHealer

	

强烈推荐

	

从个人治疗转成团队辅助




Regeneration

	

强烈推荐

	

自动效果转主动决策




IncreaseSpeed

	

强烈推荐

	

从数值成长转移动操作




Wolf

	

推荐

	

团队协同身份更鲜明




Giant

	

推荐

	

体型特色终于参与玩法




Berserker

	

推荐

	

风险与收益由玩家控制




Vampire

	

推荐

	

增加资源管理和团队价值




Pope

	

谨慎

	

原有全队 HP 已经很强




RoyalBarrier

	

谨慎

	

阵地模式可能影响正常移动




Paladin

	

谨慎

	

需要防止与 Shield 重复

Q4. 被低估的 5 个 API / 技巧

这里不讨论 API 能不能做光效，而讨论怎样用现有 API 创造新玩法。

API / 技巧

	

可以开发的 dice

	

具体玩法

	

为什么值得




OnPlayerButtonsChanged 的按下/释放边沿

	

CounterBeat

	

受击后在极短窗口按 E，完成一次反制

	

可以做反应、节奏、连招，而不只是监听按键




EventSmokegrenadeDetonate

	

SmokeBeacon

	

烟雾爆炸后，玩家可以选择将烟雾变成侦察信标

	

投掷物从一次性道具变成可操作的战术区域




EventWeaponReload + EventWeaponFire

	

MagazineTempo

	

识别射击次数、停火间隔、换弹顺序

	

可以构建完整的武器操作节奏




CDynamicProp.SetParent

	

BaitAndSwitch

	

将复用模型的动态道具附着到指定对象，或在分身完成后解除父子关系

	

可以做跟随、假身、动态诱饵，而不必增加模型




CEnvParticleGlow 的半径、Alpha 缩放和生命周期

	

FieldAnchor

	

构建随时间收缩的区域，玩家需要在区域消失前完成防守任务

	

把表现物变成明确的空间规则

我认为最值得进一步挖掘的是按钮状态。

OnPlayerButtonsChanged 不应该只被当成：

纯文本
按 E → 触发效果

它可以表达完整的行为：

纯文本
按下 → 保持 → 释放 → 间隔 → 再按下

例如：

短按 E：反制。

长按 E：蓄力。

松开 E：释放。

Duck + E：进入防御姿态。

Jump + E：空中技能。

Reload 后 E：主动释放换弹资源。

这些都不需要新的实体类型。

需要注意： 这里的长按时间、按键组合必须由已有输入状态和时间记录实现，不能假设引擎直接提供一个新的长按事件。

另外，UserMessage 208 也值得继续挖掘，但目前不建议在没有验证消息结构的情况下设计任意自定义雷达标记。你已经验证过的雷达干扰能力可以作为基础，其他能力需要单独验证。

Q5. 设计门槛：5 条硬规则

我建议把下面五条作为以后新增 dice 的内容准入标准。

每条都可以在一分钟内判断。

规则 1：必须有玩家主动行为
不合格条件

抽到骰子后，玩家不需要改变任何操作习惯，效果依然完整生效。

快速判断：

如果玩家完全不知道自己抽到了这个骰子，能不能照常玩，而且获得全部收益？

如果答案是能，原则上不应该作为新 dice。

例外：少量专门设计成被动防御的骰子可以保留，但不能让整个内容池都这样。

规则 2：必须存在决策窗口

每个主动技能至少要有一个值得玩家判断的时机。

例如：

什么时候反制？

什么时候治疗队友？

什么时候释放积累的能量？

什么时候开始冲锋？

什么时候使用侦察能力？

如果任何时候按 E 都一样，主动性仍然不足。

规则 3：必须改变玩家行为，而不只是改变结果

以下不合格：

伤害增加 20%。

移速增加 15%。

每次命中额外回血 5 HP。

每 10 秒自动触发一次增益。

以下合格：

必须控制射击节奏。

必须利用敌人换弹窗口。

必须和队友同步行动。

必须选择合适落点。

必须承担主动防御的站位成本。

规则 4：必须有明确的反制或代价

每个强力 dice 至少存在一种限制：

冷却。

引导时间。

资源消耗。

位置要求。

操作失败惩罚。

使用后的虚弱期。

队友配合条件。

没有代价的主动技能，很容易变成另一种自动增伤。

规则 5：必须产生可感知的玩法差异

一分钟测试：

把原骰子和新骰子分别交给两名玩家。

如果旁观者无法通过玩家行为判断他们拿到的是不同骰子，那么重做可能不够成功。

例如：

不合格

	

合格




两个骰子都是命中回血，只是回血不同

	

一个个人吸血，一个主动治疗队友




两个骰子都是增加移速

	

一个持续移动积累，一个主动突进




两个骰子都是敌人发光

	

一个自动暴露，一个需要玩家主动扫描




两个骰子都是增加护甲

	

一个自动防御，一个需要选择阵地

最终准入标准： 一个新 dice 至少满足主动行为、决策窗口、玩法差异三项；另外两项作为强力骰子的必要审查条件。

Q6. 下一步先做哪 5 个？

这里综合考虑：

实现成本：越低越优先。

玩家感知：能不能明显感受到玩法变化。

内容差异：是否避开现有 171 个骰子的同质化。

评分为设计阶段估算，5 分最高，不代表实测数据。

1. GunHealer 主动化

第一优先
5
成本优势
5
玩家感知
5
差异程度

从个人回血转为团队医疗。现有命中回血逻辑可以复用，新增内容主要是目标选择和治疗转移。

预计难度：低至中

2. CounterBeat

第二优先
4
成本优势
5
玩家感知
5
差异程度

受击后主动反制，能够直接利用已经验证的受击钩子和按键事件。非常适合做成有操作感的 rare。

预计难度：中

3. Regeneration 主动化

第三优先
5
成本优势
4
玩家感知
5
差异程度

现有恢复机制可以保留，只需增加主动治疗姿态和中断条件。投入很小，能明显改善被动数值贴纸的问题。

预计难度：低

4. TwinSignal

第四优先
4
成本优势
5
玩家感知
5
差异程度

两个人必须主动同步按键，天然具备娱乐服的互动性。可以用现有 ShockRingFx 做视觉反馈。

预计难度：中

5. SmokeBeacon

第五优先
3
成本优势
5
玩家感知
5
差异程度

让烟雾弹从单纯遮挡变成主动侦察工具。能把现有投掷物事件、GlowUtil 和 CBeam 结合起来。

预计难度：中

最终开发顺序

顺序

	

内容

	

建议定位

	

验收重点




1

	

GunHealer 重做

	

common

	

能否真正治疗指定队友




2

	

CounterBeat

	

rare

	

输入窗口是否稳定、是否有操作感




3

	

Regeneration 重做

	

common

	

引导中断是否可靠




4

	

TwinSignal

	

epic

	

多人同步是否稳定




5

	

SmokeBeacon

	

epic

	

烟雾位置和区域识别是否可靠

我刻意没有把 Giant、Pope、RoyalBarrier 放在前五。

原因是它们已经有鲜明的视觉和数值身份，改动成本更高，而且很容易引发平衡问题。相比之下，前五项更容易证明这次内容更新确实改变了玩法。

最后：我对下一阶段内容方向的判断

目前 171 个 dice 已经有很丰富的数值、特效、复活、控制和随机机制。继续增加同类效果，内容数量会增长，但实际体验未必增长。

我建议把未来新增内容的重心调整为下面五个方向：

反应型骰子

反制、闪避、换弹窗口、时机判断

协作型骰子

双人同步、医疗、队形、交叉火力

环境型骰子

烟雾、燃烧区域、阵地、空间控制

操作型骰子

跳跃、落地、突进、移动轨迹

资源决策型骰子

能量储存、治疗分配、主动消耗、风险管理

还有一个我认为非常重要的判断：

不要要求每个骰子都必须主动按 E。

否则 171 个骰子的问题会从「被动数值贴纸」变成「按 E 技能合集」。

真正的多样性应该是：

有些骰子考验反应。

有些骰子考验瞄准。

有些骰子考验移动。

有些骰子考验队友配合。

有些骰子考验资源管理。

有些骰子考验风险判断。

主动按键只是其中一种交互。

我的最终建议：先做 GunHealer、CounterBeat、Regeneration、TwinSignal、SmokeBeacon 五项，完成后再决定下一批内容。 这五项足以验证新内容方向，而不需要再增加一批同质化的数值骰子。

随着这段对话越来越长，ChatGPT 可能会遗漏聊天中较早提到的细节。升级订阅，即可在每次对话中保留更多上下文。
升级至 Plus