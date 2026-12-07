using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class PopeConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("health_multiplier")]
	public int HealthMultiplier { get; set; } = 2;

	/// <summary>按 E 神圣集结的有效半径。</summary>
	[JsonPropertyName("aegis_radius")]
	public float AegisRadius { get; set; } = 500f;

	/// <summary>神圣集结的减伤比例。</summary>
	[JsonPropertyName("aegis_reduction")]
	public float AegisReduction { get; set; } = 0.3f;

	/// <summary>神圣集结持续时间。</summary>
	[JsonPropertyName("aegis_seconds")]
	public float AegisSeconds { get; set; } = 5f;

	/// <summary>神圣集结冷却。</summary>
	[JsonPropertyName("aegis_cooldown")]
	public float AegisCooldown { get; set; } = 20f;
}
