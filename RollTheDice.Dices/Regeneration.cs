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
/// 生命之泉：保留脱战持续回血；按 E 进入 2s 引导，完成时治疗自己和附近队友。
/// 移动/开火/受击会打断引导。
/// </summary>
public class Regeneration : DiceBlueprint
{
	private sealed class ChannelState
	{
		public float Until;
		public float CooldownUntil;
	}

	private readonly Dictionary<CCSPlayerController, float> _lastCombat = new Dictionary<CCSPlayerController, float>();

	private readonly Dictionary<CCSPlayerController, float> _accum = new Dictionary<CCSPlayerController, float>();

	private readonly Dictionary<ulong, ChannelState> _channels = new Dictionary<ulong, ChannelState>();

	private float _lastTick;

	public override string ClassName => "Regeneration";

	public override List<string> Events => new List<string> { "EventPlayerHurt", "EventWeaponFire" };

	public override List<string> Listeners => new List<string> { "OnTick", "OnPlayerButtonsChanged" };

	public Regeneration(PluginConfig globalConfig, MapConfig config, IStringLocalizer localizer)
		: base(globalConfig, config, localizer)
	{
		RollTheDice.LogDebug(_localizer["dice.class.initialize"].Value.Replace("{name}", ClassName) + "\n");
	}

	public override void Add(CCSPlayerController player)
	{
		if (player == null || !player.IsValid || HasPlayer(player.SteamID))
		{
			return;
		}
		base.Add(player);
		if (!HasPlayer(player.SteamID))
		{
			return;
		}
		_lastCombat[player] = Server.CurrentTime;
		_accum[player] = 0f;
		_channels[player.SteamID] = new ChannelState();
		if (DiceSynergy.HasPartner(player, "JumpHeal"))
		{
			DiceSynergy.AnnounceCombo(player, "生命律动", "脱战判定时间减半，回血更频繁！");
		}
	}

	public override void Remove(CCSPlayerController player, DiceRemoveReason reason = DiceRemoveReason.GameLogic)
	{
		if (player != null)
		{
			_lastCombat.Remove(player);
			_accum.Remove(player);
			_channels.Remove(player.SteamID);
		}
		base.Remove(player, reason);
	}

	public override void Reset()
	{
		_players.Clear();
		_lastCombat.Clear();
		_accum.Clear();
		_channels.Clear();
	}

	public override void Destroy()
	{
		Reset();
	}

	public override void OnHolderRemoved(ulong steamId, DiceRemoveReason reason)
	{
		RemoveControllerEntries(_lastCombat, steamId);
		RemoveControllerEntries(_accum, steamId);
		_channels.Remove(steamId);
	}

	public HookResult EventPlayerHurt(EventPlayerHurt @event, GameEventInfo info)
	{
		MarkCombat(@event.Userid);
		CancelChannel(@event.Userid, "受击");
		return HookResult.Continue;
	}

	public HookResult EventWeaponFire(EventWeaponFire @event, GameEventInfo info)
	{
		MarkCombat(@event.Userid);
		CancelChannel(@event.Userid, "开火");
		return HookResult.Continue;
	}

	private void MarkCombat(CCSPlayerController? player)
	{
		if (player != null && player.IsValid && HasPlayer(player.SteamID))
		{
			_lastCombat[player] = Server.CurrentTime;
			_accum[player] = 0f;
		}
	}

	public void OnPlayerButtonsChanged(CCSPlayerController player, PlayerButtons pressed, PlayerButtons released)
	{
		if (player == null || !player.IsValid || (pressed & PlayerButtons.Use) == 0 || !HasPlayer(player.SteamID))
		{
			return;
		}
		ChannelState state = GetChannel(player.SteamID);
		float now = Server.CurrentTime;
		if (now < state.CooldownUntil)
		{
			player.PrintToCenterAlert(_localizer["dice_Regeneration_cooldown"].Value
				.Replace("{seconds}", Math.Ceiling(state.CooldownUntil - now).ToString("0")));
			return;
		}
		if (state.Until > now)
		{
			return;
		}
		float duration = Math.Max(0.5f, _config.Dices.Regeneration.ChannelSeconds);
		state.Until = now + duration;
		player.PrintToCenterAlert(_localizer["dice_Regeneration_channel"].Value
			.Replace("{seconds}", duration.ToString("0.0")));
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
		RegenerationConfig cfg = _config.Dices.Regeneration;
		foreach (CCSPlayerController player in _players.ToList())
		{
			try
			{
				CCSPlayerPawn? pawn = player?.PlayerPawn?.Value;
				if (player == null || !player.IsValid || pawn == null || !((CEntityInstance)pawn).IsValid ||
					((CBaseEntity)pawn).LifeState != 0)
				{
					continue;
				}

				ChannelState channel = GetChannel(player.SteamID);
				if (channel.Until > 0f)
				{
					if (now >= channel.Until)
					{
						CompleteChannel(player, channel, now);
						continue;
					}
					if (IsMoving(pawn))
					{
						CancelChannel(player, "移动");
						continue;
					}
				}

				if (!_lastCombat.TryGetValue(player, out float lastCombat))
				{
					lastCombat = now;
					_lastCombat[player] = now;
				}
				float outOfCombat = cfg.OutOfCombatSeconds;
				if (DiceSynergy.HasPartner(player, "JumpHeal"))
				{
					outOfCombat *= 0.5f;
				}
				if (now - lastCombat < outOfCombat)
				{
					continue;
				}
				float accum = (_accum.TryGetValue(player, out float value) ? value : 0f) + cfg.HealPerSecond * dt;
				int whole = (int)accum;
				if (whole <= 0)
				{
					_accum[player] = accum;
					continue;
				}
				CBaseEntity entity = pawn;
				if (entity.Health < entity.MaxHealth)
				{
					entity.Health = Math.Min(entity.Health + whole, entity.MaxHealth);
					Utilities.SetStateChanged(entity, "CBaseEntity", "m_iHealth", 0);
					accum -= whole;
				}
				_accum[player] = accum;
			}
			catch
			{
				_lastCombat.Remove(player);
				_accum.Remove(player);
			}
		}
	}

	private void CompleteChannel(CCSPlayerController player, ChannelState state, float now)
	{
		state.Until = 0f;
		state.CooldownUntil = now + Math.Max(1f, _config.Dices.Regeneration.ActiveCooldown);
		int healed = HealArea(player, _config.Dices.Regeneration.ActiveHeal, _config.Dices.Regeneration.ActiveRadius);
		string text = _localizer["dice_Regeneration_complete"].Value.Replace("{count}", healed.ToString());
		player.PrintToCenterAlert(text);
		player.PrintToChat(_localizer["command.prefix"].Value + text);
	}

	private void CancelChannel(CCSPlayerController? player, string reason)
	{
		if (player == null || !player.IsValid || !HasPlayer(player.SteamID))
		{
			return;
		}
		ChannelState state = GetChannel(player.SteamID);
		if (state.Until <= 0f)
		{
			return;
		}
		state.Until = 0f;
		state.CooldownUntil = Server.CurrentTime + 2f;
		player.PrintToCenterAlert(_localizer["dice_Regeneration_cancel"].Value.Replace("{reason}", reason));
	}

	private int HealArea(CCSPlayerController source, int amount, float radius)
	{
		CCSPlayerPawn? sourcePawn = source.PlayerPawn?.Value;
		Vector? origin = sourcePawn != null && ((CEntityInstance)sourcePawn).IsValid
			? ((CBaseEntity)sourcePawn).AbsOrigin
			: null;
		if (origin == null || amount <= 0)
		{
			return 0;
		}
		float range = Math.Max(50f, radius);
		int healed = 0;
		foreach (CCSPlayerController candidate in Utilities.GetPlayers())
		{
			if (candidate == null || !candidate.IsValid || candidate.IsBot || candidate.IsHLTV ||
				((CBaseEntity)candidate).TeamNum != ((CBaseEntity)source).TeamNum)
			{
				continue;
			}
			CCSPlayerPawn? pawn = candidate.PlayerPawn?.Value;
			if (pawn == null || !((CEntityInstance)pawn).IsValid || ((CBaseEntity)pawn).LifeState != 0)
			{
				continue;
			}
			Vector? position = ((CBaseEntity)pawn).AbsOrigin;
			if (position == null || Vectors.GetDistance(origin, position) > range)
			{
				continue;
			}
			if (Heal(pawn, amount))
			{
				healed++;
			}
		}
		return healed;
	}

	private static bool Heal(CCSPlayerPawn pawn, int amount)
	{
		CBaseEntity entity = pawn;
		if (amount <= 0 || entity.Health >= entity.MaxHealth)
		{
			return false;
		}
		entity.Health = Math.Min(entity.Health + amount, entity.MaxHealth);
		Utilities.SetStateChanged(entity, "CBaseEntity", "m_iHealth", 0);
		return true;
	}

	private static bool IsMoving(CCSPlayerPawn pawn)
	{
		Vector? velocity = ((CBaseEntity)pawn).AbsVelocity;
		if (velocity == null)
		{
			return false;
		}
		return velocity.X * velocity.X + velocity.Y * velocity.Y > 100f * 100f;
	}

	private ChannelState GetChannel(ulong steamId)
	{
		if (!_channels.TryGetValue(steamId, out ChannelState? state))
		{
			state = new ChannelState();
			_channels[steamId] = state;
		}
		return state;
	}
}
