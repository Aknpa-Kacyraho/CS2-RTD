using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class IronHeadConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("headshot_reduction")]
	public float HeadshotReduction { get; set; } = 0.99f;

	/// <summary>被爆头后身体变脆的持续时间。</summary>
	[JsonPropertyName("counter_seconds")]
	public float CounterSeconds { get; set; } = 2f;

	/// <summary>被爆头后，身体受到的伤害倍率。</summary>
	[JsonPropertyName("body_damage_multiplier")]
	public float BodyDamageMultiplier { get; set; } = 1.25f;
}
