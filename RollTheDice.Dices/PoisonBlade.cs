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
/// 淬毒之刃 PoisonBlade：近战命中叠毒（最多 4 层），每层每秒掉血；满层引爆一次。
/// 从"概率中毒"改成"连续命中同一目标"的压制型。
/// </summary>
public class PoisonBlade : DiceBlueprint
{
	private sealed class PoisonState
	{
		public int Stacks;
		public float LastApply;
		public float LastBurst;
		public float NextTick;
	}

	private readonly Dictionary<CCSPlayerController, PoisonState> _poisoned = new Dictionary<CCSPlayerController, PoisonState>();

	public override string ClassName => "PoisonBlade";

	public override List<string> Events => new List<string> { "EventPlayerHurt" };

	public override List<string> Listeners => new List<string> { "OnTick" };

	public PoisonBlade(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
		: base(GlobalConfig, Config, Localizer)
	{
		RollTheDice.LogDebug(_localizer["dice.class.initialize"].Value.Replace("{name}", ClassName) + "\n");
	}

	public override void Add(CCSPlayerController player)
	{
		if (player == null || !player.IsValid || player.PlayerPawn?.Value == null || !player.PlayerPawn.Value.IsValid)
		{
			return;
		}
		_players.Add(player);
		NotifyPlayers(player, ClassName, new Dictionary<string, string>
		{
			{
				"playerName",
				((CBasePlayerController)player).PlayerName
			}
		});
	}

	public override void Remove(CCSPlayerController player, DiceRemoveReason reason = DiceRemoveReason.GameLogic)
	{
		_players.Remove(player);
	}

	public override void OnHolderRemoved(ulong steamId, DiceRemoveReason reason)
	{
		// 毒层挂在目标上，不按持有者清理；这里只清理目标已失效的状态。
		PruneInvalidTargets();
	}

	public override void Reset()
	{
		_poisoned.Clear();
		_players.Clear();
	}

	public HookResult EventPlayerHurt(EventPlayerHurt @event, GameEventInfo info)
	{
		CCSPlayerController? attacker = @event.Attacker;
		CCSPlayerController? victim = @event.Userid;
		if (attacker == null || !attacker.IsValid || victim == null || !victim.IsValid ||
			attacker == victim || !_players.Contains(attacker))
		{
			return HookResult.Continue;
		}
		if (attacker.TeamNum == victim.TeamNum)
		{
			return HookResult.Continue;
		}
		string? weapon = @event.Weapon;
		if (string.IsNullOrEmpty(weapon) || !IsMelee(weapon))
		{
			return HookResult.Continue;
		}
		PoisonBladeConfig cfg = _config.Dices.PoisonBlade;
		float now = Server.CurrentTime;
		if (!_poisoned.TryGetValue(victim, out PoisonState? state))
		{
			state = new PoisonState { NextTick = now + cfg.TickInterval };
			_poisoned[victim] = state;
		}
		state.Stacks = Math.Min(Math.Max(1, cfg.MaxStacks), state.Stacks + 1);
		state.LastApply = now;
		if (state.Stacks >= Math.Max(1, cfg.MaxStacks) && now - state.LastBurst >= Math.Max(0.5f, cfg.BurstCooldown))
		{
			state.Stacks = 0;
			state.LastBurst = now;
			ApplyPoisonDamage(victim, cfg.BurstDamage);
			attacker.PrintToCenterAlert($"☠ 剧毒引爆：{cfg.BurstDamage} 伤害");
		}
		else
		{
			victim.PrintToCenterAlert($"☠ 中毒 {state.Stacks}/{cfg.MaxStacks}");
		}
		return HookResult.Continue;
	}

	public void OnTick()
	{
		if (_poisoned.Count == 0)
		{
			return;
		}
		PoisonBladeConfig cfg = _config.Dices.PoisonBlade;
		float now = Server.CurrentTime;
		foreach (var (victim, state) in _poisoned.ToList())
		{
			CCSPlayerPawn? pawn = victim?.PlayerPawn?.Value;
			if (victim == null || !victim.IsValid || pawn == null || !pawn.IsValid || pawn.LifeState != 0)
			{
				_poisoned.Remove(victim);
				continue;
			}
			if (now - state.LastApply > Math.Max(1f, cfg.CombatTimeout))
			{
				_poisoned.Remove(victim);
				continue;
			}
			if (state.Stacks <= 0 || now < state.NextTick)
			{
				continue;
			}
			state.NextTick = now + Math.Max(0.2f, cfg.TickInterval);
			ApplyPoisonDamage(victim, state.Stacks * Math.Max(1, cfg.TickDamage));
		}
	}

	private static void ApplyPoisonDamage(CCSPlayerController victim, int damage)
	{
		if (damage <= 0)
		{
			return;
		}
		CCSPlayerPawn? pawn = victim?.PlayerPawn?.Value;
		if (pawn == null || !pawn.IsValid || pawn.LifeState != 0)
		{
			return;
		}
		DiceDamage.Apply(pawn, damage);
		if (pawn.Health > 0)
		{
			return;
		}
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

	private void PruneInvalidTargets()
	{
		foreach (CCSPlayerController target in _poisoned.Keys.ToList())
		{
			CCSPlayerPawn? pawn = target?.PlayerPawn?.Value;
			if (target == null || !target.IsValid || pawn == null || !pawn.IsValid || pawn.LifeState != 0)
			{
				_poisoned.Remove(target);
			}
		}
	}

	private static bool IsMelee(string weapon)
	{
		string name = weapon.ToLowerInvariant();
		return name.Contains("knife") || name.Contains("bayonet") || name.Contains("melee");
	}
}
