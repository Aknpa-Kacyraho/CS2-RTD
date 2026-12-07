using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class IncreaseSpeedConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("max_bonus")]
	public float MaxBonus { get; set; } = 0.5f;

	[JsonPropertyName("gain_per_second")]
	public float GainPerSecond { get; set; } = 0.1f;

	/// <summary>按 E 冲刺所需的最低累计加成。</summary>
	[JsonPropertyName("dash_threshold")]
	public float DashThreshold { get; set; } = 0.25f;

	/// <summary>冲刺消耗的累计加成。</summary>
	[JsonPropertyName("dash_cost")]
	public float DashCost { get; set; } = 0.25f;

	/// <summary>冲刺期间额外的移速倍率（加到 VelocityModifier）。</summary>
	[JsonPropertyName("dash_bonus")]
	public float DashBonus { get; set; } = 0.8f;

	/// <summary>冲刺持续时间。</summary>
	[JsonPropertyName("dash_seconds")]
	public float DashSeconds { get; set; } = 0.35f;

	/// <summary>冲刺冷却。</summary>
	[JsonPropertyName("dash_cooldown")]
	public float DashCooldown { get; set; } = 3f;
}
