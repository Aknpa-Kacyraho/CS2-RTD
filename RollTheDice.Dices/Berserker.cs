using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Timers;
using CounterStrikeSharp.API.Modules.Utils;
using Microsoft.Extensions.Localization;
using RollTheDice.Configs;
using RollTheDice.Enums;
using RollTheDice.Utils;

namespace RollTheDice.Dices;

public class Berserker : DiceBlueprint
{
	private readonly Dictionary<ulong, float> _rageCooldown = new Dictionary<ulong, float>();

	private readonly Dictionary<ulong, Timer> _rageTimers = new Dictionary<ulong, Timer>();

	public override string ClassName => "Berserker";

	public override List<string> Listeners => new List<string> { "OnPlayerTakeDamagePre", "OnPlayerButtonsChanged" };

	public Berserker(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
		: base(GlobalConfig, Config, Localizer)
	{
		RollTheDice.LogDebug(_localizer["dice.class.initialize"].Value.Replace("{name}", ClassName) + "\n");
	}

	public override void Add(CCSPlayerController player)
	{
		if (!((CEntityInstance)(object)player == (CEntityInstance)null) && ((CEntityInstance)player).IsValid && !((CEntityInstance)(object)((CBasePlayerController)player).Pawn?.Value == (CEntityInstance)null) && ((CEntityInstance)((CBasePlayerController)player).Pawn.Value).IsValid)
		{
			_players.Add(player);
			DamageBonusManager.Register(player, "Berserker", 0f);
			_rageCooldown[player.SteamID] = 0f;
			NotifyPlayers(player, ClassName, new Dictionary<string, string> { 
			{
				"playerName",
				((CBasePlayerController)player).PlayerName
			} });
		}
	}

	public override void Remove(CCSPlayerController player, DiceRemoveReason reason = DiceRemoveReason.GameLogic)
	{
		_players.Remove(player);
		DamageBonusManager.Unregister(player, "Berserker");
		DamageBonusManager.Unregister(player, "BerserkerRage");
		DamageBonusManager.Unregister(player, "BerserkerWeak");
		if (player != null)
		{
			_rageCooldown.Remove(player.SteamID);
			if (_rageTimers.Remove(player.SteamID, out Timer? timer))
			{
				CancelScopedTimer(timer);
			}
		}
	}

	public override void Reset()
	{
		foreach (CCSPlayerController item in _players.ToList())
		{
			DamageBonusManager.Unregister(item, "Berserker");
			DamageBonusManager.Unregister(item, "BerserkerRage");
			DamageBonusManager.Unregister(item, "BerserkerWeak");
			if (_rageTimers.Remove(item.SteamID, out Timer? timer))
			{
				CancelScopedTimer(timer);
			}
		}
		_players.Clear();
		_rageCooldown.Clear();
		_rageTimers.Clear();
	}

	public HookResult OnPlayerTakeDamagePre(CBaseEntity entity, CTakeDamageInfo info)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		if ((CEntityInstance)(object)entity == (CEntityInstance)null || !((CEntityInstance)entity).IsValid || (CEntityInstance)(object)info.Attacker.Value == (CEntityInstance)null)
		{
			return (HookResult)0;
		}
		CCSPlayerPawn obj = ((NativeObject)info.Attacker.Value).As<CCSPlayerPawn>();
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			CHandle<CBasePlayerController> controller = ((CBasePlayerPawn)obj).Controller;
			if (controller == null)
			{
				obj2 = null;
			}
			else
			{
				CBasePlayerController value = controller.Value;
				obj2 = ((value != null) ? ((NativeObject)value).As<CCSPlayerController>() : null);
			}
		}
		CCSPlayerController val = (CCSPlayerController)obj2;
		if ((CEntityInstance)(object)val == (CEntityInstance)null || !((CEntityInstance)val).IsValid || !_players.Contains(val))
		{
			return (HookResult)0;
		}
		CCSPlayerPawn val2 = val.PlayerPawn?.Value;
		if ((CEntityInstance)(object)val2 == (CEntityInstance)null || !((CEntityInstance)val2).IsValid)
		{
			return (HookResult)0;
		}
		float num = (float)((CBaseEntity)val2).Health / (float)Math.Max(((CBaseEntity)val2).MaxHealth, 1);
		float maxMultiplier = _config.Dices.Berserker.MaxMultiplier;
		float num2 = 1f + (1f - num) * (maxMultiplier - 1f) - 1f;
		if ((DiceSynergy.HasPartner(val, "Adrenaline") || DiceSynergy.HasPartner(val, "DamageMultiplier")) && num2 < 0.3f)
		{
			num2 = 0.3f;
		}
		DamageBonusManager.Register(val, "Berserker", num2);
		return (HookResult)0;
	}

	public void OnPlayerButtonsChanged(CCSPlayerController player, PlayerButtons pressed, PlayerButtons released)
	{
		if (player == null || !player.IsValid || (pressed & PlayerButtons.Use) == 0 || !HasPlayer(player.SteamID))
		{
			return;
		}
		BerserkerConfig cfg = _config.Dices.Berserker;
		float now = Server.CurrentTime;
		if (_rageCooldown.TryGetValue(player.SteamID, out float cooldown) && now < cooldown)
		{
			player.PrintToCenterAlert(_localizer["dice_Berserker_rage_cooldown"].Value
				.Replace("{seconds}", Math.Ceiling(cooldown - now).ToString("0")));
			return;
		}
		CCSPlayerPawn? pawn = player.PlayerPawn?.Value;
		if (pawn == null || !((CEntityInstance)pawn).IsValid || ((CBaseEntity)pawn).LifeState != 0)
		{
			return;
		}
		float ratio = (float)((CBaseEntity)pawn).Health / Math.Max(((CBaseEntity)pawn).MaxHealth, 1);
		if (ratio > cfg.RageHealthThreshold)
		{
			player.PrintToCenterAlert(_localizer["dice_Berserker_rage_healthy"].Value);
			return;
		}
		DamageBonusManager.Register(player, "BerserkerRage", Math.Max(0.1f, cfg.RageBonus),
			durationSeconds: Math.Max(0.5f, cfg.RageSeconds));
		_rageCooldown[player.SteamID] = now + Math.Max(1f, cfg.RageCooldown);
		if (_rageTimers.Remove(player.SteamID, out Timer? oldTimer))
		{
			CancelScopedTimer(oldTimer);
		}
		ulong steamId = player.SteamID;
		_rageTimers[steamId] = ScopedTimer(Math.Max(0.5f, cfg.RageSeconds), () => EndRage(steamId));
		player.PrintToCenterAlert(_localizer["dice_Berserker_rage"].Value);
	}

	public override void OnHolderRemoved(ulong steamId, DiceRemoveReason reason)
	{
		_rageCooldown.Remove(steamId);
		if (_rageTimers.Remove(steamId, out Timer? timer))
		{
			CancelScopedTimer(timer);
		}
		DamageBonusManager.UnregisterBySteamId(steamId, "BerserkerRage");
		DamageBonusManager.UnregisterBySteamId(steamId, "BerserkerWeak");
	}

	private void EndRage(ulong steamId)
	{
		_rageTimers.Remove(steamId);
		CCSPlayerController? player = Utilities.GetPlayerFromSteamId(steamId);
		if (player == null || !player.IsValid)
		{
			return;
		}
		DamageBonusManager.Unregister(player, "BerserkerRage");
		DamageBonusManager.Register(player, "BerserkerWeak",
			-Math.Abs(_config.Dices.Berserker.Weakness),
			durationSeconds: Math.Max(0.5f, _config.Dices.Berserker.WeaknessSeconds));
		player.PrintToCenterAlert(_localizer["dice_Berserker_weak"].Value);
	}
}
