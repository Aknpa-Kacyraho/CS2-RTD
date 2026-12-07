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
/// 霜之哀伤 Frostmourne：持刀击杀叠层，每层提供持刀减伤与缓慢回血；死亡清空。
/// 从固定 60% 减伤 + 每秒回血改成需要击杀维持的成长。
/// </summary>
public class Frostmourne : DiceBlueprint
{
	private readonly Dictionary<ulong, int> _stacks = new Dictionary<ulong, int>();

	private readonly Dictionary<ulong, float> _lastHeal = new Dictionary<ulong, float>();

	public override string ClassName => "Frostmourne";

	public override List<string> Listeners => new List<string> { "OnTick", "OnPlayerTakeDamagePre" };

	public override List<string> Events => new List<string> { "EventPlayerDeath" };

	public Frostmourne(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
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
		_stacks[player.SteamID] = 0;
		_lastHeal[player.SteamID] = 0f;
		if (DiceSynergy.HasPartner(player, "DeathKnight"))
		{
			RollTheDice? instance = RollTheDice.Instance;
			if (instance != null && instance.HasDiceActive(player, "DeathKnight"))
			{
				DiceSynergy.AnnounceCombo(player, "死亡骑士完全体", "死亡骑士+霜之哀伤合成为死亡骑士完全体！");
				CCSPlayerController captured = player;
				Server.NextFrame(() =>
				{
					if (instance != null && captured.IsValid)
					{
						instance.RemoveDiceFromPlayer(captured, "DeathKnight");
						instance.RemoveDiceFromPlayer(captured, "Frostmourne");
						instance.ForceDiceForPlayer(captured, "DeathKnightComplete");
					}
				});
				return;
			}
			DiceSynergy.AnnounceCombo(player, "死亡骑士完全体", "队伍中有死亡骑士，霜之哀伤共享成长");
		}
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
		if (player != null)
		{
			_stacks.Remove(player.SteamID);
			_lastHeal.Remove(player.SteamID);
		}
		_players.Remove(player);
	}

	public override void Reset()
	{
		_stacks.Clear();
		_lastHeal.Clear();
		_players.Clear();
	}

	public override void Destroy()
	{
		Reset();
	}

	public HookResult EventPlayerDeath(EventPlayerDeath @event, GameEventInfo info)
	{
		CCSPlayerController? attacker = @event.Attacker;
		CCSPlayerController? victim = @event.Userid;
		if (victim != null && victim.IsValid && _players.Contains(victim))
		{
			_stacks[victim.SteamID] = 0;
			victim.PrintToCenterAlert("❄ 霜之哀伤层数已清空");
		}
		if (attacker == null || !attacker.IsValid || victim == null || !victim.IsValid ||
			attacker == victim || !_players.Contains(attacker) || attacker.TeamNum == victim.TeamNum)
		{
			return HookResult.Continue;
		}
		string? weapon = @event.Weapon;
		if (weapon == null || !weapon.ToLowerInvariant().Contains("knife"))
		{
			return HookResult.Continue;
		}
		int max = Math.Max(1, _config.Dices.Frostmourne.MaxStacks);
		int stacks = _stacks.TryGetValue(attacker.SteamID, out int s) ? s : 0;
		stacks = Math.Min(max, stacks + 1);
		_stacks[attacker.SteamID] = stacks;
		attacker.PrintToCenterAlert($"❄ 霜之哀伤 {stacks}/{max} 层");
		return HookResult.Continue;
	}

	public HookResult OnPlayerTakeDamagePre(CBaseEntity entity, CTakeDamageInfo info)
	{
		if (_players.Count == 0 || info == null || info.Damage <= 0f)
		{
			return HookResult.Continue;
		}
		CCSPlayerController? victim = PlayerResolver.FromEntity(entity);
		if (victim == null || !victim.IsValid || !_players.Contains(victim))
		{
			return HookResult.Continue;
		}
		if (!IsKnifeOut(victim))
		{
			return HookResult.Continue;
		}
		int stacks = _stacks.TryGetValue(victim.SteamID, out int s) ? s : 0;
		if (stacks <= 0)
		{
			return HookResult.Continue;
		}
		float reduction = Math.Clamp(stacks * Math.Max(0f, _config.Dices.Frostmourne.DamageReductionPerStack), 0f, 0.5f);
		info.Damage *= 1f - reduction;
		return HookResult.Changed;
	}

	public void OnTick()
	{
		if (_players.Count == 0)
		{
			return;
		}
		float now = Server.CurrentTime;
		foreach (CCSPlayerController player in _players.ToList())
		{
			CCSPlayerPawn? pawn = player?.PlayerPawn?.Value;
			if (player == null || !player.IsValid || pawn == null || !pawn.IsValid || pawn.LifeState != 0)
			{
				continue;
			}
			if (!IsKnifeOut(player))
			{
				continue;
			}
			int stacks = _stacks.TryGetValue(player.SteamID, out int s) ? s : 0;
			if (stacks <= 0)
			{
				continue;
			}
			float last = _lastHeal.TryGetValue(player.SteamID, out float l) ? l : 0f;
			if (now - last < 2f)
			{
				continue;
			}
			_lastHeal[player.SteamID] = now;
			int heal = Math.Max(1, _config.Dices.Frostmourne.HealPer2s) * stacks;
			CCSPlayerPawn value = pawn;
			((CBaseEntity)value).Health = Math.Min(((CBaseEntity)value).Health + heal, ((CBaseEntity)value).MaxHealth);
			Utilities.SetStateChanged((CBaseEntity)value, "CBaseEntity", "m_iHealth", 0);
		}
	}

	private static bool IsKnifeOut(CCSPlayerController player)
	{
		CBasePlayerWeapon? weapon = player?.PlayerPawn?.Value?.WeaponServices?.ActiveWeapon?.Value;
		if (weapon == null || !weapon.IsValid)
		{
			return false;
		}
		string? name = weapon.DesignerName;
		return name != null && name.ToLowerInvariant().Contains("knife");
	}
}
