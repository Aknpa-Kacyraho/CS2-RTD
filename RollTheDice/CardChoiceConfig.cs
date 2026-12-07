using System.Text.Json.Serialization;

namespace RollTheDice;

/// <summary>
/// 每回合开始的三选一卡片模式。开启后取代 <c>RollTheDiceOnRoundStart</c> 的随机发放：
/// 每个活着的真人玩家获得一组候选，选择后只保留所选骰子。
/// </summary>
public class CardChoiceConfig
{
	[JsonPropertyName("enabled")]
	public bool Enabled { get; set; } = false;

	[JsonPropertyName("candidate_count")]
	public int CandidateCount { get; set; } = 3;

	[JsonPropertyName("choice_seconds")]
	public int ChoiceSeconds { get; set; } = 15;

	[JsonPropertyName("auto_open")]
	public bool AutoOpen { get; set; } = true;

	[JsonPropertyName("reopen_with_command")]
	public bool ReopenWithCommand { get; set; } = true;

	/// <summary>
	/// 展示层：center_html（数字键菜单，默认）或 panorama（可点击卡片）。
	/// panorama 需要客户端 UI addon；失败时自动回退 center_html。
	/// </summary>
	[JsonPropertyName("ui_mode")]
	public string UiMode { get; set; } = "center_html";

	/// <summary>panorama 模式使用的客户端布局路径。</summary>
	[JsonPropertyName("panorama_layout")]
	public string PanoramaLayout { get; set; } = "panorama/layout/custom_game/rtd_cards.vxml";

	/// <summary>
	/// 候选是否来自同一个稀有度档。true 时先抽档位再抽同档候选，最终获得概率
	/// 与 tier_weights 一致；false 时回退到旧的全池加权抽。
	/// </summary>
	[JsonPropertyName("same_tier_candidates")]
	public bool SameTierCandidates { get; set; } = true;

	/// <summary>候选优先排除玩家已持有的非叠加 dice。</summary>
	[JsonPropertyName("exclude_held")]
	public bool ExcludeHeld { get; set; } = true;

	/// <summary>每回合允许免费重抽的次数（0 = 关闭）。</summary>
	[JsonPropertyName("reroll_per_round")]
	public int RerollPerRound { get; set; } = 1;

	/// <summary>连续 N 次未获得 epic 及以上后，下一次强制 epic+；0 = 关闭。</summary>
	[JsonPropertyName("pity_epic")]
	public int PityEpic { get; set; } = 0;

	/// <summary>连续 N 次未获得 legendary/combo 后，下一次强制其中之一；0 = 关闭。</summary>
	[JsonPropertyName("pity_legendary")]
	public int PityLegendary { get; set; } = 0;
}
