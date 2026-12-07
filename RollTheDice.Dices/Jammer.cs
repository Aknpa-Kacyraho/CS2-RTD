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
/// 干扰器 Jammer：被动移速 +10%；按 E 开启 3 秒范围 HUD 干扰，CD 20s。
/// 从整回合永久屏蔽敌方 HUD 改成有窗口、可恢复的战术干扰。
/// </summary>
public class Jammer : DiceBlueprint
{
	private const uint HIDE_VISUAL_ONLY = 12593u;

	private readonly Dictionary<CCSPlayerController, uint> _originalHUDs = new Dictionary<CCSPlayerController, uint>();

	private readonly Dictionary<CCSPlayerController, float> _activeUntil = new Dictionary<CCSPlayerController, float>();

	private readonly Dictionary<CCSPlayerController, float> _cooldownUntil = new Dictionary<CCSPlayerController, float>();

	public override string ClassName => "Jammer";

	public override List<string> Listeners => new List<string> { "OnTick", "OnPlayerButtonsChanged" };

	public Jammer(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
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
		_activeUntil[player] = 0f;
		_cooldownUntil[player] = 0f;
		SpeedBonusManager.Register(player, "Jammer", Math.Max(0f, _config.Dices.Jammer.SpeedMultiplier - 1f));
		NotifyPlayers(player, ClassName, new Dictionary<string, string>
		{
			{
				"playerName",
				((CBasePlayerController)player).PlayerName
			}
		});
		player.PrintToCenterAlert("📡 干扰器：按 E 开启 3 秒范围 HUD 干扰");
	}

	public override void Remove(CCSPlayerController player, DiceRemoveReason reason = DiceRemoveReason.GameLogic)
	{
		RestoreAllHUDs();
		SpeedBonusManager.Unregister(player, "Jammer");
		_activeUntil.Remove(player);
		_cooldownUntil.Remove(player);
		_players.Remove(player);
	}

	public override void Reset()
	{
		RestoreAllHUDs();
		foreach (CCSPlayerController player in _players.ToList())
		{
			SpeedBonusManager.Unregister(player, "Jammer");
		}
		_activeUntil.Clear();
		_cooldownUntil.Clear();
		_players.Clear();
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
		float now = Server.CurrentTime;
		foreach (CCSPlayerController player in _players.ToList())
		{
			CCSPlayerPawn? pawn = player?.PlayerPawn?.Value;
			if (player == null || !player.IsValid || pawn == null || !pawn.IsValid || pawn.LifeState != 0)
			{
				continue;
			}
			if (_activeUntil.TryGetValue(player, out float until) && until > 0f && now >= until)
			{
				_activeUntil[player] = 0f;
				RestoreAllHUDs();
				player.PrintToCenterAlert("📡 干扰结束");
			}
			float effective = SpeedBonusManager.GetEffective(player);
			pawn.VelocityModifier = 1f + effective;
			Utilities.SetStateChanged(pawn, "CCSPlayerPawn", "m_flVelocityModifier", 0);
		}
	}

	public void OnPlayerButtonsChanged(CCSPlayerController player, PlayerButtons pressed, PlayerButtons released)
	{
		if (player == null || !player.IsValid || (pressed & PlayerButtons.Use) == 0 || !HasPlayer(player.SteamID))
		{
			return;
		}
		JammerConfig cfg = _config.Dices.Jammer;
		float now = Server.CurrentTime;
		if (_cooldownUntil.TryGetValue(player, out float cooldown) && now < cooldown)
		{
			player.PrintToCenterAlert($"📡 干扰冷却中：{Math.Ceiling(cooldown - now):0}s");
			return;
		}
		RestoreAllHUDs();
		int affected = 0;
		foreach (CCSPlayerController enemy in Utilities.GetPlayers())
		{
			if (enemy == null || !enemy.IsValid || enemy.IsBot || enemy.IsHLTV || enemy == player || enemy.TeamNum == player.TeamNum)
			{
				continue;
			}
			CCSPlayerPawn? pawn = enemy.PlayerPawn?.Value;
			if (pawn == null || !pawn.IsValid || pawn.LifeState != 0)
			{
				continue;
			}
			_originalHUDs[enemy] = pawn.HideHUD;
			pawn.HideHUD |= HIDE_VISUAL_ONLY;
			Utilities.SetStateChanged(pawn, "CBasePlayerPawn", "m_iHideHUD", 0);
			affected++;
		}
		_activeUntil[player] = now + Math.Max(1f, cfg.ActiveSeconds);
		_cooldownUntil[player] = _activeUntil[player] + Math.Max(1f, cfg.Cooldown);
		player.PrintToCenterAlert($"📡 干扰 {affected} 名敌人 {cfg.ActiveSeconds:0}s");
	}

	private void RestoreAllHUDs()
	{
		foreach (KeyValuePair<CCSPlayerController, uint> original in _originalHUDs)
		{
			CCSPlayerController enemy = original.Key;
			CCSPlayerPawn? pawn = enemy?.PlayerPawn?.Value;
			if (enemy == null || !enemy.IsValid || pawn == null || !pawn.IsValid)
			{
				continue;
			}
			pawn.HideHUD = original.Value;
			Utilities.SetStateChanged(pawn, "CBasePlayerPawn", "m_iHideHUD", 0);
		}
		_originalHUDs.Clear();
	}
}
