using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

/// <summary>
/// CounterBeat：受到有效敌方枪械伤害后开启短窗口，按 E 触发 0.6s 减伤。
/// 第一版只做防御，不做反伤；窗口外按 E 不消耗冷却。
/// </summary>
public class CounterBeatConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	/// <summary>受击后允许按 E 反制的窗口长度。</summary>
	[JsonPropertyName("window_seconds")]
	public float WindowSeconds { get; set; } = 0.5f;

	/// <summary>成功触发后的减伤比例（0~0.99）。</summary>
	[JsonPropertyName("reduction")]
	public float Reduction { get; set; } = 0.4f;

	/// <summary>减伤持续时间。</summary>
	[JsonPropertyName("active_seconds")]
	public float ActiveSeconds { get; set; } = 0.6f;

	/// <summary>成功触发后的冷却。</summary>
	[JsonPropertyName("cooldown_seconds")]
	public float CooldownSeconds { get; set; } = 8f;
}
