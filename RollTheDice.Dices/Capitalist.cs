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
/// 资本家 Capitalist：存活时每 interval 秒把收益存进"投资账户"，不直接进钱包。
/// 击杀时按 1.5 倍结算，死亡损失 50%，回合结束全额结算。
/// 从纯挂机经济改成"何时兑现"的决策。
/// </summary>
public class Capitalist : DiceBlueprint
{
	private readonly Dictionary<CCSPlayerController, float> _nextTick = new Dictionary<CCSPlayerController, float>();

	private readonly Dictionary<CCSPlayerController, int> _account = new Dictionary<CCSPlayerController, int>();

	public override string ClassName => "Capitalist";

	public override List<string> Listeners => new List<string> { "OnTick" };

	public override List<string> Events => new List<string> { "EventPlayerDeath" };

	public Capitalist(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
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
		_nextTick[player] = Server.CurrentTime + _config.Dices.Capitalist.Interval;
		_account[player] = 0;
		if (DiceSynergy.HasPartner(player, "Bounty"))
		{
			DiceSynergy.AnnounceCombo(player, "赏金猎人", "资本利息×2");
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
		// 回合结束/卸载时全额结算，避免账户凭空消失；死亡路径已由 EventPlayerDeath 结算。
		Settle(player, 1f, "回合结算");
		_nextTick.Remove(player);
		_account.Remove(player);
		_players.Remove(player);
	}

	public override void Reset()
	{
		foreach (CCSPlayerController player in _players.ToList())
		{
			Settle(player, 1f, "回合结算");
		}
		_nextTick.Clear();
		_account.Clear();
		_players.Clear();
	}

	public override void Destroy()
	{
		Reset();
	}

	public HookResult EventPlayerDeath(EventPlayerDeath @event, GameEventInfo info)
	{
		CCSPlayerController? attacker = @event.Attacker;
		CCSPlayerController? victim = @event.Userid;
		if (attacker != null && attacker.IsValid && _players.Contains(attacker))
		{
			Settle(attacker, Math.Max(1f, _config.Dices.Capitalist.KillSettleMultiplier), "击杀兑现");
		}
		if (victim != null && victim.IsValid && _players.Contains(victim))
		{
			float keep = Math.Clamp(1f - _config.Dices.Capitalist.DeathLossPercent, 0f, 1f);
			Settle(victim, keep, "阵亡损失");
		}
		return HookResult.Continue;
	}

	public void OnTick()
	{
		if (_players.Count == 0)
		{
			return;
		}
		CapitalistConfig cfg = _config.Dices.Capitalist;
		float now = Server.CurrentTime;
		foreach (CCSPlayerController player in _players.ToList())
		{
			CCSPlayerPawn? pawn = player?.PlayerPawn?.Value;
			if (player == null || !player.IsValid || pawn == null || !pawn.IsValid || pawn.LifeState != 0)
			{
				continue;
			}
			if (!_nextTick.TryGetValue(player, out float next) || now < next)
			{
				continue;
			}
			_nextTick[player] = now + cfg.Interval;
			int account = _account.TryGetValue(player, out int current) ? current : 0;
			if (account >= cfg.MaxTotal || player.InGameMoneyServices == null)
			{
				continue;
			}
			int amount = Math.Min(cfg.AmountPerTick, cfg.MaxTotal - account);
			if (DiceSynergy.HasPartner(player, "Bounty"))
			{
				amount *= 2;
			}
			_account[player] = account + amount;
		}
	}

	/// <summary>把投资账户按倍率兑现到钱包；multiplier=1 是全额，0.5 是死亡损失后剩余。</summary>
	private void Settle(CCSPlayerController? player, float multiplier, string reason)
	{
		if (player == null || !player.IsValid || !_account.TryGetValue(player, out int account) || account <= 0)
		{
			return;
		}
		_account[player] = 0;
		if (player.InGameMoneyServices == null)
		{
			return;
		}
		int payout = Math.Max(0, (int)MathF.Round(account * multiplier));
		if (payout <= 0)
		{
			return;
		}
		player.InGameMoneyServices.Account += payout;
		Utilities.SetStateChanged(player, "CCSPlayerController", "m_pInGameMoneyServices", 0);
		player.PrintToCenterAlert($"💰 {reason}：投资账户 ${account} → 兑现 ${payout}");
	}
}
