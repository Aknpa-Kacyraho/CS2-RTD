using System;
using System.Collections.Generic;
using System.Linq;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;
using Microsoft.Extensions.Localization;
using RollTheDice.Enums;
using RollTheDice.Utils;

namespace RollTheDice.Dices;

public class Prophet : DiceBlueprint
{
	private readonly Dictionary<ulong, int> _stacks = new Dictionary<ulong, int>();

	private readonly Dictionary<ulong, float> _nextGrant = new Dictionary<ulong, float>();

	private readonly Dictionary<ulong, int> _lastBlockTick = new Dictionary<ulong, int>();

	private readonly Dictionary<ulong, float> _blockCooldownUntil = new Dictionary<ulong, float>();

	public override string ClassName => "Prophet";

	public override List<string> Listeners => new List<string> { "OnTick", "OnPlayerTakeDamagePre" };

	public Prophet(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
		: base(GlobalConfig, Config, Localizer)
	{
		RollTheDice.LogDebug(_localizer["dice.class.initialize"].Value.Replace("{name}", ClassName) + "\n");
	}

	public override void Add(CCSPlayerController player)
	{
		if ((CEntityInstance)(object)player == (CEntityInstance)null || !((CEntityInstance)player).IsValid || (CEntityInstance)(object)player.PlayerPawn?.Value == (CEntityInstance)null || !((CEntityInstance)player.PlayerPawn.Value).IsValid)
		{
			return;
		}
		_players.Add(player);
		ulong steamID = ((CBasePlayerController)player).SteamID;
		_stacks[steamID] = 0;
		_nextGrant[steamID] = Server.CurrentTime + _config.Dices.Prophet.GainInterval;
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
		if ((CEntityInstance)(object)player == (CEntityInstance)null)
		{
			return;
		}
		_players.Remove(player);
		ulong steamID = ((CBasePlayerController)player).SteamID;
		_stacks.Remove(steamID);
		_nextGrant.Remove(steamID);
		_lastBlockTick.Remove(steamID);
		_blockCooldownUntil.Remove(steamID);
	}

	public override void Reset()
	{
		_players.Clear();
		_stacks.Clear();
		_nextGrant.Clear();
		_lastBlockTick.Clear();
		_blockCooldownUntil.Clear();
	}

	public override void Destroy()
	{
		Reset();
	}

	public void OnTick()
	{
		if (_players.Count == 0)
		{
			return;
		}
		float gainInterval = _config.Dices.Prophet.GainInterval;
		int maxStacks = _config.Dices.Prophet.MaxStacks;
		if (gainInterval <= 0f || maxStacks <= 0)
		{
			return;
		}
		float now = Server.CurrentTime;
		foreach (CCSPlayerController prophet in _players.ToList())
		{
			if ((CEntityInstance)(object)prophet == (CEntityInstance)null || !((CEntityInstance)prophet).IsValid)
			{
				continue;
			}
			ulong steamID = ((CBasePlayerController)prophet).SteamID;
			float next = (_nextGrant.TryGetValue(steamID, out float value) ? value : now);
			if (now < next)
			{
				continue;
			}
			int current = (_stacks.TryGetValue(steamID, out int value2) ? value2 : 0);
			_stacks[steamID] = Math.Min(current + 1, maxStacks);
			_nextGrant[steamID] = now + gainInterval;
		}
	}

	public HookResult OnPlayerTakeDamagePre(CBaseEntity entity, CTakeDamageInfo info)
	{
		if (_players.Count == 0 || info.Damage <= 0f)
		{
			return HookResult.Continue;
		}
		// ★ 非玩家实体（道具/世界/炸弹）直接放行，避免当 pawn 读 schema（越界读 → 错实体甚至原生崩）。
		if (PlayerResolver.FromEntity(entity) == null)
		{
			return HookResult.Continue;
		}
		CCSPlayerController victim = ResolvePlayerController(entity);
		if ((CEntityInstance)(object)victim == (CEntityInstance)null || !((CEntityInstance)victim).IsValid)
		{
			return (HookResult)0;
		}
		ulong steamID = ((CBasePlayerController)victim).SteamID;
		if (!_stacks.TryGetValue(steamID, out int stacks) || stacks <= 0)
		{
			return (HookResult)0;
		}
		CCSPlayerController attacker = ResolvePlayerController(info.Attacker?.Value);
		if ((CEntityInstance)(object)attacker == (CEntityInstance)null || !((CEntityInstance)attacker).IsValid || ((CBasePlayerController)attacker).IsHLTV || ((CBaseEntity)attacker).TeamNum == ((CBaseEntity)victim).TeamNum)
		{
			return (HookResult)0;
		}
		if (_lastBlockTick.TryGetValue(steamID, out int lastTick) && lastTick == Server.TickCount)
		{
			return (HookResult)0;
		}
		float now = Server.CurrentTime;
		if (_blockCooldownUntil.TryGetValue(steamID, out float blockUntil) && now < blockUntil)
		{
			return (HookResult)0;
		}
		_lastBlockTick[steamID] = Server.TickCount;
		_blockCooldownUntil[steamID] = now + Math.Max(0.05f, _config.Dices.Prophet.BlockCooldown);
		int remaining = stacks - 1;
		_stacks[steamID] = remaining;
		info.Damage = 0f;
		victim.PrintToCenterAlert($"\ud83d\udee1 预知抵挡！剩余 {remaining} 层");
		return (HookResult)1;
	}

	private static CCSPlayerController? ResolvePlayerController(CBaseEntity entity)
	{
		// Never cast an arbitrary damage-hook entity to CCSPlayerPawn; see PlayerResolver.
		return PlayerResolver.FromEntity(entity);
	}
}
