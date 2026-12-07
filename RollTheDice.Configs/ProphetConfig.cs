using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class ProphetConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("gain_interval")]
	public float GainInterval { get; set; } = 5f;

	[JsonPropertyName("max_stacks")]
	public int MaxStacks { get; set; } = 10;

	/// <summary>两次抵挡之间的最短间隔，避免霰弹枪/多段伤害一发消耗多层。</summary>
	[JsonPropertyName("block_cooldown")]
	public float BlockCooldown { get; set; } = 0.25f;
}
