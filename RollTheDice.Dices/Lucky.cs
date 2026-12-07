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
/// 幸运星 Lucky：每 N 秒获得 1 枚幸运币（最多 5），按 E 一次性兑现。
/// 每枚幸运币给钱，并随机附带速度/伤害/回血/护甲 buff。
/// </summary>
public class Lucky : DiceBlueprint
{
	private readonly Dictionary<CCSPlayerController, int> _coins = new Dictionary<CCSPlayerController, int>();

	private readonly Dictionary<CCSPlayerController, float> _nextCoin = new Dictionary<CCSPlayerController, float>();

	private readonly Dictionary<CCSPlayerController, (float EndTime, float Multiplier, string Type)> _activeBuffs = new Dictionary<CCSPlayerController, (float, float, string)>();

	private readonly Random _random = new Random(Guid.NewGuid().GetHashCode());

	public override string ClassName => "Lucky";

	public override List<string> Listeners => new List<string> { "OnTick", "OnPlayerButtonsChanged" };

	public Lucky(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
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
		_coins[player] = 0;
		_nextCoin[player] = Server.CurrentTime + RandomInterval();
		if (DiceSynergy.HasPartner(player, "Lottery"))
		{
			DiceSynergy.AnnounceCombo(player, "彩票", "幸运币兑现时额外抽一次");
		}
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
		UnregisterBuffs(player);
		_coins.Remove(player);
		_nextCoin.Remove(player);
		_activeBuffs.Remove(player);
		_players.Remove(player);
	}

	public override void OnHolderRemoved(ulong steamId, DiceRemoveReason reason)
	{
		CCSPlayerController? player = Utilities.GetPlayers().FirstOrDefault(p => p != null && p.IsValid && p.SteamID == steamId);
		if (player != null)
		{
			UnregisterBuffs(player);
		}
		_coins.Keys.Where(p => p == null || !p.IsValid || p.SteamID == steamId).ToList().ForEach(p => _coins.Remove(p));
		_nextCoin.Keys.Where(p => p == null || !p.IsValid || p.SteamID == steamId).ToList().ForEach(p => _nextCoin.Remove(p));
		_activeBuffs.Keys.Where(p => p == null || !p.IsValid || p.SteamID == steamId).ToList().ForEach(p => _activeBuffs.Remove(p));
	}

	public override void Reset()
	{
		foreach (CCSPlayerController player in _players.ToList())
		{
			UnregisterBuffs(player);
		}
		_coins.Clear();
		_nextCoin.Clear();
		_activeBuffs.Clear();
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
		LuckyConfig cfg = _config.Dices.Lucky;
		// 过期 buff 清理
		foreach (CCSPlayerController player in _activeBuffs.Keys.ToList())
		{
			if (_activeBuffs.TryGetValue(player, out var buff) && now >= buff.EndTime)
			{
				UnregisterBuffs(player);
			}
		}
		foreach (CCSPlayerController player in _players.ToList())
		{
			CCSPlayerPawn? pawn = player?.PlayerPawn?.Value;
			if (player == null || !player.IsValid || pawn == null || !pawn.IsValid || pawn.LifeState != 0)
			{
				continue;
			}
			int coins = _coins.TryGetValue(player, out int c) ? c : 0;
			if (coins >= Math.Max(1, cfg.MaxCoins))
			{
				continue;
			}
			float next = _nextCoin.TryGetValue(player, out float n) ? n : now;
			if (now < next)
			{
				continue;
			}
			coins++;
			_coins[player] = coins;
			_nextCoin[player] = now + RandomInterval();
			player.PrintToCenterAlert($"🍀 幸运币 {coins}/{cfg.MaxCoins}（按 E 兑现）");
		}
	}

	public void OnPlayerButtonsChanged(CCSPlayerController player, PlayerButtons pressed, PlayerButtons released)
	{
		if (player == null || !player.IsValid || (pressed & PlayerButtons.Use) == 0 || !HasPlayer(player.SteamID))
		{
			return;
		}
		LuckyConfig cfg = _config.Dices.Lucky;
		int coins = _coins.TryGetValue(player, out int c) ? c : 0;
		if (coins <= 0)
		{
			player.PrintToCenterAlert("🍀 还没有幸运币");
			return;
		}
		_coins[player] = 0;
		int draws = coins + (DiceSynergy.HasPartner(player, "Lottery") ? 1 : 0);
		int money = Math.Max(0, cfg.CoinMoney) * coins;
		if (player.InGameMoneyServices != null && money > 0)
		{
			player.InGameMoneyServices.Account += money;
			Utilities.SetStateChanged(player, "CCSPlayerController", "m_pInGameMoneyServices", 0);
		}
		List<string> results = new List<string>();
		for (int i = 0; i < draws; i++)
		{
			int roll = _random.Next(0, 4);
			switch (roll)
			{
				case 0:
					ApplyBuff(player, "speed", 0.2f, 5f);
					results.Add("加速");
					break;
				case 1:
					ApplyBuff(player, "damage", 0.2f, 5f);
					results.Add("增伤");
					break;
				case 2:
					Heal(player, 20);
					results.Add("回血");
					break;
				default:
					Armor(player, 20);
					results.Add("护甲");
					break;
			}
		}
		player.PrintToCenterAlert($"🍀 兑现 {coins} 枚：+${money}，{string.Join("/", results)}");
	}

	private void ApplyBuff(CCSPlayerController player, string type, float amount, float seconds)
	{
		UnregisterBuffs(player);
		if (type == "speed")
		{
			SpeedBonusManager.Register(player, "Lucky", amount, durationSeconds: seconds);
		}
		else
		{
			DamageBonusManager.Register(player, "Lucky", amount, durationSeconds: seconds);
		}
		_activeBuffs[player] = (Server.CurrentTime + seconds, amount, type);
	}

	private void UnregisterBuffs(CCSPlayerController player)
	{
		if (player == null || !player.IsValid)
		{
			return;
		}
		SpeedBonusManager.Unregister(player, "Lucky");
		DamageBonusManager.Unregister(player, "Lucky");
		CCSPlayerPawn? pawn = player.PlayerPawn?.Value;
		if (pawn != null && pawn.IsValid)
		{
			pawn.VelocityModifier = 1f + SpeedBonusManager.GetEffective(player);
			Utilities.SetStateChanged(pawn, "CCSPlayerPawn", "m_flVelocityModifier", 0);
		}
	}

	private static void Heal(CCSPlayerController player, int amount)
	{
		CCSPlayerPawn? pawn = player?.PlayerPawn?.Value;
		if (pawn == null || !pawn.IsValid)
		{
			return;
		}
		pawn.Health = Math.Min(pawn.Health + amount, pawn.MaxHealth);
		Utilities.SetStateChanged(pawn, "CBaseEntity", "m_iHealth", 0);
	}

	private static void Armor(CCSPlayerController player, int amount)
	{
		CCSPlayerPawn? pawn = player?.PlayerPawn?.Value;
		if (pawn == null || !pawn.IsValid)
		{
			return;
		}
		pawn.ArmorValue = Math.Min(100, pawn.ArmorValue + amount);
		Utilities.SetStateChanged(pawn, "CCSPlayerPawn", "m_ArmorValue", 0);
	}

	private float RandomInterval()
	{
		LuckyConfig cfg = _config.Dices.Lucky;
		return Math.Max(1f, cfg.IntervalMin + (float)_random.NextDouble() * Math.Max(0f, cfg.IntervalMax - cfg.IntervalMin));
	}
}
