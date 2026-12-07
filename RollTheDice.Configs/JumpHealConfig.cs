using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class JumpHealConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("max_momentum")]
	public float MaxMomentum { get; set; } = 100f;

	[JsonPropertyName("gain_per_second")]
	public float GainPerSecond { get; set; } = 35f;

	[JsonPropertyName("decay_per_second")]
	public float DecayPerSecond { get; set; } = 33f;

	[JsonPropertyName("min_release_percent")]
	public float MinReleasePercent { get; set; } = 0.3f;

	[JsonPropertyName("heal_low")]
	public int HealLow { get; set; } = 5;

	[JsonPropertyName("heal_high")]
	public int HealHigh { get; set; } = 10;

	[JsonPropertyName("speed_bonus")]
	public float SpeedBonus { get; set; } = 0.1f;

	[JsonPropertyName("speed_seconds")]
	public float SpeedSeconds { get; set; } = 0.8f;

	[JsonPropertyName("release_cooldown")]
	public float ReleaseCooldown { get; set; } = 2f;

	[JsonPropertyName("max_heal_per_round")]
	public int MaxHealPerRound { get; set; } = 40;
}
