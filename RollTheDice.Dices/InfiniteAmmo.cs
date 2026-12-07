using System;
using System.Collections.Generic;
using System.Linq;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using Microsoft.Extensions.Localization;
using RollTheDice.Enums;
using RollTheDice.Utils;

namespace RollTheDice.Dices;

/// <summary>
/// 无限火力：弹匣打空后自动补满，但补弹会带来 1.5 秒的"弹药过载"减速。
/// 从纯被动无限弹药改成有取舍的节奏资源。
/// </summary>
public class InfiniteAmmo : DiceBlueprint
{
	private readonly Dictionary<ulong, float> _overloadUntil = new Dictionary<ulong, float>();

	public override string ClassName => "InfiniteAmmo";

	public override List<string> Listeners => new List<string> { "OnTick" };

	public override List<string> Events => new List<string> { "EventWeaponFire", "EventWeaponReload" };

	public InfiniteAmmo(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
		: base(GlobalConfig, Config, Localizer)
	{
		RollTheDice.LogDebug(_localizer["dice.class.initialize"].Value.Replace("{name}", ClassName) + "\n");
	}

	public HookResult EventWeaponFire(EventWeaponFire @event, GameEventInfo info)
	{
		CCSPlayerController? userid = @event.Userid;
		if (userid == null || !userid.IsValid || !_players.Contains(userid))
		{
			return HookResult.Continue;
		}
		CBasePlayerWeapon? weapon = userid.PlayerPawn?.Value?.WeaponServices?.ActiveWeapon?.Value;
		if (weapon == null || !weapon.IsValid || weapon.Clip1 > 0)
		{
			// 还有子弹：正常消耗，不补。
			return HookResult.Continue;
		}
		int maxClip = weapon.VData?.MaxClip1 ?? 30;
		weapon.Clip1 = maxClip;
		SpeedBonusManager.Register(userid, "InfiniteAmmoOverload", -0.1f, durationSeconds: 1.5f);
		_overloadUntil[userid.SteamID] = Server.CurrentTime + 1.5f;
		userid.PrintToCenterAlert("弹药过载：弹匣已补满，1.5 秒内移速 -10%");
		return HookResult.Continue;
	}

	public HookResult EventWeaponReload(EventWeaponReload @event, GameEventInfo info)
	{
		CCSPlayerController? userid = @event.Userid;
		if (userid == null || !userid.IsValid || !_players.Contains(userid))
		{
			return HookResult.Continue;
		}
		// 不需要换弹：阻止换弹动作，保持射击节奏。
		return HookResult.Stop;
	}

	public void OnTick()
	{
		float now = Server.CurrentTime;
		foreach (CCSPlayerController player in _players.ToList())
		{
			CCSPlayerPawn? pawn = player?.PlayerPawn?.Value;
			if (player == null || !player.IsValid || pawn == null || !pawn.IsValid || pawn.LifeState != 0)
			{
				continue;
			}
			ulong steamId = player.SteamID;
			if (_overloadUntil.TryGetValue(steamId, out float until) && now >= until)
			{
				_overloadUntil.Remove(steamId);
				SpeedBonusManager.Unregister(player, "InfiniteAmmoOverload");
			}
			float effective = SpeedBonusManager.GetEffective(player);
			pawn.VelocityModifier = 1f + effective;
			Utilities.SetStateChanged(pawn, "CCSPlayerPawn", "m_flVelocityModifier", 0);
		}
	}

	public override void OnHolderRemoved(ulong steamId, DiceRemoveReason reason)
	{
		_overloadUntil.Remove(steamId);
		SpeedBonusManager.UnregisterBySteamId(steamId, "InfiniteAmmoOverload");
	}

	public override void Reset()
	{
		foreach (CCSPlayerController player in _players.ToList())
		{
			SpeedBonusManager.Unregister(player, "InfiniteAmmoOverload");
		}
		_overloadUntil.Clear();
		base.Reset();
	}
}
