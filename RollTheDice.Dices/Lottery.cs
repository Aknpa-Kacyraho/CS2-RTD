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
/// 彩票 Lottery：按 E 押注 $500，本回合达到击杀要求返还 $1500；否则失去押注。
/// 从"全员随机加钱"改成玩家自己决定是否下注的风险回报。
/// </summary>
public class Lottery : DiceBlueprint
{
	private readonly Dictionary<CCSPlayerController, bool> _bet = new Dictionary<CCSPlayerController, bool>();

	private readonly Dictionary<CCSPlayerController, int> _kills = new Dictionary<CCSPlayerController, int>();

	public override string ClassName => "Lottery";

	public override List<string> Listeners => new List<string> { "OnPlayerButtonsChanged" };

	public override List<string> Events => new List<string> { "EventPlayerDeath" };

	public Lottery(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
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
		_bet[player] = false;
		_kills[player] = 0;
		if (DiceSynergy.HasPartner(player, "Lucky"))
		{
			DiceSynergy.AnnounceCombo(player, "彩票", "中奖返还翻倍");
		}
		NotifyPlayers(player, ClassName, new Dictionary<string, string>
		{
			{
				"playerName",
				((CBasePlayerController)player).PlayerName
			}
		});
		player.PrintToCenterAlert($"🎟 彩票：按 E 押注 ${_config.Dices.Lottery.BetCost}，本回合击杀 {_config.Dices.Lottery.KillsRequired} 人返还 ${_config.Dices.Lottery.BetPayout}");
	}

	public override void Remove(CCSPlayerController player, DiceRemoveReason reason = DiceRemoveReason.GameLogic)
	{
		Settle(player);
		_bet.Remove(player);
		_kills.Remove(player);
		_players.Remove(player);
	}

	public override void OnHolderRemoved(ulong steamId, DiceRemoveReason reason)
	{
		CCSPlayerController? player = Utilities.GetPlayers().FirstOrDefault(p => p != null && p.IsValid && p.SteamID == steamId);
		if (player != null)
		{
			Settle(player);
		}
		_bet.Keys.Where(p => p == null || !p.IsValid || p.SteamID == steamId).ToList().ForEach(p => _bet.Remove(p));
		_kills.Keys.Where(p => p == null || !p.IsValid || p.SteamID == steamId).ToList().ForEach(p => _kills.Remove(p));
	}

	public override void Reset()
	{
		foreach (CCSPlayerController player in _players.ToList())
		{
			Settle(player);
		}
		_bet.Clear();
		_kills.Clear();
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
		LotteryConfig cfg = _config.Dices.Lottery;
		if (_bet.TryGetValue(player, out bool bet) && bet)
		{
			player.PrintToCenterAlert($"🎟 已押注 ${cfg.BetCost}，当前击杀 {_kills.GetValueOrDefault(player)}/{cfg.KillsRequired}");
			return;
		}
		if (player.InGameMoneyServices == null || player.InGameMoneyServices.Account < cfg.BetCost)
		{
			player.PrintToCenterAlert($"🎟 资金不足：需要 ${cfg.BetCost}");
			return;
		}
		player.InGameMoneyServices.Account -= cfg.BetCost;
		Utilities.SetStateChanged(player, "CCSPlayerController", "m_pInGameMoneyServices", 0);
		_bet[player] = true;
		_kills[player] = 0;
		player.PrintToCenterAlert($"🎟 已押注 ${cfg.BetCost}：击杀 {cfg.KillsRequired} 人返还 ${cfg.BetPayout}");
	}

	public HookResult EventPlayerDeath(EventPlayerDeath @event, GameEventInfo info)
	{
		CCSPlayerController? attacker = @event.Attacker;
		CCSPlayerController? victim = @event.Userid;
		if (attacker == null || !attacker.IsValid || victim == null || !victim.IsValid)
		{
			return HookResult.Continue;
		}
		if (attacker == victim || !_players.Contains(attacker) || attacker.TeamNum == victim.TeamNum)
		{
			return HookResult.Continue;
		}
		if (!_bet.TryGetValue(attacker, out bool bet) || !bet)
		{
			return HookResult.Continue;
		}
		_kills[attacker] = _kills.GetValueOrDefault(attacker) + 1;
		attacker.PrintToCenterAlert($"🎟 押注击杀 {_kills[attacker]}/{_config.Dices.Lottery.KillsRequired}");
		return HookResult.Continue;
	}

	private void Settle(CCSPlayerController player)
	{
		if (player == null || !player.IsValid || !_bet.TryGetValue(player, out bool bet) || !bet)
		{
			return;
		}
		LotteryConfig cfg = _config.Dices.Lottery;
		int kills = _kills.GetValueOrDefault(player);
		_bet[player] = false;
		_kills[player] = 0;
		if (kills < Math.Max(1, cfg.KillsRequired) || player.InGameMoneyServices == null)
		{
			player.PrintToCenterAlert("🎟 未达成击杀要求，押注损失");
			return;
		}
		int payout = Math.Max(0, cfg.BetPayout);
		if (DiceSynergy.HasPartner(player, "Lucky"))
		{
			payout *= 2;
		}
		player.InGameMoneyServices.Account += payout;
		Utilities.SetStateChanged(player, "CCSPlayerController", "m_pInGameMoneyServices", 0);
		player.PrintToCenterAlert($"🎟 中奖！返还 ${payout}");
	}
}
