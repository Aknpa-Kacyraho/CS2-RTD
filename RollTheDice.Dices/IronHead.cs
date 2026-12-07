using System;
using System.Collections.Generic;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;
using Microsoft.Extensions.Localization;
using RollTheDice.Enums;

namespace RollTheDice.Dices;

/// <summary>
/// 铁头功 IronHead：爆头伤害减免 99%，但被爆头后 2 秒内身体受到 25% 额外伤害。
/// 从纯减伤改成"头硬但身体更脆"的取舍。
/// </summary>
public class IronHead : DiceBlueprint
{
	private readonly Dictionary<ulong, float> _counterUntil = new Dictionary<ulong, float>();

	public override string ClassName => "IronHead";

	public override List<string> Listeners => new List<string> { "OnPlayerTakeDamagePre" };

	public IronHead(PluginConfig globalConfig, MapConfig config, IStringLocalizer localizer)
		: base(globalConfig, config, localizer)
	{
	}

	public override void Add(CCSPlayerController player)
	{
		if (player == null || !player.IsValid)
		{
			return;
		}
		_players.Add(player);
		_counterUntil[player.SteamID] = 0f;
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
			_counterUntil.Remove(player.SteamID);
		}
		_players.Remove(player);
	}

	public override void Reset()
	{
		_counterUntil.Clear();
		_players.Clear();
	}

	public HookResult OnPlayerTakeDamagePre(CBaseEntity entity, CTakeDamageInfo info)
	{
		if (_players.Count == 0 || info == null || info.Damage <= 0f)
		{
			return HookResult.Continue;
		}
		CCSPlayerController? victim = ResolvePlayer(entity);
		if (victim == null || !_players.Contains(victim))
		{
			return HookResult.Continue;
		}
		float now = Server.CurrentTime;
		if (info.GetHitGroup() == HitGroup_t.HITGROUP_HEAD)
		{
			info.Damage *= 1f - Math.Clamp(_config.Dices.IronHead.HeadshotReduction, 0f, 0.99f);
			_counterUntil[victim.SteamID] = now + Math.Max(0.5f, _config.Dices.IronHead.CounterSeconds);
			victim.PrintToCenterAlert("🪖 铁头功：爆头减伤，身体短暂变脆");
			return HookResult.Changed;
		}
		if (_counterUntil.TryGetValue(victim.SteamID, out float until) && now < until)
		{
			info.Damage *= Math.Max(1f, _config.Dices.IronHead.BodyDamageMultiplier);
			return HookResult.Changed;
		}
		return HookResult.Continue;
	}

	private static CCSPlayerController? ResolvePlayer(CBaseEntity entity)
	{
		if (entity == null)
		{
			return null;
		}
		CCSPlayerPawn? pawn = entity.As<CCSPlayerPawn>();
		if (pawn == null)
		{
			return null;
		}
		CHandle<CBasePlayerController> controller = ((CBasePlayerPawn)pawn).Controller;
		if (controller == null || controller.Value == null)
		{
			return null;
		}
		return controller.Value.As<CCSPlayerController>();
	}
}
