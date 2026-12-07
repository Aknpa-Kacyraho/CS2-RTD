# 独立评审：CS2 RollTheDice（171 个 dice）的架构、装配/抽取方式与内容重复度

你是资深 Source 2 / CounterStrikeSharp 插件架构师，同时也是多人娱乐玩法的游戏设计师。请基于下面的事实独立判断。不要因为"已经写了 171 个 dice"就默认现状合理，也不要为了显得深刻而提出无法落地的大重写。我需要能执行的取舍。

## 1. 产品与硬约束

- CS2 1.42 娱乐服，CounterStrikeSharp（CSS）1.0.381，.NET 10，同一服务器还跑 14 个其它 CSS 插件。
- 玩法：每回合开始，真人玩家按概率/命令抽 1 个 dice（可配置多骰），整回合持有；死亡通常保留/按配置移除；有 68 条双人/队友组合技；四档稀有度（普通/稀有/史诗/传说）+ 特殊 combo 档。
- 内容量是卖点：玩家期待"这回合会抽到什么"。
- 维护者只有 1 人 + AI，长期仍要加内容。单体插件，不能拆成多个 dll（需要共享 dice 状态与伤害钩子）。
- 服务器对 addon/模型/粒子的限制很硬：只能加载 map manifest 里的模型/粒子；不能动态创建 point_script；实体操作必须 DispatchSpawn 后 SetModel；同帧批量建删实体会崩。

## 2. 实测指标（当前代码）

| 指标 | 数值 |
|---|---|
| dice 实现类 | 171 |
| dice 源码总行数 | 33,758（平均 197 行/个，中位 176，最大 860） |
| 独立 config 类 | 174（总计 4,021 行，平均 5 个配置项） |
| DicesConfig 属性 | 172（171 dice + rarity，属性名必须与类名一致） |
| lang 条目 | dice_*_name 170 个、dice_*_player 170 个（单文件 en.json 54KB，中文内容） |
| dicefx 条目 | 43（171 个 dice 中只有 43 个有专属粒子配置，其余走默认/无特效） |
| combo 对 | 68（硬编码在静态构造函数） |
| 声明 OnTick 的 dice | 103（60%） |
| override Add / Remove / Reset / Destroy | 160 / 164 / 157 / 127 |
| 伤害钩子 OnPlayerTakeDamagePre | 53 个 dice |
| EventPlayerDeath handler | 55 个 dice 各自注册 |
| 使用 SpeedBonusManager / DamageBonusManager / DamageReductionManager | 37 / 29 / 17 |
| 使用 Invulnerability / GlowUtil / MoveLockManager | 15 / 12 / 11 |
| 已确认无 override 的死属性 | RequiresDrawSimulation、ExcludeFromReroll、TeammateBonusDice、TeammateBonusChance |
| 源码状态 | 核心文件有明显反编译痕迹：(HookMode)1、goto IL_00a4、CollectionsMarshal.SetCount 手写 span 初始化、大量 (CBaseEntity) 强转 |

## 3. 当前装配链路

1. 首次载图 `InitializeModules()`：
   - 反射扫描 `DiceBlueprint` 的所有非抽象子类，得到 `类名 → Type`。
   - 反射遍历 `DicesConfig` 的所有属性；**属性名与类名必须完全相同**才配对。
   - 取属性值的 `Enabled`，为 true 才 `Activator.CreateInstance(type, Config, _currentMapConfig, Localizer)`。
   - 把实例加入 `_dices`，建 `_diceByName` 字典；`_drawablePool` = CanBeDrawn 的子集。
2. 每个 dice 通过 `virtual List<string> Listeners` / `Events` 声明要哪些 hook（如 "OnTick"、"OnPlayerTakeDamagePre"、"EventPlayerDeath"）。
   `DynamicHandlers` 用反射找同名方法，`Delegate.CreateDelegate` + `MakeGenericMethod` 注册到 BasePlugin。
   - OnTick 和伤害钩子额外包一层 wrapper：无 holder 时直接 return。
3. 生命周期：基类只维护 `_players` 列表。160+ 个 dice 各自 override Add/Remove/Reset/Destroy 来清自己的字典/实体/计时器。
4. combo：`DiceSynergy` 静态构造函数里 68 对 `(A, B, ComboName)` 硬编码；`HasPartner(player, "X")` 在 dice 代码里被手写调用；combo 的实际效果也分散在各 dice 内。`ResolveComboNames` 只负责显示名字。
5. 抽卡：先按 `RarityConfig.TierWeights` 抽 tier（普通 70 / 稀有 20 / 史诗 6 / 传说 2 / combo 2），再在 tier 内**均匀**抽一个；`DiceBlueprint.Weight` 在 tier 模式下不生效（只在没有 tier 配置的 fallback 里用）。
6. 特殊机制：只有 `DragonSoul`（10%）和 `WolfKing`（90%）实现 `IsSpecial` + `SecondRoundProbability`；第二轮可能把特殊 dice 再发给别人，`WolfKing` 会把奖励替换成 `Wolf`。
7. 新增一个 dice 的成本：1 个 dice 类 + 1 个 config 类 + 1 个 `DicesConfig` 属性 + lang 2~3 条 + rarity 1 条 + dicefx 1 条（可选）+ README/docs。漏掉任何一处，`DiceRegistry` 只在启动日志里 warning/error，不会阻断。
8. 未提交的新功能 `CardChoice`：每回合给每个真人 3 选 1（可配置 N），用 CenterHtmlMenu；候选从同一可抽池按权重抽、不重复；可能包含玩家已持有的 dice；超时随机选；死亡/断线取消。

## 4. 关键代码证据

### 4.1 基类：持有者 + 生命周期 + 反射清理

```csharp
public class DiceBlueprint(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
{
    public readonly List<CCSPlayerController> _players = new();
    public bool HasAnyHolder => _players.Count > 0;
    public virtual bool NeedsBackgroundTick => false;

    public virtual void Add(CCSPlayerController player) {
        if (!valid) return;
        if (HasPlayer(player.SteamID)) return;
        _players.Add(player);
        NotifyPlayers(player, ClassName, ...);
    }
    public virtual void Remove(CCSPlayerController player, DiceRemoveReason reason = GameLogic)
        => _players.RemoveAll(p => ... || p.SteamID == steamId);
    public virtual void Reset() => _players.Clear();
    public virtual void Destroy() => Reset();

    public virtual void OnHolderRemoved(ulong steamId, DiceRemoveReason reason) { }
    // 兜底：反射扫描子类所有 Dictionary<CCSPlayerController,T>/HashSet<CCSPlayerController>
    // 字段并在断线时清理，避免旧 dice 忘记 override 造成泄漏。
    private void CleanControllerState(ulong steamId) { ... reflection ... }
}
```

### 4.2 装配：属性名反射匹配

```csharp
Dictionary<string, Type> types = assembly.GetTypes()
    .Where(t => t.IsSubclassOf(typeof(DiceBlueprint)) && !t.IsAbstract)
    .ToDictionary(t => t.Name, t => t);
PropertyInfo[] properties = typeof(DicesConfig).GetProperties();
foreach (var property in properties) {
    if (!types.TryGetValue(property.Name, out var type)) continue;
    object cfg = property.GetValue(_currentMapConfig.Dices);
    if (cfg == null) continue;
    bool enabled = (bool)cfg.GetType().GetProperty("Enabled").GetValue(cfg);
    if (enabled) built.Add((DiceBlueprint)Activator.CreateInstance(type, Config, _currentMapConfig, Localizer));
}
```

### 4.3 Hook 注册：每个 dice 每个 listener 一次反射注册

```csharp
public static void RegisterModuleListener(BasePlugin plugin, string listenerName, DiceBlueprint dice)
{
    Type nested = typeof(Listeners).GetNestedType(listenerName);
    MethodInfo method = dice.GetType().GetMethod(listenerName, ...);
    Delegate obj = Delegate.CreateDelegate(nested, dice, method);
    // OnTick / OnPlayerTakeDamagePre 额外包 wrapper
    MethodInfo register = typeof(BasePlugin).GetMethods()
        .First(m => m.Name == "RegisterListener" && m.IsGenericMethodDefinition && m.GetParameters().Length == 1);
    register.MakeGenericMethod(nested).Invoke(plugin, new object[] { obj });
}
```

### 4.4 抽卡：tier 加权 + tier 内均匀

```csharp
foreach (dice in pool) byTier[GetDiceTier(dice)].Add(dice);
foreach (tier in byTier) if (TierWeights[tier] > 0) tiers.Add((bucket, weight));
float roll = rng.NextDouble() * totalWeight;
foreach (var tier in tiers) if (roll < accumulated) return tier.Bucket[rng.Next(tier.Bucket.Count)];
```

### 4.5 combo：硬编码对 + dice 内手写特判

```csharp
static DiceSynergy() {
    span[0] = ("Giant", "RoyalBarrier", "钢铁要塞");
    span[1] = ("Vampire", "SoulEater", "噬魂血族");
    // ... 共 68 对
}
public static bool HasPartner(CCSPlayerController player, string partnerClassName) {
    var partner = RollTheDice.Instance.GetDiceByName(partnerClassName);
    foreach (var holder in partner._players)
        if (holder.SteamID == player.SteamID || holder.TeamNum == player.TeamNum) return true;
    return false;
}
// Combo.cs 内部：
if (DiceSynergy.HasPartner(attacker, "Vampire")) heal = stacks;
if (DiceSynergy.HasPartner(attacker, "Overheat")) window *= 1.5f;
if (stacks == 5 && DiceSynergy.HasPartner(attacker, "SpeedOnKill")) SpeedOnKill.Instance.TriggerBoost(attacker);
```

### 4.6 典型 dice 的骨架（Bank / Gaia / JumpHeal / Capitalist 几乎同构）

```csharp
public class Bank : DiceBlueprint {
    private float _nextPayout;
    public override string ClassName => "Bank";
    public override List<string> Listeners => new() { "OnTick" };
    public override void Add(player) { base.Add(player); /* 初始化 */ }
    public override void Remove(player, reason) { /* 清字典 */ base.Remove(player, reason); }
    public override void Reset() { /* 清状态 */ base.Reset(); }
    public override void Destroy() { Reset(); }
    public void OnTick() { foreach (var p in _players) { if (now >= next) { 给钱; next = now + interval; } } }
}
```

## 5. 我的初步判断（请逐条反驳或强化，不要照抄）

- **架构**：不需要换框架，但"新增 dice 的五处登记 + 反射按名字配对"是最大的长期摩擦；生命周期样板和 combo 双份真相是第二大的债务。核心运行时（holder、timer、伤害包装）已经比上游好，不应推倒重来。
- **重复**：171 个里，真正有独立玩法价值的可能只有 90~110 个；其余是同一机制的数值皮肤（回血、减伤、增伤、移速、标记、复活、经济、武器特化）。删减应优先删"机制重复且没有组合技生态位"的，而不是按稀有度砍。
- **抽取**：tier 内均匀让 68 个普通 dice 每个只有 1.03%，而 12 个传说每个 0.167%；稀有度区分主要靠"池子小"，不是权重设计。CardChoice 三选一是正确方向，但缺少重复保护、保底和"已持有"处理，会让 3 选 1 经常出现"两个废物 + 一个已有"。
- **代码**：反编译痕迹让改动风险高，建议先"改到哪、还原到哪"，不搞全量重写。

## 6. 需要你回答的问题

> 完整 171 个 dice 清单见文末附录（也作为附件上传）。

**Q1 架构总判断**：现在应该 (a) 继续加内容、(b) 先还债再扩展、还是 (c) 重构核心？给出判断阈值和理由。

**Q2 装配/注册方式**：反射 + `DicesConfig` 属性名匹配是否必须改？如果改，推荐哪种方案（扫描类 + 可选配置字典 / 特性标注 / source generator / 外部 manifest）？迁移成本与风险如何控制？是否值得做"配置缺失也能实例化，只是不可抽"的宽松模式？

**Q3 生命周期**：160+ 个 Add/Remove/Reset/Destroy override 是否值得抽象？请给出具体的基类钩子设计（例如 OnHolderAdded/OnHolderRemoved/OnRoundReset），以及如何避免把 20 行的简单 dice 逼成 60 行。

**Q4 重复度与删减**：按"玩家感知的机制"对 171 个 dice 聚类，列出 6~10 个最严重的簇；每簇给出"合并 / 删除 / 保留重做"的具体类名清单；给出建议的最终 dice 数量区间，并解释为什么不是越少越好。附件是完整清单。

**Q5 抽取玩法**：tier 内均匀 + 3 选 1 + 重复保护/保底/ban/重抽/已持有转化，推荐哪种组合？给出具体参数（例如 3 选 1、每 N 抽保底、重复转金币、传说保底次数）和对 171 池子的影响。

**Q6 优先级**：给出 P0/P1/P2 清单，每项写收益、风险、改动面（文件数/行数量级）、是否可以先做最小版本。

**Q7 反编译源码**：核心 92KB 的 `RollTheDice.cs` 有明显 ILSpy 痕迹。应该先还原可维护源码，还是只在每次改动时局部重写？给出可执行的策略。

## 7. 输出格式

1. **结论先行**（≤10 行）
2. **逐问回答**（Q1~Q7）
3. **重复簇表格**：簇 | 共同机制 | 成员（类名） | 处置（删/并/改） | 理由
4. **明确删减清单**（只写类名，按"建议删除/建议合并/建议重做"分组）
5. **反例与风险**（你认为作者判断错的地方）
6. **如果只能做 3 件事**（按投入产出排序）

不要写客套话。不要假设你见过的其它 RTD 插件与本项目相同；以本文事实为准。


---

## 附录：完整 dice 清单（171）

### 传说 (legendary)（12）
Awakener（觉醒者）：每次击杀/助攻：+160HP(可破上限)、伤害+100%、减伤+40%，减伤上限99%
Cthulhu（克苏恩）：自身60%减伤，敌人每秒-1%移速-1HP，80s后全灭敌人
FinalJudgment（坠落天空）：按E长出苍白穹顶 + 高空法阵群，20s后贯下通天光柱；落点50m内 2000→250 衰减；越近越白；CD 90s
Fate（命运）：持有者必得正向命运(天秤/罗盘/黎明)，其余人随机；骰运可定时重抽命运
FourHorsemen（四骑士）：随机获得四骑士之力：战争(±50%伤) 瘟疫(传染扣血) 饥荒(攻击者弹夹清零) 死亡(击杀者同归于尽)
God（神王）：整回合666生命+666护甲，伤害×2，减伤20%；击杀回50HP并获得1.5s无敌
Ragnarok（终焉）：开局30s无敌，60s后审判所有敌人(250伤害)
SwordSaint（剑仙）：持刀时，面向来袭方向可挡下子弹（背对无效）
WheelOfFate（命运之轮）：每次死亡66%概率复活！可连续触发
WolfKing（狼王）：300HP+40%伤害+40%移速，击杀回50HP！其他玩家有概率获得狼骰子
World（世界）：额外获得{extraCount}个骰子
Excalibur（誓约胜利之剑）：按住E蓄力，松手释放贯穿全场的金色光炮；满蓄500伤害；CD 90s

### combo (combo)（6）
BeyondHeaven（超越天堂）：按E暂停时间9s，可移动攻击杀人，仅一次
DeathKnightComplete（死亡骑士完全体）：333HP/333全甲，初始50%减伤，每失1HP+1%减伤(上限99%)，持刀回3HP/s，击杀的人下回合无骰
FireDragon（火巨龙）：222HP+333全甲！攻击灼烧2s(-20HP/s)，持续累加
IceDragon（冰巨龙）：333HP+222全甲！攻击冰冻0.2s，持续累加
Phoenix（菲尼克斯）：致命伤害触发涅槃：10s无敌+漂浮+发光，结束爆炸+444HP/444甲+AK
RadarStation（雷达站）：全敌发光+标记！移速×0.6

### 史诗 (epic)（26）
DeathKnight（死亡骑士）：每失1HP→+1%减伤(上限99%)，持刀每秒回1HP
DivineResurrection（神迹）：击杀50%概率复活一名死队友，CD 30s；复活后 2s 无敌
Dragonborn（龙裔）：击杀2人后按E化身为龙！复活至出生点+300HP+300甲
Drone（无人机）：无人机环绕，每1.6s对800范围内最近敌人造成14~24伤害
Emperor（皇帝）：队友阵亡时自动复活；每回合全队共享4次，复活后 2s 无敌
Forsaken（Forsaken）：子弹必爆头！
FourtyTwo（42）：每22s触发→6s无敌+2s隐身
GunGod（枪神）：免疫投掷物/燃烧/刀；每击杀+30%减伤（上限66%），死亡清零
ImposterSyndrome（第六感）：被雷达发现时通知！每15s获得诱饵弹；击杀敌人暴露全敌3s
InfiniteProliferation（无限增殖）：复活4次！每次HP减半，甲全满；复活后 1s 无敌
Izayoi（十六夜）：周期时间加速：每次自身移速×1.5~2.2，持续5s，每10s触发
Kinship（羁绊）：队友阵亡→你获得3s无敌；你阵亡→存活队友获得3s无敌
Mosquito（蚊子）：体型 0.2、生命 20；攻击命中使敌人减速 30% 持续 2s
Nirvana（彼岸）：受击30%~50%触发彼岸→回出生点+满血满甲
NukeLeak（核弹泄露）：核弹60s后引爆，敌人全灭（持有者免疫）！
Pope（教皇）：全队HP×2
Prophet（先知）：每5秒获得1层预知（上限10层），每层抵挡一次敌人伤害
Reincarnation（轮回）：立即+1额外骰子；每死一次→下回合再+1(上限2)
RoyalBarrier（皇家壁垒）：{health}HP+{armor}甲，移速×0.55（可正常跳跃）
Singularity（奇点）：按E释放奇点！15s吸附敌人（不拉队友/自己），CD 60s（各自独立）
Supernova（光之剑：超新星）：按E：充能0.5s后释放5s白蓝电磁炮（穿墙）：路径上敌人连续-100HP/s，自身减速，CD 30s
Tactician（军师）：每15s暴露所有敌人4s！击杀时额外触发暴露
Taotie（饕餮）：攻击命中→吞噬对方骰子！获得100HP
Titanfall（泰坦陨落）：锁定60s！HP和甲逐渐涨至500，觉醒后解锁移动+50%伤害
Void（虚无）：按E进入虚无！5s无敌+飞行+隐身，不可攻击，CD 45s
Yagorou（亚戈鲁）：每次击杀敌人获得1s无敌；首次受到的致命伤害被免疫并获得0.5s无敌

### 稀有 (rare)（59）
Afterimage（残影）：每几秒留下残影，按E回溯至残影位置
Berserker（狂战士）：HP越低伤害越高，最高+300%
BlackHole（小型黑洞）：化身黑洞！吸附周围玩家+掉落武器+投掷物
BoneMaggot（附骨之疽）：命中标记敌人（隔墙可见），被标记目标受到额外伤害；击杀标记目标回血并补一颗手雷
C4Expert（C4专家）：CT秒拆包！T安包3s即爆！
ChaosStorm（混沌风暴）：每45s全存活玩家位置随机互换
Combo（连击）：连续命中敌人叠层：每层+10%伤害(上限10层)，≥5层每次命中回5HP，满层+15%移速并标记敌人5s；3秒未命中清零
Countdown（倒计时）：按 E 启动 5s 倒计时；结束回到出生点满血满甲并还原武器；CD 60s
DeagleKing（沙漠之鹰）：沙鹰伤害×3；沙鹰爆头击杀回复 50 HP（可超过血量上限）
Disarm（缴械）：攻击打掉敌人武器（不掉刀和C4）
DivinePunishment（天罚）：每杀2人随机处决一名敌人
DragonSoul（巨龙之魂）：+150HP！场上有队友也持有龙魂时，两人进化为冰/火巨龙
DuskDawn（暮光）：受到致命伤害时触发破晓：保留1HP，随后每秒回复100HP+10护甲，上限150HP
Empress（女皇）：收入翻倍！累计1200复活一名死队友→AK+沙鹰+100甲
Evasion（闪避）：首次攻击必闪避！上轮未闪本次必闪；命中后按20%~66%闪避(取骰时随机)
Fibonacci（斐波那契）：斐波那契数列伤害(1,2,3,5,8,13,21,34,55)免疫！+13HP
FireLord（炎魔）：免疫火焰！所有投掷物变为燃烧瓶
Fool（愚者）：攻击 50% 概率无效（连败 3 次后必中）；被攻击 50% 概率获 2s 无敌
FrontlineBeast（前线巨兽）：击杀时回出生点+满血+移速×2
Giant（巨人）：体型极大化！HP×4
Goddess（神后）：随机2名队友额外获得一个骰子
GravityWell（黑洞）：死后尸体变引力井！吸附全图掉落武器+投掷物，10s
GrenadeKing（手雷王）：手雷伤害 ×2.5、范围 +25%；手雷击杀返还一颗
GuardianAngel（守护天使）：下次致命伤害被抵挡！回复HP+短暂无敌
Guillotine（斩首）：对 HP<35% 的敌人造成伤害即处决
Heaven（天堂）：按E加速时间0.5x→3x，每2s+0.1倍
Hermit（隐者）：常驻半透明；开火或受击后现形 2 秒
IceBeam（寒冰射线）：攻击有 {chance}% 概率冻结敌人
Knight（骑士）：队友每10s从你吸取50HP！你拥有300HP
LaserCage（激光牢笼）：旋转激光牢笼环绕！靠近敌人持续受伤
MagneticPulse（磁力脉冲）：1s内受>20伤害→脉冲缴械周围敌人+减速40%，CD 12s
Martyrdom（殉爆）：按E主动自爆(CD30s)！死亡时自动爆炸，对队友伤害减半
Mimic（模仿大师）：击杀敌人→获得其骰子
Necromancer（死灵法师）：队友死亡→消耗50HP在死亡位复活，1s无敌，每人每回合限1次
Nightglow（夜光）：地图极暗，玩家发光！持续整回合
PainConverter（痛觉转化）：受到敌人伤害按掉血比例积蓄痛觉(上限100，每秒-3)；按E消耗(≥40)爆发5s：伤害+痛觉×2%、移速+痛觉×0.2%、每秒回15HP；CD20s
Parasite（寄生）：被你伤害过的目标死亡→你+50HP+10%伤害+10%移速
PlayAsChicken（鸡神）：化身为鸡！300HP，移速+40%
Prayer（祈愿）：每20s祈愿(50%成功)，3次成功→敌方全灭
Rally（集结）：500码内每有一名存活队友，自己与附近队友+5%伤害/+2%减伤(上限5层)
RepulsionField（斥力场）：周围8m投掷物自动弹回！
ResetOnReload（快手）：击杀敌人或换弹瞬间补满弹匣
Respawn（涅槃）：死亡后原地复活！复活后 2s 无敌
ReturnToSender（遣返）：每第 4 次命中把敌人送回出生点
ReverseCausality（因果倒置）：所受伤害延迟5s生效，期间你的伤害翻倍
RouletteGambler（轮盘赌徒）：每次开枪1%概率死亡！非死射击+1%移速+1%伤害(无上限)
Sacrifice（献祭）：4名队友死亡时触发！复活随机队友(300HP+300甲+AK47+移速×2)，自己献祭
Satellite（卫星）：极低重力 + 空中射击精准；滞空时移速 +30%（滑翔）
Shield（坚盾）：+{armor} 护甲，护盾可吸收伤害（打破后击杀充能）
Skyline（天际）：按E飞行3s！空中自由移动，CD 30s
SmokeVision（烟雾克星）：看穿烟雾！烟中敌人高亮，且对其+30%伤害
SniperElite（狙击精英）：使用狙击枪时开镜越久伤害越高（最多 +200%），收镜重置
SoulEater（噬魂者）：击杀→回复30~50HP+获得2随机投掷物
SpeedOnKill（猎杀快感）：击杀获随机移速爆发+1投掷物
Synced（心有灵犀）：你换弹时，范围内最近的敌人被迫掉一个弹匣
Twilight（黄昏之时）：开局敌我两两配对互换位置
Vampire（吸血鬼）：造成伤害吸血；自身 HP<50% 时吸血翻倍
WASDChaos（方向错乱）：敌方WASD方向错乱！持续40秒
WhiteHole（白洞）：死后在尸体生成白洞，推开敌人+吸队友+弹射物品，10s

### 普通 (common)（68）
Adrenaline（肾上腺素）：HP<40%时爆发，移速×1.4~2.0，减伤50%~90%
Amber（琥珀）：受击时40%~70%概率冻结攻击者2秒
Anatomist（解剖学家）：爆头伤害+60%，非爆头伤害-20%
Bank（银行）：每15s给队内最穷的2名队友各 +$800
Bounty（赏金猎人）：击杀获随机赏金！每回合有一个赏金目标，击杀得额外骰子
Bugle（冲锋号）：开局60s全队+50%移速+20%伤害，60s后解除
Capitalist（资本家）：存活时每5s +$150，单回合累计上限 $3000
Corona（日冕）：45s后浴火重生→太阳神(200HP+200甲)，攻击5HP/s灼烧
Crouch（蹲伏）：蹲下每秒回5HP、减伤30%；站立无效
Cupid（丘比特）：死亡时随机带走一名玩家
Curse（怨念）：阵亡时标记击杀者8s(其受伤+30%)，存活队友+15%伤害5s
Cutter（刺客信条）：持刀一击必杀！移速+30%
DamageMultiplier（毁灭之力）：站定不动时伤害倍率逐秒上涨，移动或离地立刻回落；与狂战士组合半血蓄力翻倍
DeadHand（死手）：开枪自伤15HP，命中恢复30HP，bot 0HP即死
Deaf（失聪）：完全失聪；受到伤害时透视攻击者 2 秒
DecoyDummy（假人诱饵）：开局得诱饵弹，每20s补一颗，投出召唤假人
Echo（回音）：命中敌人 0.8s 后对同一目标追加一次 50% 的回声伤害
Eclipse（月蚀）：15s新月(移速×1.2+半透明+伤害×0.8)→15s满月(移速×0.8+伤害×1.5)循环
Evolution（进化）：每存活25s进化一次：伤害/移速/HP随机+1层，每类至多5层
Fireball（火球术）：燃烧弹爆炸范围增大，附带80~200范围火焰伤害
FogOfWar（迷雾行者）：战争迷雾笼罩全场！所有玩家视野受限
Frostmourne（霜之哀伤）：持刀60%减伤，每秒回2HP
Gaia（大地母亲）：站立不动时每秒 +2 最大生命（可破上限，最多 +200），移动/离地停止
Gargoyle（石像）：按E石化！3s免疫子弹，攻击者反伤10HP，CD 15s
GunHealer（绝命枪师）：命中敌人回复 5 HP
HangedMan（倒吊者）：每秒流失1HP！击杀→诅咒逆转，每秒回8HP
HighGravity（千钧）：超高重力；高处落地砸出震波伤害并减速，免疫摔伤
HotPotato（烫手山芋）：C4变烫手山芋！持有C4者和附近玩家每秒受4伤害
IncreaseSpeed（疾风步）：持续移动时移速递增到上限，受到伤害立刻清零
InfiniteAmmo（无限火力）：无限弹药，无需换弹
InfoHole（信息黑洞）：敌方雷达黑屏！我方正常
IronHead（铁头功）：被爆头伤害减免99%（命中身体正常）
Jammer（干扰器）：敌方HUD被屏蔽！你保留准心，移速+15%
Jester（小丑）：移动每秒-1HP，移速+30%伤害+20%！首次击杀后每秒回4HP
JumpHeal（跳跳糖）：每次落地回复 10 HP
Karma（因果报应）：移速×1.5+每秒回1HP！击杀→随机敌人也获得此buff
LastStand（最后一发）：弹匣打空的最后一发伤害×3
LoanShark（高利贷）：获得50000贷款！本回合未击杀→下回合破产
LongerFlashes（闪光大师）：你的闪光致盲更久；你被闪后 3 秒移速 +30%
Lottery（彩票）：全员！所有人随机获得0~5000元
Lucky（幸运星）：每N秒随机获得幸运金币+随机Buff(加速/增伤/回血/甲)
Miser（吝啬鬼）：每花费785→减伤+10%，上限50%
NoExplosives（哑火）：你附近的敌人投掷的爆炸物会失效
NoRecoil（铁腕）：静止 0.1 秒进入精准态（无后坐/不扩散/伤害+10%），移动退出
Overheat（红温）：每5s+5%移速+3%伤害，上限14层！击杀降10%层数
Paladin（圣骑士）：+200额外甲！每次破甲强化：移速+10%+HP+10，移速上限+50%
Payback（以牙还牙）：死亡时掠夺击杀者：-50HP + 金钱清零 + 弹匣清空
Pickpocket（扒窃）：攻击可偷取敌人金钱
PistolMaster（手枪大师）：手枪伤害 +100%；手枪击杀 +$300
Plague（瘟疫）：每秒-1HP，攻击可传染敌人
PoisonBlade（淬毒之刃）：攻击附带中毒（持续伤害）
Priest（牧师）：攻击队友=治疗！
RadarJammer（雷达干扰）：击杀敌人→黑掉敌方雷达20s，CD 25s
Redemption（赎罪）：伤害+40%！死亡时本回合被你杀的敌人全部复活
Regeneration（生命之泉）：脱战 2 秒后每秒回复 6 HP，受击或开火中断
ReloadGap（换弹窗口）：换弹中减伤80%；换弹完成3s内伤害+40%
SacrificeSelf（牺牲）：按E自我牺牲！全队+20%伤害、+50%移速
ShadowWarrior（影子武士）：按E召唤半透明分身跑在前面(6s/CD12s)；自身常驻半透明
SlyFox（狡猾狐狸）：投掷物随机延迟爆炸(1~20s)
SmokeBomb（迷雾逃生）：HP<25%时自动释放烟雾弹+隐身3s(烟雾克星组合6s)
Teneril（忒尼尔）：每有一名队友阵亡，随机诅咒一名敌人：减速30%持续20s，且当前血量减半
Thorns（魔镜）：受击100%反弹伤害给攻击者
ThunderChain（雷劫）：击杀引发雷霆连锁！弹射2~4次，每次递减伤害
ToxicSmoke（致命毒雾）：你的烟雾弹带毒！
Traitor（叛徒）：击杀队友→随机杀死一名敌人
Trickster（诡术师）：假骰子！首次击杀后揭露真相+获得新骰子
WeaponRoulette（武器轮盘）：每开一枪随机换武器！伤害×1.3
Wolf（狼）：开局5s后按狼队友数加成：HP/甲/伤害/移速
