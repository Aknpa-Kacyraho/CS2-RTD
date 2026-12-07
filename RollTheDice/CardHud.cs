using System;
using System.Collections.Generic;
using CounterStrikeSharp.API.Core;
using PanoramaManager;

namespace RollTheDice;

/// <summary>
/// PanoramaManager-backed clickable card panel. The library owns custom_hud_layout
/// entity lifetime, per-player variables, transmit filtering, input capture and cleanup;
/// this class only maps RTD card state to row variables/classes.
/// </summary>
public sealed class CardHud
{
	public sealed record CardView(string Name, string TierLabel, string TierClass, string Description);

	private const string LayoutPath = "panorama/layout/custom_game/rtd_cards.vxml_c";

	private static readonly LayoutContract Contract = new()
	{
		RootPanelId = "rtd_cards_root",
		RowCount = 3,
		CaptureInput = true,
		HideFromSpectators = true,
		SharedText = false,
		HiddenClass = "hidden",
	};

	private static readonly string[] TierClasses =
	{
		"TierCommon", "TierRare", "TierEpic", "TierLegendary", "TierCombo"
	};

	private PanelHandle? _panel;

	public bool IsReady => _panel != null;

	/// <summary>Raised with the clicked row index (0..2).</summary>
	public event Action<CCSPlayerController, int>? CardClicked;

	public bool Ensure()
	{
		if (_panel != null)
		{
			return true;
		}
		try
		{
			_panel = Panorama.Spawn(LayoutPath, Contract);
			_panel.OnEvent += OnPanelEvent;
			return true;
		}
		catch (Exception ex)
		{
			Console.WriteLine("[RTD] CardHud.Ensure failed: " + ex.Message);
			_panel = null;
			return false;
		}
	}

	public bool Show(CCSPlayerController player, IReadOnlyList<CardView> cards, string title, string subtitle)
	{
		if (_panel == null || player == null || !player.IsValid)
		{
			return false;
		}
		_panel.Title = title;
		_panel.Subtitle = subtitle;
		_panel.Open(player);
		// Open() closes itself when the client has no layout / no per-slot state
		// (PanoramaManager logs "first draw ... wrote nothing"). That is the reliable
		// runtime signal to fall back to CenterHtml instead of leaving an empty cursor.
		if (!_panel.IsOpenFor(player))
		{
			return false;
		}
		for (int i = 0; i < 3; i++)
		{
			string row = "row" + i;
			if (i >= cards.Count)
			{
				_panel.SetClassFor(player, row, "hidden", true);
				continue;
			}
			CardView view = cards[i];
			// Title gets name + tier; the full description goes on the second line.
			_panel.SetVariableFor(player, row + "_title", $"{view.Name} [{view.TierLabel}]");
			_panel.SetVariableFor(player, row + "_sub", view.Description);
			_panel.SetClassFor(player, row, "hidden", false);
			foreach (string tierClass in TierClasses)
			{
				_panel.SetClassFor(player, row, tierClass, tierClass == view.TierClass);
			}
		}
		return true;
	}

	public void Hide(CCSPlayerController player)
	{
		if (_panel == null || player == null || !player.IsValid)
		{
			return;
		}
		_panel.Close(player);
	}

	private void OnPanelEvent(PanelEvent e)
	{
		if (e.Action != PanelAction.Button && e.Action != PanelAction.Click)
		{
			return;
		}
		string id = e.ElementId;
		// The layout uses rtd_card_N_btn instead of the contract's rowN_btn, so a click
		// is delivered as PanelAction.Button. rowN_btn would be matched against the
		// menu's RowMap first, and our per-player cards never populate SetItems(RowMap).
		if (string.IsNullOrEmpty(id) ||
			!id.StartsWith("rtd_card_", StringComparison.Ordinal) ||
			!id.EndsWith("_btn", StringComparison.Ordinal))
		{
			return;
		}
		if (!int.TryParse(id.AsSpan(9, 1), out int index) || index < 0 || index >= 3)
		{
			return;
		}
		CardClicked?.Invoke(e.Player, index);
	}

	public void Dispose()
	{
		if (_panel == null)
		{
			return;
		}
		try
		{
			_panel.Dispose();
		}
		catch
		{
		}
		_panel = null;
	}
}
