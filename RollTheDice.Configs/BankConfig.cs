using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class BankConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("teammates_count")]
	public int TeammatesCount { get; set; } = 2;

	[JsonPropertyName("amount")]
	public int Amount { get; set; } = 800;

	/// <summary>按 E 发钱的冷却。</summary>
	[JsonPropertyName("cooldown")]
	public float Cooldown { get; set; } = 15f;

	/// <summary>银行家自己获得的利息。</summary>
	[JsonPropertyName("interest")]
	public int Interest { get; set; } = 200;
}
