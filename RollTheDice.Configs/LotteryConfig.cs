using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class LotteryConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	/// <summary>按 E 押注的金额。</summary>
	[JsonPropertyName("bet_cost")]
	public int BetCost { get; set; } = 500;

	/// <summary>本回合达到击杀要求后的返还金额。</summary>
	[JsonPropertyName("bet_payout")]
	public int BetPayout { get; set; } = 1500;

	[JsonPropertyName("kills_required")]
	public int KillsRequired { get; set; } = 1;
}
