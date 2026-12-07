using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class BerserkerConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("max_multiplier")]
	public float MaxMultiplier { get; set; } = 4f;

	/// <summary>按 E 主动狂暴所需的最高血量比例（低于该比例才能开启）。</summary>
	[JsonPropertyName("rage_health_threshold")]
	public float RageHealthThreshold { get; set; } = 0.5f;

	/// <summary>狂暴期间的额外伤害加成。</summary>
	[JsonPropertyName("rage_bonus")]
	public float RageBonus { get; set; } = 0.5f;

	/// <summary>狂暴持续时间。</summary>
	[JsonPropertyName("rage_seconds")]
	public float RageSeconds { get; set; } = 5f;

	/// <summary>狂暴结束后的虚弱伤害惩罚。</summary>
	[JsonPropertyName("weakness")]
	public float Weakness { get; set; } = 0.15f;

	/// <summary>虚弱持续时间。</summary>
	[JsonPropertyName("weakness_seconds")]
	public float WeaknessSeconds { get; set; } = 3f;

	/// <summary>两次狂暴之间的冷却。</summary>
	[JsonPropertyName("rage_cooldown")]
	public float RageCooldown { get; set; } = 15f;
}
