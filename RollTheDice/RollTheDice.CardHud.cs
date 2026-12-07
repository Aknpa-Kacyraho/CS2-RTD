using System;
using System.Collections.Generic;
using System.Linq;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Commands;
using RollTheDice.Dices;

namespace RollTheDice;

/// <summary>
/// 可点击卡片的展示/输入接线。真正的抽取/结算仍在 CardChoice；这里只负责
/// 把候选渲染成 3 张卡，并把点击转回 ResolveCardChoice。
/// PanoramaManager 负责 custom_hud_layout 的实体、传输、输入捕获与清理。
/// </summary>
public partial class RollTheDice
{
	private CardHud? _cardHud;
	private bool _cardHudTestMode;

	private bool EnsureCardHud()
	{
		if (_cardHud != null)
		{
			return true;
		}
		_cardHud = new CardHud();
		if (_cardHud.Ensure())
		{
			_cardHud.CardClicked += OnCardHudClicked;
			return true;
		}
		DisposeCardHud();
		return false;
	}

	private void DisposeCardHud()
	{
		if (_cardHud != null)
		{
			_cardHud.CardClicked -= OnCardHudClicked;
			_cardHud.Dispose();
		}
		_cardHud = null;
		_cardHudTestMode = false;
	}

	private bool ShowCardHud(CCSPlayerController player, PendingCardChoice state, int remaining)
	{
		if (!EnsureCardHud())
		{
			return false;
		}
		List<CardHud.CardView> cards = state.Candidates.Take(3).Select(dice =>
		{
			string tier = GetDiceTier(dice);
			string description = DiceUi.DiceDescription(dice, ((BasePlugin)this).Localizer);
			if (description.Length > 160)
			{
				description = description[..157] + "...";
			}
			return new CardHud.CardView(
				DiceUi.DiceName(dice, ((BasePlugin)this).Localizer),
				DiceUi.TierLabel(tier),
				TierClass(tier),
				description);
		}).ToList();
		string title = ((BasePlugin)this).Localizer["card_choice.title"].Value
			.Replace("{seconds}", remaining.ToString());
		string subtitle = ((BasePlugin)this).Localizer["card_choice.panorama_hint"].Value;
		_cardHudTestMode = false;
		return _cardHud!.Show(player, cards, title, subtitle);
	}

	private static string TierClass(string tier)
	{
		return tier switch
		{
			"rare" => "TierRare",
			"epic" => "TierEpic",
			"legendary" => "TierLegendary",
			"combo" => "TierCombo",
			_ => "TierCommon"
		};
	}

	private void HandleCardHudTest(CCSPlayerController player, CommandInfo command)
	{
		if (player == null || !player.IsValid)
		{
			return;
		}
		if (!EnsureCardHud())
		{
			player.PrintToChat(" [RTD] CardHud unavailable: PanoramaManager spawn failed.");
			return;
		}
		List<CardHud.CardView> cards = new List<CardHud.CardView>
		{
			new CardHud.CardView("测试卡片 A", "普通", "TierCommon", "这是一张测试卡，点我。"),
			new CardHud.CardView("测试卡片 B", "稀有", "TierRare", "第二张测试卡。"),
			new CardHud.CardView("测试卡片 C", "史诗", "TierEpic", "第三张测试卡。")
		};
		_cardHudTestMode = true;
		if (!_cardHud!.Show(player, cards, "RTD 可点击卡片 PoC", "点击任意卡片；再次输入 !rtd cardhud 重开"))
		{
			_cardHudTestMode = false;
			player.PrintToChat(" [RTD] Panorama layout unavailable on this client: subscribe/mount the card UI addon (3849987613).");
			return;
		}
		player.PrintToChat(" [RTD] cardhud shown. If you see NO cards, the client did not load the UI addon:");
		player.PrintToChat(" [RTD] subscribe workshop item 3849987613, wait for download, then fully restart CS2.");
	}

	private void OnCardHudClicked(CCSPlayerController player, int index)
	{
		if (player == null || !player.IsValid || player.IsBot || player.IsHLTV)
		{
			return;
		}
		// A real click is the only reliable proof that the client loaded the layout.
		// It also covers the !rtd cardhud test cards.
		MarkCardHudVerified(player);
		if (_cardHudTestMode)
		{
			_cardHudTestMode = false;
			_cardHud?.Hide(player);
			player.PrintToChat($" [RTD] cardhud click: {index}");
			return;
		}
		if (_cardChoices.TryGetValue(player.SteamID, out PendingCardChoice? state) && !state.Resolved)
		{
			ResolveCardChoice(player.SteamID, index, timedOut: false);
		}
	}
}
