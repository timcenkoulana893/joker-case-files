using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The read-outs across the top of a case: how many clues are in, how much clock is left,
/// how much suspicion the inspector has drawn, and what the chain is currently worth.
///
/// The clock bar is ANCHOR driven rather than measured, so it is correct on the very first
/// frame, before any layout pass has run - a bar that waits for a measurement shows empty
/// in exactly the frame a capture is most likely to take.
///
/// It answers in colour before it answers in length: the fill turns crimson under a quarter
/// left, which is a thing a player reads without reading.
/// </summary>
public sealed class JcHudView
{
    private static int PipCount { get; } = 5;

    private static float PipSize { get; } = 34f;

    private static float PipGap { get; } = 14f;

    private TextMeshProUGUI _clues;
    private TextMeshProUGUI _clock;
    private TextMeshProUGUI _chain;
    private Image _clockFill;
    private Image[] _pips;
    private RectTransform _clockRect;

    public RectTransform ClockRect
    {
        get { return this._clockRect; }
    }

    /// <summary>Build the HUD into the card body it is handed. Sizes come in rather than
    /// being measured, because this runs before the first layout pass.</summary>
    public JcHudView Build(RectTransform body, float width, float height)
    {
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;

        RectTransform cluesRect = JcUi.At(body, "Clues", 160f, 58f, 280f, 56f);
        this._clues = JcUi.Label(cluesRect, font, "", JcConfig.CaptionSize, JcPalette.Gold);

        RectTransform clockLabel = JcUi.At(body, "Clock", width * 0.5f, 58f, 280f, 64f);
        this._clock = JcUi.Label(clockLabel, font, "", JcConfig.TitleSize, JcPalette.Paper);

        this.BuildPips(body, width);

        this._clockRect = JcUi.At(body, "ClockBar", width * 0.5f, 140f, width - 66f, 36f);
        this._clockFill = JcUi.Meter(this._clockRect, art == null ? null : art.Plate,
            JcPalette.Surface, JcPalette.Gold, 18f, 4f);

        RectTransform chainRect = JcUi.At(body, "Chain", width * 0.5f, 192f, width - 66f, 44f);
        this._chain = JcUi.Label(chainRect, font, "", JcConfig.LabelSize, JcPalette.PaperSoft);
        return this;
    }

    /// <summary>Five diamonds in their own column on the right, well clear of the clock
    /// figure's band so no glyph ever runs under a pip (C.25).</summary>
    private void BuildPips(RectTransform body, float width)
    {
        JcArt art = JcArt.Instance;
        this._pips = new Image[PipCount];
        float span = PipCount * PipSize + (PipCount - 1) * PipGap;
        float first = width - 24f - span + PipSize * 0.5f;
        for (int i = 0; i < PipCount; i++)
        {
            RectTransform pip = JcUi.At(body, "Pip" + i.ToString(),
                first + (PipSize + PipGap) * i, 58f, PipSize, PipSize);
            this._pips[i] = JcUi.Plate(pip, art == null ? null : art.Plate, JcPalette.Border, 8f);
            JcUi.SetAngle(pip, 45f);
        }
    }

    public void Repaint(JcRound round)
    {
        if (round == null)
        {
            return;
        }

        JcText.SetText(this._clues, "CLUES  " + JcText.OutOf(round.CluesFound, JcCases.CluesPerCase));
        JcText.SetText(this._clock, JcText.Clock(round.Clock.Remaining));
        JcText.SetColour(this._clock, JcPalette.ClockTint(round.Clock.Share));
        JcUi.SetMeter(this._clockFill, round.Clock.Share);
        if (this._clockFill != null)
        {
            this._clockFill.color = JcPalette.ClockTint(round.Clock.Share);
        }

        this.PaintPips(round.Suspicion);
        JcText.SetText(this._chain, this.ChainLine(round));
    }

    private string ChainLine(JcRound round)
    {
        string lens = round.Phase == JcRound.PhaseSweep
            ? JcConfig.Lens + " " + round.LensLeft.ToString()
            : "LINKS " + JcText.OutOf(round.LinksMade, JcCases.LinksPerCase);
        return "CHAIN " + JcText.Multiplier(round.Multiplier) + "   ·   " + lens;
    }

    private void PaintPips(int suspicion)
    {
        for (int i = 0; i < this._pips.Length; i++)
        {
            if (this._pips[i] == null)
            {
                continue;
            }

            this._pips[i].color = i < suspicion ? JcPalette.Crimson : JcPalette.Border;
        }
    }
}
