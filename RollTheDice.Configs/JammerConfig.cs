using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class JammerConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("speed_multiplier")]
	public float SpeedMultiplier { get; set; } = 1.1f;

	[JsonPropertyName("active_radius")]
	public float ActiveRadius { get; set; } = 1200f;

	[JsonPropertyName("active_seconds")]
	public float ActiveSeconds { get; set; } = 3f;

	[JsonPropertyName("cooldown")]
	public float Cooldown { get; set; } = 20f;
}
