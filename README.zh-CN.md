[English](README.md) | **简体中文**

# RollTheDice — CS2 骰子插件（Kacyra 增强版）

[![License](https://img.shields.io/badge/License-GPLv3-blue)](LICENSE)

**基于 [Kandru/cs2-roll-the-dice](https://github.com/Kandru/cs2-roll-the-dice) 的深度修改版**，扩展至 173 个骰子、69 条组合技（Combo Synergy）、四档稀有度抽取、可点击三选一卡片、多骰子叠加、统一无敌/buff 系统与作弊指令守卫等大量新机制。

> **原项目**：[Kandru/cs2-roll-the-dice](https://github.com/Kandru/cs2-roll-the-dice) by [@Kandru](https://github.com/Kandru) & [@derkalle4](https://github.com/derkalle4)  
> 本项目遵循 GPLv3 协议，保留原作者全部版权。

---

## 目录

- [特性概览](#特性概览)
- [骰子列表](#骰子列表)
- [安装指南](#安装指南)
- [命令说明](#命令说明)
- [JSON 配置详解](#json-配置详解)
- [平衡性调整指南](#平衡性调整指南)
- [编译指南](#编译指南)
- [常见问题](#常见问题)
- [许可证](#许可证)

---

## 特性概览

相比原版 35 个骰子，本版大幅扩展：

| 特性 | 说明 |
|------|------|
| **173 个骰子** | 涵盖战斗、生存、团队、经济、全局等各类效果 |
| **6 个合成 / 进化骰** | 冰巨龙、火巨龙、死亡骑士完全体、超越天堂、菲尼克斯、雷达站（稀有度 combo 档，仍可极低概率抽到） |
| **69 条组合技 (Combo Synergy)** | 两名玩家持有特定骰子对时双方效果增强，按持有者同队实时判定 |
| **四档稀有度抽取** | 普通 / 稀有 / 史诗 / 传说 + combo 档，权重与逐骰定档均可配置；抽到传说/combo 全服播报 |
| **多骰子叠加** | 玩家可同时持有多个不同类型的骰子 |
| **统一 buff 系统** | 伤害 / 减伤 / 移速经 `StackingBonusManager` 统一结算，支持叠层与限时 |
| **统一无敌** | `Invulnerability` 由主插件伤害钩子统一拦截，复活类骰子共用 |
| **作弊指令守卫 (CheatGuard)** | `sv_cheats 1` 环境下，仅 ≥2 真人时拦截非管理员的作弊指令与常见作弊 cvar |
| **分类粒子特效** | 173 个骰子逐一配粒子，覆盖「玩家实体（持续附着/环绕/痕迹）、射击战斗（枪口/击杀/击杀者/爆头/伤害反馈）、回合事件（触发/回合开始/回合结束）、UI（HUD 面板/粒子预览菜单）」四类；**稀有度越高覆盖类别越多**。持续类均用每 tick 跟随的独立粒子，**不挂常驻光环** |
| **可点击三选一卡片** | 订阅工坊 UI addon 后，用鼠标点击选择骰子；客户端没有 UI 或未验证时自动随机发放。服务器依赖 PanoramaManager + 工坊 `3849987613` |
| **选中即显示效果** | 选完/随机获得 dice 后，聊天自动显示名字与完整效果，不需要手动 `!rtd status` |
| **回合 MVP 奖励** | 回合 MVP 下回合额外获得 1 个骰子；仅真人、不叠加 |
| **软/硬保底** | Epic 18 抽、Legendary 60 抽硬保底；软保底渐进，稀有度不会泛滥 |
| **狼群 opt-in** | `!rtd pack on/off`；默认只增强自己，队友开启后才接受 Wolf 狼群/狼嚎增益 |
| **Dice 质量重构** | Capitalist、JumpHeal、PistolMaster、PoisonBlade、Thorns、Frostmourne、Echo、Prophet、NoExplosives、Jammer、Lucky、Lottery、IronHead、Bank、InfiniteAmmo |
| **全中文界面** | 所有提示、骰子名、描述均已汉化 |
| **高度可配置** | 每个骰子的参数均通过 JSON 配置，支持地图级覆盖 |

### 设计理念

- 骰子名称偏好创意短名（如"涅槃""疾风步""命悬一线"），描述白话易懂
- 数值优先使用随机区间（如 `min: 40, max: 120`）而非固定值
- 全局效果持续整回合，临时 buff 到期只移除自身加成
- 组合技优先考虑跨玩家触发（每人只有 1 个骰子时也能体验）

---

## 骰子列表

### 🔥 战斗增强（伤害 / 攻击）

| 类名 | 骰子名 | 效果简述 |
|------|--------|---------|
| `Berserker` | 狂战士 | 血量越低伤害越高，最高 +300% |
| `DamageMultiplier` | 毁灭之力 | 伤害 ×1.4~2.2（随机） |
| `Cutter` | 刺客信条 | 持刀一击必杀，+30% 速度 |
| `DeagleKing` | 沙漠之鹰 | 沙鹰伤害 ×3 |
| `SniperElite` | 狙击精英 | 狙击枪伤害 ×3 |
| `PistolMaster` | 手枪大师 | 手枪伤害 +100%（左轮除外） |
| `GrenadeKing` | 手雷王 | 手雷伤害大幅提升 |
| `Fireball` | 火球术 | 燃烧弹爆炸范围 + 火焰伤害 |
| `FireLord` | 炎魔 | 免疫火焰，所有投掷物变燃烧瓶 |
| `ThunderChain` | 雷劫 | 击杀引发雷霆连锁弹射 |
| `PoisonBlade` | 淬毒之刃 | 攻击附带中毒持续伤害 |
| `IceBeam` | 寒冰射线 | 攻击概率冻结敌人 |
| `Amber` | 琥珀 | 受击概率冻结攻击者 |
| `Disarm` | 缴械 | 攻击能打掉敌人武器 |
| `Martyrdom` | 殉道者 | 死亡时原地爆炸 |
| `DeadHand` | 死手 | 开枪自伤 15HP，命中恢复 30HP；命中 bot 直接击杀 |
| `RouletteGambler` | 轮盘赌徒 | 开枪 2% 概率死亡，否则叠加速度/伤害 |
| `Overheat` | 红温 | 每 5s 叠加速度/伤害，击杀降层 |
| `SwordSaint` | 剑仙 | 持刀时免疫子弹伤害 |
| `GunGod` | 枪神 | 免疫投掷物和刀伤，减伤 66% |
| `Awakener` | 觉醒者 | 击杀升级：伤害 ×2 + 速度 ×1.5 |
| `Forsaken` | Forsaken | 子弹必爆头 |
| `ReverseCausality` | 因果倒置 | 受伤延迟 5s，期间伤害翻倍 |
| `Vampire` | 吸血鬼 | 造成伤害回复自身 HP |
| `ReturnToSender` | 遣返 | 射击概率将敌人送回出生点 |
| `Combo` | 连击 | 连续命中叠层：每层 +10% 伤害（上限 10 层），≥5 层每次命中回 5HP，满层 +15% 移速并标记敌人 5s |
| `PainConverter` | 痛觉转化 | 受敌伤按掉血比例蓄痛（上限 100），按 E 释放 5s 爆发：伤害 / 移速 / 回血 |
| `Anatomist` | 解剖学家 | 爆头伤害 ×1.6，非爆头伤害 ×0.8 |
| `IronHead` | 铁头功 | 受到爆头伤害减少 99% |
| `Guillotine` | 斩首 | 对 HP < 35% 的敌人造成致死伤害 |
| `LastStand` | 最后一发 | 弹匣只剩最后一发时，该发伤害 ×3 |

### 🛡️ 生命与护甲

| 类名 | 骰子名 | 效果简述 |
|------|--------|---------|
| `Giant` | 巨人 | 体型极大化，MaxHP ×4 |
| `RoyalBarrier` | 皇家壁垒 | 超高血甲，但移速极慢 |
| `Shield` | 坚盾 | 额外护甲 + 50% 减伤 |
| `Regeneration` | 生命之泉 | 每秒回复 HP |
| `Gaia` | 大地母亲 | 每秒 +1HP，最高 500HP |
| `GunHealer` | 绝命枪师 | 每次开枪回复 5HP |
| `JumpHeal` | 跳跳糖 | 跳跃时回复 5-8HP |
| `Mosquito` | 蚊子 | 体型极小（20%），22HP |
| `GuardianAngel` | 守护天使 | 抵挡下一次致命伤害 |
| `Evasion` | 闪避 | 概率闪避攻击 |
| `Nirvana` | 彼岸 | 受击概率传送回出生点 + 满血 |
| `DuskDawn` | 暮光 | 命悬一线时爆发回血 |
| `FrontlineBeast` | 前线巨兽 | 击杀回出生点 + 满血 + 速度 ×2 |
| `Sacrifice` | 献祭 | 队友死 4 人时触发群体复活 |
| `SacrificeSelf` | 牺牲 | 按 E 牺牲自己，全队 +20% 伤害 +50% 速度 |
| `WheelOfFate` | 命运之轮 | 死亡 66% 概率复活 |
| `Respawn` | 涅槃 | 死亡后复活 |
| `InfiniteProliferation` | 无限增殖 | 复活 4 次，每次 HP 减半 |
| `Emperor` | 皇帝 | 队友首次死亡后复活 |
| `Phoenix` | 菲尼克斯 | 受致命伤触发涅槃，10s 无敌后爆炸回血（combo 档） |
| `Crouch` | 蹲伏 | 蹲下时减伤 30% 并每秒回复 5HP |
| `Kinship` | 羁绊 | 队友阵亡时自己 1s 无敌；自己阵亡时存活队友 1s 无敌 |

### ⚡ 速度与移动

| 类名 | 骰子名 | 效果简述 |
|------|--------|---------|
| `IncreaseSpeed` | 疾风步 | 速度提升（随机区间） |
| `SpeedOnKill` | 猎杀快感 | 击杀获得速度爆发 + 投掷物 |
| `HighGravity` | 千钧 | 超高重力 + 60% 减伤 |
| `Satellite` | 卫星 | 极低重力 + 空中精准射击 |
| `Skyline` | 天际 | 按 E 飞行 3 秒 |
| `Void` | 虚无 | 按 E 遁入虚无：无敌 + noclip + 隐身 |
| `Gargoyle` | 石像 | 按 E 石化 3s，免疫子弹 |
| `Titanfall` | 泰坦陨落 | 锁定 60s，HP/甲涨至 500 后觉醒 |
| `Adrenaline` | 肾上腺素 | HP < 40% 时速度爆发 |

### 🎯 武器与装备

| 类名 | 骰子名 | 效果简述 |
|------|--------|---------|
| `InfiniteAmmo` | 无限火力 | 无限弹药，无需换弹 |
| `NoRecoil` | 铁腕 | 无后坐力，伤害 +10% |
| `WeaponRoulette` | 武器轮盘 | 每开一枪随机换武器，伤害 ×1.3 |
| `ResetOnReload` | 快手 | 换弹触发重生 |
| `LongerFlashes` | 闪光大师 | 闪光弹时间延长 + 减速 |
| `SmokeVision` | 烟雾克星 | 看穿烟雾 |
| `ToxicSmoke` | 致命毒雾 | 烟雾弹有毒 |
| `SmokeBomb` | 迷雾逃生 | HP < 25% 自动烟雾弹 + 隐身 |
| `SlyFox` | 狡猾狐狸 | 投掷物爆炸时间随机 |
| `NoExplosives` | 哑火 | 随机 2 名敌人禁用爆炸物 |
| `DecoyDummy` | 假人诱饵 | 获得真诱饵弹，定时补给 |
| `ReloadGap` | 换弹窗口 | 换弹过程中减伤 80%，换完 3s 内伤害 +40% |

### 🌍 全局效果（影响全图）

| 类名 | 骰子名 | 效果简述 |
|------|--------|---------|
| `FogOfWar` | 迷雾行者 | 战争迷雾，视野受限 |
| `Jammer` | 干扰器 | 全场 HUD 屏蔽，持有者保留准心 |
| `Nightglow` | 夜光 | 地图极暗，但所有玩家发光 |
| `FourHorsemen` | 四骑士 | 全图分配战争/瘟疫/饥荒/死亡 |
| `ChaosStorm` | 混沌风暴 | 每 45s 存活玩家位置随机交换 |
| `WASDChaos` | 方向错乱 | 全员 WASD 随机旋转 |
| `NukeLeak` | 核弹泄露 | 60s 后全员死亡 |
| `Ragnarok` | 终焉 | 30s 无敌，60s 后回合结束 |
| `Cthulhu` | 克苏恩 | 1HP 不能移动，100s 后全灭 |
| `FinalJudgment` | 坠落天空 | 按 E 落点长出苍白穹顶、高空铺开法阵群，20s 后贯下通天光柱；落点 50m 内 2000→250 衰减，越近越白，CD 90s |
| `Twilight` | 黄昏之时 | 全部玩家出生点随机互换 |
| `Synced` | 心有灵犀 | 全员换弹同步 |
| `Lottery` | 彩票 | 全员随机获得 0~5000 元 |

### 💰 经济系统

| 类名 | 骰子名 | 效果简述 |
|------|--------|---------|
| `Bank` | 银行 | 每 15s 随机 2 队友获得随机金额 |
| `Capitalist` | 资本家 | 每死一名玩家获得 500 |
| `Pickpocket` | 扒窃 | 攻击偷取敌人金钱 |
| `Bounty` | 赏金猎人 | 击杀获赏金 + 指定目标额外骰子 |
| `LoanShark` | 高利贷 | 获得 50000 贷款，未击杀则破产 |
| `Miser` | 吝啬鬼 | 花费满 785 后减伤 |
| `Empress` | 女皇 | 金钱收入 +100%，每 2000 复活队友 |

### 👥 团队 / 辅助

| 类名 | 骰子名 | 效果简述 |
|------|--------|---------|
| `Pope` | 教皇 | 所有队友 +100% HP |
| `Priest` | 牧师 | 攻击队友治疗他们 |
| `Knight` | 骑士 | 持有者 300HP；队友每 10s 从持有者吸取 50HP（团队血库） |
| `Goddess` | 女神 | 随机 2 队友额外获得骰子 |
| `Bugle` | 冲锋号 | 开局 60s 全队 +100% 速度 +20% 伤害 |
| `Paladin` | 圣骑士 | 200 额外护甲，受击叠加速度/HP |
| `Necromancer` | 死灵法师 | 消耗 50HP 复活阵亡队友 |
| `DivineResurrection` | 神迹 | 击杀概率复活队友 |
| `Prophet` | 先知 | 每 5s +1 层预知（上限 10），每层抵挡一次敌人伤害 |
| `ImposterSyndrome` | 第六感 | 被雷达发现时通知 + 诱饵弹高亮敌人 |

### 🌀 特殊机制

| 类名 | 骰子名 | 效果简述 |
|------|--------|---------|
| `World` | 世界 | 额外获得 +3 个骰子 |
| `Fool` | 愚者 | 暗加 1 骰，攻击 50% 无效，受击 50% 无敌 2s |
| `DragonSoul` | 巨龙之魂 | 250HP，双龙魂合成冰/火巨龙 |
| `Mimic` | 模仿大师 | 击杀获得其骰子 |
| `Trickster` | 诡术师 | 假骰子，首次击杀揭露真相 |
| `Reincarnation` | 轮回 | 每死一次下回合多一骰子 |
| `Evolution` | 进化 | 每 25s 随机进化，最多 5 次 |
| `Corona` | 日冕 | 45s 后烧死 → 复活为太阳神 |
| `Countdown` | 倒计时 | 时间到回溯出生点满状态 |
| `Izayoi` | 十六夜 | 时间之力躁动 |
| `Heaven` | 天堂 | 按 E 打开天堂之门，时间加速 |
| `Afterimage` | 残影 | 留下空间残影，按 E 时空回溯 |
| `Dragonborn` | 龙裔 | 杀 2 人后按 E 化龙：300HP + 300 护甲 |
| `Parasite` | 寄生 | 攻击目标死亡时获得增益 |
| `Plague` | 瘟疫 | 感染瘟疫，传染敌人 |
| `Karma` | 因果报应 | 移速 ×1.5 + 回血，击杀传播 |
| `SoulEater` | 噬魂者 | 击杀吸取灵魂回复 + 获得投掷物 |
| `Taotie` | 饕餮 | 攻击吃掉对方骰子 + 100HP |
| `Lucky` | 幸运星 | 定时获随机金币 + Buff |
| `FourtyTwo` | 42 | 每 22s 获得 6s 无敌 + 2s 加速 |
| `Eclipse` | 月蚀 | 新月/满月循环切换 |
| `Cupid` | 丘比特 | 死亡随机带走一名玩家 |
| `Traitor` | 叛徒 | 杀队友随机杀一敌人 |
| `Payback` | 以牙还牙 | 杀你的人 -50HP + 金钱清零 |
| `Redemption` | 赎罪 | +40% 伤害，死亡复活被击杀者 |
| `DivinePunishment` | 天罚 | 每杀 2 人随机处决敌人 |
| `C4Expert` | C4 专家 | CT 秒拆，T 安包 3s 爆炸 |
| `HotPotato` | 烫手山芋 | C4 附近玩家持续受伤 |
| `BoneMaggot` | 附骨之疽 | 击中敌人发光标记 5s |
| `Tactician` | 军师 | 每 15s 暴露敌人位置 1s |
| `InfoHole` | 信息黑洞 | 敌方雷达屏蔽 |
| `RadarJammer` | 雷达干扰 | 击杀后黑敌人雷达 20s |
| `RadarStation` | 雷达站 | 所有敌人发光，移速 ×0.6（combo 档） |
| `ShadowWarrior` | 影子武士 | 按 E 召唤分身 |
| `Hermit` | 隐者 | 脚步无声，几乎完全隐身 |
| `LaserCage` | 激光牢笼 | 旋转激光牢笼环绕 |
| `Drone` | 无人机 | 无人机环绕自动攻击 |
| `BlackHole` | 小型黑洞 | 吸附周围武器和投掷物 |
| `WhiteHole` | 白洞 | 死亡生成白洞推离敌人 |
| `GravityWell` | 黑洞 | 死亡生成引力井吸附全图 |
| `Singularity` | 奇点 | 按 E 释放全图引力 |
| `Supernova` | 光之剑：超新星 | 按 E：充能后召唤电磁炮，释放 5s 穿墙白蓝光束，路径敌人连续 -100HP/s，CD 30s |
| `RepulsionField` | 斥力场 | 周围投掷物自动弹回 |
| `PlayAsChicken` | 鸡神 | 变成大鸡，300HP + 40% 速度 |
| `HangedMan` | 倒吊者 | 每秒流失 1HP，击杀反转 |
| `Jester` | 小丑 | 移动掉血 + 速度，击杀反转 |
| `DeathKnight` | 死亡骑士 | 每失 1HP 获得 1% 减伤，持刀回血 |
| `Frostmourne` | 霜之哀伤 | 持刀 60% 减伤 + 回血 |
| `God` | 上帝 | 90s 试炼：3× 移速 / 3× 伤害、+500 护甲、60% 减伤；击杀回 150HP 并短暂无敌 |
| `Prayer` | 祈愿 | 每 20s 祈祷，成功 3 次全灭敌方 |
| `Wolf` | 狼 | 每只狼给所有狼 +30HP +30 甲 +10% 伤害 +10% 速度 |
| `WolfKing` | 狼王 | 300HP +40% 伤害 +40% 速度，队友必定得狼 |
| `Fibonacci` | 斐波那契 | 受到斐波那契数列伤害时免疫 + 回复 |
| `Deaf` | 失聪 | 失聪 + 按 E 透视敌人 |
| `Rally` | 集结 | 400~500 码内每名存活队友为自己与附近队友提供光环伤害 / 减伤（上限 5 层） |
| `Echo` | 回音 | 命中敌人 0.8s 后对同一目标追加一次回音伤害 |
| `Curse` | 怨念 | 自身阵亡后标记击杀者受伤增加，存活队友获得短时伤害加成 |
| `Yagorou` | 亚戈鲁 | 击杀后短时无敌；每回合一次致命伤免疫 |
| `Teneril` | 忒尼尔 | 队友阵亡时随机诅咒一名敌人（减速 + 削减当前血量） |
| `Excalibur` | 誓约胜利之剑 | 按住 E 蓄力、松手释放：光丝拼凑成剑，挥落后贯穿全场的金色光带（穿墙），命中 500 伤害，CD 90s |
| `Fate` | 命运 | 被击杀者的骰子必掉落，可触发平衡/预兆/命运效果 |
| `MagneticPulse` | 磁力脉冲 | 1s 内造成 20+ 伤害时把附近敌人吸到身边并减速 40%，CD 12s |
| `Thorns` | 荆棘 | 受击时 100% 反弹伤害给攻击者 |

### 🧬 合成 / 进化骰（稀有度 combo 档）

> 平时主要通过特定骰子组合合成触发；同时也以 combo 档（权重 2）参与随机抽取，极难直接抽到。`DragonSoul`（巨龙之魂）与 `WolfKing`（狼王）为独立特殊池。

| 类名 | 骰子名 | 合成条件 |
|------|--------|---------|
| `IceDragon` | 冰巨龙 | 双龙魂触发：222HP + 333 甲，攻击附冰冻 |
| `FireDragon` | 火巨龙 | 双龙魂触发：333HP + 222 甲，攻击附灼烧 |
| `DeathKnightComplete` | 死亡骑士完全体 | 死亡骑士 + 霜之哀伤：333HP/333 甲，99% 减伤 |
| `BeyondHeaven` | 超越天堂 | 世界/十六夜 + 天堂：按 E 暂停时间 9s，其他玩家无法移动/开火 |
| `Phoenix` | 菲尼克斯 | 彼岸 + 守护天使：受致命伤触发涅槃 |
| `RadarStation` | 雷达站 | 所有敌人发光，自身移速 ×0.6 |

---

## v1.4.18 二次收尾

- Fate/Excalibur/FinalJudgment/MagneticPulse/Necromancer/ReverseCausality 增加专用断线清理，覆盖实体所有权 map。
- Excalibur 光剑仍走分帧拆除队列；FinalJudgment 清理穹顶/天空/光柱/冲击环。
- `AnnounceDiceRarity`/`BroadcastDiceSound` 拆到 `RollTheDice.Announce.cs`，主类 2730→2659。
- 不做性能索引/其余实体 map 通用清理/实机验证，原因见指南。

## v1.4.17 收尾清理

- TOML 配置也走原子重载；JSON/TOML 失败都会回滚。
- Izayoi+Heaven 改名「月华天堂」，68 个 Combo 显示名唯一。
- Add 期间抑制 Dice 自身 `NotifyPlayers`，抽到播报只保留一套 reveal；HUD 关闭时聊天补效果描述。
- Fate 黎明冻结/复活/清理迁移到 `MoveLockManager.ReleaseTo`，Dice 内不再直接写 MoveType。
- 断线清理扩展 ulong primitive/string/enum/HashSet 状态；实体 map 跳过。
- 不做性能索引/主类拆分/实机验证，原因见指南。

## v1.4.16 配置原子重载

- JSON 配置重载改为“先验证、再快照、再应用、失败回滚”；setter 中途异常不再留下半套配置。
- 保持 CSS 持有的 Config 对象身份不变；TOML 仍走 CSS 原生 Reload。
- setter 异常解包，错误信息显示真实原因。
- 新增正常复制、回滚、JSON 解析/应用测试。
- 不改配置 Key、Dice 数值或命令。

## v1.4.15 Dice 设计优化

- TAB Combo 标签不再“贪心消费”共享 Dice：先收集全部命中 Combo，再保留未参与 Dice。
- `Adrenaline + Berserker + Overheat` 现在同时显示「狂暴血脉」「狂热」。
- 独立 Dice 保留，Combo 顺序稳定，`[A]+N` 压缩不变。
- 不改 Combo 数据、数值、概率或 TAB 开关。

## v1.4.14 Dice 播报优化

- 抽到 Dice 的中央 HUD 描述改用与 `!rtd status` 一致的本地化文本，不再出现英文/Unknown/过期描述。
- HUD 动态文本做 HTML 编码，`&`/`<`/`>` 不再破坏版面。
- 传说/组合全服播报使用真名，不带 TAB `[Dice]` 前缀。
- 不改播报文案、音效、开关、概率或 Dice 效果。

## v1.4.13 Dice 联动优化

- `HasPartner` 改为扫描伙伴 Dice 的持有者列表，不再每次分配全服玩家列表。
- `RefreshCombos` 在没有 Dice 覆写 `OnDiceSetChanged` 时跳过 171 个空虚调用。
- Combo 公告使用真名，不再带 TAB `[Dice]` 前缀。
- Registry 增加自联动、重复配对、空显示名校验。
- 不改 68 个 Combo 的配对、名称、效果或数值。

## v1.4.12 配置预检查对齐

- 预检查改用 CSS 同款 JSON 选项：注释可用、尾逗号拒绝、与 Reload 规则一致。
- 预检查与地图 overlay 改用 `Config.GetConfigPath()`，不再手拼插件目录路径。
- `.toml` 配置跳过 JSON 预检查，仍由 CSS 负责。
- 纠正认知：CSS Reload 先完整反序列化再复制属性，类型错误不会部分更新。
- 不改配置 Key、Dice 数值、命令或移动状态。

## v1.4.11 移动作用域进化

- `MoveLockManager` 升级为命名作用域栈：最后激活者优先，最后一个作用域结束时恢复进入前的 `MoveType` + `ActualMoveType`。
- `Skyline`/`Void` 的 noclip 改走统一作用域，不再直接写 MoveType；死亡/移除会显式释放，减少重生残留。
- `!rtd_health` 增加 `move_locks=keys/players`。
- 新增 `MoveScopeStack` 纯逻辑测试与 4 项源码守卫。
- 不改飞行/虚无/冻结/涅槃的时长、冷却、伤害或奖励。

## v1.4.10 配置与命令 Bug 修复

- 配置重载前做完整类型校验：`"enabled": "yes"` 这类错误会在改内存前失败，旧配置保持生效。
- `!givedice` 允许 0 参数，已有“可用 Dice”列表现在可达；带玩家参数的行为不变。
- 自动抽骰在无可抽 Dice 时不再先移除玩家现有 Dice。
- 不改概率、伤害、持续时间、奖励、命令参数或配置 Key。

## v1.4.9 生命周期热修

- 有效 controller 断线时，在 Dice 自己的 `Remove` 之后补跑 `CleanupHolderState`。
- 覆盖“旧 `Remove` 只删 `_players`、留下次级 controller 字典”的路径；`PruneInvalid` 之后找不到的残留也能清掉。
- 不改变概率、伤害、持续时间、奖励、命令或配置 Key。

## v1.4.8 新老 Dice 生命周期对齐

- 断线与 `PruneInvalid` 统一清理：先执行 Dice 自己的 `OnHolderRemoved`，再兜底移除残留的 controller 键字典/集合。
- `Phoenix` 增加断线清理：光翼、光晕、最大生命值与 9 个玩家状态字典；光晕拆除不再依赖有效 Pawn。
- `Amber` 移除 Dice 时立即解除冻结与移动锁。
- `Amber`/`Phoenix` 改用 `MoveLockManager`，不再直接写 `MoveType`；冻结/漂浮表现不变。
- 不改概率、伤害、持续时间、奖励、命令或配置 Key。

## v1.4.7 只读骰子目录

- 新增 `!rtd list`：总览各稀有度数量；`!rtd list 传说` 按稀有度浏览；`!rtd list <关键词>` 按中文名/类名搜索。
- 已持有的骰子带绿色 `✓`；列表有上限并提示剩余数量，不会刷屏。
- `!rtd help` 增加新子命令说明。
- 不改抽骰概率、冷却、伤害、命令参数或配置 Key。

## v1.4.6 命令界面统一

- 新增 `DiceUi`：稀有度标签/颜色/排序、Dice 名称/描述、骰子行与三列排版收口到一处。
- `!rtd status` 标题显示数量，骰子按稀有度排序；`!rtd help` 增加一行提示。
- `!givedice` 无目标时改为中文名、三列排版并显示数量。
- `!rtd_health` 拆为四行，便于管理员扫读。
- 不改抽骰概率、冷却、伤害、命令参数或配置 Key。

## v1.4.5 Dice 元数据校验

- 新增只读 `DiceRegistry`：启动时校验 Dice 类型、配置、稀有度、本地化名称、Combo 引用与 `dicefx` profile。
- `!rtd_health` 增加 `registry=ok` / `registry=E{错误}/W{警告}`。
- 新增 8 项 Registry 回归断言，覆盖 171 个 Dice 的类型、构造与配置对齐；CI 自动运行。
- 不改抽骰概率、冷却、伤害、时长、命令、配置 Key 或玩家可见文案。

## v1.4.4 架构优化

- 抽取 `PlayerNameService`：真名缓存、TAB 刷新 Timer、已知 dice/combo 前缀拥有独立所有者。
- 主类从 ~2851 行降至 ~2668 行；名称/TAB 行为保持不变。
- 未改 Dice 概率、冷却、伤害、命令、配置格式或玩家可见文案。

## v1.4.3 稳定性修复

- 断线兜底清理玩家级 Invulnerability/MoveLock/StackingHealth/StackingBonus；13/14 个生命值 Dice 增加按 SteamID 清理（Phoenix 因翅膀/光效实体延后）。
- `MoveLockManager` 恢复锁定前 MoveType，不再固定 Walk。
- `StackingHealth` 使用实际基础 MaxHealth，不再假设 100。
- `DynamicHandlers` 包装失败时不再注册原始危险回调；注册/注销按 Dice 隔离。
- `DiceEffects` 按玩家隔离异常并限频记录。
- 回合结束清理移动/血量/Buff；地图配置 Reload 增加诊断和失败回退。
- 新增配置回归测试与 CI；TEST/稀有度文档与 171 个 Dice 对齐。

## v1.4.2 稳定性修复

- 修复 v1.4.0 空持有者短路冻结拆除队列的问题：FinalJudgment/Excalibur/Supernova 在淡出队列未清空时继续 Tick。
- 自动掷骰计入一次抽取，手动 `!rtd` 不能在其上再叠一颗。
- 地图配置改为标量覆盖合并，禁用一项不会把其余骰子重置为默认值。
- TAB 名字只剥已知骰子/组合标签，保留真实 `[CLAN]`。
- 热身阶段 `RoundActive=false`；断线控制器失效时按 SteamID 清理持有者。
- `!rtd status` 使用本地化描述；换图清理测试法阵实体；玩家配置按 SteamID 合并。
- 配置重载/地图覆盖/OnConfigParsed 拆到 `RollTheDice.Config.cs`，主类约 2.76k 行。

## v1.4.1 架构整理

- 主类拆分为 `RollTheDice.Help.cs` 与 `RollTheDice.CheatGuard.cs`，主文件约 2.7k 行。
- `RefreshCombos` 只对“受影响队伍持有”的骰子调用 `OnDiceSetChanged`；空骰子跳过。
- TAB 名字的组合解析改用 `_diceByName`，不再对每条组合扫描 171 个骰子。
- 新增 `scripts/check-rtd-architecture.ps1`：新增裸 `new Timer` 或主类超过 2900 行时失败。

## v1.4.0 架构与稳定性

- 骰子定时器统一走 `ScopedTimer`，回合结束/换图/卸载时 `KillTimers`，避免旧回调跨回合。
- 没有持有者的骰子不再进入 `OnTick` / 伤害钩子（空持有者短路）。
- 每个玩家的 TAB 名字刷新最多保留一个 1 秒定时器，不再随抽骰叠加。
- 配置重载与换图不再写回配置，避免覆盖手改。
- 换图清理 `GameRules` 缓存、测试法阵与粒子预缓存集合；回合开始清理轮回待发状态。
- 新增 `_diceByName` 索引与抽取池缓存，`HasDiceActive` 为 O(1)。
- `rtd_health` 增加 roundActive、fx profile、定时器数量。

## v1.3.1 使用体验

- 新增 `!rtd tab`：开关 TAB 名字里的骰子前缀（按 SteamID 持久化，默认开）。
- 新增 `!rtd help`：一屏看清抽骰、自动抽骰、状态查询和皮肤入口。
- 新增 `!rtd status`：当前骰子、档位、描述、冷却、自动状态、本回合已抽次数。
- 抽骰 HUD 增加效果描述；聊天尾部提示 `!rtd status 查看效果`。
- combo 档改称“组合”，不再与“传说”混用。
- 每回合全服公告改为 20 秒后仅私聊“还没抽骰且存活”的真人。
- 多骰子“已掷过”列出全部名称；未知子命令不再误触发抽骰。
- `!rtd auto` 会持久化，重连/重载后保留。

## v1.2.2 稳定性修复

- 回合结束/地图结束/卸载时关闭 `RoundActive`：黑洞 10s 坍缩爆炸、死灵法师 1s 复苏等延迟回调不再跨回合生效。
- `PlayerResolver` 按 tick 缓存 pawn→controller，伤害高峰时每次伤害只做 O(1) 查询。
- 卸载/换图不再同帧删除上千根 CBeam，避免 `CopyExistingEntity` 崩溃；残留光束由换图时引擎清理。
- 所有骰子的伤害钩子统一包装：非玩家实体（道具/世界/手雷）不会进入 `CCSPlayerPawn` 强转。
- 管理命令 `!rollthedice` 现在需要 `@rollthedice/admin`（此前任意玩家可执行）。
- 中央伤害钩子改用实体句柄解析玩家，非玩家实体不再被强转成 `CCSPlayerPawn`。
- “每 X 秒自动掷骰”改为单条可取消定时器，不再随回合数叠加。
- 玩家断线后骰子持有者按 SteamID 清理；同一骰子不再重复持有同一玩家。
- `!rollthedice reload` 与换图会重建骰子，per-dice 配置与地图覆盖真正生效。
- 卸载插件不再重载/写回配置，避免覆盖手工修改。
- 新增 `!rtd_health` 管理员自检命令。

## 安装指南

### 前提条件

- CS2 1.41.9.7（2026-11-16 更新）
- [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp) **1.0.380**（net10.0 运行时）
- [Metamod:Source](https://www.sourcemm.net/) **2.0.0-dev+1483**（dev 构建）
- **PanoramaManager 0.4.5**（MIT）：`PanoramaManager.dll` 必须与 `RollTheDice.dll` 放在同一插件目录
- **客户端 UI addon（可选，启用可点击三选一）**：工坊 item [`3849987613`](https://steamcommunity.com/sharedfiles/filedetails/?id=3849987613)；dedicated 用 MAM `mm_client_extra_addons "3849987613"`，listen server 订阅或把布局放入 `game\csgo\panorama`

### 安装步骤

1. 从 [Releases](../../releases) 下载最新版本
2. 将 `RollTheDice` 文件夹复制到服务器的 `/addons/counterstrikesharp/plugins/` 目录；把 `PanoramaManager.dll` 一并放入该目录
3. 语言文件已在 `lang/` 中（中文内容），无需额外配置
4. 重启服务器，或在控制台执行 `css_plugins reload RollTheDice`

### 更新

直接覆盖所有插件文件，插件会自动热重载。

---

## 命令说明

### 玩家命令

| 命令 | 说明 |
|------|------|
| `!rtd` / `!dice` | 掷骰子 |
| `!rtd auto` | 开启/关闭自动掷骰（每回合自动掷） |
| `!rtd status` | 查看当前持有的骰子 |
| `!rtd tab` | 开关 TAB 名字上的骰子前缀 |
| `!rtd combo` | 查看当前队伍激活的组合技（含参与者） |
| `!rtd pack` | 查看狼群增益 opt-in 状态 |
| `!rtd pack on/off` | 开启/关闭接受队友 Wolf 的狼群/狼嚎增益 |
| `!rtd card` | 查看可点击三选一状态（已验证/未验证/已关闭） |
| `!rtd card on/off` | 开启/关闭可点击三选一；关闭后每回合随机发放 |
| `!rtd card test` / `!rtd cardhud` | 显示可点击测试卡片 |
| `!rtd help` | 显示帮助 |

> `!rollthedice` **不是**玩家抽骰命令，它是管理员命令（见下表）。

**绑定按键掷骰**（在控制台输入）：
```
bind o rtd
```

### 管理员命令（需要 `@rollthedice/admin` 权限）

| 命令 | 说明 |
|------|------|
| `!givedice` | 给所有玩家随机掷骰 |
| `!givedice PlayerName` | 给指定玩家随机掷骰 |
| `!givedice * DiceName` | 给所有玩家发指定骰子 |
| `!givedice PlayerName DiceName` | 给指定玩家发指定骰子 |
| `!rollthedice <reload\|enable\|disable\|createmapconfig\|deletemapconfig>` | 重载配置 / 启停插件 / 地图配置管理 |
| `!rtd_health` | 打印运行时状态摘要（回合、定时器、特效数） |
| `!rtdfx reload` | 重载 `dicefx.json` |
| `!rtdeffect <particles/....vpcf> [self\|crosshair\|near] [秒]` | 播放指定粒子（排查 / 预览特效用） |
| `!rtdsigil`、`!rtddome`、`!rtdsky`、`!rtdex`、`!rtdpillar` | 特效调试预览 |
| `!rtdinfo [name]` | 打印玩家内部骰子状态 |

> 骰子名大小写不敏感，对应 `RollTheDice.Dices/` 目录中的类名（如 `Glow`、`IncreaseSpeed`）。
> `rtdeffect` 的粒子路径可带 `.vpcf` 或 `.vpcf_c`（会自动归一化）。

### 服务器控制台命令

| 命令 | 说明 |
|------|------|
| `rollthedice reload` | 重载配置 |
| `rollthedice enable` | 启用插件 |
| `rollthedice disable` | 禁用插件 |
| `rollthedice createmapconfig` | 为当前地图创建独立配置 |
| `rollthedice deletemapconfig` | 删除当前地图独立配置 |

---

## JSON 配置详解

配置文件位置：`/addons/counterstrikesharp/configs/plugins/RollTheDice/RollTheDice.json`

插件首次加载时自动生成完整配置文件。以下是完整配置项说明：

### 全局设置

```json
{
  "enabled": true,                // 全局开关，false 则插件不工作
  "debug": false,                 // 调试模式，排查问题用
  "allow_rtd_during_warmup": false, // 是否允许热身时间掷骰
  "trigger": {
    "event": "RoundStart",        // 自动掷骰触发时机: "RoundStart" 或 "RoundFreezeEnd"
    "force_all_players": false,   // true = 强制所有玩家自动掷骰
    "allow_player_auto_rtd": true, // 允许玩家使用 !rtd auto 自动掷骰
    "roll_the_dice_every_x_seconds": 0 // 每隔 X 秒自动掷骰，0 = 禁用
  },
  "cooldown_rounds": 0,           // 掷骰冷却回合数（与 cooldown_seconds 二选一）
  "cooldown_seconds": 0,          // 掷骰冷却秒数（与 cooldown_rounds 二选一）
  "price_to_dice": 0,             // 掷骰花费（$），0 = 免费
  "allow_dice_after_respawn": false, // 复活后是否允许再次掷骰
  "notify_player_via_chatmsg": true,   // 通过聊天消息通知
  "notify_player_via_centermsg": true  // 通过屏幕中央消息通知
```

### 骰子配置

每个骰子都在 `dices` 下有一个独立配置块：

```json
{
  "dices": {
    "berserker": {
      "enabled": true,            // 是否启用此骰子
      "max_damage_multiplier": 4.0, // 最高伤害倍率（1.0 = 无加成，4.0 = +300%）
      "min_health_threshold": 1   // 触发最低血量（1HP 时达到最大倍率）
    },
    "increase_speed": {
      "enabled": true,
      "min_speed": 1.5,           // 最小速度倍率
      "max_speed": 2.0            // 最大速度倍率（实际值在区间内随机）
    }
  }
}
```

#### 配置模式说明

大多数骰子遵循以下命名约定：

| 后缀 | 含义 | 示例 |
|------|------|------|
| `_min` / `_max` | 随机区间，掷骰时在区间内随机取值 | `"min_speed": 1.5, "max_speed": 2.0` |
| 单独数值 | 固定值 | `"gravity_scale": 0.4` |
| 无参数 | 纯开关型骰子 | `"enabled": true` |

### 地图独立配置

```json
{
  "maps": {
    "de_dust2": {
      "dices": {
        "low_gravity": { "enabled": false }  // 在 dust2 禁用低重力
      }
    }
  }
}
```

在 `maps` 下添加地图名（如 `de_dust2`、`de_inferno`），只覆盖**显式写出**的标量字段，其余沿用全局配置；`rarity` 与嵌套块不参与覆盖。也可以用 `rollthedice createmapconfig` 命令自动生成模板。

### 音效配置

```json
{
  "sounds": {
    "dice_sound": "sounds/ui/coin_pickup_01.vsnd",  // 掷骰音效（空字符串 = 禁用）
    "play_on_command_only": false,  // true = 仅手动 !rtd 播放音效
    "volume": 0.5  // 掷骰音效音量（0.0 ~ 1.0）
  },
  "precache": {
    "soundevent_file": "soundevents/soundevents_rollthedice.vsndevts"
  }
}
```

### 特效配置 (Particles / Effects)

```jsonc
{
  "effects": {
    "enabled": true,  // 总开关：false = 关闭全部粒子（性能/排查用）
    "trails": true,   // false = 只关「持续类」（脚底痕迹 / 持续附着 / 环绕），保留触发类
    "hud": true       // 抽到骰子时在屏幕中央显示 HUD 面板（骰子名 + 档位 + 覆盖的特效类别）
  }
}
```

每个骰子用哪种粒子写在源码 `RollTheDice.Utils/DiceEffects.cs` 的设计表里（一行一个骰子），
不需要、也不要改各个骰子文件。特效按类别组织，**稀有度越高覆盖的类别越多**：

| 类别 | 字段 | 时机 | 例子 |
|------|------|------|------|
| 玩家实体 · 持续附着 | `hold` | 持续贴在玩家身上（每 tick 跟随，不挂 Parent） | 护盾 / 圣骑士 → 护甲辉光 |
| 玩家实体 · 环绕 | `orbit` | 绕玩家旋转（每 tick 跟随） | 神 / 狼王 → 环绕光环 |
| 玩家实体 · 脚底痕迹 | `trail` | 周期性在**脚底**留下小粒子 | 火魔 → 小火余烬；毒刃 → 孢子；幽灵 → 雾气 |
| 射击战斗 · 枪口/弹道 | `onFire` | 开火时（0.05s 节流；跳过刀/雷/C4） | 枪械骰 → 枪口火花 |
| 射击战斗 · 击杀 | `onKill` | 击杀敌人在**尸体处** | 火龙 → 火焰覆盖 |
| 射击战斗 · 击杀者 | `onKillSelf` | 击杀时在**自己**身上 | 狙击精英 → 弹壳 |
| 射击战斗 · 爆头 | `onKillHeadshot` | **爆头**击杀（否则退回 `onKill`） | 传说骰 → 爆头血花 |
| 射击战斗 · 阵亡 | `onDeath` | 自己阵亡 | 凤凰 → 浴火 |
| 射击战斗 · 伤害反馈 | `onHurt` / `onHit` | 自己受击 / 命中敌人（各 0.25s 节流） | 护甲跳弹 |
| 射击战斗 · 爆头标记 | `onHitHeadshot` | 命中头部（否则退回 `onHit`） | 爆头血花 |
| 回合与事件 | `burst` / `roundStart` / `roundEnd` / `remove` | 抽到 / 回合开始 / 回合结束 / 效果结束 | 传说骰 → 全类别覆盖 |

**稀有度决定覆盖范围，以及是否「特调」**：

- **普通**：只有 `burst`。
- **稀有**：+ `onKill`（这两个档位按主粒子 theme 自动补，属大众化）。
- **史诗 / 传说 / 组合**：**逐条特调** —— 每个骰子的**每个事件都单独挑选**贴合该骰子语义的粒子（不做 theme 自动填充），并覆盖持续附着/环绕/枪口/击杀/击杀者/爆头/阵亡/伤害反馈/爆头标记/回合开始/回合结束。

> 例如「上帝」= 金色光环射线 + 金色爆闪 + 护甲辉光；「诸神黄昏」= 风暴闪电 / 电光 / 电弧；「虚空」= 幽灵雾气；「核泄漏」= 危险区 + 放射性余烬；「蚊子/饕餮」= 血；「尤格/奇点」= 黑烬 + 扭曲。同为传说也不会撞同一套粒子。

> **不再使用「常驻光环」**：旧版几乎每个骰子都往玩家身上挂一个常驻粒子（火系全是 `env_fire_large`），
> 看起来就是一团火挂在身上、又丑又挡视线。现在持续类特效都用「每 tick 重新定位的独立粒子实体」实现，
> 只给盾/护盾类（`hold`）和传说/组合（`orbit`）等确有语义的骰子使用，且不会有挂 Parent 的未知行为。

**粒子菜单（预览各类特效）**：管理员可用 `!rtdeffect <preset>` 预览类别，`preset` 取值：
`muzzle` / `tracer` / `kill` / `killer` / `headshot` / `hurt` / `hit` / `aura` / `orbit` / `trail` / `roundstart` / `roundend` / `death`；
也可 `!rtdeffect <particles/....vpcf> [self|crosshair|near] [秒]` 直接播放任意粒子。

**主机（listen server 本地客户端）看不到粒子？** 粒子资源通过 `OnServerPrecacheResources` 预缓存，
该回调**只在载入地图时触发** → 必须换图或重启服务器才会生效，`css_reload` 不够。

### 稀有度配置

```jsonc
{
  "dices": {
    "rarity": {
      "tier_weights": { "common": 70, "rare": 20, "epic": 6, "legendary": 2, "combo": 2 },
      "broadcast_legendary": true,
      "dice_tier": {
        "Fate": "legendary",
        "God": "legendary",
        "Shield": "rare",
        "GunGod": "rare",
        "Anatomist": "common"
        // ... 未列出的默认 common
      }
    }
  }
}
```

- `tier_weights`：各档位抽取权重（会按当前池中实际出现的档位归一化，所以档位概率即配置值）。
- `dice_tier`：逐骰定档；完整清单见仓库 `docs/dice-cn-tier.txt` 与 `docs/dice-rarity-list.md`。
- `broadcast_legendary`：抽到传说 / combo 时是否全服播报（默认 `true`）。

### 作弊指令守卫 (CheatGuard)

dice 的「无扩散」「时间」类效果需要服务器 `sv_cheats 1`，为防止加入的玩家借此开挂，插件内置守卫：

```jsonc
{
  "cheat_guard": {
    "enabled": true,
    "bypass_permission": "@css/root",
    "blocked_commands": [
      // 玩家动作类
      "noclip", "god", "buddha", "notarget", "hurtme",
      "give", "impulse",
      "setpos", "setang", "setpos_exact", "setang_exact", "getpos",
      "ent_create", "ent_remove", "ent_remove_all", "ent_fire", "ent_dump", "ent_info", "ent_text", "ent_teleport", "ent_bbox",
      "thirdperson",
      // cheats 总开关 + 移动/速度/弹药/时间/武器手感/经济/回合流程（常见作弊 cvar，2026-09-21 扩容）
      "sv_cheats",
      "sv_infinite_ammo", "sv_gravity", "sv_accelerate", "sv_airaccelerate",
      "sv_air_max_wishspeed", "sv_friction", "sv_staminajumpcost", "sv_staminalandcost",
      "sv_maxspeed", "sv_maxvelocity", "sv_enablebunnyhopping", "sv_autobunnyhopping",
      "host_timescale", "phys_timescale",
      "weapon_accuracy_nospread", "weapon_recoil_scale", "weapon_air_spread_scale",
      "mp_buy_anywhere", "mp_buytime", "mp_freezetime", "mp_startmoney", "mp_maxmoney",
      "mp_roundtime", "mp_roundtime_defuse", "mp_maxrounds", "mp_restartgame",
      "mp_warmuptime", "mp_warmup_end", "mp_autoteambalance", "mp_limitteams",
      "mp_teammates_are_enemies", "mp_pause_match", "mp_unpause_match"
    ]
  }
}
```

- 拦「玩家动作类」作弊指令与常见作弊 cvar（无限弹药 / 重力 / bhop 加速 / 时间倍率 / 无扩散 / 经济与回合设置等）。
- **只拦玩家**：服务器控制台与插件执行的命令 `player == null`，一律放行 —— cfg 里的 `sv_infinite_ammo`、dice 自己的 `host_timescale`（`Server.ExecuteCommand`）与无扩散/雷达（`ReplicateConVar`）都不受影响，所以 `sv_*` / `mp_*` / `weapon_*` 可以安全列入。
- **仍不拦** `bot_*` / `map` / `changelevel` / `kickid` / `banid`（开局与管理流程，曾因误拦导致单机人机起不来）；也不拦普通玩家的 `drop`（丢枪指令）。
- **只在 ≥2 个真人（非 bot/HLTV）时启用**：单机 / 本地人机完全不受影响。
- `bypass_permission` 指定的管理员始终放行。
- 客户端本地 cvar（透视 `r_drawothermodels`、线框 `mat_wireframe`）服务器收不到，无法拦截 —— 引擎层限制。

---

## 平衡性调整指南

### 快速上手：调整骰子强度

所有骰子的参数都在 `RollTheDice.json` 中。以下是常见调整场景：

#### 1. 禁用某个太强的骰子

```json
"dices": {
  "god": {
    "enabled": false   // 把 true 改成 false
  }
}
```

#### 2. 调整数值区间

```json
// 举例：削弱疾风步的速度
"increase_speed": {
  "enabled": true,
  "min_speed": 1.2,    // 原来 1.5 → 1.2
  "max_speed": 1.5     // 原来 2.0 → 1.5
}
```

#### 3. 调整概率型骰子

```json
// 举例：降低彼岸触发概率
"nirvana": {
  "enabled": true,
  "min_chance": 0.15,  // 原来 0.30 → 0.15 (15%)
  "max_chance": 0.30   // 原来 0.50 → 0.30 (30%)
}
```

#### 4. 多骰子来源

每玩家基础只持有 **1** 颗骰子，代码里**没有** `max_dice_count` 配置项。额外骰子只来自特定骰子：

| 来源 | 加成 |
|---|---|
| `World` | `dices.world.extra_dice_count`（默认 3） |
| `Reincarnation` | 待发额外骰 `PendingExtraDice` +N |
| `Goddess` | 被祝福的队友 +1 |

要降低叠加强度，应禁用或调弱上述骰子，而不是寻找上限配置。

#### 5. 设置冷却

```json
"cooldown_rounds": 2   // 每 2 回合才能掷一次
// 或
"cooldown_seconds": 120 // 每 120 秒才能掷一次
```

### 进阶：理解骰子分发机制

本版使用**四档稀有度两段式抽取**：

1. **定档**：每个骰子在 `dices.rarity.dice_tier` 中有一个档位（`common` / `rare` / `epic` / `legendary` / `combo`），未列出的默认 `common`。
2. **选档**：在「当前可抽取池中实际出现的档位」之间按 `dices.rarity.tier_weights` 归一化抽取 —— 因此档位概率就等于配置值，不随各档骰子数量偏移。默认权重：普通 70 / 稀有 20 / 史诗 6 / 传说 2 / combo 2。
3. **选骰**：在该档位内均匀随机选一个骰子。
4. **特殊池**：`DragonSoul`、`WolfKing` 为 `IsSpecial`，走独立概率池，不参与上述档位抽取。

抽到 `legendary` 或 `combo` 时默认全服播报（`broadcast_legendary`），每个骰子都会按档位颜色给玩家发一条「🎲 你抽到了 [档位] 名字」。

### 调整特殊骰子概率

```csharp
// 在源码中调整（需重新编译）：
// DragonSoul.cs: SecondRoundProbability = 0.1  → 10% 队友获额外龙魂
// WolfKing.cs: SecondRoundProbability = 0.9    → 90% 队友获狼
```

### 地图级别的平衡

不同地图适合不同的骰子组合。例如：

```json
{
  "maps": {
    "de_dust2": {
      "dices": {
        "satellite": { "enabled": false },  // 长距离地图禁用浮空
        "giant": { "enabled": false }        // 窄通道地图禁用巨大化
      }
    },
    "de_nuke": {
      "dices": {
        "low_gravity": { "enabled": false }  // 多层地图禁用低重力
      }
    }
  }
}
```

### 常见调平建议

| 问题 | 解决方案 |
|------|---------|
| 某些骰子出现太频繁 | 在 `dices.xxx.enabled = false` 禁用 |
| 游戏节奏太快 | 增加 `cooldown_rounds` 或设置 `price_to_dice` |
| 多骰子太强 | 禁用或调弱 `World` / `Reincarnation` / `Goddess`（多骰子的唯一来源） |
| 热身时间不想让玩家掷骰 | `allow_rtd_during_warmup: false` |
| 只想手动掷骰 | `trigger.force_all_players: false` 且 `trigger.allow_player_auto_rtd: false` |
| 管理员测试用 | `!givedice PlayerName DiceName` 强制发骰 |
| 某地图骰子太 OP | 用 `maps` 地图配置单独禁用 |

---

## 编译指南

### 环境要求

- .NET 10.0 SDK
- CounterStrikeSharp 官方 NuGet 包

### 编译步骤

在仓库根目录（含 `RollTheDice.csproj`）执行：

```powershell
dotnet restore RollTheDice.csproj
dotnet build RollTheDice.csproj -c Release
```

产物在 `bin/Release/RollTheDice.dll`（csproj 设置了 `AppendTargetFrameworkToOutputPath=false`，所以没有 `net10.0/` 子目录）。`lang/` 会按 `PreserveNewest` 一并复制到输出目录。

### 部署

把以下内容放进 `addons/counterstrikesharp/plugins/RollTheDice/`：

```
RollTheDice.dll
RollTheDice.deps.json
lang/
```

插件目录名必须与 dll 名一致；**不要**复制 `CounterStrikeSharp.API.dll` 等宿主 dll，也不要只覆盖 dll 而漏掉 `deps.json` 和 `lang/`。

---

## 常见问题

### Q: 为什么有些骰子从没见过？

A: 骰子按稀有度两段式抽取：先按 `tier_weights`（普通 70 / 稀有 20 / 史诗 6 / 传说 2 / combo 2）选档，再在该档内均匀抽一个。传说档总概率仅 2%，单个传说骰概率更低；combo 档（冰巨龙、火巨龙、死亡骑士完全体、超越天堂、菲尼克斯、雷达站）平时主要靠合成触发。

### Q: 组合技为什么很少触发？

A: 骰子池有 171 个，两人同时抽到特定一对骰子的概率极低。这是数学事实，不是 bug。想体验 combo 可以用 `!givedice` 命令手动测试。

### Q: 如何测试某个骰子？

A: 管理员使用 `!givedice * DiceName` 给所有人发指定骰子，或 `!givedice YourName DiceName` 给自己发。

### Q: 配置文件改了不生效？

A: 执行 `rollthedice reload` 重载配置，或 `css_plugins reload RollTheDice` 重载插件。

### Q: 如何让骰子只在特定地图启用？

A: 用 `maps` 配置。在 `maps` 下添加地图名，覆盖 `dices` 中的 `enabled` 状态。也可用 `rollthedice createmapconfig` 命令自动生成。

### Q: 插件不工作？

A: 检查：
1. `configs/plugins/RollTheDice/RollTheDice.json` 中 `"enabled": true`
2. CSS 控制台日志中是否有报错
3. `css_plugins list` 确认插件已加载

### Q: 主机（本地开房）看不到骰子粒子特效，队友却能看到？

A: 这是 CS2 资源加载机制：粒子必须在地图载入时通过 `OnServerPrecacheResources` 预缓存，
而该回调**只在载图时触发**。执行 `css_reload RollTheDice` 或重载配置**不足以**让主机看到特效，
需要**换图或重启服务器**。联网队友一般不受影响。

---

## 许可证

本项目基于 [Kandru/cs2-roll-the-dice](https://github.com/Kandru/cs2-roll-the-dice) 修改，遵循 **GNU General Public License v3.0 (GPLv3)**。

- 原项目版权 © [Kandru](https://github.com/Kandru) & [derkalle4](https://github.com/derkalle4)
- 修改部分版权 © Kacyra

完整许可证文本见 [LICENSE](LICENSE)。

> GPLv3 要求：如果你分发此项目的修改版，必须同样以 GPLv3 开源，并保留原始版权声明。

---

## 致谢

- [Kandru](https://github.com/Kandru) — 原版 RollTheDice 作者
- [derkalle4](https://github.com/derkalle4) — 原版开发
- [CounterStrikeSharp](https://github.com/roflmuffin/CounterStrikeSharp) — CS2 插件框架
- [CS2-Warcraft-Plugin](https://github.com/abnerfs/cs2-warcraft-plugin) — 部分实体 API 参考
- [jRandomSkills](https://github.com/IMFROMCYBERTRUCK/jRandomSkills) — 部分技能实现参考
