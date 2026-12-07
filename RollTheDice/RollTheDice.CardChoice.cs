using System;
using System.Collections.Generic;
using System.Linq;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Commands;
using CounterStrikeSharp.API.Modules.Extensions;
using CounterStrikeSharp.API.Modules.Menu;
using CounterStrikeSharp.API.Modules.Timers;
using RollTheDice.Configs;
using RollTheDice.Dices;

namespace RollTheDice;

/// <summary>
/// 每回合开始的三选一卡片模式：为每个活着的真人玩家生成一组不重复候选，
/// 用 CSS 内置 CenterHtmlMenu 展示（数字键选择），超时随机选一张。
/// 状态以 SteamID 为键，避免 controller 句柄复用导致的串号。
///
/// 抽取规则：先按 tier_weights 决定稀有度，再在同档里生成候选；这样最终
/// 获得概率仍然是 70/20/6/2/2，不会因为"三选一"而整体偏向高稀有度。
/// 已持有的 dice 优先排除；同档不足时用同档已持有补位（菜单里标注）。
/// </summary>
public partial class RollTheDice
{
	private sealed class PendingCardChoice
	{
		public required ulong SteamId { get; init; }
		public required int RoundSerial { get; init; }
		public List<DiceBlueprint> Candidates { get; set; } = new List<DiceBlueprint>();
		public HashSet<string> OfferedClasses { get; } = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		public double ExpiresAt { get; set; }
		public Timer? Timeout { get; set; }
		public bool Resolved { get; set; }
		public int RerollsLeft { get; set; }
	}

	private sealed class CardPityState
	{
		public int EpicMisses;
		public int LegendaryMisses;
	}

	private readonly Dictionary<ulong, PendingCardChoice> _cardChoices = new Dictionary<ulong, PendingCardChoice>();
	private readonly Dictionary<ulong, CardPityState> _cardPity = new Dictionary<ulong, CardPityState>();
	private int _roundSerial;

	private CardChoiceConfig CardConfig
	{
		get
		{
			Config.CardChoice ??= new CardChoiceConfig();
			return Config.CardChoice;
		}
	}

	/// <summary>卡片模式是否生效（配置、插件和当前地图都启用）。</summary>
	private bool CardChoiceEnabled =>
		Config?.CardChoice?.Enabled == true &&
		Config.Enabled &&
		_currentMapConfig?.Enabled != false;

	private void NormalizeCardChoiceConfig()
	{
		Config.CardChoice ??= new CardChoiceConfig();
		Config.CardChoice.CandidateCount = Math.Clamp(Config.CardChoice.CandidateCount, 2, 9);
		Config.CardChoice.ChoiceSeconds = Math.Clamp(Config.CardChoice.ChoiceSeconds, 3, 120);
		Config.CardChoice.RerollPerRound = Math.Clamp(Config.CardChoice.RerollPerRound, 0, 5);
		Config.CardChoice.PityEpic = Math.Clamp(Config.CardChoice.PityEpic, 0, 1000);
		Config.CardChoice.PityLegendary = Math.Clamp(Config.CardChoice.PityLegendary, 0, 1000);
		string uiMode = (Config.CardChoice.UiMode ?? "center_html").Trim().ToLowerInvariant();
		Config.CardChoice.UiMode = uiMode == "panorama" ? "panorama" : "center_html";
		if (Config.CardChoice.UiMode == "panorama")
		{
			// 可点击布局固定 3 行；候选多于 3 个时第 4+ 张无法点击。
			Config.CardChoice.CandidateCount = 3;
		}
		if (string.IsNullOrWhiteSpace(Config.CardChoice.PanoramaLayout))
		{
			Config.CardChoice.PanoramaLayout = "panorama/layout/custom_game/rtd_cards.vxml";
		}
	}

	/// <summary>回合开始入口：清掉上一回合残留，然后延迟一秒弹卡（等玩家重生）。</summary>
	private void StartCardChoiceForRound()
	{
		_roundSerial++;
		ClearCardChoices(closeMenus: true);
		if (!CardChoiceEnabled || !CardConfig.AutoOpen)
		{
			return;
		}
		AddTimer(1.0f, () =>
		{
			if (!_isDuringRound || !CardChoiceEnabled)
			{
				return;
			}
			foreach (CCSPlayerController player in Utilities.GetPlayers())
			{
				if (!IsCardChoiceEligible(player))
				{
					continue;
				}
				PlayerConfig config = GetOrCreatePlayerConfig(player);
				// 回合 MVP 的额外 dice 先随机发放；三选一玩家仍然保留第二次选择。
				if (_mvpBonusThisRound.Contains(player.SteamID))
				{
					RollRandomFromCardPool(player);
				}
				// 已验证的玩家每回合三选一；未验证的只尝试一次，避免没装 UI 的玩家每回合
				// 都对着空白等 15 秒。明确关闭的玩家直接随机。
				if (config.CardHudEnabled && (config.CardHudVerified || !config.CardHudAttempted))
				{
					OpenCardChoice(player);
				}
				else
				{
					int rolls = GetMaxDiceCount(player) - GetDiceRollCount(player);
					for (int i = 0; i < rolls; i++)
					{
						RollRandomFromCardPool(player);
					}
				}
			}
		}, TimerFlags.STOP_ON_MAPCHANGE);
	}

	/// <summary>
	/// 自动弹卡条件：服务器允许自动弹、玩家开启、且已验证或尚未尝试。
	/// 点击过卡片是"客户端已加载 UI addon"的唯一可靠证据。
	/// </summary>
	private bool ShouldAutoOpenCardChoice(CCSPlayerController player)
	{
		if (!CardConfig.AutoOpen)
		{
			return false;
		}
		PlayerConfig config = GetOrCreatePlayerConfig(player);
		return config.CardHudEnabled && (config.CardHudVerified || !config.CardHudAttempted);
	}

	private PlayerConfig GetOrCreatePlayerConfig(CCSPlayerController player)
	{
		if (!_playerConfigs.TryGetValue(player.SteamID, out PlayerConfig? config))
		{
			config = new PlayerConfig();
			_playerConfigs[player.SteamID] = config;
		}
		return config;
	}

	/// <summary>没有 UI 的玩家：复用同一套档位/候选生成器，由服务端随机选一个。</summary>
	private void RollRandomFromCardPool(CCSPlayerController player)
	{
		if (player == null || !player.IsValid || GetDiceRollCount(player) >= GetMaxDiceCount(player))
		{
			return;
		}
		HashSet<string> exclude = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		string? tier = CardConfig.SameTierCandidates ? DrawCardTier(player.SteamID, exclude) : null;
		List<DiceBlueprint> candidates = BuildCardCandidates(player, tier, 3, exclude);
		if (candidates.Count == 0)
		{
			return;
		}
		DiceBlueprint dice = candidates[_random.Next(candidates.Count)];
		var (className, _) = RollTheDiceForPlayer(player, dice.ClassName);
		if (string.IsNullOrEmpty(className))
		{
			return;
		}
		IncrementDiceRollCount(player);
		PlayDiceSoundForPlayer(player, className);
		player.PrintToChat($" {((BasePlugin)this).Localizer["command.prefix"].Value}{((BasePlugin)this).Localizer["card_choice.random_fallback"].Value.Replace("{name}", DiceUi.DiceName(dice, ((BasePlugin)this).Localizer))}");
	}

	/// <summary>点击卡片 = 客户端确实加载了 UI；之后默认三选一。</summary>
	private void MarkCardHudVerified(CCSPlayerController player)
	{
		PlayerConfig config = GetOrCreatePlayerConfig(player);
		if (config.CardHudVerified)
		{
			return;
		}
		config.CardHudVerified = true;
		config.CardHudAttempted = true;
		config.CardHudEnabled = true;
		UpdatePlayerConfig();
		PluginConfigExtensions.Update<PluginConfig>(Config);
		player.PrintToChat($" {((BasePlugin)this).Localizer["command.prefix"].Value}{((BasePlugin)this).Localizer["card_choice.verified"].Value}");
	}

	private bool IsCardChoiceEligible(CCSPlayerController? player)
	{
		if (player == null || !player.IsValid || player.IsBot || player.IsHLTV)
		{
			return false;
		}
		CCSPlayerPawn? pawn = player.PlayerPawn?.Value;
		if (pawn == null || !pawn.IsValid || pawn.LifeState != 0)
		{
			return false;
		}
		return GetDiceRollCount(player) < GetMaxDiceCount(player);
	}

	/// <summary>打开（或重开）某玩家的选择面板；已有候选时复用，不重新抽卡。</summary>
	/// <returns>本次是否成功生成了新的重抽候选。</returns>
	private bool OpenCardChoice(CCSPlayerController player, bool reroll = false)
	{
		if (!IsCardChoiceEligible(player))
		{
			return false;
		}
		ulong steamId = player.SteamID;
		if (_cardChoices.TryGetValue(steamId, out PendingCardChoice? state) && state.Resolved)
		{
			_cardChoices.Remove(steamId);
			state = null;
		}

		bool created = state == null;
		if (created)
		{
			state = new PendingCardChoice
			{
				SteamId = steamId,
				RoundSerial = _roundSerial,
				RerollsLeft = Math.Max(0, CardConfig.RerollPerRound)
			};
			_cardChoices[steamId] = state;
		}

		if (state == null)
		{
			return false;
		}

		PlayerConfig config = GetOrCreatePlayerConfig(player);
		bool firstProbe = !config.CardHudVerified && !config.CardHudAttempted;
		if (firstProbe)
		{
			// 只尝试一次：没有 UI 的玩家不会每回合都被空白卡住。
			config.CardHudAttempted = true;
			UpdatePlayerConfig();
			PluginConfigExtensions.Update<PluginConfig>(Config);
		}
		int choiceSeconds = config.CardHudVerified
			? CardConfig.ChoiceSeconds
			: Math.Min(CardConfig.ChoiceSeconds, 8);
		if (firstProbe && created)
		{
			player.PrintToChat($" {((BasePlugin)this).Localizer["command.prefix"].Value}{((BasePlugin)this).Localizer["card_choice.capability_probe"].Value.Replace("{seconds}", choiceSeconds.ToString())}");
		}

		bool rerolled = false;
		bool shouldDraw = created || (reroll && state.RerollsLeft > 0);
		if (shouldDraw)
		{
			bool rerolling = reroll && !created;
			HashSet<string> exclude = new HashSet<string>(state.OfferedClasses, StringComparer.OrdinalIgnoreCase);
			string? tier = CardConfig.SameTierCandidates ? DrawCardTier(steamId, exclude) : null;
			List<DiceBlueprint> candidates = BuildCardCandidates(player, tier, CardConfig.CandidateCount, exclude);
			if (candidates.Count == 0)
			{
				// 同档全部被排除时退回全池，绝不出现空面板。
				candidates = BuildFallbackCandidates(player, CardConfig.CandidateCount, exclude);
			}
			if (candidates.Count == 0)
			{
				if (!rerolling)
				{
					_cardChoices.Remove(steamId);
					player.PrintToChat($" {((BasePlugin)this).Localizer["command.prefix"].Value}{((BasePlugin)this).Localizer["card_choice.no_candidates"].Value}");
					return false;
				}
				// 重抽没有新候选：保留原候选，不扣重抽次数，明确告诉玩家。
				player.PrintToChat($" {((BasePlugin)this).Localizer["command.prefix"].Value}{((BasePlugin)this).Localizer["card_choice.no_new_candidates"].Value}");
			}
			else
			{
				state.Candidates = candidates;
				foreach (DiceBlueprint dice in candidates)
				{
					state.OfferedClasses.Add(dice.ClassName);
				}
				if (rerolling)
				{
					state.RerollsLeft--;
					rerolled = true;
				}
				state.ExpiresAt = Server.CurrentTime + choiceSeconds;
				state.Timeout?.Kill();
				state.Timeout = AddTimer(choiceSeconds, () => ResolveCardChoice(steamId, -1, timedOut: true), TimerFlags.STOP_ON_MAPCHANGE);
			}
		}

		int remaining = Math.Max(1, (int)Math.Ceiling(state.ExpiresAt - Server.CurrentTime));
		if (string.Equals(CardConfig.UiMode, "panorama", StringComparison.OrdinalIgnoreCase))
		{
			if (ShowCardHud(player, state, remaining))
			{
				return rerolled;
			}
			// panorama 是正式模式：客户端没有布局时直接随机，不回退数字键菜单。
			state.Resolved = true;
			state.Timeout?.Kill();
			state.Timeout = null;
			_cardChoices.Remove(steamId);
			RollRandomFromCardPool(player);
			return rerolled;
		}
		MenuManager.CloseActiveMenu(player);
		string title = ((BasePlugin)this).Localizer["card_choice.title"].Value
			.Replace("{seconds}", remaining.ToString());
		CenterHtmlMenu menu = new CenterHtmlMenu(title);
		menu.ExitButton = false;
		menu.PostSelectAction = PostSelectAction.Close;
		HashSet<string> held = new HashSet<string>(
			GetDiceOf(player).Select(dice => dice.ClassName),
			StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < state.Candidates.Count; i++)
		{
			DiceBlueprint dice = state.Candidates[i];
			int index = i;
			string name = DiceUi.HtmlEncode(DiceUi.DiceName(dice, ((BasePlugin)this).Localizer));
			string tier = DiceUi.TierLabel(GetDiceTier(dice));
			string heldMark = held.Contains(dice.ClassName) ? " [已持有]" : "";
			// 只显示名字 + 稀有度：CenterHtml 的选项有长度限制，长描述会被截断。
			// 完整描述走 !rtd card info <编号>，避免"字多显示不全"。
			string label = $"{name} [{tier}]{heldMark}";
			menu.AddMenuOption(label, (p, option) => ResolveCardChoice(steamId, index, timedOut: false));
		}
		MenuManager.OpenCenterHtmlMenu(this, player, menu);
		return rerolled;
	}

	/// <summary>从可抽池按现有稀有度权重抽一个档位；保底开启时强制高稀有度档。</summary>
	private string? DrawCardTier(ulong steamId, HashSet<string> exclude)
	{
		CardPityState pity = GetPity(steamId);
		if (CardConfig.PityLegendary > 0 && pity.LegendaryMisses >= CardConfig.PityLegendary)
		{
			string? forced = DrawTierFrom(new[] { "legendary", "combo" }, exclude);
			if (forced != null)
			{
				return forced;
			}
		}
		if (CardConfig.PityEpic > 0 && pity.EpicMisses >= CardConfig.PityEpic)
		{
			string? forced = DrawTierFrom(new[] { "epic", "legendary", "combo" }, exclude);
			if (forced != null)
			{
				return forced;
			}
		}
		return DrawWeightedTier(steamId, exclude);
	}

	private string? DrawWeightedTier(ulong steamId, HashSet<string> exclude)
	{
		RarityConfig? rarity = CurrentRarity;
		if (rarity?.TierWeights == null || rarity.TierWeights.Count == 0)
		{
			return null;
		}
		CardPityState pity = GetPity(steamId);
		List<(string Tier, float Weight)> tiers = new List<(string, float)>();
		float total = 0f;
		foreach (KeyValuePair<string, float> entry in rarity.TierWeights)
		{
			if (entry.Value <= 0f || !HasTierCandidate(entry.Key, exclude))
			{
				continue;
			}
			float weight = entry.Value;
			// 软保底：只加权重，不直接改档；硬保底仍在 DrawCardTier 里兜底。
			if (entry.Key == "epic" && CardConfig.SoftPityEpicStart > 0)
			{
				int miss = Math.Max(0, pity.EpicMisses - CardConfig.SoftPityEpicStart + 1);
				weight += Math.Max(0f, CardConfig.SoftPityEpicStep) * miss;
			}
			else if (entry.Key == "legendary" && CardConfig.SoftPityLegendaryStart > 0)
			{
				int miss = Math.Max(0, pity.LegendaryMisses - CardConfig.SoftPityLegendaryStart + 1);
				weight += Math.Max(0f, CardConfig.SoftPityLegendaryStep) * miss;
			}
			tiers.Add((entry.Key, weight));
			total += weight;
		}
		if (tiers.Count == 0 || total <= 0f)
		{
			return null;
		}
		float roll = (float)_random.NextDouble() * total;
		float accumulated = 0f;
		foreach (var (tier, weight) in tiers)
		{
			accumulated += weight;
			if (roll < accumulated)
			{
				return tier;
			}
		}
		return tiers[tiers.Count - 1].Tier;
	}

	private string? DrawTierFrom(IReadOnlyList<string> allowed, HashSet<string> exclude)
	{
		RarityConfig? rarity = CurrentRarity;
		if (rarity?.TierWeights == null || rarity.TierWeights.Count == 0)
		{
			return null;
		}
		List<(string Tier, float Weight)> tiers = new List<(string, float)>();
		float total = 0f;
		foreach (string tier in allowed)
		{
			if (!rarity.TierWeights.TryGetValue(tier, out float weight) || weight <= 0f || !HasTierCandidate(tier, exclude))
			{
				continue;
			}
			tiers.Add((tier, weight));
			total += weight;
		}
		if (tiers.Count == 0 || total <= 0f)
		{
			return null;
		}
		float roll = (float)_random.NextDouble() * total;
		float accumulated = 0f;
		foreach (var (tier, weight) in tiers)
		{
			accumulated += weight;
			if (roll < accumulated)
			{
				return tier;
			}
		}
		return tiers[tiers.Count - 1].Tier;
	}

	private bool HasTierCandidate(string tier, HashSet<string> exclude)
	{
		foreach (DiceBlueprint dice in GetDrawablePool())
		{
			if (!exclude.Contains(dice.ClassName) &&
				string.Equals(GetDiceTier(dice), tier, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}
		return false;
	}

	/// <summary>同档生成不重复候选；已持有的 dice 优先排除，不足时用同档已持有补位。</summary>
	private List<DiceBlueprint> BuildCardCandidates(
		CCSPlayerController player,
		string? tier,
		int count,
		HashSet<string> exclude)
	{
		count = Math.Clamp(count, 1, 9);
		IEnumerable<DiceBlueprint> pool = GetDrawablePool()
			.Where(dice => !exclude.Contains(dice.ClassName));
		if (!string.IsNullOrEmpty(tier))
		{
			pool = pool.Where(dice => string.Equals(GetDiceTier(dice), tier, StringComparison.OrdinalIgnoreCase));
		}
		List<DiceBlueprint> list = pool.ToList();
		if (list.Count == 0)
		{
			return new List<DiceBlueprint>();
		}

		HashSet<string> held = new HashSet<string>(
			GetDiceOf(player).Select(dice => dice.ClassName),
			StringComparer.OrdinalIgnoreCase);
		IEnumerable<DiceBlueprint> ordered = CardConfig.ExcludeHeld
			? Shuffle(list.Where(dice => !held.Contains(dice.ClassName)))
			: Shuffle(list);
		List<DiceBlueprint> fresh = ordered.Take(count).ToList();
		if (CardConfig.ExcludeHeld && fresh.Count < count)
		{
			List<DiceBlueprint> repeats = Shuffle(list.Where(dice =>
					held.Contains(dice.ClassName) &&
					!fresh.Any(selected => string.Equals(selected.ClassName, dice.ClassName, StringComparison.OrdinalIgnoreCase))))
				.Take(count - fresh.Count)
				.ToList();
			fresh.AddRange(repeats);
		}
		return fresh;
	}

	/// <summary>同档没有可用候选时的全池兜底。</summary>
	private List<DiceBlueprint> BuildFallbackCandidates(CCSPlayerController player, int count, HashSet<string> exclude)
	{
		count = Math.Clamp(count, 1, 9);
		List<DiceBlueprint> pool = GetDrawablePool()
			.Where(dice => !exclude.Contains(dice.ClassName))
			.ToList();
		if (pool.Count == 0)
		{
			return new List<DiceBlueprint>();
		}
		HashSet<string> held = new HashSet<string>(
			GetDiceOf(player).Select(dice => dice.ClassName),
			StringComparer.OrdinalIgnoreCase);
		IEnumerable<DiceBlueprint> ordered = CardConfig.ExcludeHeld
			? Shuffle(pool.Where(dice => !held.Contains(dice.ClassName)))
			: Shuffle(pool);
		List<DiceBlueprint> fresh = ordered.Take(count).ToList();
		if (CardConfig.ExcludeHeld && fresh.Count < count)
		{
			fresh.AddRange(Shuffle(pool.Where(dice =>
					held.Contains(dice.ClassName) &&
					!fresh.Any(selected => string.Equals(selected.ClassName, dice.ClassName, StringComparison.OrdinalIgnoreCase))))
				.Take(count - fresh.Count));
		}
		return fresh;
	}

	private IEnumerable<DiceBlueprint> Shuffle(IEnumerable<DiceBlueprint> source)
	{
		List<DiceBlueprint> list = source.ToList();
		for (int i = list.Count - 1; i > 0; i--)
		{
			int j = _random.Next(i + 1);
			(list[i], list[j]) = (list[j], list[i]);
		}
		return list;
	}

	private CardPityState GetPity(ulong steamId)
	{
		if (!_cardPity.TryGetValue(steamId, out CardPityState? state))
		{
			state = new CardPityState();
			_cardPity[steamId] = state;
		}
		return state;
	}

	/// <summary>按实际获得的 dice 更新保底计数；展示或重抽不计数。</summary>
	private void UpdateCardPity(ulong steamId, string tier)
	{
		CardPityState pity = GetPity(steamId);
		if (string.Equals(tier, "legendary", StringComparison.OrdinalIgnoreCase) ||
			string.Equals(tier, "combo", StringComparison.OrdinalIgnoreCase))
		{
			pity.LegendaryMisses = 0;
			pity.EpicMisses = 0;
			return;
		}
		if (string.Equals(tier, "epic", StringComparison.OrdinalIgnoreCase))
		{
			pity.EpicMisses = 0;
			pity.LegendaryMisses++;
			return;
		}
		pity.EpicMisses++;
		pity.LegendaryMisses++;
	}

	/// <summary>结算一次选择：index &lt; 0 表示超时随机。</summary>
	private void ResolveCardChoice(ulong steamId, int index, bool timedOut)
	{
		if (!_cardChoices.TryGetValue(steamId, out PendingCardChoice? state) || state.Resolved)
		{
			return;
		}
		state.Resolved = true;
		_cardChoices.Remove(steamId);
		state.Timeout?.Kill();
		state.Timeout = null;

		CCSPlayerController? player = Utilities.GetPlayerFromSteamId(steamId);
		if (player != null && player.IsValid)
		{
			_cardHud?.Hide(player);
			MenuManager.CloseActiveMenu(player);
		}
		if (!_isDuringRound || state.RoundSerial != _roundSerial || !CardChoiceEnabled)
		{
			return;
		}
		if (player == null || !player.IsValid || GetDiceRollCount(player) >= GetMaxDiceCount(player))
		{
			return;
		}
		if (state.Candidates.Count == 0)
		{
			return;
		}

		int pick = index >= 0 && index < state.Candidates.Count ? index : _random.Next(state.Candidates.Count);
		DiceBlueprint dice = state.Candidates[pick];
		var (className, _) = RollTheDiceForPlayer(player, dice.ClassName);
		if (string.IsNullOrEmpty(className))
		{
			return;
		}
		IncrementDiceRollCount(player);
		PlayDiceSoundForPlayer(player, className);
		UpdateCardPity(steamId, GetDiceTier(dice));
		if (timedOut)
		{
			player.PrintToChat($" {((BasePlugin)this).Localizer["command.prefix"].Value}{((BasePlugin)this).Localizer["card_choice.timeout"].Value.Replace("{name}", DiceUi.DiceName(dice, ((BasePlugin)this).Localizer))}");
		}
	}

	/// <summary>死亡 / 断线：取消待选并关闭菜单，不补选。</summary>
	private void CancelCardChoice(ulong steamId)
	{
		if (steamId == 0UL || !_cardChoices.TryGetValue(steamId, out PendingCardChoice? state))
		{
			return;
		}
		state.Resolved = true;
		state.Timeout?.Kill();
		state.Timeout = null;
		_cardChoices.Remove(steamId);
		CCSPlayerController? player = Utilities.GetPlayerFromSteamId(steamId);
		if (player != null && player.IsValid)
		{
			_cardHud?.Hide(player);
			MenuManager.CloseActiveMenu(player);
		}
	}

	private void ClearCardChoices(bool closeMenus)
	{
		foreach (PendingCardChoice state in _cardChoices.Values)
		{
			state.Resolved = true;
			state.Timeout?.Kill();
			state.Timeout = null;
			if (!closeMenus)
			{
				continue;
			}
			CCSPlayerController? player = Utilities.GetPlayerFromSteamId(state.SteamId);
			if (player != null && player.IsValid)
			{
				_cardHud?.Hide(player);
				MenuManager.CloseActiveMenu(player);
			}
		}
		_cardChoices.Clear();
	}

	/// <summary>卡片模式下 !rtd 的行为：不随机抽骰，重开或重抽本回合的选择面板。</summary>
	private void HandleCardChoiceCommand(CCSPlayerController player, CommandInfo command)
	{
		if (!_isDuringRound)
		{
			command.ReplyToCommand((string?)((BasePlugin)this).Localizer["command.rollthedice.noactiveround"]);
			return;
		}
		if (GetDiceRollCount(player) >= GetMaxDiceCount(player))
		{
			string text = ((BasePlugin)this).Localizer["command.rollthedice.alreadyrolled"].Value.Replace("{dice}", GetLastDiceDescription(player));
			command.ReplyToCommand(text);
			return;
		}
		if (CardConfig.ReopenWithCommand && IsCardChoiceEligible(player))
		{
			bool canReroll = _cardChoices.TryGetValue(player.SteamID, out PendingCardChoice? pending) &&
				!pending.Resolved &&
				pending.RerollsLeft > 0;
			bool rerolled = OpenCardChoice(player, reroll: canReroll);
			if (!canReroll)
			{
				command.ReplyToCommand((string?)((BasePlugin)this).Localizer["card_choice.reopen"]);
			}
			else if (rerolled)
			{
				command.ReplyToCommand((string?)((BasePlugin)this).Localizer["card_choice.reroll"]);
			}
			// 重抽失败时 OpenCardChoice 已经提示 no_new_candidates，不重复回复。
			return;
		}
		command.ReplyToCommand((string?)((BasePlugin)this).Localizer["card_choice.closed"]);
	}

	/// <summary>显示某个候选的完整描述；CenterHtml 选项只放名字+稀有度。</summary>
	private void PrintCardChoiceDetail(CCSPlayerController player, string indexText)
	{
		if (!_cardChoices.TryGetValue(player.SteamID, out PendingCardChoice? state) ||
			state.Resolved || state.Candidates.Count == 0)
		{
			player.PrintToChat(((BasePlugin)this).Localizer["card_choice.info.none"].Value);
			return;
		}
		if (!int.TryParse(indexText, out int index) || index < 1 || index > state.Candidates.Count)
		{
			player.PrintToChat(((BasePlugin)this).Localizer["card_choice.info.invalid"].Value
				.Replace("{count}", state.Candidates.Count.ToString()));
			return;
		}
		DiceBlueprint dice = state.Candidates[index - 1];
		string name = DiceUi.DiceName(dice, ((BasePlugin)this).Localizer);
		string tier = DiceUi.TierLabel(GetDiceTier(dice));
		string desc = DiceUi.DiceDescription(dice, ((BasePlugin)this).Localizer);
		player.PrintToChat(((BasePlugin)this).Localizer["card_choice.info.title"].Value
			.Replace("{index}", index.ToString())
			.Replace("{name}", name)
			.Replace("{tier}", tier));
		player.PrintToChat(((BasePlugin)this).Localizer["card_choice.info.desc"].Value
			.Replace("{desc}", desc));
	}

	/// <summary>选中/随机获得 dice 后立即显示名字和效果，玩家不需要再输入 !rtd status。</summary>
	private void ShowDiceEffect(CCSPlayerController player, DiceBlueprint dice)
	{
		if (player == null || !player.IsValid || dice == null)
		{
			return;
		}
		string name = DiceUi.DiceName(dice, ((BasePlugin)this).Localizer);
		string desc = DiceUi.DiceDescription(dice, ((BasePlugin)this).Localizer);
		player.PrintToChat($" {((BasePlugin)this).Localizer["command.prefix"].Value}{((BasePlugin)this).Localizer["card_choice.picked"].Value.Replace("{name}", name)}");
		if (!string.IsNullOrWhiteSpace(desc))
		{
			player.PrintToChat($" {desc}");
		}
	}
}
