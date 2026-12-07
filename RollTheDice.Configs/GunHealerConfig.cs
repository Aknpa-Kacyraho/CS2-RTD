using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class GunHealerConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("heal_per_hit")]
	public int HealPerHit { get; set; } = 5;

	/// <summary>链接队友后，每次命中额外转给队友的治疗量。</summary>
	[JsonPropertyName("link_heal_per_hit")]
	public int LinkHealPerHit { get; set; } = 8;

	/// <summary>按 E 选择受伤队友的最大距离。</summary>
	[JsonPropertyName("link_range")]
	public float LinkRange { get; set; } = 500f;

	/// <summary>链接持续时间。</summary>
	[JsonPropertyName("link_seconds")]
	public float LinkSeconds { get; set; } = 10f;

	/// <summary>两次链接之间的冷却。</summary>
	[JsonPropertyName("link_cooldown")]
	public float LinkCooldown { get; set; } = 8f;
}
