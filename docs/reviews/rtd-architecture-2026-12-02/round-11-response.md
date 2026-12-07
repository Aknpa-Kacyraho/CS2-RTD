第十一轮：bug 修复评审结果

无 P0 2 个可确认问题 其余证据不足，不列为 Bug

本轮严格区分三类问题：

确认 Bug：给出的代码本身存在明确的错误路径。

条件性 Bug：代码缺陷明确，但需要特定调用路径才能触发。

不成立的指控：仅凭当前代码无法证明，不能当作 Bug 提交。

先给结论：目前最值得检查的是 EchoMark 的计时器生命周期和 CardChoice 重抽候选回退。Registry strict 另有一个配置重载风险。

一、Bug 清单（按严重度）
P0：没有

没有证据表明存在必然导致服务器崩溃、数据损坏或大范围游戏状态破坏的问题。

不为了凑数设置 P0。

P1：没有确认项

当前提供的代码不足以证明存在 P1 级别问题。

P2：具体问题
RTD-011-01：CardChoice 重抽可能重新提供已经排除的骰子

P2 代码路径明确

位置

OpenCardChoice()：

C#
if (candidates.Count == 0 && !created)
    candidates = state.Candidates;

触发条件

玩家已经获得一组候选骰子。

玩家执行重抽。

BuildCardCandidates() 因为 OfferedClasses 排除条件无法找到候选。

BuildFallbackCandidates() 同样无法找到候选。

进入 state.Candidates 回退分支。

问题证据

前面已经构造：

C#
HashSet<string> exclude =
    new(state.OfferedClasses, StringComparer.OrdinalIgnoreCase);

并且：

C#
foreach (var dice in candidates)
    state.OfferedClasses.Add(dice.ClassName);

这说明 OfferedClasses 的语义是排除已经展示过的骰子。

但候选耗尽时：

C#
candidates = state.Candidates;

直接恢复上一轮候选，绕过了排除条件。

随后还会正常执行：

C#
state.RerollsLeft--;

实际后果

玩家可能消耗一次重抽机会，却重新看到完全相同的候选。

这不是随机性问题，而是候选排除规则与回退逻辑不一致。

修复方案

明确候选不足时的语义。

如果重抽必须提供新骰子：

C#
if (candidates.Count == 0)
{
    if (!created)
        return;

    _cardChoices.Remove(steamId);
    return;
}

同时要注意：不能在没有成功生成新候选的情况下扣除重抽次数。

如果设计允许候选耗尽后重新提供旧骰子，则应该明确这是一次无有效重抽的情况，而不是伪装成成功重抽。

回归风险

低。

主要测试：

候选池充足。

候选池只剩一个。

候选池全部耗尽。

连续重抽。

重抽失败后继续选择原候选。

RTD-011-02：EchoMark 重复创建反馈计时器时，旧计时器可能提前结束新标记

P2 条件性 Bug

位置

EchoMark.OnPlayerButtonsChanged()：

C#
state.MarkedVictimId = target.SteamID;
state.MarkUntil = now + duration;
state.AccumulatedDamage = 0;
state.CooldownUntil = now + cooldown;

state.FeedbackTimer =
    ScopedTimer(duration, () => FinishMark(steamId));

触发条件

需要满足：

EchoMark 允许在上一次标记尚未结束时重新施放。

新标记覆盖 FeedbackTimer。

旧计时器没有被 Kill。

旧计时器触发时，FinishMark(steamId) 操作的是当前玩家状态，而不是旧标记状态。

其中第一个条件取决于实际的 duration 和 cooldown 配置。

问题证据

代码直接覆盖：

C#
state.FeedbackTimer = ScopedTimer(...);

没有先处理原有的 FeedbackTimer。

更重要的是，回调只捕获：

C#
steamId

没有捕获本次标记的唯一标识，也没有检查当前标记是否仍然是自己创建的那一次。

因此，如果允许标记重叠，旧回调可能操作新状态。

修复方案

创建新计时器之前：

C#
state.FeedbackTimer?.Kill();
state.FeedbackTimer = null;

另外建议使用标记序号保护回调：

C#
int markVersion = ++state.MarkVersion;

state.FeedbackTimer = ScopedTimer(duration, () =>
{
    if (!_states.TryGetValue(steamId, out var current))
        return;

    if (current.MarkVersion != markVersion)
        return;

    FinishMark(steamId);
});

这样即使旧计时器意外触发，也不能结束新标记。

回归风险

低。

重点测试：

cooldown 小于 duration。

cooldown 等于 duration。

连续施放。

玩家死亡后旧计时器触发。

玩家状态被清理后旧计时器触发。

RTD-011-03：Registry strict 关闭后，骰子池可能保留旧过滤结果

P2 配置重载条件性 Bug

位置

ApplyRegistryStrictMode()：

C#
if (Config.Registry?.Strict != true ||
    _diceRegistry == null ||
    _diceRegistry.IncompleteDice.Count == 0)
    return;

触发条件

strict 开启。

IncompleteDice 非空。

执行过滤，重建 _drawablePool。

配置 reload 关闭 strict。

再次调用 ApplyRegistryStrictMode()。

问题证据

strict 关闭时直接：

C#
return;

没有重新构建：

C#
_drawablePool
_normalPool

之前被排除的骰子仍可能留在缓存池中。

这意味着配置已经关闭 strict，但实际抽取池仍然保留 strict 模式下的过滤结果。

修复方案

将池重建与 strict 条件判断分离：

C#
private void ApplyRegistryStrictMode()
{
    var blocked = Config.Registry?.Strict == true
        ? new HashSet<string>(
            _diceRegistry?.IncompleteDice
                ?? Enumerable.Empty<string>(),
            StringComparer.OrdinalIgnoreCase)
        : new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

    _drawablePool = _dices
        .Where(d => IsDiceDrawable(d) &&
                    !blocked.Contains(d.ClassName))
        .ToList();

    _normalPool = _dices
        .Where(d => IsDiceDrawable(d) &&
                    !d.IsSpecial &&
                    !blocked.Contains(d.ClassName))
        .ToList();
}

这里还需要确保 IncompleteDice 已经完成构建。

回归风险

低至中。

尤其测试：

strict 开启 → 关闭。

strict 关闭 → 开启。

strict 开启但 IncompleteDice 为空。

reload 后重新抽取。

二、重点检查项：为什么不列为 Bug

下面这些项目很值得关注，但当前代码不足以支持一个真实 Bug 的结论。

检查项目

	

结论

	

缺少的关键证据




CounterBeat 死亡清理

	

不判定

	

状态清理和插件卸载代码




CounterBeat 断线清理

	

不判定

	

PlayerDisconnect 处理




CounterBeat 换回合

	

不判定

	

RoundStart / RoundEnd 处理




CounterBeat 换图

	

不判定

	

ScopedTimer 和状态容器生命周期




EchoMark 死亡清理

	

不判定

	

死亡事件处理




EchoMark 断线清理

	

不判定

	

玩家状态清理实现




EchoMark 换图

	

不判定

	

ScopedTimer 实现




Damage Hook 顺序

	

不判定

	

钩子注册顺序及伤害管理器实现




disabled_dice

	

不判定

	

IsDiceDrawable 和所有抽取入口




地图配置跳过 rarity

	

不判定

	

地图配置加载与 CurrentRarity 更新流程




InfoHole 默认禁用

	

不判定

	

默认配置初始化和 reload




Registry strict 与缓存

	

已列 RTD-011-03

	

reload 调用链




IncompleteDice 重建

	

不判定

	

Registry 构建及调用顺序




CounterBeat / EchoMark 档位

	

不判定

	

DiceBlueprint 默认值、tier 解析代码




多骰模式已持有排除

	

不判定

	

多骰抽取实现




Combo 伙伴和补位

	

不判定

	

Combo 选择与补位代码

特别说明：伤害钩子顺序

这是本轮最不能凭猜测下结论的部分。

CounterBeat：

C#
DamageReductionManager.Register(
    player, "CounterBeat", 0.4f,
    cap: 0.4f,
    durationSeconds: 0.6f);

EchoMark：

C#
state.AccumulatedDamage += info.Damage;

两者的确存在潜在的伤害数据一致性问题：

EchoMark 读取的是当前钩子执行时的 info.Damage。

其他钩子可能修改伤害。

其他钩子也可能阻止伤害继续处理。

但必须区分三个概念：

原始伤害。

减伤之后的伤害。

最终实际生效的伤害。

如果 EchoMark 设计上累计的是原始伤害，那么当前读取方式可能正确。

如果设计上累计的是实际生效伤害，那么仅依靠当前 Pre Hook 就无法保证准确。

尤其不能仅凭插件名称断定 Invulnerability、GuardianAngel、Thorns、ReverseCauseality 的执行顺序。

需要检查的不是插件名称，而是实际 Hook 注册顺序、HookResult 和伤害修改位置。

因此，本轮不把它虚构成已确认 Bug。

三、只修 3 个：优先级清单

第一优先：EchoMark

P2

修复旧 FeedbackTimer 与新标记之间的生命周期竞争。

第二优先：CardChoice

P2

修复候选耗尽时重新提供已展示骰子，以及失败重抽消耗次数的问题。

第三优先：Registry strict

P2

修复 strict 配置关闭后缓存池没有恢复的问题。

四、我的最终判断

当前不应该扩大修复范围。

建议执行顺序：

修复上述三个问题。

为每个问题增加针对性回归测试。

重新运行 Registry 79/79、Config 43/43。

确认构建 0/0。

再进行部署前检查。

但有一个重要限制： 这次只提供了几个关键方法，没有提供完整状态管理、伤害管理器和抽取器实现。因此，计时器清理、伤害顺序、多骰补位等项目不能宣称已经通过审查。

我的结论是：没有 P0，没有已证实的 P1；三个 P2 值得优先修复。暂时不增加骰子，不扩展功能，也不把尚未证实的风险变成修复任务。