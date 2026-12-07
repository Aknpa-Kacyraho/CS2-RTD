using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using RollTheDice.Dices;

namespace RollTheDice.Utils;

/// <summary>
/// 插件内部直扣血的统一入口。所有不经过 CTakeDamageInfo 的 HP 修改都应走这里，
/// 否则会绕过 <see cref="Invulnerability"/> 和 Phoenix 的免死判定。
/// 只负责扣血；死亡处理（CommitSuicide / Kill）仍由调用点决定。
/// </summary>
public static class DiceDamage
{
	/// <summary>
	/// 对目标直接扣血。共享无敌窗和 Phoenix 免死会吸收本次伤害。
	/// 返回实际扣掉的 HP（0 表示被吸收）。
	/// </summary>
	public static int Apply(CBaseEntity? target, int amount)
	{
		if (target == null || !target.IsValid || amount <= 0)
		{
			return 0;
		}
		CCSPlayerController? controller = PlayerResolver.FromEntity(target);
		if (controller != null && controller.IsValid)
		{
			if (Invulnerability.IsInvulnerable(controller))
			{
				return 0;
			}
			Phoenix? phoenix = RollTheDice.Instance?.GetDiceByName("Phoenix") as Phoenix;
			if (phoenix != null && phoenix.TryAbsorbLethal(controller, amount))
			{
				return 0;
			}
		}
		int before = target.Health;
		target.Health -= amount;
		Utilities.SetStateChanged(target, "CBaseEntity", "m_iHealth", 0);
		return before - target.Health;
	}
}
