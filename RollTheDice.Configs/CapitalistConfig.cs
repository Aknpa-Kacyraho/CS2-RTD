using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class CapitalistConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("interval")]
	public float Interval { get; set; } = 5f;

	[JsonPropertyName("amount_per_tick")]
	public int AmountPerTick { get; set; } = 150;

	[JsonPropertyName("max_total")]
	public int MaxTotal { get; set; } = 3000;

	/// <summary>击杀时结算账户的倍率；1.5 而不是 2，避免连续击杀经济雪球。</summary>
	[JsonPropertyName("kill_settle_multiplier")]
	public float KillSettleMultiplier { get; set; } = 1.5f;

	/// <summary>死亡时损失的账户比例；剩余部分自动发放。</summary>
	[JsonPropertyName("death_loss_percent")]
	public float DeathLossPercent { get; set; } = 0.5f;
}
