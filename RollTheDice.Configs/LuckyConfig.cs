using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class LuckyConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("interval_min")]
	public float IntervalMin { get; set; } = 8f;

	[JsonPropertyName("interval_max")]
	public float IntervalMax { get; set; } = 14f;

	[JsonPropertyName("money_min")]
	public int MoneyMin { get; set; } = 100;

	[JsonPropertyName("money_max")]
	public int MoneyMax { get; set; } = 300;

	/// <summary>最多储存的幸运币；按 E 一次性兑现。</summary>
	[JsonPropertyName("max_coins")]
	public int MaxCoins { get; set; } = 5;

	/// <summary>每枚幸运币保底给的钱。</summary>
	[JsonPropertyName("coin_money")]
	public int CoinMoney { get; set; } = 100;
}
