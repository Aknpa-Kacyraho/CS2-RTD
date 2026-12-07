using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

public class EchoConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	[JsonPropertyName("base_fraction")]
	public float BaseFraction { get; set; } = 0.2f;

	[JsonPropertyName("stack_step")]
	public float StackStep { get; set; } = 0.1f;

	[JsonPropertyName("max_stacks")]
	public int MaxStacks { get; set; } = 4;

	[JsonPropertyName("delay_seconds")]
	public float DelaySeconds { get; set; } = 0.8f;

	[JsonPropertyName("max_damage")]
	public float MaxDamage { get; set; } = 60f;

	/// <summary>切换目标后多久重置共鸣层数。</summary>
	[JsonPropertyName("reset_seconds")]
	public float ResetSeconds { get; set; } = 3f;

	/// <summary>连续命中同一目标的叠层窗口。</summary>
	[JsonPropertyName("stack_window")]
	public float StackWindow { get; set; } = 1f;
}
