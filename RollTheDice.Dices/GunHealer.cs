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
/// 绝命枪师（重做）：保留命中自回血；按 E 链接最近受伤队友，链接期间命中
/// 敌人会把额外治疗转给队友。链接有距离、持续时间和冷却。
/// </summary>
public class GunHealer : DiceBlueprint
{
	private sealed class LinkState
	{
		public ulong TargetSteamId;
		public float Until;
		public float CooldownUntil;
	}

	private readonly Dictionary<ulong, LinkState> _links = new Dictionary<ulong, LinkState>();

	public override string ClassName => "GunHealer";

	public override List<string> Events => new List<string> { "EventPlayerHurt" };

	public override List<string> Listeners => new List<string> { "OnPlayerButtonsChanged" };

	public GunHealer(PluginConfig globalConfig, MapConfig config, IStringLocalizer localizer)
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
			_links[player.SteamID] = new LinkState();
		}
	}

	public override void Remove(CCSPlayerController player, DiceRemoveReason reason = DiceRemoveReason.GameLogic)
	{
		if (player != null)
		{
			_links.Remove(player.SteamID);
		}
		base.Remove(player, reason);
	}

	public override void Reset()
	{
		_links.Clear();
		base.Reset();
	}

	public override void Destroy()
	{
		Reset();
	}

	public override void OnHolderRemoved(ulong steamId, DiceRemoveReason reason)
	{
		_links.Remove(steamId);
	}

	public HookResult EventPlayerHurt(EventPlayerHurt @event, GameEventInfo info)
	{
		if (_players.Count == 0)
		{
			return HookResult.Continue;
		}
		CCSPlayerController attacker = @event.Attacker;
		CCSPlayerController victim = @event.Userid;
		if (attacker == null || !attacker.IsValid || victim == null || !victim.IsValid)
		{
			return HookResult.Continue;
		}
		if (attacker == victim || !HasPlayer(attacker.SteamID))
		{
			return HookResult.Continue;
		}
		if (((CBaseEntity)attacker).TeamNum == ((CBaseEntity)victim).TeamNum)
		{
			return HookResult.Continue;
		}

		Heal(attacker, _config.Dices.GunHealer.HealPerHit);
		if (!_links.TryGetValue(attacker.SteamID, out LinkState? link))
		{
			return HookResult.Continue;
		}
		float now = Server.CurrentTime;
		if (link.TargetSteamId == 0UL || now >= link.Until)
		{
			link.TargetSteamId = 0UL;
			return HookResult.Continue;
		}
		CCSPlayerController? target = Utilities.GetPlayerFromSteamId(link.TargetSteamId);
		if (target == null || !target.IsValid || target.IsBot || target.IsHLTV ||
			((CBaseEntity)target).TeamNum != ((CBaseEntity)attacker).TeamNum ||
			!IsAlive(target))
		{
			link.TargetSteamId = 0UL;
			return HookResult.Continue;
		}
		if (Distance(attacker, target) > Math.Max(50f, _config.Dices.GunHealer.LinkRange))
		{
			link.TargetSteamId = 0UL;
			attacker.PrintToCenterAlert(_localizer["dice_GunHealer_link_broken"].Value);
			return HookResult.Continue;
		}
		Heal(target, _config.Dices.GunHealer.LinkHealPerHit);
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
		LinkState link = GetLink(player.SteamID);
		float now = Server.CurrentTime;
		if (now < link.CooldownUntil)
		{
			player.PrintToCenterAlert(_localizer["dice_GunHealer_cooldown"].Value
				.Replace("{seconds}", Math.Ceiling(link.CooldownUntil - now).ToString("0")));
			return;
		}
		CCSPlayerController? target = FindNearestInjuredTeammate(player);
		if (target == null)
		{
			player.PrintToCenterAlert(_localizer["dice_GunHealer_no_target"].Value);
			return;
		}
		float duration = Math.Max(1f, _config.Dices.GunHealer.LinkSeconds);
		link.TargetSteamId = target.SteamID;
		link.Until = now + duration;
		link.CooldownUntil = now + Math.Max(1f, _config.Dices.GunHealer.LinkCooldown);
		NotifyStatus(player, ClassName, new Dictionary<string, string>
		{
			{ "name", target.PlayerName },
			{ "seconds", duration.ToString("0") }
		});
	}

	private CCSPlayerController? FindNearestInjuredTeammate(CCSPlayerController player)
	{
		CCSPlayerPawn? pawn = player.PlayerPawn?.Value;
		Vector? origin = pawn != null && ((CEntityInstance)pawn).IsValid ? ((CBaseEntity)pawn).AbsOrigin : null;
		if (origin == null)
		{
			return null;
		}
		float range = Math.Max(50f, _config.Dices.GunHealer.LinkRange);
		CCSPlayerController? best = null;
		float bestDistance = float.MaxValue;
		foreach (CCSPlayerController candidate in Utilities.GetPlayers())
		{
			if (candidate == null || !candidate.IsValid || candidate.IsBot || candidate.IsHLTV ||
				candidate.SteamID == player.SteamID ||
				((CBaseEntity)candidate).TeamNum != ((CBaseEntity)player).TeamNum)
			{
				continue;
			}
			CCSPlayerPawn? candidatePawn = candidate.PlayerPawn?.Value;
			if (candidatePawn == null || !((CEntityInstance)candidatePawn).IsValid ||
				((CBaseEntity)candidatePawn).LifeState != 0 ||
				candidatePawn.Health >= candidatePawn.MaxHealth)
			{
				continue;
			}
			Vector? position = ((CBaseEntity)candidatePawn).AbsOrigin;
			if (position == null)
			{
				continue;
			}
			float distance = Vectors.GetDistance(origin, position);
			if (distance <= range && distance < bestDistance)
			{
				best = candidate;
				bestDistance = distance;
			}
		}
		return best;
	}

	private static bool IsAlive(CCSPlayerController player)
	{
		CCSPlayerPawn? pawn = player.PlayerPawn?.Value;
		return pawn != null && ((CEntityInstance)pawn).IsValid && ((CBaseEntity)pawn).LifeState == 0;
	}

	private static float Distance(CCSPlayerController a, CCSPlayerController b)
	{
		CCSPlayerPawn? aPawn = a.PlayerPawn?.Value;
		CCSPlayerPawn? bPawn = b.PlayerPawn?.Value;
		if (aPawn == null || bPawn == null)
		{
			return float.MaxValue;
		}
		Vector? aPos = ((CBaseEntity)aPawn).AbsOrigin;
		Vector? bPos = ((CBaseEntity)bPawn).AbsOrigin;
		if (aPos == null || bPos == null)
		{
			return float.MaxValue;
		}
		return Vectors.GetDistance(aPos, bPos);
	}

	private static void Heal(CCSPlayerController player, int amount)
	{
		if (player == null || amount <= 0)
		{
			return;
		}
		CCSPlayerPawn? pawn = player.PlayerPawn?.Value;
		if (pawn == null || !((CEntityInstance)pawn).IsValid || ((CBaseEntity)pawn).LifeState != 0)
		{
			return;
		}
		CBaseEntity entity = pawn;
		if (entity.Health >= entity.MaxHealth)
		{
			return;
		}
		entity.Health = Math.Min(entity.Health + amount, entity.MaxHealth);
		Utilities.SetStateChanged(entity, "CBaseEntity", "m_iHealth", 0);
	}

	private LinkState GetLink(ulong steamId)
	{
		if (!_links.TryGetValue(steamId, out LinkState? link))
		{
			link = new LinkState();
			_links[steamId] = link;
		}
		return link;
	}
}
