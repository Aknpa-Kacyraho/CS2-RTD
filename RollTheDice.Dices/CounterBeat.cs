using System;
using System.Collections.Generic;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;
using Microsoft.Extensions.Localization;
using RollTheDice.Enums;
using RollTheDice.Utils;

namespace RollTheDice.Dices;

/// <summary>
/// 反击窗口：受到有效敌方枪械伤害后 0.5s 内按 E，获得 0.6s 的 40% 减伤。
/// 减伤走 DamageReductionManager，由主插件统一伤害入口应用；本类不直接改
/// info.Damage，避免绕开统一叠加/无敌/致命保护顺序。
/// </summary>
public class CounterBeat : DiceBlueprint
{
	private sealed class BeatState
	{
		public float WindowUntil;
		public float CooldownUntil;
	}

	private readonly Dictionary<ulong, BeatState> _states = new Dictionary<ulong, BeatState>();

	public override string ClassName => "CounterBeat";

	public override List<string> Listeners => new List<string> { "OnPlayerTakeDamagePre", "OnPlayerButtonsChanged" };

	public CounterBeat(PluginConfig globalConfig, MapConfig config, IStringLocalizer localizer)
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
			_states[player.SteamID] = new BeatState();
		}
	}

	public override void Remove(CCSPlayerController player, DiceRemoveReason reason = DiceRemoveReason.GameLogic)
	{
		if (player != null)
		{
			ulong steamId = player.SteamID;
			_states.Remove(steamId);
			DamageReductionManager.UnregisterBySteamId(steamId, "CounterBeat");
		}
		base.Remove(player, reason);
	}

	public override void Reset()
	{
		// 以 _states 为准注销：_players 可能已被清空，但 DamageReductionManager
		// 的 CounterBeat entry 仍按 SteamID 存在；只遍历 _players 会留下永久减伤。
		foreach (ulong steamId in _states.Keys)
		{
			DamageReductionManager.UnregisterBySteamId(steamId, "CounterBeat");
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
		_states.Remove(steamId);
		DamageReductionManager.UnregisterBySteamId(steamId, "CounterBeat");
	}

	public HookResult OnPlayerTakeDamagePre(CBaseEntity entity, CTakeDamageInfo info)
	{
		if (info == null || info.Damage <= 0f || _players.Count == 0)
		{
			return HookResult.Continue;
		}
		CCSPlayerController? victim = PlayerResolver.FromEntity(entity);
		if (victim == null || !HasPlayer(victim.SteamID) || Invulnerability.IsInvulnerable(victim))
		{
			return HookResult.Continue;
		}
		CCSPlayerController? attacker = PlayerResolver.FromEntity(info.Attacker?.Value);
		if (attacker == null || !attacker.IsValid || attacker.IsBot || attacker.IsHLTV)
		{
			return HookResult.Continue;
		}
		if (attacker.SteamID == victim.SteamID || ((CBaseEntity)attacker).TeamNum == ((CBaseEntity)victim).TeamNum)
		{
			return HookResult.Continue;
		}
		if (IsGrenadeOrFire(info))
		{
			return HookResult.Continue;
		}

		float now = Server.CurrentTime;
		if (!_states.TryGetValue(victim.SteamID, out BeatState? state))
		{
			state = new BeatState();
			_states[victim.SteamID] = state;
		}
		// 冷却中受击不重新开窗；窗口超时只失效本次机会，不进冷却。
		if (now < state.CooldownUntil)
		{
			return HookResult.Continue;
		}
		state.WindowUntil = now + Math.Max(0.05f, _config.Dices.CounterBeat.WindowSeconds);
		return HookResult.Continue;
	}

	public void OnPlayerButtonsChanged(CCSPlayerController player, PlayerButtons pressed, PlayerButtons released)
	{
		if (player == null || !player.IsValid || (pressed & PlayerButtons.Use) == 0)
		{
			return;
		}
		if (!HasPlayer(player.SteamID) || !_states.TryGetValue(player.SteamID, out BeatState? state))
		{
			return;
		}
		float now = Server.CurrentTime;
		// 窗口外按 E：不触发、不消耗冷却；冷却是“成功使用”的代价，不是“出现机会”的代价。
		if (now >= state.WindowUntil || now < state.CooldownUntil)
		{
			return;
		}

		float reduction = Math.Clamp(_config.Dices.CounterBeat.Reduction, 0f, 0.99f);
		float active = Math.Max(0.05f, _config.Dices.CounterBeat.ActiveSeconds);
		DamageReductionManager.Register(player, "CounterBeat", reduction, cap: reduction, durationSeconds: active);
		state.WindowUntil = 0f;
		state.CooldownUntil = now + Math.Max(0.1f, _config.Dices.CounterBeat.CooldownSeconds);
		NotifyStatus(player, ClassName, new Dictionary<string, string>
		{
			{ "seconds", active.ToString("0.0") }
		});
	}

	private static bool IsGrenadeOrFire(CTakeDamageInfo info)
	{
		CBaseEntity? inflictor = info.Inflictor?.Value;
		if (inflictor == null || !((CEntityInstance)inflictor).IsValid)
		{
			return false;
		}
		string name = inflictor.DesignerName ?? string.Empty;
		return name.Contains("grenade", StringComparison.OrdinalIgnoreCase)
			|| name.Contains("molotov", StringComparison.OrdinalIgnoreCase)
			|| name.Contains("inferno", StringComparison.OrdinalIgnoreCase);
	}
}
