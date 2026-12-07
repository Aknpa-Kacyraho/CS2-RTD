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
/// 银行 Bank：按 E 主动给队内最穷的队友发钱，自己获得利息；CD 15s。
/// 从每 15 秒自动发钱改成由玩家决定时机的团队经济。
/// </summary>
public class Bank : DiceBlueprint
{
	private readonly Dictionary<CCSPlayerController, float> _cooldownUntil = new Dictionary<CCSPlayerController, float>();

	public override string ClassName => "Bank";

	public override List<string> Listeners => new List<string> { "OnPlayerButtonsChanged" };

	public Bank(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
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
		_cooldownUntil[player] = 0f;
		if (DiceSynergy.HasPartner(player, "Miser"))
		{
			DiceSynergy.AnnounceCombo(player, "资本家", "注资金额翻倍");
		}
		NotifyPlayers(player, ClassName, new Dictionary<string, string>
		{
			{
				"playerName",
				((CBasePlayerController)player).PlayerName
			}
		});
		player.PrintToCenterAlert("🏦 银行：按 E 给最穷队友发钱，自己获得利息");
	}

	public override void Remove(CCSPlayerController player, DiceRemoveReason reason = DiceRemoveReason.GameLogic)
	{
		_cooldownUntil.Remove(player);
		_players.Remove(player);
	}

	public override void Reset()
	{
		_cooldownUntil.Clear();
		_players.Clear();
	}

	public override void Destroy()
	{
		Reset();
	}

	public void OnPlayerButtonsChanged(CCSPlayerController player, PlayerButtons pressed, PlayerButtons released)
	{
		if (player == null || !player.IsValid || (pressed & PlayerButtons.Use) == 0 || !HasPlayer(player.SteamID))
		{
			return;
		}
		BankConfig cfg = _config.Dices.Bank;
		float now = Server.CurrentTime;
		if (_cooldownUntil.TryGetValue(player, out float cooldown) && now < cooldown)
		{
			player.PrintToCenterAlert($"🏦 银行冷却中：{Math.Ceiling(cooldown - now):0}s");
			return;
		}
		List<CCSPlayerController> teammates = Utilities.GetPlayers()
			.Where(p => p != null && p.IsValid && !p.IsHLTV && p != player &&
				p.TeamNum == player.TeamNum &&
				p.PlayerPawn?.Value != null && p.PlayerPawn.Value.IsValid && p.PlayerPawn.Value.LifeState == 0)
			.OrderBy(p => p.InGameMoneyServices?.Account ?? 0)
			.ToList();
		if (teammates.Count == 0)
		{
			player.PrintToCenterAlert("🏦 附近没有可资助的队友");
			return;
		}
		int count = Math.Min(Math.Max(1, cfg.TeammatesCount), teammates.Count);
		int amount = Math.Max(0, cfg.Amount);
		if (DiceSynergy.HasPartner(player, "Miser"))
		{
			amount *= 2;
		}
		int given = 0;
		for (int i = 0; i < count; i++)
		{
			CCSPlayerController target = teammates[i];
			if (target.InGameMoneyServices == null)
			{
				continue;
			}
			target.InGameMoneyServices.Account += amount;
			Utilities.SetStateChanged(target, "CCSPlayerController", "m_pInGameMoneyServices", 0);
			target.PrintToChat($" {_localizer["command.prefix"].Value}🏦 银行资助 +${amount}");
			given++;
		}
		if (given == 0)
		{
			return;
		}
		if (player.InGameMoneyServices != null && cfg.Interest > 0)
		{
			player.InGameMoneyServices.Account += cfg.Interest;
			Utilities.SetStateChanged(player, "CCSPlayerController", "m_pInGameMoneyServices", 0);
		}
		_cooldownUntil[player] = now + Math.Max(1f, cfg.Cooldown);
		player.PrintToCenterAlert($"🏦 资助 {given} 名队友，利息 +${cfg.Interest}");
	}
}
