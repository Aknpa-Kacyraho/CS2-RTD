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

public class Wolf : DiceBlueprint
{
	private float _roundStartTime;

	private readonly HashSet<ulong> _bonusGranted = new HashSet<ulong>();

	private readonly Dictionary<ulong, float> _howlCooldown = new Dictionary<ulong, float>();

	public override string ClassName => "Wolf";

	public override List<string> Listeners => new List<string> { "OnTick", "OnPlayerButtonsChanged" };

	public Wolf(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
		: base(GlobalConfig, Config, Localizer)
	{
		RollTheDice.LogDebug(_localizer["dice.class.initialize"].Value.Replace("{name}", ClassName) + "\n");
	}

	public override void Add(CCSPlayerController player)
	{
		if (!((CEntityInstance)(object)player == (CEntityInstance)null) && ((CEntityInstance)player).IsValid && !((CEntityInstance)(object)player.PlayerPawn?.Value == (CEntityInstance)null) && ((CEntityInstance)player.PlayerPawn.Value).IsValid)
		{
			_players.Add(player);
			if (_roundStartTime == 0f)
			{
				_roundStartTime = Server.CurrentTime;
			}
			_bonusGranted.Remove(((CBasePlayerController)player).SteamID);
			_howlCooldown[((CBasePlayerController)player).SteamID] = 0f;
			NotifyPlayers(player, ClassName, new Dictionary<string, string> { 
			{
				"playerName",
				((CBasePlayerController)player).PlayerName
			} });
			if (DiceSynergy.HasPartner(player, "WolfKing"))
			{
				DiceSynergy.AnnounceCombo(player, "月下狼群", "每只狼的加成额外 +1 档！");
			}
		}
	}

	public override void Remove(CCSPlayerController player, DiceRemoveReason reason = DiceRemoveReason.GameLogic)
	{
		_players.Remove(player);
		DamageBonusManager.Unregister(player, "Wolf");
		DamageBonusManager.Unregister(player, "WolfHowl");
		SpeedBonusManager.Unregister(player, "Wolf");
		SpeedBonusManager.Unregister(player, "WolfHowl");
		if (player != null)
		{
			_howlCooldown.Remove(player.SteamID);
		}
	}

	public override void Reset()
	{
		foreach (CCSPlayerController item in _players.ToList())
		{
			DamageBonusManager.Unregister(item, "Wolf");
			DamageBonusManager.Unregister(item, "WolfHowl");
			SpeedBonusManager.Unregister(item, "Wolf");
			SpeedBonusManager.Unregister(item, "WolfHowl");
		}
		_players.Clear();
		_roundStartTime = 0f;
		_bonusGranted.Clear();
		_howlCooldown.Clear();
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
		float num = Server.CurrentTime;
		if (num - _roundStartTime >= _config.Dices.Wolf.BonusDelay)
		{
			ApplyWolfPackBonuses();
		}
		foreach (CCSPlayerController item in _players.ToList())
		{
			if (!((CEntityInstance)(object)item == (CEntityInstance)null) && ((CEntityInstance)item).IsValid && !((CEntityInstance)(object)item.PlayerPawn?.Value == (CEntityInstance)null) && ((CEntityInstance)item.PlayerPawn.Value).IsValid)
			{
				float effective = SpeedBonusManager.GetEffective(item);
				item.PlayerPawn.Value.VelocityModifier = 1f + effective;
				Utilities.SetStateChanged((CBaseEntity)(object)item.PlayerPawn.Value, "CCSPlayerPawn", "m_flVelocityModifier", 0);
			}
		}
	}

	public override void OnHolderRemoved(ulong steamId, DiceRemoveReason reason)
	{
		DamageBonusManager.UnregisterBySteamId(steamId, "WolfHowl");
		SpeedBonusManager.UnregisterBySteamId(steamId, "WolfHowl");
		_howlCooldown.Remove(steamId);
	}

	public void OnPlayerButtonsChanged(CCSPlayerController player, PlayerButtons pressed, PlayerButtons released)
	{
		if (player == null || !player.IsValid || (pressed & PlayerButtons.Use) == 0 || !HasPlayer(player.SteamID))
		{
			return;
		}
		WolfConfig cfg = _config.Dices.Wolf;
		float now = Server.CurrentTime;
		if (_howlCooldown.TryGetValue(player.SteamID, out float cooldown) && now < cooldown)
		{
			player.PrintToCenterAlert(_localizer["dice_Wolf_howl_cooldown"].Value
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
		float radius = Math.Max(100f, cfg.HowlRadius);
		List<CCSPlayerController> pack = new List<CCSPlayerController>();
		foreach (CCSPlayerController candidate in _players)
		{
			if (candidate == null || !candidate.IsValid || candidate.IsBot || candidate.IsHLTV ||
				((CBaseEntity)candidate).TeamNum != ((CBaseEntity)player).TeamNum)
			{
				continue;
			}
			// 队友必须主动 !rtd pack on 才接受狼嚎；自己的狼嚎始终生效。
			if (candidate.SteamID != player.SteamID &&
				!(RollTheDice.Instance?.IsWolfPackOptIn(candidate.SteamID) ?? false))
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
			pack.Add(candidate);
		}
		if (pack.Count < 2)
		{
			player.PrintToCenterAlert(_localizer["dice_Wolf_howl_no_pack"].Value);
			return;
		}
		float duration = Math.Max(0.5f, cfg.HowlSeconds);
		foreach (CCSPlayerController member in pack)
		{
			DamageBonusManager.Register(member, "WolfHowl", Math.Max(0.05f, cfg.HowlDamage),
				durationSeconds: duration);
			SpeedBonusManager.Register(member, "WolfHowl", Math.Max(0.05f, cfg.HowlSpeed),
				durationSeconds: duration);
			member.PrintToCenterAlert(_localizer["dice_Wolf_howl_buff"].Value
				.Replace("{seconds}", duration.ToString("0")));
		}
		_howlCooldown[player.SteamID] = now + Math.Max(1f, cfg.HowlCooldown);
		player.PrintToCenterAlert(_localizer["dice_Wolf_howl"].Value
			.Replace("{count}", pack.Count.ToString()));
	}

	private void ApplyWolfPackBonuses()
	{
		foreach (CCSPlayerController player in _players.ToList())
		{
			if (!((CEntityInstance)(object)player == (CEntityInstance)null) && ((CEntityInstance)player).IsValid && !((CEntityInstance)(object)player.PlayerPawn?.Value == (CEntityInstance)null) && ((CEntityInstance)player.PlayerPawn.Value).IsValid && !_bonusGranted.Contains(((CBasePlayerController)player).SteamID))
			{
				int num = _players.Count((CCSPlayerController p) =>
					((CEntityInstance)p).IsValid &&
					((CBaseEntity)p).TeamNum == ((CBaseEntity)player).TeamNum &&
					(p.SteamID == player.SteamID ||
					 (RollTheDice.Instance != null && RollTheDice.Instance.IsWolfPackOptIn(p.SteamID))));
				// 狼群数量收益递减，避免 5 只狼直接叠出 5 倍。
				num = Math.Min(num, 3);
				if (DiceSynergy.HasPartner(player, "WolfKing"))
				{
					num++;
				}
				int num2 = _config.Dices.Wolf.HpPerWolf * num;
				int num3 = _config.Dices.Wolf.ArmorPerWolf * num;
				float num4 = _config.Dices.Wolf.DamagePerWolf * (float)num;
				float num5 = _config.Dices.Wolf.SpeedPerWolf * (float)num;
				CCSPlayerPawn value = player.PlayerPawn.Value;
				((CBaseEntity)value).MaxHealth += num2;
				((CBaseEntity)value).Health += num2;
				value.ArmorValue = Math.Min(value.ArmorValue + num3, 100);
				Utilities.SetStateChanged((CBaseEntity)(object)value, "CBaseEntity", "m_iMaxHealth", 0);
				Utilities.SetStateChanged((CBaseEntity)(object)value, "CBaseEntity", "m_iHealth", 0);
				Utilities.SetStateChanged((CBaseEntity)(object)value, "CCSPlayerPawn", "m_ArmorValue", 0);
				DamageBonusManager.Register(player, "Wolf", num4);
				SpeedBonusManager.Register(player, "Wolf", num5);
				_bonusGranted.Add(((CBasePlayerController)player).SteamID);
				player.PrintToCenterAlert($"\ud83d\udc3a 狼群之力！+{num2}HP +{num3}甲 +{(int)(num4 * 100f)}%伤害 +{(int)(num5 * 100f)}%速度！({num}只狼)");
			}
		}
	}
}
