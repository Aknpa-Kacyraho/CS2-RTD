using System.Text.Json.Serialization;

namespace RollTheDice.Configs;

/// <summary>
/// EchoMark：对敌人造成伤害后短窗口内按 E 标记目标，记录目标随后受到的伤害并反馈。
/// 只做情报，不追加伤害；目标死亡/断线不会影响已记录的反馈。
/// </summary>
public class EchoMarkConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = true;

	/// <summary>造成伤害后允许按 E 标记的窗口。</summary>
	[JsonPropertyName("mark_window_seconds")]
	public float MarkWindowSeconds { get; set; } = 3f;

	/// <summary>标记持续时间，也是伤害记录窗口。</summary>
	[JsonPropertyName("mark_seconds")]
	public float MarkSeconds { get; set; } = 5f;

	/// <summary>两次标记之间的冷却。</summary>
	[JsonPropertyName("cooldown_seconds")]
	public float CooldownSeconds { get; set; } = 10f;
}
