using System;
using System.Collections.Generic;
using System.Linq;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;
using Microsoft.Extensions.Localization;
using RollTheDice.Configs;
using RollTheDice.Enums;
using RollTheDice.Utils;

namespace RollTheDice.Dices;

/// <summary>
/// 疾风步 IncreaseSpeed：持续移动时移速递增到上限；受到伤害立即清零。
/// </summary>
public class IncreaseSpeed : DiceBlueprint
{
	private const float MoveSpeedThreshold = 30f;

	private readonly Dictionary<CCSPlayerController, float> _bonus = new Dictionary<CCSPlayerController, float>();

	private readonly Dictionary<CCSPlayerController, float> _dashCooldown = new Dictionary<CCSPlayerController, float>();

	private float _lastTick;

	public override string ClassName => "IncreaseSpeed";

	public override List<string> Events => new List<string> { "EventPlayerHurt" };

	public override List<string> Listeners => new List<string> { "OnTick", "OnPlayerButtonsChanged" };

	public IncreaseSpeed(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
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
		_bonus[player] = 0f;
		_dashCooldown[player] = 0f;
		SpeedBonusManager.Register(player, ClassName, 0f);
		WriteSpeed(player);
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
		SpeedBonusManager.Unregister(player, ClassName);
		SpeedBonusManager.Unregister(player, "IncreaseSpeedDash");
		_bonus.Remove(player);
		_dashCooldown.Remove(player);
		_players.Remove(player);
		WriteSpeed(player);
	}

	public override void OnHolderRemoved(ulong steamId, DiceRemoveReason reason)
	{
		SpeedBonusManager.UnregisterBySteamId(steamId, ClassName);
		SpeedBonusManager.UnregisterBySteamId(steamId, "IncreaseSpeedDash");
		RemoveControllerEntries(_dashCooldown, steamId);
		RemoveControllerEntries(_bonus, steamId);
	}

	public override void Reset()
	{
		foreach (CCSPlayerController player in _players.ToList())
		{
			SpeedBonusManager.Unregister(player, ClassName);
			SpeedBonusManager.Unregister(player, "IncreaseSpeedDash");
			WriteSpeed(player);
		}
		_players.Clear();
		_bonus.Clear();
		_dashCooldown.Clear();
	}

	public override void Destroy()
	{
		Reset();
	}

	public HookResult EventPlayerHurt(EventPlayerHurt @event, GameEventInfo info)
	{
		CCSPlayerController player = @event.Userid;
		if (player == null || !player.IsValid || !_players.Contains(player))
		{
			return HookResult.Continue;
		}
		if (_bonus.TryGetValue(player, out float current) && current != 0f)
		{
			_bonus[player] = 0f;
			SpeedBonusManager.Register(player, ClassName, 0f);
			SpeedBonusManager.Unregister(player, "IncreaseSpeedDash");
			WriteSpeed(player);
		}
		return HookResult.Continue;
	}

	public void OnPlayerButtonsChanged(CCSPlayerController player, PlayerButtons pressed, PlayerButtons released)
	{
		if (player == null || !player.IsValid || (pressed & PlayerButtons.Use) == 0 || !HasPlayer(player.SteamID))
		{
			return;
		}
		IncreaseSpeedConfig cfg = _config.Dices.IncreaseSpeed;
		float now = Server.CurrentTime;
		if (_dashCooldown.TryGetValue(player, out float cooldown) && now < cooldown)
		{
			player.PrintToCenterAlert(_localizer["dice_IncreaseSpeed_dash_cooldown"].Value
				.Replace("{seconds}", Math.Ceiling(cooldown - now).ToString("0")));
			return;
		}
		if (!_bonus.TryGetValue(player, out float current) || current < cfg.DashThreshold)
		{
			player.PrintToCenterAlert(_localizer["dice_IncreaseSpeed_dash_low"].Value);
			return;
		}
		CCSPlayerPawn? pawn = player.PlayerPawn?.Value;
		if (pawn == null || !((CEntityInstance)pawn).IsValid || ((CBaseEntity)pawn).LifeState != 0)
		{
			return;
		}
		Vector? velocity = ((CBaseEntity)pawn).AbsVelocity;
		float horizontal = velocity == null ? 0f : MathF.Sqrt(velocity.X * velocity.X + velocity.Y * velocity.Y);
		if (horizontal <= MoveSpeedThreshold)
		{
			player.PrintToCenterAlert(_localizer["dice_IncreaseSpeed_dash_move"].Value);
			return;
		}
		float cost = Math.Min(Math.Max(0f, cfg.DashCost), current);
		_bonus[player] = Math.Max(0f, current - cost);
		SpeedBonusManager.Register(player, ClassName, _bonus[player]);
		SpeedBonusManager.Register(player, "IncreaseSpeedDash", Math.Max(0.1f, cfg.DashBonus),
			durationSeconds: Math.Max(0.1f, cfg.DashSeconds));
		_dashCooldown[player] = now + Math.Max(0.5f, cfg.DashCooldown);
		WriteSpeed(player);
		player.PrintToCenterAlert(_localizer["dice_IncreaseSpeed_dash"].Value);
	}

	public void OnTick()
	{
		if (_players.Count == 0)
		{
			return;
		}
		float now = Server.CurrentTime;
		float dt = (_lastTick <= 0f) ? 0f : Math.Min(now - _lastTick, 0.25f);
		_lastTick = now;
		if (dt <= 0f)
		{
			return;
		}
		IncreaseSpeedConfig cfg = _config.Dices.IncreaseSpeed;
		foreach (CCSPlayerController player in _players.ToList())
		{
			try
			{
				CCSPlayerPawn pawn = player?.PlayerPawn?.Value;
				if (player == null || !player.IsValid || pawn == null || !pawn.IsValid || ((CBaseEntity)pawn).LifeState != 0)
				{
					continue;
				}
				if (!_bonus.TryGetValue(player, out float current))
				{
					current = 0f;
				}
				CBaseEntity entity = pawn;
				Vector velocity = entity.AbsVelocity;
				float horizontal = (velocity == null) ? 0f : MathF.Sqrt(velocity.X * velocity.X + velocity.Y * velocity.Y);
				// 每 tick 同步一次，保证临时 dash source 到期后 VelocityModifier 会回落。
				WriteSpeed(player);
				if (horizontal <= MoveSpeedThreshold)
				{
					continue;
				}
				float next = Math.Min(current + cfg.GainPerSecond * dt, cfg.MaxBonus);
				if (Math.Abs(next - current) > 0.005f)
				{
					_bonus[player] = next;
					SpeedBonusManager.Register(player, ClassName, next);
					WriteSpeed(player);
				}
			}
			catch
			{
				_bonus.Remove(player);
			}
		}
	}

	private static void WriteSpeed(CCSPlayerController player)
	{
		CCSPlayerPawn pawn = player?.PlayerPawn?.Value;
		if (pawn == null || !pawn.IsValid)
		{
			return;
		}
		pawn.VelocityModifier = 1f + SpeedBonusManager.GetEffective(player, 100f);
		Utilities.SetStateChanged(pawn, "CCSPlayerPawn", "m_flVelocityModifier", 0);
	}
}
