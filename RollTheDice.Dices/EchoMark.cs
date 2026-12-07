using System;
using System.Collections.Generic;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Timers;
using CounterStrikeSharp.API.Modules.Utils;
using Microsoft.Extensions.Localization;
using RollTheDice.Enums;
using RollTheDice.Utils;

namespace RollTheDice.Dices;

/// <summary>
/// 残响标记：对敌人造成伤害后短窗口内按 E 标记目标，记录目标随后受到的伤害，
/// 标记结束时向持有者反馈总量。只做情报，不追加伤害。
/// </summary>
public class EchoMark : DiceBlueprint
{
	private sealed class MarkState
	{
		public ulong LastVictimId;
		public float LastHitAt;
		public ulong MarkedVictimId;
		public float MarkUntil;
		public float CooldownUntil;
		public float AccumulatedDamage;
		public int MarkVersion;
		public Timer? FeedbackTimer;
	}

	private readonly Dictionary<ulong, MarkState> _states = new Dictionary<ulong, MarkState>();

	public override string ClassName => "EchoMark";

	public override List<string> Listeners => new List<string> { "OnPlayerTakeDamagePre", "OnPlayerButtonsChanged" };

	public EchoMark(PluginConfig globalConfig, MapConfig config, IStringLocalizer localizer)
		: base(globalConfig, config, localizer)
	{
		RollTheDice.LogDebug(_localizer["dice.class.initialize"].Value.Replace("{name}", ClassName) + "\n");
	}

	public override void Add(CCSPlayerController player)
	{
		if (player == null || !player.IsValid || HasPlayer(player.SteamID))
		{
			return;
		}
		base.Add(player);
		if (HasPlayer(player.SteamID))
		{
			_states[player.SteamID] = new MarkState();
		}
	}

	public override void Remove(CCSPlayerController player, DiceRemoveReason reason = DiceRemoveReason.GameLogic)
	{
		if (player != null)
		{
			ulong steamId = player.SteamID;
			CancelMark(steamId);
			_states.Remove(steamId);
		}
		base.Remove(player, reason);
	}

	public override void Reset()
	{
		foreach (MarkState state in _states.Values)
		{
			state.MarkVersion++;
			CancelScopedTimer(state.FeedbackTimer);
			state.FeedbackTimer = null;
		}
		_states.Clear();
		base.Reset();
	}

	public override void Destroy()
	{
		Reset();
	}

	public override void OnHolderRemoved(ulong steamId, DiceRemoveReason reason)
	{
		CancelMark(steamId);
		_states.Remove(steamId);
	}

	public HookResult OnPlayerTakeDamagePre(CBaseEntity entity, CTakeDamageInfo info)
	{
		if (info == null || info.Damage <= 0f || _states.Count == 0)
		{
			return HookResult.Continue;
		}
		CCSPlayerController? victim = PlayerResolver.FromEntity(entity);
		if (victim == null)
		{
			return HookResult.Continue;
		}
		float now = Server.CurrentTime;

		// 记录 holder 最近一次对敌人的有效伤害，作为按 E 标记的目标。
		CCSPlayerController? attacker = PlayerResolver.FromEntity(info.Attacker?.Value);
		if (attacker != null && attacker.IsValid && HasPlayer(attacker.SteamID) &&
			attacker.SteamID != victim.SteamID &&
			((CBaseEntity)attacker).TeamNum != ((CBaseEntity)victim).TeamNum)
		{
			MarkState attackerState = GetState(attacker.SteamID);
			attackerState.LastVictimId = victim.SteamID;
			attackerState.LastHitAt = now;
		}

		// 标记期间累计目标受到的所有伤害（不追加伤害）。
		foreach (MarkState state in _states.Values)
		{
			if (state.MarkedVictimId == victim.SteamID && now < state.MarkUntil)
			{
				state.AccumulatedDamage += info.Damage;
			}
		}
		return HookResult.Continue;
	}

	public void OnPlayerButtonsChanged(CCSPlayerController player, PlayerButtons pressed, PlayerButtons released)
	{
		if (player == null || !player.IsValid || (pressed & PlayerButtons.Use) == 0)
		{
			return;
		}
		if (!HasPlayer(player.SteamID))
		{
			return;
		}
		MarkState state = GetState(player.SteamID);
		float now = Server.CurrentTime;
		if (now < state.CooldownUntil)
		{
			return;
		}
		if (state.LastVictimId == 0UL ||
			now - state.LastHitAt > Math.Max(0.1f, _config.Dices.EchoMark.MarkWindowSeconds))
		{
			return;
		}
		CCSPlayerController? target = Utilities.GetPlayerFromSteamId(state.LastVictimId);
		if (target == null || !target.IsValid || target.IsBot || target.IsHLTV)
		{
			return;
		}
		if (((CBaseEntity)target).TeamNum == ((CBaseEntity)player).TeamNum)
		{
			return;
		}

		float duration = Math.Max(0.5f, _config.Dices.EchoMark.MarkSeconds);
		state.MarkedVictimId = target.SteamID;
		state.MarkUntil = now + duration;
		state.AccumulatedDamage = 0f;
		state.CooldownUntil = now + Math.Max(1f, _config.Dices.EchoMark.CooldownSeconds);
		CancelScopedTimer(state.FeedbackTimer);
		state.FeedbackTimer = null;
		int markVersion = ++state.MarkVersion;
		ulong steamId = player.SteamID;
		state.FeedbackTimer = ScopedTimer(duration, () => FinishMark(steamId, markVersion));
		NotifyStatus(player, ClassName, new Dictionary<string, string>
		{
			{ "name", target.PlayerName },
			{ "seconds", duration.ToString("0.0") }
		});
	}

	private void FinishMark(ulong steamId, int markVersion)
	{
		if (!_states.TryGetValue(steamId, out MarkState? state) ||
			state.MarkVersion != markVersion ||
			state.MarkUntil <= 0f)
		{
			return;
		}
		float total = state.AccumulatedDamage;
		state.MarkedVictimId = 0UL;
		state.MarkUntil = 0f;
		state.AccumulatedDamage = 0f;
		state.FeedbackTimer = null;
		CCSPlayerController? player = Utilities.GetPlayerFromSteamId(steamId);
		if (player == null || !player.IsValid)
		{
			return;
		}
		string text = _localizer["dice_EchoMark_result"].Value.Replace("{damage}", Math.Round(total).ToString("0"));
		player.PrintToCenter(text);
		player.PrintToChat(_localizer["command.prefix"].Value + text);
	}

	private void CancelMark(ulong steamId)
	{
		if (!_states.TryGetValue(steamId, out MarkState? state))
		{
			return;
		}
		state.MarkVersion++;
		CancelScopedTimer(state.FeedbackTimer);
		state.FeedbackTimer = null;
		state.MarkedVictimId = 0UL;
		state.MarkUntil = 0f;
		state.AccumulatedDamage = 0f;
	}

	private MarkState GetState(ulong steamId)
	{
		if (!_states.TryGetValue(steamId, out MarkState? state))
		{
			state = new MarkState();
			_states[steamId] = state;
		}
		return state;
	}
}
