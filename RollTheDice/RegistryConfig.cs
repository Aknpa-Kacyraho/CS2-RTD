using System.Text.Json.Serialization;

namespace RollTheDice;

/// <summary>
/// 启动时的 dice 登记审计策略。默认只记录日志，不改变任何抽取行为；
/// 打开 strict 后，缺 config / 名称 / 稀有度的 dice 会被移出抽取池。
/// </summary>
public class RegistryConfig
{
	[JsonPropertyName("strict")]
	public bool Strict { get; set; } = false;

	/// <summary>保留字段：特效缺失目前只计数，不参与禁用。</summary>
	[JsonPropertyName("require_fx")]
	public bool RequireFx { get; set; } = false;
}
