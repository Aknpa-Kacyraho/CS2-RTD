using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class PistolMasterConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	/// <summary>手枪击杀后，下一次手枪命中的额外伤害倍率。</summary>
	[JsonPropertyName("next_hit_multiplier")]
	public float NextHitMultiplier { get; set; } = 1.5f;

	[JsonPropertyName("kill_reward")]
	public int KillReward { get; set; } = 150;
}
