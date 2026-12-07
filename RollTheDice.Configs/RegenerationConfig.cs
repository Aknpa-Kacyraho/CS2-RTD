using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class RegenerationConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("out_of_combat_seconds")]
	public float OutOfCombatSeconds { get; set; } = 2f;

	[JsonPropertyName("heal_per_second")]
	public float HealPerSecond { get; set; } = 6f;

	/// <summary>按 E 引导完成后，自己与附近队友回复的生命值。</summary>
	[JsonPropertyName("active_heal")]
	public int ActiveHeal { get; set; } = 25;

	/// <summary>主动治疗的作用半径。</summary>
	[JsonPropertyName("active_radius")]
	public float ActiveRadius { get; set; } = 400f;

	/// <summary>按 E 后的引导时间；移动/开火/受击会取消。</summary>
	[JsonPropertyName("channel_seconds")]
	public float ChannelSeconds { get; set; } = 2f;

	/// <summary>主动治疗的冷却。</summary>
	[JsonPropertyName("active_cooldown")]
	public float ActiveCooldown { get; set; } = 12f;
}
