using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class WolfConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("hp_per_wolf")]
	public int HpPerWolf { get; set; } = 30;

	[JsonPropertyName("armor_per_wolf")]
	public int ArmorPerWolf { get; set; } = 30;

	[JsonPropertyName("damage_per_wolf")]
	public float DamagePerWolf { get; set; } = 0.1f;

	[JsonPropertyName("speed_per_wolf")]
	public float SpeedPerWolf { get; set; } = 0.1f;

	[JsonPropertyName("bonus_delay")]
	public float BonusDelay { get; set; } = 5f;

	/// <summary>按 E 狼嚎的有效半径。</summary>
	[JsonPropertyName("howl_radius")]
	public float HowlRadius { get; set; } = 600f;

	/// <summary>狼嚎给附近狼队友的额外伤害。</summary>
	[JsonPropertyName("howl_damage")]
	public float HowlDamage { get; set; } = 0.2f;

	/// <summary>狼嚎给附近狼队友的额外移速。</summary>
	[JsonPropertyName("howl_speed")]
	public float HowlSpeed { get; set; } = 0.2f;

	/// <summary>狼嚎持续时间。</summary>
	[JsonPropertyName("howl_seconds")]
	public float HowlSeconds { get; set; } = 4f;

	/// <summary>狼嚎冷却。</summary>
	[JsonPropertyName("howl_cooldown")]
	public float HowlCooldown { get; set; } = 20f;
}
