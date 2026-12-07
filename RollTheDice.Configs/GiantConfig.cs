using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class GiantConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("size_scale")]
	public float SizeScale { get; set; } = 4f;

	[JsonPropertyName("health_multiplier")]
	public float HealthMultiplier { get; set; } = 4f;

	/// <summary>落地震波所需的最低下落速度。</summary>
	[JsonPropertyName("shock_min_fall_speed")]
	public float ShockMinFallSpeed { get; set; } = 600f;

	/// <summary>落地震波半径。</summary>
	[JsonPropertyName("shock_radius")]
	public float ShockRadius { get; set; } = 400f;

	/// <summary>落地震波伤害。</summary>
	[JsonPropertyName("shock_damage")]
	public int ShockDamage { get; set; } = 30;
}
