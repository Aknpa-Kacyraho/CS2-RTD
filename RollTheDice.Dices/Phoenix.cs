using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Memory;
using CounterStrikeSharp.API.Modules.Utils;
using Microsoft.Extensions.Localization;
using RollTheDice.Enums;
using RollTheDice.Utils;

namespace RollTheDice.Dices;

public class Phoenix : DiceBlueprint
{
	private readonly Dictionary<CCSPlayerController, float> _phoenixEndTime = new Dictionary<CCSPlayerController, float>();

	private readonly Dictionary<CCSPlayerController, (CDynamicProp?, CDynamicProp?)> _phoenixGlows = new Dictionary<CCSPlayerController, (CDynamicProp, CDynamicProp)>();

	private readonly Dictionary<CCSPlayerController, bool> _phoenixExploded = new Dictionary<CCSPlayerController, bool>();

	private readonly Dictionary<CCSPlayerController, float> _cooldownEnd = new Dictionary<CCSPlayerController, float>();

	private readonly Dictionary<CCSPlayerController, Vector> _floatAnchor = new Dictionary<CCSPlayerController, Vector>();

	private readonly Dictionary<CCSPlayerController, float> _floatStart = new Dictionary<CCSPlayerController, float>();

	private readonly Dictionary<CCSPlayerController, int> _originalMaxHealth = new Dictionary<CCSPlayerController, int>();

	// 涅槃 10s 的金色光翼（CBeam 自造，每 tick 按朝向重摆）。
	private readonly Dictionary<CCSPlayerController, WingFx> _phoenixWings = new Dictionary<CCSPlayerController, WingFx>();

	// 涅槃漂浮期的余烬拖尾节流。
	private readonly Dictionary<CCSPlayerController, float> _emberNext = new Dictionary<CCSPlayerController, float>();

	public override string ClassName => "Phoenix";

	/// <summary>Fall/world damage has no player attacker; Phoenix must still see it.</summary>
	public override bool HandlesWorldDamage => true;


	public override List<string> Listeners
	{
		get
		{
			int num = 2;
			List<string> list = new List<string>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<string> span = CollectionsMarshal.AsSpan(list);
			int num2 = 0;
			span[num2] = "OnPlayerTakeDamagePre";
			num2++;
			span[num2] = "OnTick";
			return list;
		}
	}

	public Phoenix(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
		: base(GlobalConfig, Config, Localizer)
	{
		RollTheDice.LogDebug(_localizer["dice.class.initialize"].Value.Replace("{name}", ClassName) + "\n");
	}

	public override void Add(CCSPlayerController player)
	{
		if (!((CEntityInstance)(object)player == (CEntityInstance)null) && ((CEntityInstance)player).IsValid && !((CEntityInstance)(object)player.PlayerPawn?.Value == (CEntityInstance)null) && ((CEntityInstance)player.PlayerPawn.Value).IsValid)
		{
			_players.Add(player);
			_phoenixExploded[player] = false;
			_cooldownEnd[player] = 0f;
			_originalMaxHealth[player] = player.PlayerPawn.Value.MaxHealth;
			NotifyPlayers(player, ClassName, new Dictionary<string, string> { 
			{
				"playerName",
				((CBasePlayerController)player).PlayerName
			} });
		}
	}

	public override void Remove(CCSPlayerController player, DiceRemoveReason reason = DiceRemoveReason.GameLogic)
	{
		DeactivatePhoenix(player);
		RestoreMaxHealth(player);
		_players.Remove(player);
		RemoveState(player);
	}

	/// <summary>
	/// Disconnect/prune cleanup. The controller may already be invalid, so match by
	/// SteamID and tear down wings/glows before dropping the controller-keyed maps.
	/// </summary>
	public override void OnHolderRemoved(ulong steamId, DiceRemoveReason reason)
	{
		HashSet<CCSPlayerController> keys = new HashSet<CCSPlayerController>();
		AddKeys(keys, _phoenixEndTime);
		AddKeys(keys, _phoenixGlows);
		AddKeys(keys, _phoenixExploded);
		AddKeys(keys, _cooldownEnd);
		AddKeys(keys, _floatAnchor);
		AddKeys(keys, _floatStart);
		AddKeys(keys, _originalMaxHealth);
		AddKeys(keys, _phoenixWings);
		AddKeys(keys, _emberNext);
		foreach (CCSPlayerController player in _players)
		{
			keys.Add(player);
		}
		foreach (CCSPlayerController player in keys)
		{
			if (player == null)
			{
				continue;
			}
			ulong playerSteamId = 0UL;
			try
			{
				playerSteamId = player.SteamID;
			}
			catch
			{
			}
			if (!player.IsValid || playerSteamId == steamId)
			{
				try
				{
					DeactivatePhoenix(player);
					RestoreMaxHealth(player);
					RemoveState(player);
				}
				catch
				{
					RemoveState(player);
				}
			}
		}
		_players.RemoveAll(p => p == null || !p.IsValid || p.SteamID == steamId);
		MoveLockManager.Clear(steamId);
	}

	private static void AddKeys<T>(HashSet<CCSPlayerController> keys, Dictionary<CCSPlayerController, T> map)
	{
		foreach (CCSPlayerController player in map.Keys)
		{
			keys.Add(player);
		}
	}

	private void RemoveState(CCSPlayerController player)
	{
		if (player == null)
		{
			return;
		}
		_phoenixEndTime.Remove(player);
		_phoenixGlows.Remove(player);
		_phoenixExploded.Remove(player);
		_cooldownEnd.Remove(player);
		_floatAnchor.Remove(player);
		_floatStart.Remove(player);
		_originalMaxHealth.Remove(player);
		_phoenixWings.Remove(player);
		_emberNext.Remove(player);
	}

	public override void Reset()
	{
		foreach (CCSPlayerController item in _players.ToList())
		{
			DeactivatePhoenix(item);
			RestoreMaxHealth(item);
		}
		_players.Clear();
		_phoenixEndTime.Clear();
		_phoenixGlows.Clear();
		_phoenixExploded.Clear();
		_cooldownEnd.Clear();
		_floatAnchor.Clear();
		_floatStart.Clear();
		_originalMaxHealth.Clear();
		_phoenixWings.Clear();
		_emberNext.Clear();
	}

	/// <summary>爆炸后 MaxHealth 被设为 444，移除/回合结束必须还原，否则残留到重生。</summary>
	private void RestoreMaxHealth(CCSPlayerController player)
	{
		if (player == null || !player.IsValid || !_originalMaxHealth.TryGetValue(player, out int original))
		{
			_originalMaxHealth.Remove(player);
			return;
		}
		CCSPlayerPawn pawn = player.PlayerPawn?.Value;
		if (pawn != null && pawn.IsValid)
		{
			((CBaseEntity)pawn).MaxHealth = original;
			if (((CBaseEntity)pawn).Health > original)
			{
				((CBaseEntity)pawn).Health = original;
			}
			Utilities.SetStateChanged(pawn, "CBaseEntity", "m_iMaxHealth", 0);
			Utilities.SetStateChanged(pawn, "CBaseEntity", "m_iHealth", 0);
		}
		_originalMaxHealth.Remove(player);
	}

	public override void Destroy()
	{
		Reset();
	}

	private void DeactivatePhoenix(CCSPlayerController player)
	{
		if (player == null)
		{
			return;
		}
		// 光翼/光晕即使控制器已失效也要先拆，避免 CBeam/实体残留。
		if (_phoenixWings.TryGetValue(player, out WingFx phoenixWing))
		{
			phoenixWing.Remove();
			_phoenixWings.Remove(player);
		}
		if (_phoenixGlows.TryGetValue(player, out (CDynamicProp, CDynamicProp) glow))
		{
			GlowUtil.RemoveGlow((CBaseEntity?)(object)glow.Item1, (CBaseEntity?)(object)glow.Item2);
			_phoenixGlows.Remove(player);
		}
		_emberNext.Remove(player);
		if (!((CEntityInstance)player).IsValid)
		{
			MoveLockManager.Unlock(player, "Phoenix");
			return;
		}
		CCSPlayerPawn val = player.PlayerPawn?.Value;
		if (val != null && ((CEntityInstance)val).IsValid && ((CBaseEntity)val).LifeState == 0)
		{
			((CBaseEntity)val).ActualGravityScale = 1f;
		}
		MoveLockManager.Unlock(player, "Phoenix");
	}

	/// <summary>
	/// 直扣血路径的统一免死入口。只有"这一下会致死"时才触发涅槃；
	/// 冷却中（本回合已触发过）返回 false，让调用方继续正常扣血。
	/// </summary>
	public bool TryAbsorbLethal(CCSPlayerController player, int incoming)
	{
		if (player == null || !((CEntityInstance)player).IsValid || !_players.Contains(player) || incoming <= 0)
		{
			return false;
		}
		CCSPlayerPawn? pawn = player.PlayerPawn?.Value;
		if (pawn == null || !((CEntityInstance)pawn).IsValid || ((CBaseEntity)pawn).LifeState != 0)
		{
			return false;
		}
		float now = Server.CurrentTime;
		if (_cooldownEnd.TryGetValue(player, out float cooldown) && now < cooldown)
		{
			return false;
		}
		int health = ((CBaseEntity)pawn).Health;
		if (health - incoming > 0)
		{
			return false;
		}
		((CBaseEntity)pawn).Health = Math.Max(health, 1);
		Utilities.SetStateChanged(pawn, "CBaseEntity", "m_iHealth", 0);
		_phoenixExploded[player] = false;
		TriggerPhoenixRevive(player);
		return true;
	}

	public void TriggerPhoenixRevive(CCSPlayerController player)
	{
		CCSPlayerPawn val = ((player == null) ? null : player.PlayerPawn?.Value);
		if (val == null || !((CEntityInstance)val).IsValid)
		{
			return;
		}
		if (((CBaseEntity)val).LifeState != 0)
		{
			return;
		}
		float num = Server.CurrentTime;
		float invulDuration = _config.Dices.Phoenix.InvulDuration;
		_phoenixEndTime[player] = num + invulDuration;
		// 每回合一次免死：不再用 60 秒冷却，避免"触发过一次后本回合再被秒杀"的落差。
		_cooldownEnd[player] = float.MaxValue;
		// 同时授予共享无敌：直扣血类伤害（灼烧/核爆等）也会被主插件统一拦截。
		Invulnerability.Grant(player, invulDuration);
		RollTheDice.LogDebug($"[Phoenix] TRIGGER: sid={((CBasePlayerController)player).SteamID} invul={invulDuration:F1}s now={num:F2}\n");
		MoveLockManager.Lock(player, "Phoenix");
		((CBaseEntity)val).ActualGravityScale = 0.1f;
		Vector? absOrigin = ((CBaseEntity)val).AbsOrigin;
		if (absOrigin != null)
		{
			_floatAnchor[player] = new Vector(absOrigin.X, absOrigin.Y, absOrigin.Z);
			_floatStart[player] = num;
			// 涅槃特效：金色光晕爆发 + 火焰炸开 + 地面震动。
			Vector fxOrigin = new Vector(absOrigin.X, absOrigin.Y, absOrigin.Z + 40f);
			Effects.Play(fxOrigin, ParticlePaths.GoldHaloRaysRadiate, 1.4f);
			Effects.Play(fxOrigin, ParticlePaths.GoldHaloFlare, 1f);
			Effects.Play(fxOrigin, ParticlePaths.MolotovExplosion, 1.8f);
			Effects.Shake(absOrigin, 8f, 30f, 0.7f, 900f);
			// 金色光翼（CBeam 自造，跟随朝向；10s 漂浮期一直展开）。
			WingFx phoenixWings = new WingFx(Color.Gold, 4f, 6, 120f, 34f, 22f, 52f, 14f);
			if (!phoenixWings.IsEmpty)
			{
				_phoenixWings[player] = phoenixWings;
			}
			_emberNext[player] = num + 0.4f;
		}
		Effects.SoundAll(_config.Dices.Phoenix.TriggerSound, _config.Dices.Phoenix.TriggerSoundVolume);
		CCSPlayerController captured = player;
		Server.NextFrame((Action)delegate
		{
			AttachPhoenixVisual(captured);
		});
		player.PrintToCenterAlert($"\ud83d\udd25 菲尼克斯涅槃！{invulDuration}s无敌！");
		Server.PrintToChatAll($" {_localizer["command.prefix"].Value}\ud83d\udd25 {((CBasePlayerController)player).PlayerName} 触发菲尼克斯！涅槃重生！");
	}

	private void AttachPhoenixVisual(CCSPlayerController player)
	{
		// ★ 下一帧才执行：玩家可能已断开/换边 → 先验有效性再读 PlayerPawn（否则原生崩）。
		if (player == null || !((CEntityInstance)player).IsValid || !_phoenixEndTime.ContainsKey(player))
		{
			return;
		}
		CCSPlayerPawn val = player.PlayerPawn?.Value;
		if (val == null || !((CEntityInstance)val).IsValid || ((CBaseEntity)val).LifeState != 0)
		{
			return;
		}
		if (_phoenixGlows.ContainsKey(player))
		{
			return;
		}
		_phoenixGlows[player] = GlowUtil.CreateGlow((CBaseEntity)(object)val, Color.Gold);
	}

	public HookResult OnPlayerTakeDamagePre(CBaseEntity entity, CTakeDamageInfo info)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		if ((CEntityInstance)(object)entity == (CEntityInstance)null || !((CEntityInstance)entity).IsValid)
		{
			return (HookResult)0;
		}
		CCSPlayerPawn obj = ((NativeObject)entity).As<CCSPlayerPawn>();
		object obj2;
		if (obj == null)
		{
			obj2 = null;
		}
		else
		{
			CHandle<CBasePlayerController> controller = ((CBasePlayerPawn)obj).Controller;
			if (controller == null)
			{
				obj2 = null;
			}
			else
			{
				CBasePlayerController value = controller.Value;
				obj2 = ((value != null) ? ((NativeObject)value).As<CCSPlayerController>() : null);
			}
		}
		CCSPlayerController val = (CCSPlayerController)obj2;
		if ((CEntityInstance)(object)val == (CEntityInstance)null || !((CEntityInstance)val).IsValid || !_players.Contains(val))
		{
			return (HookResult)0;
		}
		float num = Server.CurrentTime;
		bool lethalIncoming = entity.Health - (int)float.Round(info.Damage) <= 0;
		RollTheDice.LogDebug($"[Phoenix] dmg: sid={((CBasePlayerController)val).SteamID} hp={entity.Health} dmg={info.Damage:F1} lethal={lethalIncoming} invul={(_phoenixEndTime.TryGetValue(val, out var _e) && num < _e)} cd={(_cooldownEnd.TryGetValue(val, out var _c) && num < _c)} now={num:F2}\n");
		if (_phoenixEndTime.TryGetValue(val, out var value2) && num < value2)
		{
			info.Damage = 0f;
			return (HookResult)1;
		}
		if (_cooldownEnd.TryGetValue(val, out var value3) && num < value3)
		{
			if (entity.Health - (int)float.Round(info.Damage) <= 0)
			{
				val.PrintToCenterAlert("本回合涅槃已触发，本次致命伤无法阻止");
			}
			return (HookResult)0;
		}
		if (TryAbsorbLethal(val, (int)float.Round(info.Damage)))
		{
			info.Damage = 0f;
			return (HookResult)1;
		}
		return (HookResult)0;
	}

	public void OnTick()
	{
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Expected O, but got Unknown
		//IL_059a: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Expected O, but got Unknown
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Expected O, but got Unknown
		//IL_0249: Expected O, but got Unknown
		float num = Server.CurrentTime;
		foreach (KeyValuePair<CCSPlayerController, float> item in _phoenixEndTime.ToList())
		{
			CCSPlayerController player = item.Key;
			// ★ 字典键是控制器：玩家断开后键会失效 → 先验有效性再读 PlayerPawn（否则原生崩）。
			if (player == null || !((CEntityInstance)player).IsValid)
			{
				_phoenixEndTime.Remove(player);
				continue;
			}
			float value = item.Value;
			if (num >= value)
			{
				DeactivatePhoenix(player);
				_phoenixEndTime.Remove(player);
				if (!_phoenixExploded.TryGetValue(player, out var value2) || value2)
				{
					continue;
				}
				_phoenixExploded[player] = true;
				CCSPlayerController obj = player;
				CCSPlayerPawn val = ((obj == null) ? null : obj.PlayerPawn?.Value);
				if (val == null || !((CEntityInstance)val).IsValid || ((CBaseEntity)val).LifeState != 0)
				{
					continue;
				}
				((CBaseEntity)val).Health = _config.Dices.Phoenix.HealHP;
				((CBaseEntity)val).MaxHealth = _config.Dices.Phoenix.HealHP;
				val.ArmorValue = _config.Dices.Phoenix.HealArmor;
				Utilities.SetStateChanged((CBaseEntity)(object)val, "CBaseEntity", "m_iMaxHealth", 0);
				Utilities.SetStateChanged((CBaseEntity)(object)val, "CBaseEntity", "m_iHealth", 0);
				Utilities.SetStateChanged((CBaseEntity)(object)val, "CCSPlayerPawn", "m_ArmorValue", 0);
				// 涅槃结束发普通 AK-47（不再使用自制模型换模）。
				player.GiveNamedItem("weapon_ak47");
				Effects.SoundAll(_config.Dices.Phoenix.FinaleSound, _config.Dices.Phoenix.FinaleSoundVolume);
				Vector absOrigin = ((CBaseEntity)val).AbsOrigin;
				if (absOrigin != null)
				{
					// 火焰爆炸特效 + 震动（伤害仍由下面的 env_explosion / 范围结算负责）。
					Vector fxOrigin = new Vector(absOrigin.X, absOrigin.Y, absOrigin.Z + 30f);
					Effects.Play(fxOrigin, ParticlePaths.MolotovExplosion, 2f);
					Effects.Play(fxOrigin, ParticlePaths.GoldHaloRaysRadiate, 1.4f);
					Effects.Shake(absOrigin, 12f, 40f, 0.8f, 1400f);
					float explosionRadius = _config.Dices.Phoenix.ExplosionRadius;
					int explosionDamage = _config.Dices.Phoenix.ExplosionDamage;
					Vector val2 = absOrigin;
					CBaseEntity val3 = Utilities.CreateEntityByName<CBaseEntity>("env_explosion");
					if ((CEntityInstance)(object)val3 != (CEntityInstance)null && ((CEntityInstance)val3).IsValid)
					{
						val3.Teleport(val2, new QAngle((float?)0f, (float?)0f, (float?)0f), new Vector((float?)0f, (float?)0f, (float?)0f));
						val3.DispatchSpawn();
						((CEntityInstance)val3).AcceptInput("Explode", (CEntityInstance)null, (CEntityInstance)null, "", 0);
					}
					foreach (CCSPlayerController item2 in from p in Utilities.GetPlayers()
						where ((CEntityInstance)p).IsValid && !((CBasePlayerController)p).IsHLTV && (CEntityInstance)(object)p != (CEntityInstance)(object)player && ((CBaseEntity)p).TeamNum != ((CBaseEntity)player).TeamNum && (CEntityInstance)(object)((CBasePlayerController)p).Pawn?.Value != (CEntityInstance)null && ((CEntityInstance)((CBasePlayerController)p).Pawn.Value).IsValid && ((CBaseEntity)((CBasePlayerController)p).Pawn.Value).LifeState == 0 && ((CBaseEntity)((CBasePlayerController)p).Pawn.Value).AbsOrigin != null
						select p)
					{
						float distance = Vectors.GetDistance(val2, ((CBaseEntity)((CBasePlayerController)item2).Pawn.Value).AbsOrigin);
						if (!(distance <= explosionRadius))
						{
							continue;
						}
						float num2 = 1f - distance / explosionRadius;
						int num3 = (int)float.Round((float)explosionDamage * num2);
						DiceDamage.Apply(((CBaseEntity)((CBasePlayerController)item2).Pawn.Value), num3);
						if (((CBaseEntity)((CBasePlayerController)item2).Pawn.Value).Health > 0)
						{
							continue;
						}
						if (!item2.IsBot && !((CBasePlayerController)item2).IsHLTV)
						{
							((CBasePlayerController)item2).Pawn.Value.CommitSuicide(false, true);
							continue;
						}
						try
						{
							((CBasePlayerController)item2).Pawn.Value.CommitSuicide(false, true);
						}
						catch
						{
							((CBaseEntity)((CBasePlayerController)item2).Pawn.Value).Health = 0;
							Utilities.SetStateChanged((CBaseEntity)(object)((CBasePlayerController)item2).Pawn.Value, "CBaseEntity", "m_iHealth", 0);
						}
					}
				}
				player.PrintToCenterAlert("\ud83d\udd25 菲尼克斯涅槃完成！444HP/444甲/AK！");
				Server.PrintToChatAll($" {_localizer["command.prefix"].Value}\ud83d\udd25 {((CBasePlayerController)player).PlayerName} 菲尼克斯涅槃重生！");
				continue;
			}
			CCSPlayerController obj3 = player;
			CCSPlayerPawn val4 = ((obj3 == null) ? null : obj3.PlayerPawn?.Value);
			if (val4 != null && ((CEntityInstance)val4).IsValid)
			{
				MoveLockManager.Lock(player, "Phoenix");
				if (((CBaseEntity)val4).ActualGravityScale > 0.15f)
				{
					((CBaseEntity)val4).ActualGravityScale = 0.1f;
				}
				if (_floatAnchor.TryGetValue(player, out Vector anchor))
				{
					float floatSpeed = _config.Dices.Phoenix.FloatSpeed;
					float num4 = _floatStart.TryGetValue(player, out float floatStartTime) ? (num - floatStartTime) : 0f;
					Vector val5 = new Vector(anchor.X, anchor.Y, anchor.Z + floatSpeed * num4);
					((CBaseEntity)val4).Teleport(val5, ((CBaseEntity)val4).AbsRotation, new Vector(0f, 0f, 0f));
					((CBaseEntity)val4).BaseVelocity.Z = floatSpeed;
				}
				Vector floatOrigin = ((CBaseEntity)val4).AbsOrigin;
				if (floatOrigin != null && _phoenixWings.TryGetValue(player, out WingFx phoenixWing))
				{
					// 光翼跟随朝向（yaw 与 DiceEffects 同口径）并持续扇动。
					float wingYaw = val4.EyeAngles.Y * MathF.PI / 180f;
					phoenixWing.Update(floatOrigin, wingYaw, num * 3f);
				}
				if (floatOrigin != null && _emberNext.TryGetValue(player, out float nextEmber) && num >= nextEmber)
				{
					_emberNext[player] = num + 0.25f;
					Effects.Play(new Vector(floatOrigin.X, floatOrigin.Y, floatOrigin.Z + 30f), ParticlePaths.Embers, 0.7f);
				}
			}
		}
	}
}
