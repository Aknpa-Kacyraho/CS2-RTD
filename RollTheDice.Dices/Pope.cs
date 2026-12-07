using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;
using Microsoft.Extensions.Localization;
using RollTheDice.Configs;
using RollTheDice.Enums;
using RollTheDice.Utils;

namespace RollTheDice.Dices;

public class Pope : DiceBlueprint
{
	private bool _comboActive;

	private readonly Dictionary<CCSPlayerController, Dictionary<ulong, int>> _buffedTeammates = new Dictionary<CCSPlayerController, Dictionary<ulong, int>>();

	private readonly Dictionary<ulong, float> _aegisCooldown = new Dictionary<ulong, float>();

	public override string ClassName => "Pope";

	public override List<string> Listeners => new List<string> { "OnTick", "OnPlayerButtonsChanged" };

	public Pope(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
		: base(GlobalConfig, Config, Localizer)
	{
		RollTheDice.LogDebug(_localizer["dice.class.initialize"].Value.Replace("{name}", ClassName) + "\n");
	}

	public override void Add(CCSPlayerController player)
	{
		if (!((CEntityInstance)(object)player == (CEntityInstance)null) && ((CEntityInstance)player).IsValid && !((CEntityInstance)(object)player.PlayerPawn?.Value == (CEntityInstance)null) && ((CEntityInstance)player.PlayerPawn.Value).IsValid)
		{
			_players.Add(player);
			_comboActive = DiceSynergy.HasPartner(player, "Priest");
			if (_comboActive)
			{
				DiceSynergy.AnnounceCombo(player, "神圣共鸣", "神圣共鸣联动生效！");
			}
			_buffedTeammates[player] = new Dictionary<ulong, int>();
			_aegisCooldown[player.SteamID] = 0f;
			ApplyBuffToTeammates(player);
			NotifyPlayers(player, ClassName, new Dictionary<string, string> { 
			{
				"playerName",
				((CBasePlayerController)player).PlayerName
			} });
		}
	}

	public override void Remove(CCSPlayerController player, DiceRemoveReason reason = DiceRemoveReason.GameLogic)
	{
		RestoreTeammates(player);
		_players.Remove(player);
		_buffedTeammates.Remove(player);
		if (player != null)
		{
			_aegisCooldown.Remove(player.SteamID);
			DamageReductionManager.UnregisterBySteamId(player.SteamID, "PopeAegis");
		}
	}

	public override void Reset()
	{
		foreach (CCSPlayerController item in _players.ToList())
		{
			RestoreTeammates(item);
			DamageReductionManager.UnregisterBySteamId(item.SteamID, "PopeAegis");
		}
		_players.Clear();
		_buffedTeammates.Clear();
		_aegisCooldown.Clear();
	}

	public override void Destroy()
	{
		Reset();
	}

	public void OnTick()
	{
		foreach (CCSPlayerController item in _players.ToList())
		{
			try
			{
				if (!((CEntityInstance)(object)item == (CEntityInstance)null) && ((CEntityInstance)item).IsValid)
				{
					ApplyBuffToTeammates(item);
				}
			}
			catch
			{
			}
		}
	}

	public override void OnHolderRemoved(ulong steamId, DiceRemoveReason reason)
	{
		_aegisCooldown.Remove(steamId);
		DamageReductionManager.UnregisterBySteamId(steamId, "PopeAegis");
	}

	public void OnPlayerButtonsChanged(CCSPlayerController player, PlayerButtons pressed, PlayerButtons released)
	{
		if (player == null || !player.IsValid || (pressed & PlayerButtons.Use) == 0 || !HasPlayer(player.SteamID))
		{
			return;
		}
		PopeConfig cfg = _config.Dices.Pope;
		float now = Server.CurrentTime;
		if (_aegisCooldown.TryGetValue(player.SteamID, out float cooldown) && now < cooldown)
		{
			player.PrintToCenterAlert(_localizer["dice_Pope_aegis_cooldown"].Value
				.Replace("{seconds}", Math.Ceiling(cooldown - now).ToString("0")));
			return;
		}
		CCSPlayerPawn? pawn = player.PlayerPawn?.Value;
		if (pawn == null || !((CEntityInstance)pawn).IsValid || ((CBaseEntity)pawn).LifeState != 0)
		{
			return;
		}
		Vector? origin = ((CBaseEntity)pawn).AbsOrigin;
		if (origin == null)
		{
			return;
		}
		float radius = Math.Max(100f, cfg.AegisRadius);
		int affected = 0;
		foreach (CCSPlayerController candidate in Utilities.GetPlayers())
		{
			if (candidate == null || !candidate.IsValid || candidate.IsBot || candidate.IsHLTV ||
				((CBaseEntity)candidate).TeamNum != ((CBaseEntity)player).TeamNum)
			{
				continue;
			}
			CCSPlayerPawn? candidatePawn = candidate.PlayerPawn?.Value;
			if (candidatePawn == null || !((CEntityInstance)candidatePawn).IsValid ||
				((CBaseEntity)candidatePawn).LifeState != 0)
			{
				continue;
			}
			Vector? position = ((CBaseEntity)candidatePawn).AbsOrigin;
			if (position == null || Vectors.GetDistance(origin, position) > radius)
			{
				continue;
			}
			DamageReductionManager.Register(candidate, "PopeAegis",
				Math.Clamp(cfg.AegisReduction, 0.05f, 0.8f),
				cap: 0.8f,
				durationSeconds: Math.Max(0.5f, cfg.AegisSeconds));
			affected++;
		}
		if (affected == 0)
		{
			player.PrintToCenterAlert(_localizer["dice_Pope_aegis_none"].Value);
			return;
		}
		_aegisCooldown[player.SteamID] = now + Math.Max(1f, cfg.AegisCooldown);
		player.PrintToCenterAlert(_localizer["dice_Pope_aegis"].Value
			.Replace("{count}", affected.ToString()));
	}

	private void ApplyBuffToTeammates(CCSPlayerController pope)
	{
		if (!_buffedTeammates.TryGetValue(pope, out Dictionary<ulong, int> value))
		{
			return;
		}
		int num = _config.Dices.Pope.HealthMultiplier + (DiceSynergy.HasPartner(pope, "Priest") ? 1 : 0);
		foreach (CCSPlayerController item in Utilities.GetPlayers().Where(delegate(CCSPlayerController p)
		{
			int result;
			if (((CEntityInstance)p).IsValid)
			{
				CHandle<CCSPlayerPawn> playerPawn = p.PlayerPawn;
				if (playerPawn != null)
				{
					CCSPlayerPawn value3 = playerPawn.Value;
					if (((value3 != null) ? new bool?(((CEntityInstance)value3).IsValid) : ((bool?)null)) == true && ((CBaseEntity)p).TeamNum == ((CBaseEntity)pope).TeamNum)
					{
						result = (((CEntityInstance)(object)p != (CEntityInstance)(object)pope) ? 1 : 0);
						goto IL_0061;
					}
				}
			}
			result = 0;
			goto IL_0061;
			IL_0061:
			return (byte)result != 0;
		}))
		{
			ulong steamID = ((CBasePlayerController)item).SteamID;
			if (!value.ContainsKey(steamID))
			{
				CCSPlayerPawn value2 = item.PlayerPawn.Value;
				int num2 = (value[steamID] = ((CBaseEntity)value2).MaxHealth);
				int num3 = num2 * num;
				((CBaseEntity)value2).MaxHealth = num3;
				((CBaseEntity)value2).Health = num3;
				Utilities.SetStateChanged((CBaseEntity)(object)value2, "CBaseEntity", "m_iMaxHealth", 0);
				Utilities.SetStateChanged((CBaseEntity)(object)value2, "CBaseEntity", "m_iHealth", 0);
			}
		}
	}

	private void RestoreTeammates(CCSPlayerController pope)
	{
		if (!_buffedTeammates.TryGetValue(pope, out Dictionary<ulong, int> value))
		{
			return;
		}
		foreach (KeyValuePair<ulong, int> item in value)
		{
			ulong sid = item.Key;
			int value2 = item.Value;
			CCSPlayerController val = Utilities.GetPlayers().FirstOrDefault((CCSPlayerController p) => ((CEntityInstance)p).IsValid && ((CBasePlayerController)p).SteamID == sid);
			if ((CEntityInstance)(object)((val == null) ? null : val.PlayerPawn?.Value) != (CEntityInstance)null && ((CEntityInstance)val.PlayerPawn.Value).IsValid)
			{
				CCSPlayerPawn value3 = val.PlayerPawn.Value;
				((CBaseEntity)value3).MaxHealth = value2;
				if (((CBaseEntity)value3).Health > value2)
				{
					((CBaseEntity)value3).Health = value2;
				}
				Utilities.SetStateChanged((CBaseEntity)(object)value3, "CBaseEntity", "m_iMaxHealth", 0);
				Utilities.SetStateChanged((CBaseEntity)(object)value3, "CBaseEntity", "m_iHealth", 0);
			}
		}
		value.Clear();
	}
}
