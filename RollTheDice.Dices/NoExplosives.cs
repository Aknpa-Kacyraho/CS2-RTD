using System;
using System.Collections.Generic;
using System.Linq;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Timers;
using CounterStrikeSharp.API.Modules.Utils;
using Microsoft.Extensions.Localization;
using RollTheDice.Configs;
using RollTheDice.Enums;
using RollTheDice.Utils;

namespace RollTheDice.Dices;

/// <summary>
/// 哑火 NoExplosives：持有者附近的敌人投掷的爆炸物会被替换成无害道具（光环判定，非随机点名）。
/// </summary>
public class NoExplosives : DiceBlueprint
{
	private readonly HashSet<string> _grenadeProjectiles = new HashSet<string> { "smokegrenade_projectile", "hegrenade_projectile", "molotov_projectile", "decoy_projectile", "flashbang_projectile" };

	private readonly Dictionary<nint, CCSPlayerController> _grenadesThrownByPlayers = new Dictionary<nint, CCSPlayerController>();

	private readonly Dictionary<CCSPlayerController, float> _activeUntil = new Dictionary<CCSPlayerController, float>();

	private readonly Dictionary<CCSPlayerController, float> _cooldownUntil = new Dictionary<CCSPlayerController, float>();

	public override string ClassName => "NoExplosives";

	public override List<string> Listeners => new List<string> { "OnEntitySpawned", "OnEntityTakeDamagePre", "OnPlayerButtonsChanged", "OnTick" };

	public NoExplosives(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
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
		_grenadesThrownByPlayers.Clear();
	}

	public override void Destroy()
	{
		Reset();
	}

	public void OnEntitySpawned(CEntityInstance entity)
	{
		if (_players.Count != 0 && entity != null && _grenadeProjectiles.Contains(entity.DesignerName))
		{
			DiceNoExplosivesHandle(entity.Handle);
		}
	}

	public HookResult OnEntityTakeDamagePre(CBaseEntity entity, CTakeDamageInfo info)
	{
		if (entity == null || !entity.IsValid || info.Inflictor == null || !info.Inflictor.IsValid || info.Inflictor.Value == null || !info.Inflictor.Value.IsValid || !_grenadesThrownByPlayers.ContainsKey(info.Inflictor.Value.Handle))
		{
			return HookResult.Continue;
		}
		nint handle = info.Inflictor.Value.Handle;
		// ★ 缓存的是投掷当时的控制器：手雷可能要 10s 后才炸，期间投掷者可能已断开/换边 →
		//   先验有效性再读 .Pawn（在失效控制器上读 schema 会原生崩）。
		CCSPlayerController thrower = _grenadesThrownByPlayers[handle];
		if (thrower == null || !((CEntityInstance)thrower).IsValid)
		{
			return HookResult.Continue;
		}
		info.Attacker.Raw = thrower.Pawn.Raw;
		info.BitsDamageType = (DamageTypes_t)524288;
		return HookResult.Changed;
	}

	private void DiceNoExplosivesHandle(nint handle)
	{
		Server.NextFrame(delegate
		{
			if (handle == IntPtr.Zero)
			{
				return;
			}
			CBaseGrenade grenade = new CBaseGrenade((IntPtr)handle);
			if (!grenade.IsValid || grenade.Handle == IntPtr.Zero)
			{
				return;
			}
			Vector origin = ((CBaseEntity)grenade).AbsOrigin;
			CCSPlayerPawn thrower = grenade.OriginalThrower?.Value;
			if (origin == null || thrower == null || !thrower.IsValid || thrower.Controller?.Value == null)
			{
				return;
			}
			CCSPlayerController throwerController = thrower.Controller.Value.As<CCSPlayerController>();
			if (throwerController == null || !throwerController.IsValid || !IsDisabledByAura(throwerController, origin))
			{
				return;
			}
			NoExplosivesConfig cfg = _config.Dices.NoExplosives;
			if (cfg.RandomModels.Count != 0)
			{
				string model = cfg.RandomModels[new Random().Next(cfg.RandomModels.Count)];
				nint inflictorHandle = CreatePhysicsModel(model, cfg.ModelScale, origin, new QAngle(0f, 0f, 0f), new Vector(((CBaseEntity)grenade).Velocity.X, ((CBaseEntity)grenade).Velocity.Y, ((CBaseEntity)grenade).Velocity.Z));
				_grenadesThrownByPlayers.Add(inflictorHandle, throwerController);
				ScopedTimer(10f, delegate
				{
					_grenadesThrownByPlayers.Remove(inflictorHandle);
				}, (TimerFlags?)null);
				((CBaseEntity)grenade).EmitSound("StopSoundEvents.StopAllExceptMusic", null, 1f, 0f);
				grenade.AcceptInput("Kill", null, null, "", 0);
				throwerController.PrintToCenterAlert("🚫 你在哑火力场内，爆炸物失效！");
			}
		});
	}

	private bool IsDisabledByAura(CCSPlayerController thrower, Vector position)
	{
		NoExplosivesConfig cfg = _config.Dices.NoExplosives;
		float now = Server.CurrentTime;
		foreach (CCSPlayerController holder in _players.ToList())
		{
			if (holder == null || !holder.IsValid || ((CBaseEntity)holder).TeamNum == ((CBaseEntity)thrower).TeamNum)
			{
				continue;
			}
			float radius = _activeUntil.TryGetValue(holder, out float until) && now < until
				? Math.Max(cfg.PassiveRadius, cfg.ActiveRadius)
				: Math.Max(0f, cfg.PassiveRadius);
			if (radius <= 0f)
			{
				continue;
			}
			CCSPlayerPawn pawn = holder.PlayerPawn?.Value;
			if (pawn == null || !pawn.IsValid || ((CBaseEntity)pawn).LifeState != 0)
			{
				continue;
			}
			Vector holderPos = ((CBaseEntity)pawn).AbsOrigin;
			if (holderPos != null && Vectors.GetDistance(holderPos, position) <= radius)
			{
				return true;
			}
		}
		return false;
	}

	public void OnPlayerButtonsChanged(CCSPlayerController player, PlayerButtons pressed, PlayerButtons released)
	{
		if (player == null || !player.IsValid || (pressed & PlayerButtons.Use) == 0 || !HasPlayer(player.SteamID))
		{
			return;
		}
		NoExplosivesConfig cfg = _config.Dices.NoExplosives;
		float now = Server.CurrentTime;
		if (_cooldownUntil.TryGetValue(player, out float cooldown) && now < cooldown)
		{
			player.PrintToCenterAlert($"🛡 反投掷力场冷却中：{Math.Ceiling(cooldown - now):0}s");
			return;
		}
		_activeUntil[player] = now + Math.Max(1f, cfg.ActiveSeconds);
		_cooldownUntil[player] = _activeUntil[player] + Math.Max(1f, cfg.Cooldown);
		player.PrintToCenterAlert($"🛡 反投掷力场开启 {cfg.ActiveSeconds:0}s：范围 {cfg.ActiveRadius:0}");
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
				player.PrintToCenterAlert("🛡 反投掷力场结束");
			}
		}
	}

	private static nint CreatePhysicsModel(string model, float scale, Vector origin, QAngle angles, Vector velocity)
	{
		CPhysicsProp prop = Utilities.CreateEntityByName<CPhysicsProp>("prop_physics_multiplayer");
		if (prop == null || !prop.IsValid)
		{
			return 0;
		}
		((CBaseEntity)prop).Health = 10;
		((CBaseEntity)prop).MaxHealth = 10;
		CEntityKeyValues keyValues = new CEntityKeyValues();
		keyValues.SetFloat("modelscale", scale);
		((CBaseEntity)prop).DispatchSpawn(keyValues);
		// ★ SetModel 必须在 DispatchSpawn 之后（staging list 里 SetModel 会触发引擎断言）。
		((CBaseModelEntity)prop).SetModel(model);
		((CBaseEntity)prop).Teleport(origin, angles, velocity);
		return prop.Handle;
	}
}
