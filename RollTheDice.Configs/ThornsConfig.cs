using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class ThornsConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	/// <summary>被动反伤比例（不开启主动时）。</summary>
	[JsonPropertyName("passive_percent")]
	public float PassivePercent { get; set; } = 0.1f;

	/// <summary>主动荆棘领域的反伤比例。</summary>
	[JsonPropertyName("active_percent")]
	public float ActivePercent { get; set; } = 0.5f;

	[JsonPropertyName("active_seconds")]
	public float ActiveSeconds { get; set; } = 3f;

	[JsonPropertyName("cooldown")]
	public float Cooldown { get; set; } = 15f;

	/// <summary>单次反伤上限，避免高伤害武器直接反杀。</summary>
	[JsonPropertyName("max_reflect")]
	public int MaxReflect { get; set; } = 25;
}
