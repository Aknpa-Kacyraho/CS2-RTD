using System.Text.Json.Serialization;

namespace RollTheDice;

public class PlayerConfig
{
	[JsonPropertyName("rtd_on_spawn")]
	public bool RtdOnSpawn { get; set; } = false;

	[JsonPropertyName("show_dice_in_tab")]
	public bool ShowDiceInTab { get; set; } = true;

	/// <summary>
	/// 旧字段，已不再生效（自动弹卡实际看 CardHudEnabled）。
	/// 保留只为兼容已有 player_configs JSON，不要在新逻辑里读取。
	/// </summary>
	[JsonPropertyName("card_choice_auto_open")]
	public bool CardChoiceAutoOpen { get; set; } = false;

	/// <summary>
	/// 是否收到过有效的卡片点击。点击是唯一可靠的"客户端已加载 UI addon"证据；
	/// 未验证的玩家只会尝试一次三选一，超时后走随机发放。
	/// </summary>
	[JsonPropertyName("card_hud_verified")]
	public bool CardHudVerified { get; set; } = false;

	/// <summary>玩家是否允许使用可点击三选一；关闭后每回合随机发放。</summary>
	[JsonPropertyName("card_hud_enabled")]
	public bool CardHudEnabled { get; set; } = true;

	/// <summary>未验证玩家是否已经尝试过一次三选一，避免每回合都空白等待。</summary>
	[JsonPropertyName("card_hud_attempted")]
	public bool CardHudAttempted { get; set; } = false;

	/// <summary>
	/// 是否接受队友 Wolf 的狼群数量加成与狼嚎增益。默认关闭：
	/// 自己的 Wolf 效果照常生效，但不把队友拖进狼群玩法。
	/// </summary>
	[JsonPropertyName("wolf_pack_opt_in")]
	public bool WolfPackOptIn { get; set; } = false;
}
