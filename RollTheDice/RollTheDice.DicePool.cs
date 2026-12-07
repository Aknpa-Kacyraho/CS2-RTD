using System;
using System.Linq;
using RollTheDice.Configs;
using RollTheDice.Dices;

namespace RollTheDice;

/// <summary>
/// 抽取池策略。独立成 partial 文件，避免继续把配置判断塞进反编译的
/// RollTheDice.cs 主文件。
/// </summary>
public partial class RollTheDice
{
	/// <summary>
	/// 当前地图/全局稀有度配置里禁用抽取的类名。只影响随机池与选卡候选，
	/// 不影响已经在场的 dice 实例。
	/// </summary>
	private bool IsDiceDisabledForDraw(string className)
	{
		RarityConfig? rarity = CurrentRarity;
		if (rarity?.DisabledDice == null || rarity.DisabledDice.Count == 0 || string.IsNullOrEmpty(className))
		{
			return false;
		}
		return rarity.DisabledDice.Any(name => string.Equals(name, className, StringComparison.OrdinalIgnoreCase));
	}

	private bool IsDiceDrawable(DiceBlueprint dice)
	{
		return dice != null && dice.CanBeDrawn && !IsDiceDisabledForDraw(dice.ClassName);
	}
}
