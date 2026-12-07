using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class FrostmourneConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("max_stacks")]
	public int MaxStacks { get; set; } = 3;

	/// <summary>每层持刀减伤；3 层=15%，不再使用旧的 60% 固定减伤。</summary>
	[JsonPropertyName("damage_reduction_per_stack")]
	public float DamageReductionPerStack { get; set; } = 0.05f;

	/// <summary>每层每 2 秒回复的 HP。</summary>
	[JsonPropertyName("heal_per_2s")]
	public int HealPer2s { get; set; } = 1;
}
