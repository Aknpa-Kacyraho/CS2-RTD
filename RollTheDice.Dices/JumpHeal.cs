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
/// 跳跳糖 JumpHeal：移动积累动能，落地按动能档位回血；满动能额外短暂加速。
/// 从"每次落地固定回血"改成"移动-落地"的节奏资源。
/// </summary>
public class JumpHeal : DiceBlueprint
{
	private readonly Dictionary<CCSPlayerController, bool> _wasOnGround = new Dictionary<CCSPlayerController, bool>();

	private readonly Dictionary<CCSPlayerController, float> _momentum = new Dictionary<CCSPlayerController, float>();

	private readonly Dictionary<CCSPlayerController, float> _stillTime = new Dictionary<CCSPlayerController, float>();

	private readonly Dictionary<CCSPlayerController, float> _lastRelease = new Dictionary<CCSPlayerController, float>();

	private readonly Dictionary<CCSPlayerController, int> _healedThisRound = new Dictionary<CCSPlayerController, int>();

	private float _lastTick;

	public override string ClassName => "JumpHeal";

	public override List<string> Listeners => new List<string> { "OnTick" };

	public JumpHeal(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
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
		_wasOnGround[player] = true;
		_momentum[player] = 0f;
		_stillTime[player] = 0f;
		_lastRelease[player] = 0f;
		_healedThisRound[player] = 0;
		if (DiceSynergy.HasPartner(player, "Regeneration"))
		{
			DiceSynergy.AnnounceCombo(player, "生命之泉", "动能回复量提高");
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
		_wasOnGround.Remove(player);
		_momentum.Remove(player);
		_stillTime.Remove(player);
		_lastRelease.Remove(player);
		_healedThisRound.Remove(player);
		SpeedBonusManager.Unregister(player, "JumpHealKinetic");
		_players.Remove(player);
	}

	public override void Reset()
	{
		foreach (CCSPlayerController player in _players.ToList())
		{
			SpeedBonusManager.Unregister(player, "JumpHealKinetic");
		}
		_wasOnGround.Clear();
		_momentum.Clear();
		_stillTime.Clear();
		_lastRelease.Clear();
		_healedThisRound.Clear();
		_players.Clear();
		_lastTick = 0f;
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
		JumpHealConfig cfg = _config.Dices.JumpHeal;
		float now = Server.CurrentTime;
		float dt = _lastTick <= 0f ? 0f : Math.Min(now - _lastTick, 0.25f);
		_lastTick = now;
		if (dt <= 0f)
		{
			return;
		}
		foreach (CCSPlayerController player in _players.ToList())
		{
			CCSPlayerPawn? pawn = player?.PlayerPawn?.Value;
			if (player == null || !player.IsValid || pawn == null || !pawn.IsValid || pawn.LifeState != 0)
			{
				continue;
			}
			uint flags = pawn.Flags;
			bool onGround = (flags & 1u) != 0;
			bool was = _wasOnGround.TryGetValue(player, out bool w) && w;
			_wasOnGround[player] = onGround;

			float momentum = _momentum.TryGetValue(player, out float m) ? m : 0f;
			float still = _stillTime.TryGetValue(player, out float s) ? s : 0f;
			Vector? velocity = pawn.AbsVelocity;
			float speed = 0f;
			if (velocity != null)
			{
				speed = MathF.Sqrt(velocity.X * velocity.X + velocity.Y * velocity.Y);
			}
			if (speed > 30f)
			{
				momentum = Math.Min(cfg.MaxMomentum, momentum + cfg.GainPerSecond * dt);
				still = 0f;
			}
			else
			{
				still += dt;
				if (still >= 1f)
				{
					momentum = Math.Max(0f, momentum - cfg.DecayPerSecond * dt);
				}
			}
			_momentum[player] = momentum;
			_stillTime[player] = still;

			if (!was && onGround)
			{
				Release(player, pawn, momentum, now);
				momentum = 0f;
				_momentum[player] = 0f;
			}

			// 速度加成需要每 tick 写入 VelocityModifier（过期后自动回落）。
			float effective = SpeedBonusManager.GetEffective(player);
			pawn.VelocityModifier = 1f + effective;
			Utilities.SetStateChanged(pawn, "CCSPlayerPawn", "m_flVelocityModifier", 0);
		}
	}

	private void Release(CCSPlayerController player, CCSPlayerPawn pawn, float momentum, float now)
	{
		JumpHealConfig cfg = _config.Dices.JumpHeal;
		if (momentum <= 0f || now - (_lastRelease.TryGetValue(player, out float last) ? last : 0f) < Math.Max(0.2f, cfg.ReleaseCooldown))
		{
			return;
		}
		float percent = cfg.MaxMomentum <= 0f ? 0f : momentum / cfg.MaxMomentum;
		if (percent < cfg.MinReleasePercent)
		{
			return;
		}
		int healing = percent >= 0.7f ? cfg.HealHigh : cfg.HealLow;
		if (DiceSynergy.HasPartner(player, "Regeneration"))
		{
			healing = (int)MathF.Round(healing * 1.5f);
		}
		int already = _healedThisRound.TryGetValue(player, out int h) ? h : 0;
		healing = Math.Min(healing, Math.Max(0, cfg.MaxHealPerRound - already));
		if (healing > 0)
		{
			CBaseEntity entity = pawn;
			entity.Health = Math.Min(entity.Health + healing, entity.MaxHealth);
			Utilities.SetStateChanged(entity, "CBaseEntity", "m_iHealth", 0);
			_healedThisRound[player] = already + healing;
		}
		if (percent >= 1f)
		{
			SpeedBonusManager.Register(player, "JumpHealKinetic", cfg.SpeedBonus, durationSeconds: Math.Max(0.2f, cfg.SpeedSeconds));
		}
		_lastRelease[player] = now;
		player.PrintToCenterAlert($"🐸 动能释放 {(int)(percent * 100f)}%：+{healing} HP" + (percent >= 1f ? "，短暂加速" : ""));
	}
}
