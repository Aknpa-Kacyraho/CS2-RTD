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

public class Giant : DiceBlueprint
{
	private readonly Dictionary<ulong, bool> _wasOnGround = new Dictionary<ulong, bool>();

	private readonly Dictionary<ulong, float> _fallSpeed = new Dictionary<ulong, float>();

	public override string ClassName => "Giant";

	public override List<string> Listeners => new List<string> { "OnTick" };

	public Giant(PluginConfig GlobalConfig, MapConfig Config, IStringLocalizer Localizer)
		: base(GlobalConfig, Config, Localizer)
	{
		RollTheDice.LogDebug(_localizer["dice.class.initialize"].Value.Replace("{name}", ClassName) + "\n");
	}

	public override void Add(CCSPlayerController player)
	{
		if ((CEntityInstance)(object)player == (CEntityInstance)null || !((CEntityInstance)player).IsValid || (CEntityInstance)(object)player.PlayerPawn?.Value == (CEntityInstance)null || !((CEntityInstance)player.PlayerPawn.Value).IsValid)
		{
			return;
		}
		CHandle<CCSPlayerPawn> playerPawn = player.PlayerPawn;
		object obj;
		if (playerPawn == null)
		{
			obj = null;
		}
		else
		{
			CCSPlayerPawn value = playerPawn.Value;
			if (value == null)
			{
				obj = null;
			}
			else
			{
				CBodyComponent cBodyComponent = ((CBaseEntity)value).CBodyComponent;
				if (cBodyComponent == null)
				{
					obj = null;
				}
				else
				{
					CGameSceneNode sceneNode = cBodyComponent.SceneNode;
					obj = ((sceneNode != null) ? sceneNode.GetSkeletonInstance() : null);
				}
			}
		}
		if (obj != null)
		{
			CCSPlayerPawn value2 = player.PlayerPawn.Value;
			float sizeScale = _config.Dices.Giant.SizeScale;
			((CGameSceneNode)((CBaseEntity)value2).CBodyComponent.SceneNode.GetSkeletonInstance()).Scale = sizeScale;
			((CEntityInstance)value2).AcceptInput("SetScale", (CEntityInstance)null, (CEntityInstance)null, sizeScale.ToString(), 0);
			Utilities.SetStateChanged((CBaseEntity)(object)value2, "CBaseEntity", "m_CBodyComponent", 0);
			float healthMultiplier = _config.Dices.Giant.HealthMultiplier;
			StackingHealth.RegisterMultiplier(player, "Giant", healthMultiplier);
			((CBaseEntity)value2).Health = ((CBaseEntity)value2).MaxHealth;
			Utilities.SetStateChanged((CBaseEntity)(object)value2, "CBaseEntity", "m_iHealth", 0);
			if (DiceSynergy.HasPartner(player, "RoyalBarrier"))
			{
				value2.ArmorValue = Math.Max(value2.ArmorValue, 100);
				Utilities.SetStateChanged((CBaseEntity)(object)value2, "CCSPlayerPawn", "m_ArmorValue", 0);
				DiceSynergy.AnnounceCombo(player, "钢铁要塞", "巨人体魄撑起堡垒！+100 护甲");
			}
			_players.Add(player);
			_wasOnGround[player.SteamID] = true;
			_fallSpeed[player.SteamID] = 0f;
			NotifyPlayers(player, ClassName, new Dictionary<string, string> { 
			{
				"playerName",
				((CBasePlayerController)player).PlayerName
			} });
		}
	}

	public override void Remove(CCSPlayerController player, DiceRemoveReason reason = DiceRemoveReason.GameLogic)
	{
		object obj;
		if (player == null)
		{
			obj = null;
		}
		else
		{
			CHandle<CBasePlayerPawn> pawn = ((CBasePlayerController)player).Pawn;
			if (pawn == null)
			{
				obj = null;
			}
			else
			{
				CBasePlayerPawn value = pawn.Value;
				if (value == null)
				{
					obj = null;
				}
				else
				{
					CBodyComponent cBodyComponent = ((CBaseEntity)value).CBodyComponent;
					obj = ((cBodyComponent != null) ? cBodyComponent.SceneNode : null);
				}
			}
		}
		if (obj != null && ((CEntityInstance)((CBasePlayerController)player).Pawn.Value).IsValid)
		{
			((CGameSceneNode)((CBaseEntity)((CBasePlayerController)player).Pawn.Value).CBodyComponent.SceneNode.GetSkeletonInstance()).Scale = 1f;
			((CEntityInstance)((CBasePlayerController)player).Pawn.Value).AcceptInput("SetScale", (CEntityInstance)null, (CEntityInstance)null, "1", 0);
			Utilities.SetStateChanged((CBaseEntity)(object)((CBasePlayerController)player).Pawn.Value, "CBaseEntity", "m_CBodyComponent", 0);
		}
		StackingHealth.UnregisterMultiplier(player, "Giant");
		if (player != null)
		{
			_wasOnGround.Remove(player.SteamID);
			_fallSpeed.Remove(player.SteamID);
		}
		_players.Remove(player);
	}

	public override void Reset()
	{
		foreach (CCSPlayerController item in _players.ToList())
		{
			Remove(item);
		}
		_players.Clear();
		_wasOnGround.Clear();
		_fallSpeed.Clear();
	}

	public override void Destroy()
	{
		Reset();
	}

	public override void OnHolderRemoved(ulong steamId, DiceRemoveReason reason)
	{
		StackingHealth.Clear(steamId);
		_wasOnGround.Remove(steamId);
		_fallSpeed.Remove(steamId);
	}

	public void OnTick()
	{
		if (_players.Count == 0)
		{
			return;
		}
		GiantConfig cfg = _config.Dices.Giant;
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
				CBaseEntity entity = pawn;
				ulong steamId = player.SteamID;
				bool onGround = (entity.Flags & 1u) != 0;
				Vector velocity = entity.AbsVelocity;
				float vz = velocity == null ? 0f : velocity.Z;
				if (!onGround)
				{
					float previous = _fallSpeed.TryGetValue(steamId, out float value) ? value : 0f;
					_fallSpeed[steamId] = Math.Max(previous, -vz);
				}
				else
				{
					bool was = _wasOnGround.TryGetValue(steamId, out bool value) ? value : true;
					float fall = _fallSpeed.TryGetValue(steamId, out float value2) ? value2 : 0f;
					if (!was && fall >= cfg.ShockMinFallSpeed)
					{
						DoShock(player, pawn);
					}
					_fallSpeed[steamId] = 0f;
				}
				_wasOnGround[steamId] = onGround;
			}
			catch
			{
				_wasOnGround.Remove(player.SteamID);
				_fallSpeed.Remove(player.SteamID);
			}
		}
	}

	private void DoShock(CCSPlayerController holder, CCSPlayerPawn pawn)
	{
		GiantConfig cfg = _config.Dices.Giant;
		Vector? origin = ((CBaseEntity)pawn).AbsOrigin;
		if (origin == null)
		{
			return;
		}
		Effects.Shake(origin, 12f, 25f, 0.4f, cfg.ShockRadius);
		foreach (CCSPlayerController enemy in Utilities.GetPlayers())
		{
			if (enemy == null || !enemy.IsValid || enemy.IsBot || enemy.IsHLTV || enemy == holder)
			{
				continue;
			}
			if (((CBaseEntity)enemy).TeamNum == ((CBaseEntity)holder).TeamNum)
			{
				continue;
			}
			CCSPlayerPawn? enemyPawn = enemy.PlayerPawn?.Value;
			if (enemyPawn == null || !((CEntityInstance)enemyPawn).IsValid ||
				((CBaseEntity)enemyPawn).LifeState != 0)
			{
				continue;
			}
			Vector? position = ((CBaseEntity)enemyPawn).AbsOrigin;
			if (position == null || Vectors.GetDistance(origin, position) > cfg.ShockRadius)
			{
				continue;
			}
			CBaseEntity entity = enemyPawn;
			DiceDamage.Apply(entity, Math.Max(0, cfg.ShockDamage));
			if (entity.Health <= 0)
			{
				try
				{
					((CBasePlayerPawn)enemyPawn).CommitSuicide(false, true);
				}
				catch
				{
					entity.Health = 0;
					Utilities.SetStateChanged(entity, "CBaseEntity", "m_iHealth", 0);
				}
			}
		}
		holder.PrintToCenterAlert(_localizer["dice_Giant_shock"].Value);
	}
}
