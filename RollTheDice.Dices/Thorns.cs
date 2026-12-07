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
/// 魔镜 Thorns：被动反弹 10% 原始伤害；按 E 开启 3 秒荆棘领域，反弹 50%。
/// 从固定反伤改成"被动小反伤 + 主动窗口"的防御节奏。
/// </summary>
public class Thorns : DiceBlueprint
{
	private readonly Dictionary<CCSPlayerController, float> _activeUntil = new Dictionary<CCSPlayerController, float>();

	private readonly Dictionary<CCSPlayerController, float> _cooldownUntil = new Dictionary<CCSPlayerController, float>();

	public override string ClassName => "Thorns";

	public override List<string> Listeners => new List<string> { "OnPlayerTakeDamagePre", "OnPlayerButtonsChanged", "OnTick" };

	public Thorns(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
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
		if (DiceSynergy.HasPartner(player, "GuardianAngel"))
		{
			DiceSynergy.AnnounceCombo(player, "圣光荆棘", "圣光让荆棘反伤更稳定");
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
		_activeUntil.Remove(player);
		_cooldownUntil.Remove(player);
		_players.Remove(player);
	}

	public override void Reset()
	{
		_activeUntil.Clear();
		_cooldownUntil.Clear();
		_players.Clear();
	}

	public HookResult OnPlayerTakeDamagePre(CBaseEntity entity, CTakeDamageInfo info)
	{
		if (_players.Count == 0 || info == null || info.Damage <= 0f)
		{
			return HookResult.Continue;
		}
		CCSPlayerController? victim = PlayerResolver.FromEntity(entity);
		if (victim == null || !victim.IsValid || !_players.Contains(victim))
		{
			return HookResult.Continue;
		}
		CCSPlayerController? attacker = PlayerResolver.FromEntity(info.Attacker?.Value);
		if (attacker == null || !attacker.IsValid || attacker == victim || attacker.TeamNum == victim.TeamNum)
		{
			return HookResult.Continue;
		}
		ThornsConfig cfg = _config.Dices.Thorns;
		float now = Server.CurrentTime;
		bool active = _activeUntil.TryGetValue(victim, out float activeUntil) && now < activeUntil;
		float percent = Math.Clamp(active ? cfg.ActivePercent : cfg.PassivePercent, 0f, 1f);
		int reflect = Math.Min(Math.Max(1, cfg.MaxReflect), (int)MathF.Round(info.Damage * percent));
		if (reflect <= 0)
		{
			return HookResult.Continue;
		}
		CBaseEntity capturedAttacker = info.Attacker.Value;
		Server.NextFrame(() =>
		{
			if (capturedAttacker == null || !capturedAttacker.IsValid)
			{
				return;
			}
			CCSPlayerController? target = PlayerResolver.FromEntity(capturedAttacker);
			if (target == null || !target.IsValid || target.TeamNum == victim.TeamNum)
			{
				return;
			}
			DiceDamage.Apply(capturedAttacker, reflect);
			target.PrintToCenterAlert($"🪞 荆棘反伤 -{reflect}");
			victim.PrintToCenterAlert($"🪞 反弹 {reflect} 伤害");
		});
		return HookResult.Continue;
	}

	public void OnPlayerButtonsChanged(CCSPlayerController player, PlayerButtons pressed, PlayerButtons released)
	{
		if (player == null || !player.IsValid || (pressed & PlayerButtons.Use) == 0 || !HasPlayer(player.SteamID))
		{
			return;
		}
		ThornsConfig cfg = _config.Dices.Thorns;
		float now = Server.CurrentTime;
		if (_cooldownUntil.TryGetValue(player, out float cooldown) && now < cooldown)
		{
			player.PrintToCenterAlert($"🪞 荆棘领域冷却中：{Math.Ceiling(cooldown - now):0}s");
			return;
		}
		_activeUntil[player] = now + Math.Max(1f, cfg.ActiveSeconds);
		_cooldownUntil[player] = _activeUntil[player] + Math.Max(1f, cfg.Cooldown);
		player.PrintToCenterAlert($"🪞 荆棘领域开启 {cfg.ActiveSeconds:0}s：反弹 {cfg.ActivePercent * 100f:0}% 原始伤害");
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
			if (_activeUntil.TryGetValue(player, out float until) && until > 0f && now >= until)
			{
				_activeUntil[player] = 0f;
				player.PrintToCenterAlert("🪞 荆棘领域结束");
			}
		}
	}
}
