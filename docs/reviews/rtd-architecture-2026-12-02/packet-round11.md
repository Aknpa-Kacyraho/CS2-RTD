# 第十一轮：bug 修复评审

## 背景

- CS2 1.42 / CSS 1.0.381 / .NET 10；RTD 173 个 dice。
- 最近新增/改动的代码：CardChoice、CounterBeat、EchoMark、Registry strict、disabled_dice。
- 构建 0/0，Registry 79/79，Config 43/43；未部署。
- 线上旧版（12-01）日志没有 RTD 异常；下面的风险主要来自新代码静态审查，不是崩溃日志。

## 需要你找的 bug

请只找**真实、可复现或高概率**的问题，按 P0/P1/P2 排序。不要列“建议优化”或风格问题。

重点检查：

1. 计时器/状态清理：死亡、断线、换回合、换图、插件卸载。
2. 伤害钩子顺序：CounterBeat 只注册减伤，EchoMark 只读伤害；是否会被 `Invulnerability`、`GuardianAngel`、`Thorns`、`ReverseCauseality` 的独立钩子打乱。
3. CardChoice 状态机：重复打开、超时、重抽、死亡取消、玩家已持有、候选不足、菜单共存。
4. `disabled_dice` 与配置 reload：`_drawablePool` 缓存、地图配置跳过 rarity、`InfoHole` 默认禁用。
5. Registry strict：`IncompleteDice` 与 `_drawablePool` 重建。
6. 部署配置缺 `CounterBeat`/`EchoMark` 的 `dice_tier` 时，实际档位和 Registry 行为。
7. 多骰模式：已持有排除、combo 伙伴、补位。

## 关键代码

### CardChoice 打开/候选

```csharp
private void OpenCardChoice(CCSPlayerController player, bool reroll = false)
{
    if (!IsCardChoiceEligible(player)) return;
    ulong steamId = player.SteamID;
    if (_cardChoices.TryGetValue(steamId, out var state) && state.Resolved) { _cardChoices.Remove(steamId); state = null; }
    bool created = state == null;
    if (created) {
        state = new PendingCardChoice { SteamId = steamId, RoundSerial = _roundSerial, RerollsLeft = Math.Max(0, CardConfig.RerollPerRound) };
        _cardChoices[steamId] = state;
    }
    bool shouldDraw = created || (reroll && state.RerollsLeft > 0);
    if (shouldDraw) {
        HashSet<string> exclude = new(state.OfferedClasses, StringComparer.OrdinalIgnoreCase);
        string? tier = CardConfig.SameTierCandidates ? DrawCardTier(steamId, exclude) : null;
        List<DiceBlueprint> candidates = BuildCardCandidates(player, tier, CardConfig.CandidateCount, exclude);
        if (candidates.Count == 0) candidates = BuildFallbackCandidates(player, CardConfig.CandidateCount, exclude);
        if (candidates.Count == 0 && !created) candidates = state.Candidates;
        if (candidates.Count == 0) { _cardChoices.Remove(steamId); return; }
        state.Candidates = candidates;
        foreach (var dice in candidates) state.OfferedClasses.Add(dice.ClassName);
        if (reroll && !created) state.RerollsLeft--;
        state.ExpiresAt = Server.CurrentTime + CardConfig.ChoiceSeconds;
        state.Timeout?.Kill();
        state.Timeout = AddTimer(CardConfig.ChoiceSeconds, () => ResolveCardChoice(steamId, -1, true), TimerFlags.STOP_ON_MAPCHANGE);
    }
    // menu rebuild uses state.Candidates / state.ExpiresAt
}
```

### CounterBeat

```csharp
public HookResult OnPlayerTakeDamagePre(CBaseEntity entity, CTakeDamageInfo info)
{
    if (info == null || info.Damage <= 0f || _players.Count == 0) return Continue;
    var victim = PlayerResolver.FromEntity(entity);
    if (victim == null || !HasPlayer(victim.SteamID) || Invulnerability.IsInvulnerable(victim)) return Continue;
    var attacker = PlayerResolver.FromEntity(info.Attacker?.Value);
    if (attacker == null || !attacker.IsValid || attacker.IsBot || attacker.IsHLTV) return Continue;
    if (attacker.SteamID == victim.SteamID || ((CBaseEntity)attacker).TeamNum == ((CBaseEntity)victim).TeamNum) return Continue;
    if (IsGrenadeOrFire(info)) return Continue;
    float now = Server.CurrentTime;
    var state = GetState(victim.SteamID);
    if (now < state.CooldownUntil) return Continue;
    state.WindowUntil = now + _config.Dices.CounterBeat.WindowSeconds;
    return Continue;
}

public void OnPlayerButtonsChanged(player, pressed, released)
{
    if (player == null || !player.IsValid || (pressed & PlayerButtons.Use) == 0) return;
    if (!HasPlayer(player.SteamID) || !_states.TryGetValue(player.SteamID, out var state)) return;
    float now = Server.CurrentTime;
    if (now >= state.WindowUntil || now < state.CooldownUntil) return;
    DamageReductionManager.Register(player, "CounterBeat", 0.4f, cap: 0.4f, durationSeconds: 0.6f);
    state.WindowUntil = 0f;
    state.CooldownUntil = now + 8f;
}
```

### EchoMark

```csharp
public HookResult OnPlayerTakeDamagePre(CBaseEntity entity, CTakeDamageInfo info)
{
    if (info == null || info.Damage <= 0f || _states.Count == 0) return Continue;
    var victim = PlayerResolver.FromEntity(entity);
    if (victim == null) return Continue;
    float now = Server.CurrentTime;
    var attacker = PlayerResolver.FromEntity(info.Attacker?.Value);
    if (attacker != null && attacker.IsValid && HasPlayer(attacker.SteamID) &&
        attacker.SteamID != victim.SteamID &&
        ((CBaseEntity)attacker).TeamNum != ((CBaseEntity)victim).TeamNum)
    {
        var attackerState = GetState(attacker.SteamID);
        attackerState.LastVictimId = victim.SteamID;
        attackerState.LastHitAt = now;
    }
    foreach (var state in _states.Values)
        if (state.MarkedVictimId == victim.SteamID && now < state.MarkUntil)
            state.AccumulatedDamage += info.Damage;
    return Continue;
}

public void OnPlayerButtonsChanged(player, pressed, released)
{
    if (player == null || !player.IsValid || (pressed & PlayerButtons.Use) == 0) return;
    if (!HasPlayer(player.SteamID)) return;
    var state = GetState(player.SteamID);
    float now = Server.CurrentTime;
    if (now < state.CooldownUntil) return;
    if (state.LastVictimId == 0 || now - state.LastHitAt > window) return;
    var target = Utilities.GetPlayerFromSteamId(state.LastVictimId);
    if (target == null || !target.IsValid || target.IsBot || target.IsHLTV) return;
    if (((CBaseEntity)target).TeamNum == ((CBaseEntity)player).TeamNum) return;
    state.MarkedVictimId = target.SteamID;
    state.MarkUntil = now + duration;
    state.AccumulatedDamage = 0;
    state.CooldownUntil = now + cooldown;
    state.FeedbackTimer = ScopedTimer(duration, () => FinishMark(steamId));
}
```

### Registry strict

```csharp
private void ApplyRegistryStrictMode()
{
    if (Config.Registry?.Strict != true || _diceRegistry == null || _diceRegistry.IncompleteDice.Count == 0) return;
    var blocked = new HashSet<string>(_diceRegistry.IncompleteDice, StringComparer.OrdinalIgnoreCase);
    _drawablePool = _dices.Where(d => IsDiceDrawable(d) && !blocked.Contains(d.ClassName)).ToList();
    _normalPool = _dices.Where(d => IsDiceDrawable(d) && !d.IsSpecial && !blocked.Contains(d.ClassName)).ToList();
}
```

### disabled_dice

```csharp
private bool IsDiceDisabledForDraw(string className)
{
    RarityConfig? rarity = CurrentRarity;
    if (rarity?.DisabledDice == null || rarity.DisabledDice.Count == 0) return false;
    return rarity.DisabledDice.Any(name => string.Equals(name, className, StringComparison.OrdinalIgnoreCase));
}
private List<DiceBlueprint> GetDrawablePool() => _drawablePool ??= _dices.Where(IsDiceDrawable).ToList();
```

## 输出要求

- 每个 bug：ID / 严重度 / 位置 / 触发条件 / 证据 / 修复方案 / 回归风险。
- 不要列“可能”“建议观察”；只列能指出具体代码路径的问题。
- 如果没有 P0，明确说没有；不要为了凑数编造。
- 最后给一个“只修 3 个”的清单。
