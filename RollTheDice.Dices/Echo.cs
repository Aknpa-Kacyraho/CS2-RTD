using System;
using System.Collections.Generic;
using System.Linq;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using Microsoft.Extensions.Localization;
using RollTheDice.Configs;
using RollTheDice.Enums;
using RollTheDice.Utils;

namespace RollTheDice.Dices;

/// <summary>
/// 回音 Echo：连续命中同一目标叠加共鸣，0.8 秒后追加回响伤害。
/// 第 1 层 20%，每多一层 +10%，最多 4 层 / 50%；切换目标或脱战重置。
/// </summary>
public class Echo : DiceBlueprint
{
	private sealed class EchoState
	{
		public ulong VictimId;
		public int Stacks;
		public float LastHit;
	}

	private readonly Dictionary<ulong, EchoState> _state = new Dictionary<ulong, EchoState>();

	public override string ClassName => "Echo";

	public override List<string> Events => new List<string> { "EventPlayerHurt" };

	public override List<string> Listeners => new List<string> { "OnTick" };

	public Echo(PluginConfig globalConfig, MapConfig config, IStringLocalizer localizer)
		: base(globalConfig, config, localizer)
	{
	}

	public override void Remove(CCSPlayerController player, DiceRemoveReason reason = DiceRemoveReason.GameLogic)
	{
		if (player != null)
		{
			_state.Remove(player.SteamID);
		}
		_players.Remove(player);
	}

	public override void OnHolderRemoved(ulong steamId, DiceRemoveReason reason)
	{
		_state.Remove(steamId);
	}

	public override void Reset()
	{
		_state.Clear();
		_players.Clear();
	}

	public HookResult EventPlayerHurt(EventPlayerHurt @event, GameEventInfo info)
	{
		if (_players.Count == 0)
		{
			return HookResult.Continue;
		}
		CCSPlayerController? attacker = @event.Attacker;
		CCSPlayerController? victim = @event.Userid;
		if (attacker == null || !attacker.IsValid || victim == null || !victim.IsValid)
		{
			return HookResult.Continue;
		}
		if (attacker == victim || !_players.Contains(attacker) || attacker.TeamNum == victim.TeamNum)
		{
			return HookResult.Continue;
		}
		float damage = @event.DmgHealth;
		if (damage <= 0f)
		{
			return HookResult.Continue;
		}
		EchoConfig cfg = _config.Dices.Echo;
		float now = Server.CurrentTime;
		ulong attackerId = attacker.SteamID;
		ulong victimId = victim.SteamID;
		EchoState state;
		if (_state.TryGetValue(attackerId, out EchoState? existing) &&
			existing.VictimId == victimId &&
			now - existing.LastHit <= Math.Max(0.2f, cfg.StackWindow))
		{
			state = existing;
			state.Stacks = Math.Min(Math.Max(1, cfg.MaxStacks), state.Stacks + 1);
		}
		else
		{
			state = new EchoState { VictimId = victimId, Stacks = 1 };
			_state[attackerId] = state;
		}
		state.LastHit = now;
		float fraction = Math.Clamp(cfg.BaseFraction + (state.Stacks - 1) * cfg.StackStep, 0f, 0.5f);
		int echo = (int)MathF.Round(Math.Min(damage * fraction, Math.Max(1f, cfg.MaxDamage)));
		if (echo < 1)
		{
			return HookResult.Continue;
		}
		int stacks = state.Stacks;
		ScopedTimer(Math.Max(0.2f, cfg.DelaySeconds), () => ApplyEcho(victimId, echo), null);
		if (stacks >= Math.Max(1, cfg.MaxStacks))
		{
			attacker.PrintToCenterAlert($"🔊 共鸣满层：回响 {echo} 伤害");
		}
		return HookResult.Continue;
	}

	public void OnTick()
	{
		if (_state.Count == 0)
		{
			return;
		}
		EchoConfig cfg = _config.Dices.Echo;
		float now = Server.CurrentTime;
		foreach (ulong key in _state.Keys.ToList())
		{
			if (now - _state[key].LastHit > Math.Max(1f, cfg.ResetSeconds))
			{
				_state.Remove(key);
			}
		}
	}

	private void ApplyEcho(ulong victimId, int echo)
	{
		CCSPlayerController? victim = Utilities.GetPlayers()
			.FirstOrDefault(p => p != null && p.IsValid && p.SteamID == victimId);
		CCSPlayerPawn? pawn = victim?.PlayerPawn?.Value;
		if (victim == null || !victim.IsValid || pawn == null || !pawn.IsValid || pawn.LifeState != 0)
		{
			return;
		}
		DiceDamage.Apply(pawn, echo);
		if (pawn.Health <= 0)
		{
			try
			{
				((CBasePlayerPawn)pawn).CommitSuicide(false, true);
			}
			catch
			{
				pawn.Health = 0;
				Utilities.SetStateChanged(pawn, "CBaseEntity", "m_iHealth", 0);
			}
		}
	}
}
