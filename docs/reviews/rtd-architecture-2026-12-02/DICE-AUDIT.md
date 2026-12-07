# Dice 内容审计 v1（173 个）

> 基于源码类名、`RarityConfig` 默认档位、`docs/dice-rarity-list.md` 效果描述、`DiceSynergy` 68 条 combo 生成。
> 没有玩家使用率/胜率数据；这里是机制重复与 combo 依赖审计，不是统计结论。

- dice 类：173
- combo：69
- 无 combo 的 dice：66
- 档位分布：legendary=12 / combo=6 / epic=26 / rare=60 / common=69

## 逐 dice 审计

| ClassName | 名称 | 档位 | 主机制 | combo 数 | combo 伙伴 | 处置 |
|---|---|---|---|---|---|---|
| `Awakener` | 觉醒者 | legendary | 防御/输出 | 1 | Evolution | 保留（有 combo 依赖） |
| `Cthulhu` | 克苏恩 | legendary | 防御/移动 | 1 | DuskDawn | 保留（有 combo 依赖） |
| `Excalibur` | 誓约胜利之剑 | legendary | 输出 | 0 | - | 保留 |
| `Fate` | 命运 | legendary | 特殊 | 1 | WheelOfFate | 保留（有 combo 依赖） |
| `FinalJudgment` | 坠落天空 | legendary | 区域 | 1 | Ragnarok | 保留（有 combo 依赖） |
| `FourHorsemen` | 四骑士 | legendary | 特殊 | 0 | - | 保留 |
| `God` | 神王 | legendary | 防御/输出 | 1 | Goddess | 保留（有 combo 依赖） |
| `Ragnarok` | 终焉 | legendary | 防御/输出 | 2 | NukeLeak, FinalJudgment | 保留（有 combo 依赖） |
| `SwordSaint` | 剑仙 | legendary | 输出 | 1 | Cutter | 保留（有 combo 依赖） |
| `WheelOfFate` | 命运之轮 | legendary | 复活 | 2 | Reincarnation, Fate | 保留（有 combo 依赖） |
| `WolfKing` | 狼王 | legendary | 移动/输出 | 1 | Wolf | 保留（有 combo 依赖） |
| `World` | 世界 | legendary | 特殊 | 2 | Heaven, Bugle | 保留（有 combo 依赖） |
| `BeyondHeaven` | 超越天堂 | combo | 特殊 | 0 | - | 保留 |
| `DeathKnightComplete` | 死亡骑士完全体 | combo | 防御/输出 | 0 | - | 保留 |
| `FireDragon` | 火巨龙 | combo | 特殊 | 0 | - | 保留 |
| `IceDragon` | 冰巨龙 | combo | 特殊 | 0 | - | 保留 |
| `Phoenix` | 菲尼克斯 | combo | 复活/防御/输出 | 0 | - | 保留 |
| `RadarStation` | 雷达站 | combo | 移动/信息 | 0 | - | 保留 |
| `DeathKnight` | 死亡骑士 | epic | 防御/输出 | 2 | Frostmourne, PainConverter | 保留（有 combo 依赖） |
| `DivineResurrection` | 神迹 | epic | 复活/防御/团队 | 1 | Kinship | 保留（有 combo 依赖） |
| `Dragonborn` | 龙裔 | epic | 复活/体型/召唤/位置 | 2 | Respawn, DragonSoul | 保留（有 combo 依赖） |
| `Drone` | 无人机 | epic | 输出/体型/召唤 | 2 | RepulsionField, Satellite | 保留（有 combo 依赖） |
| `Emperor` | 皇帝 | epic | 复活/防御/团队 | 1 | Empress | 保留（有 combo 依赖） |
| `Forsaken` | Forsaken | epic | 输出 | 0 | - | 保留 |
| `FourtyTwo` | 42 | epic | 防御/信息 | 0 | - | 保留 |
| `GunGod` | 枪神 | epic | 防御/输出/区域 | 1 | NoRecoil | 保留（有 combo 依赖） |
| `ImposterSyndrome` | 第六感 | epic | 信息/体型/召唤 | 1 | DecoyDummy | 保留（有 combo 依赖） |
| `InfiniteProliferation` | 无限增殖 | epic | 复活/防御 | 1 | Necromancer | 保留（有 combo 依赖） |
| `Izayoi` | 十六夜 | epic | 移动 | 1 | Heaven | 保留（有 combo 依赖） |
| `Kinship` | 羁绊 | epic | 防御/团队 | 1 | DivineResurrection | 保留（有 combo 依赖） |
| `Mosquito` | 蚊子 | epic | 控制/体型/召唤 | 1 | PlayAsChicken | 保留（有 combo 依赖） |
| `Nirvana` | 彼岸 | epic | 位置 | 1 | GuardianAngel | 保留（有 combo 依赖） |
| `NukeLeak` | 核弹泄露 | epic | 防御 | 1 | Ragnarok | 保留（有 combo 依赖） |
| `Pope` | 教皇 | epic | 防御/团队 | 1 | Priest | 保留（有 combo 依赖） |
| `Prophet` | 先知 | epic | 防御/输出 | 0 | - | 保留 |
| `Reincarnation` | 轮回 | epic | 特殊 | 1 | WheelOfFate | 保留（有 combo 依赖） |
| `RoyalBarrier` | 皇家壁垒 | epic | 移动 | 1 | Giant | 保留（有 combo 依赖） |
| `Singularity` | 奇点 | epic | 控制/团队 | 0 | - | 保留 |
| `Supernova` | 光之剑：超新星 | epic | 控制 | 2 | DivinePunishment, LaserCage | 保留（有 combo 依赖） |
| `Tactician` | 军师 | epic | 信息 | 0 | - | 保留 |
| `Taotie` | 饕餮 | epic | 特殊 | 0 | - | 保留 |
| `Titanfall` | 泰坦陨落 | epic | 输出 | 1 | Gargoyle | 保留（有 combo 依赖） |
| `Void` | 虚无 | epic | 防御/移动/信息 | 0 | - | 保留 |
| `Yagorou` | 亚戈鲁 | epic | 防御/输出 | 0 | - | 保留 |
| `Afterimage` | 残影 | rare | 移动/位置 | 1 | Skyline | 保留（有 combo 依赖） |
| `Berserker` | 狂战士 | rare | 输出 | 2 | Adrenaline, DamageMultiplier | 保留（有 combo 依赖） |
| `BlackHole` | 小型黑洞 | rare | 输出/控制/体型/召唤 | 2 | GravityWell, WhiteHole | 保留（有 combo 依赖） |
| `BoneMaggot` | 附骨之疽 | rare | 恢复/输出/信息 | 0 | - | 保留 |
| `C4Expert` | C4专家 | rare | 特殊 | 1 | HotPotato | 保留（有 combo 依赖） |
| `ChaosStorm` | 混沌风暴 | rare | 位置 | 1 | Twilight | 保留（有 combo 依赖） |
| `Combo` | 连击 | rare | 移动/输出/信息 | 3 | Vampire, Overheat, SpeedOnKill | 保留（有 combo 依赖） |
| `Countdown` | 倒计时 | rare | 输出/位置 | 0 | - | 保留 |
| `CounterBeat` | 反击窗口 | rare | 防御/输出 | 0 | - | 保留 |
| `DeagleKing` | 沙漠之鹰 | rare | 恢复/输出 | 2 | SniperElite, DeadHand | 保留（有 combo 依赖） |
| `Disarm` | 缴械 | rare | 输出 | 1 | PistolMaster | 保留（有 combo 依赖） |
| `DivinePunishment` | 天罚 | rare | 特殊 | 1 | Supernova | 保留（有 combo 依赖） |
| `DragonSoul` | 巨龙之魂 | rare | 团队 | 1 | Dragonborn | 保留（有 combo 依赖） |
| `DuskDawn` | 暮光 | rare | 防御/恢复/输出 | 1 | Cthulhu | 保留（有 combo 依赖） |
| `Empress` | 女皇 | rare | 复活/输出/经济 | 1 | Emperor | 保留（有 combo 依赖） |
| `Evasion` | 闪避 | rare | 特殊 | 1 | Shield | 保留（有 combo 依赖） |
| `Fibonacci` | 斐波那契 | rare | 防御/输出 | 0 | - | 保留 |
| `FireLord` | 炎魔 | rare | 防御/输出/区域 | 1 | Fireball | 保留（有 combo 依赖） |
| `Fool` | 愚者 | rare | 防御 | 0 | - | 保留 |
| `FrontlineBeast` | 前线巨兽 | rare | 移动/位置 | 1 | SpeedOnKill | 保留（有 combo 依赖） |
| `Giant` | 巨人 | rare | 防御/体型/召唤 | 1 | RoyalBarrier | 保留（有 combo 依赖） |
| `Goddess` | 神后 | rare | 团队 | 1 | God | 保留（有 combo 依赖） |
| `GravityWell` | 黑洞 | rare | 输出/控制 | 1 | BlackHole | 保留（有 combo 依赖） |
| `GrenadeKing` | 手雷王 | rare | 输出 | 1 | Martyrdom | 保留（有 combo 依赖） |
| `GuardianAngel` | 守护天使 | rare | 防御/恢复/输出 | 2 | Thorns, Nirvana | 保留（有 combo 依赖） |
| `Guillotine` | 斩首 | rare | 输出 | 0 | - | 保留（机制独特，无 combo） |
| `Heaven` | 天堂 | rare | 移动 | 2 | World, Izayoi | 保留（有 combo 依赖） |
| `Hermit` | 隐者 | rare | 信息 | 1 | ShadowWarrior | 保留（有 combo 依赖） |
| `IceBeam` | 寒冰射线 | rare | 控制 | 2 | PoisonBlade, Amber | 保留（有 combo 依赖） |
| `Knight` | 骑士 | rare | 团队 | 0 | - | 保留 |
| `LaserCage` | 激光牢笼 | rare | 特殊 | 2 | ThunderChain, Supernova | 保留（有 combo 依赖） |
| `MagneticPulse` | 磁力脉冲 | rare | 输出/控制 | 2 | Thorns, RepulsionField | 保留（有 combo 依赖） |
| `Martyrdom` | 殉爆 | rare | 输出/区域/团队 | 1 | GrenadeKing | 保留（有 combo 依赖） |
| `Mimic` | 模仿大师 | rare | 特殊 | 1 | Trickster | 保留（有 combo 依赖） |
| `Necromancer` | 死灵法师 | rare | 复活/防御/团队 | 1 | InfiniteProliferation | 保留（有 combo 依赖） |
| `Nightglow` | 夜光 | rare | 信息 | 0 | - | 保留 |
| `PainConverter` | 痛觉转化 | rare | 移动/输出 | 3 | Adrenaline, DeathKnight, Miser | 保留（有 combo 依赖） |
| `Parasite` | 寄生 | rare | 移动/输出 | 1 | Plague | 保留（有 combo 依赖） |
| `PlayAsChicken` | 鸡神 | rare | 移动/体型/召唤 | 1 | Mosquito | 保留（有 combo 依赖） |
| `Prayer` | 祈愿 | rare | 特殊 | 0 | - | 保留 |
| `Rally` | 集结 | rare | 防御/输出/团队 | 0 | - | 保留 |
| `RepulsionField` | 斥力场 | rare | 输出 | 2 | Drone, MagneticPulse | 保留（有 combo 依赖） |
| `ResetOnReload` | 快手 | rare | 输出 | 0 | - | 保留 |
| `Respawn` | 涅槃 | rare | 复活/防御 | 1 | Dragonborn | 保留（有 combo 依赖） |
| `ReturnToSender` | 遣返 | rare | 位置 | 0 | - | 保留 |
| `ReverseCausality` | 因果倒置 | rare | 输出 | 0 | - | 保留 |
| `RouletteGambler` | 轮盘赌徒 | rare | 移动/输出 | 0 | - | 保留 |
| `Sacrifice` | 献祭 | rare | 复活/移动/团队 | 0 | - | 保留 |
| `Satellite` | 卫星 | rare | 移动 | 1 | Drone | 保留（有 combo 依赖） |
| `Shield` | 坚盾 | rare | 防御/输出 | 1 | Evasion | 保留（有 combo 依赖） |
| `Skyline` | 天际 | rare | 移动 | 2 | NoRecoil, Afterimage | 保留（有 combo 依赖） |
| `SmokeVision` | 烟雾克星 | rare | 输出/区域 | 1 | SmokeBomb | 保留（有 combo 依赖） |
| `SniperElite` | 狙击精英 | rare | 输出 | 1 | DeagleKing | 保留（有 combo 依赖） |
| `SoulEater` | 噬魂者 | rare | 恢复/输出 | 1 | Vampire | 保留（有 combo 依赖） |
| `SpeedOnKill` | 猎杀快感 | rare | 移动/输出 | 2 | FrontlineBeast, Combo | 保留（有 combo 依赖） |
| `Synced` | 心有灵犀 | rare | 输出 | 0 | - | 保留 |
| `Twilight` | 黄昏之时 | rare | 位置 | 1 | ChaosStorm | 保留（有 combo 依赖） |
| `Vampire` | 吸血鬼 | rare | 恢复/输出 | 2 | SoulEater, Combo | 保留（有 combo 依赖） |
| `WASDChaos` | 方向错乱 | rare | 控制 | 0 | - | 保留 |
| `WhiteHole` | 白洞 | rare | 控制/团队 | 1 | BlackHole | 保留（有 combo 依赖） |
| `Adrenaline` | 肾上腺素 | common | 防御/移动 | 3 | Berserker, Overheat, PainConverter | 保留（有 combo 依赖） |
| `Amber` | 琥珀 | common | 控制 | 1 | IceBeam | 保留（有 combo 依赖） |
| `Anatomist` | 解剖学家 | common | 输出 | 0 | - | 保留 |
| `Bank` | 银行 | common | 经济/团队 | 1 | Miser | 保留（有 combo 依赖） |
| `Bounty` | 赏金猎人 | common | 经济 | 1 | Capitalist | 保留（有 combo 依赖） |
| `Bugle` | 冲锋号 | common | 移动/输出/团队 | 1 | World | 保留（有 combo 依赖） |
| `Capitalist` | 资本家 | common | 经济 | 1 | Bounty | 保留（有 combo 依赖） |
| `Corona` | 日冕 | common | 复活 | 0 | - | 保留 |
| `Crouch` | 蹲伏 | common | 防御 | 0 | - | 观察（恢复类重叠，但无 combo） |
| `Cupid` | 丘比特 | common | 特殊 | 0 | - | 保留 |
| `Curse` | 怨念 | common | 输出/信息/团队 | 0 | - | 保留 |
| `Cutter` | 刺客信条 | common | 移动/输出 | 1 | SwordSaint | 保留（有 combo 依赖） |
| `DamageMultiplier` | 毁灭之力 | common | 输出 | 1 | Berserker | 保留（有 combo 依赖） |
| `DeadHand` | 死手 | common | 输出 | 1 | DeagleKing | 保留（有 combo 依赖） |
| `Deaf` | 失聪 | common | 输出/信息 | 0 | - | 保留 |
| `DecoyDummy` | 假人诱饵 | common | 体型/召唤 | 1 | ImposterSyndrome | 保留（有 combo 依赖） |
| `Echo` | 回音 | common | 输出 | 0 | - | 保留 |
| `EchoMark` | 残响标记 | common | 输出/信息 | 0 | - | 保留 |
| `Eclipse` | 月蚀 | common | 移动/输出/信息 | 0 | - | 保留 |
| `Evolution` | 进化 | common | 移动/输出 | 1 | Awakener | 保留（有 combo 依赖） |
| `Fireball` | 火球术 | common | 输出/区域 | 1 | FireLord | 保留（有 combo 依赖） |
| `FogOfWar` | 迷雾行者 | common | 信息 | 0 | - | 保留 |
| `Frostmourne` | 霜之哀伤 | common | 防御/输出 | 1 | DeathKnight | 保留（有 combo 依赖） |
| `Gaia` | 大地母亲 | common | 特殊 | 1 | HangedMan | 保留（有 combo 依赖） |
| `Gargoyle` | 石像 | common | 防御 | 1 | Titanfall | 保留（有 combo 依赖） |
| `GunHealer` | 绝命枪师 | common | 恢复 | 0 | - | 已重做（团队医疗；按 E 链接队友） |
| `HangedMan` | 倒吊者 | common | 特殊 | 1 | Gaia | 保留（有 combo 依赖） |
| `HighGravity` | 千钧 | common | 防御/移动/输出 | 0 | - | 保留 |
| `HotPotato` | 烫手山芋 | common | 输出 | 1 | C4Expert | 保留（有 combo 依赖） |
| `IncreaseSpeed` | 疾风步 | common | 移动/输出 | 0 | - | 保留 |
| `InfiniteAmmo` | 无限火力 | common | 输出 | 0 | - | 保留 |
| `InfoHole` | 信息黑洞 | common | 信息 | 0 | - | 软禁用候选（无 combo；与 Jammer/RadarJammer 重叠） |
| `IronHead` | 铁头功 | common | 输出 | 0 | - | 保留（机制独特，无 combo） |
| `Jammer` | 干扰器 | common | 移动/信息 | 0 | - | 保留 |
| `Jester` | 小丑 | common | 移动/输出 | 0 | - | 保留 |
| `JumpHeal` | 跳跳糖 | common | 恢复 | 1 | Regeneration | 保留（有 combo 依赖） |
| `Karma` | 因果报应 | common | 移动 | 1 | Plague | 保留（有 combo 依赖） |
| `LastStand` | 最后一发 | common | 输出 | 0 | - | 保留（机制独特，无 combo） |
| `LoanShark` | 高利贷 | common | 经济 | 1 | Miser | 保留（有 combo 依赖） |
| `LongerFlashes` | 闪光大师 | common | 移动 | 0 | - | 保留 |
| `Lottery` | 彩票 | common | 特殊 | 1 | Lucky | 保留（有 combo 依赖） |
| `Lucky` | 幸运星 | common | 恢复/移动 | 1 | Lottery | 保留（有 combo 依赖） |
| `Miser` | 吝啬鬼 | common | 防御 | 3 | Bank, LoanShark, PainConverter | 保留（有 combo 依赖） |
| `NoExplosives` | 哑火 | common | 区域 | 0 | - | 保留（机制独特，无 combo） |
| `NoRecoil` | 铁腕 | common | 输出 | 2 | Skyline, GunGod | 保留（有 combo 依赖） |
| `Overheat` | 红温 | common | 移动/输出 | 2 | Adrenaline, Combo | 保留（有 combo 依赖） |
| `Paladin` | 圣骑士 | common | 移动 | 0 | - | 保留 |
| `Payback` | 以牙还牙 | common | 输出/经济 | 0 | - | 保留 |
| `Pickpocket` | 扒窃 | common | 经济 | 0 | - | 保留 |
| `PistolMaster` | 手枪大师 | common | 输出/经济 | 1 | Disarm | 保留（有 combo 依赖） |
| `Plague` | 瘟疫 | common | 特殊 | 2 | Karma, Parasite | 保留（有 combo 依赖） |
| `PoisonBlade` | 淬毒之刃 | common | 输出/区域 | 1 | IceBeam | 待定（有 combo：IceBeam+PoisonBlade；先处理 combo 再禁用） |
| `Priest` | 牧师 | common | 恢复/团队 | 1 | Pope | 保留（有 combo 依赖） |
| `RadarJammer` | 雷达干扰 | common | 信息 | 0 | - | 保留 |
| `Redemption` | 赎罪 | common | 复活/输出 | 0 | - | 保留 |
| `Regeneration` | 生命之泉 | common | 恢复 | 1 | JumpHeal | 已重做（主动治疗；保留 combo） |
| `ReloadGap` | 换弹窗口 | common | 防御/输出 | 0 | - | 保留 |
| `SacrificeSelf` | 牺牲 | common | 移动/输出/团队 | 0 | - | 保留 |
| `ShadowWarrior` | 影子武士 | common | 信息/体型/召唤 | 1 | Hermit | 保留（有 combo 依赖） |
| `SlyFox` | 狡猾狐狸 | common | 输出/区域 | 0 | - | 保留 |
| `SmokeBomb` | 迷雾逃生 | common | 信息/区域 | 1 | SmokeVision | 保留（有 combo 依赖） |
| `Teneril` | 忒尼尔 | common | 控制/团队 | 0 | - | 保留 |
| `Thorns` | 魔镜 | common | 输出 | 2 | GuardianAngel, MagneticPulse | 保留（有 combo 依赖） |
| `ThunderChain` | 雷劫 | common | 防御/输出 | 1 | LaserCage | 保留（有 combo 依赖） |
| `ToxicSmoke` | 致命毒雾 | common | 区域 | 0 | - | 保留 |
| `Traitor` | 叛徒 | common | 团队 | 0 | - | 保留 |
| `Trickster` | 诡术师 | common | 特殊 | 1 | Mimic | 保留（有 combo 依赖） |
| `WeaponRoulette` | 武器轮盘 | common | 输出 | 0 | - | 保留 |
| `Wolf` | 狼 | common | 移动/输出/团队 | 1 | WolfKing | 保留（有 combo 依赖） |

## 机制簇汇总

- **输出（80）**：Awakener, Excalibur, God, Ragnarok, SwordSaint, WolfKing, DeathKnightComplete, Phoenix, DeathKnight, Drone, Forsaken, GunGod, Prophet, Titanfall, Yagorou, Berserker, BlackHole, BoneMaggot, Combo, Countdown, CounterBeat, DeagleKing, Disarm, DuskDawn, Empress, Fibonacci, FireLord, GravityWell, GrenadeKing, GuardianAngel, Guillotine, MagneticPulse, Martyrdom, PainConverter, Parasite, Rally, RepulsionField, ResetOnReload, ReverseCausality, RouletteGambler, Shield, SmokeVision, SniperElite, SoulEater, SpeedOnKill, Synced, Vampire, Anatomist, Bugle, Curse, Cutter, DamageMultiplier, DeadHand, Deaf, Echo, EchoMark, Eclipse, Evolution, Fireball, Frostmourne, HighGravity, HotPotato, IncreaseSpeed, InfiniteAmmo, IronHead, Jester, LastStand, NoRecoil, Overheat, Payback, PistolMaster, PoisonBlade, Redemption, ReloadGap, SacrificeSelf, SlyFox, Thorns, ThunderChain, WeaponRoulette, Wolf
- **防御（37）**：Awakener, Cthulhu, God, Ragnarok, DeathKnightComplete, Phoenix, DeathKnight, DivineResurrection, Emperor, FourtyTwo, GunGod, InfiniteProliferation, Kinship, NukeLeak, Pope, Prophet, Void, Yagorou, CounterBeat, DuskDawn, Fibonacci, FireLord, Fool, Giant, GuardianAngel, Necromancer, Rally, Respawn, Shield, Adrenaline, Crouch, Frostmourne, Gargoyle, HighGravity, Miser, ReloadGap, ThunderChain
- **移动（34）**：Cthulhu, WolfKing, RadarStation, Izayoi, RoyalBarrier, Void, Afterimage, Combo, FrontlineBeast, Heaven, PainConverter, Parasite, PlayAsChicken, RouletteGambler, Sacrifice, Satellite, Skyline, SpeedOnKill, Adrenaline, Bugle, Cutter, Eclipse, Evolution, HighGravity, IncreaseSpeed, Jammer, Jester, Karma, LongerFlashes, Lucky, Overheat, Paladin, SacrificeSelf, Wolf
- **团队（21）**：DivineResurrection, Emperor, Kinship, Pope, Singularity, DragonSoul, Goddess, Knight, Martyrdom, Necromancer, Rally, Sacrifice, WhiteHole, Bank, Bugle, Curse, Priest, SacrificeSelf, Teneril, Traitor, Wolf
- **特殊（20）**：Fate, FourHorsemen, World, BeyondHeaven, FireDragon, IceDragon, Reincarnation, Taotie, C4Expert, DivinePunishment, Evasion, LaserCage, Mimic, Prayer, Cupid, Gaia, HangedMan, Lottery, Plague, Trickster
- **信息（19）**：RadarStation, FourtyTwo, ImposterSyndrome, Tactician, Void, BoneMaggot, Combo, Hermit, Nightglow, Curse, Deaf, EchoMark, Eclipse, FogOfWar, InfoHole, Jammer, RadarJammer, ShadowWarrior, SmokeBomb
- **复活（12）**：WheelOfFate, Phoenix, DivineResurrection, Dragonborn, Emperor, InfiniteProliferation, Empress, Necromancer, Respawn, Sacrifice, Corona, Redemption
- **区域（11）**：FinalJudgment, GunGod, FireLord, Martyrdom, SmokeVision, Fireball, NoExplosives, PoisonBlade, SlyFox, SmokeBomb, ToxicSmoke
- **控制（11）**：Mosquito, Singularity, Supernova, BlackHole, GravityWell, IceBeam, MagneticPulse, WASDChaos, WhiteHole, Amber, Teneril
- **恢复（11）**：BoneMaggot, DeagleKing, DuskDawn, GuardianAngel, SoulEater, Vampire, GunHealer, JumpHeal, Lucky, Priest, Regeneration
- **体型（9）**：Dragonborn, Drone, ImposterSyndrome, Mosquito, BlackHole, Giant, PlayAsChicken, DecoyDummy, ShadowWarrior
- **召唤（9）**：Dragonborn, Drone, ImposterSyndrome, Mosquito, BlackHole, Giant, PlayAsChicken, DecoyDummy, ShadowWarrior
- **位置（8）**：Dragonborn, Nirvana, Afterimage, ChaosStorm, Countdown, FrontlineBeast, ReturnToSender, Twilight
- **经济（8）**：Empress, Bank, Bounty, Capitalist, LoanShark, Payback, Pickpocket, PistolMaster

## 处置汇总

- **保留（有 combo 依赖）**（106）：Awakener, Cthulhu, Fate, FinalJudgment, God, Ragnarok, SwordSaint, WheelOfFate, WolfKing, World, DeathKnight, DivineResurrection, Dragonborn, Drone, Emperor, GunGod, ImposterSyndrome, InfiniteProliferation, Izayoi, Kinship, Mosquito, Nirvana, NukeLeak, Pope, Reincarnation, RoyalBarrier, Supernova, Titanfall, Afterimage, Berserker, BlackHole, C4Expert, ChaosStorm, Combo, DeagleKing, Disarm, DivinePunishment, DragonSoul, DuskDawn, Empress, Evasion, FireLord, FrontlineBeast, Giant, Goddess, GravityWell, GrenadeKing, GuardianAngel, Heaven, Hermit, IceBeam, LaserCage, MagneticPulse, Martyrdom, Mimic, Necromancer, PainConverter, Parasite, PlayAsChicken, RepulsionField, Respawn, Satellite, Shield, Skyline, SmokeVision, SniperElite, SoulEater, SpeedOnKill, Twilight, Vampire, WhiteHole, Adrenaline, Amber, Bank, Bounty, Bugle, Capitalist, Cutter, DamageMultiplier, DeadHand, DecoyDummy, Evolution, Fireball, Frostmourne, Gaia, Gargoyle, HangedMan, HotPotato, JumpHeal, Karma, LoanShark, Lottery, Lucky, Miser, NoRecoil, Overheat, PistolMaster, Plague, Priest, Regeneration, ShadowWarrior, SmokeBomb, Thorns, ThunderChain, Trickster, Wolf
- **保留**（59）：Excalibur, FourHorsemen, BeyondHeaven, DeathKnightComplete, FireDragon, IceDragon, Phoenix, RadarStation, Forsaken, FourtyTwo, Prophet, Singularity, Tactician, Taotie, Void, Yagorou, BoneMaggot, Countdown, CounterBeat, Fibonacci, Fool, Knight, Nightglow, Prayer, Rally, ResetOnReload, ReturnToSender, ReverseCausality, RouletteGambler, Sacrifice, Synced, WASDChaos, Anatomist, Corona, Cupid, Curse, Deaf, Echo, EchoMark, Eclipse, FogOfWar, HighGravity, IncreaseSpeed, InfiniteAmmo, Jammer, Jester, LongerFlashes, Paladin, Payback, Pickpocket, RadarJammer, Redemption, ReloadGap, SacrificeSelf, SlyFox, Teneril, ToxicSmoke, Traitor, WeaponRoulette
- **保留（机制独特，无 combo）**（4）：Guillotine, IronHead, LastStand, NoExplosives
- **观察（恢复类重叠，但无 combo）**（1）：Crouch
- **保留重做（无 combo；团队医疗方向）**（1）：GunHealer
- **软禁用候选（无 combo；与 Jammer/RadarJammer 重叠）**（1）：InfoHole
- **待定（有 combo：IceBeam+PoisonBlade；先处理 combo 再禁用）**（1）：PoisonBlade
