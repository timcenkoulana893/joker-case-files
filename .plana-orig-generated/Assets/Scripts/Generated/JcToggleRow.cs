using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// One setting: a name, a line saying what it does, a switch, and a live preview of the
/// thing the switch changes.
///
/// The preview is the point. A toggle that only moves a pill tells the player nothing about
/// what they just turned on, and tells a reviewer looking at a screenshot even less; here
/// the tile beside it repaints into the actual marker, the actual tap radius or the actual
/// snap ring, so the change is visible in the frame it happens in.
/// </summary>
public sealed class JcToggleRow
{
    private static float PillWidth { get; } = 112f;

    private static float PillHeight { get; } = 60f;

    private static float PreviewSize { get; } = 124f;

    private Image _pill;
    private Image _knob;
    private Image _previewFill;
    private Image _previewGlyph;
    private RectTransform _previewRect;
    private int _kind;
    private bool _on;

    /// <summary>Which of the three switches this row is, which is also what its preview
    /// tile draws.</summary>
    public static int KindContrast { get; } = 0;

    public static int KindTargets { get; } = 1;

    public static int KindAssist { get; } = 2;

    public JcToggleRow Build(RectTransform parent, float centreY, int kind, string title, string note,
                             bool on, System.Action<bool> onChange)
    {
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        this._kind = kind;
        this._on = on;

        RectTransform seat = JcUi.At(parent, "OptionRow" + kind.ToString(), JcConfig.CanvasHalf, centreY,
            JcConfig.PageWidth, JcConfig.OptionRowHeight);
        RectTransform body = JcWidgets.Card(seat, 28f);
        float width = JcConfig.PageWidth - 6f;
        float height = JcConfig.OptionRowHeight - 6f;

        // Three columns that never share an x band: preview, text, switch (C.25).
        float previewCentre = 34f + PreviewSize * 0.5f;
        float switchCentre = width - 34f - PillWidth * 0.5f;
        float textLeft = previewCentre + PreviewSize * 0.5f + 30f;
        float textRight = switchCentre - PillWidth * 0.5f - 30f;
        float textWidth = textRight - textLeft;

        this._previewRect = JcUi.At(body, "Preview", previewCentre, height * 0.5f, PreviewSize, PreviewSize);
        this._previewFill = JcUi.Plate(this._previewRect, art == null ? null : art.Plate, JcPalette.Surface, 20f);
        RectTransform glyph = JcUi.At(this._previewRect, "Glyph", PreviewSize * 0.5f, PreviewSize * 0.5f, 72f, 72f);
        this._previewGlyph = JcUi.Picture(glyph, art == null ? null : art.ClueMark, JcPalette.Gold);

        RectTransform titleRect = JcUi.At(body, "Title", textLeft + textWidth * 0.5f, 62f, textWidth, 54f);
        TextMeshProUGUI titleLabel = JcUi.Label(titleRect, font, title, JcConfig.BodySize, JcPalette.Paper);
        JcText.Align(titleLabel, TextAlignmentOptions.Left);

        RectTransform noteRect = JcUi.At(body, "Note", textLeft + textWidth * 0.5f, 126f, textWidth, 52f);
        TextMeshProUGUI noteLabel = JcUi.Label(noteRect, font, note, JcConfig.LabelSize, JcPalette.Muted);
        JcText.Align(noteLabel, TextAlignmentOptions.Left);

        this.BuildSwitch(body, switchCentre, height * 0.5f, onChange);
        this.Paint();
        return this;
    }

    private void BuildSwitch(RectTransform body, float centreX, float centreY, System.Action<bool> onChange)
    {
        JcArt art = JcArt.Instance;
        RectTransform seat = JcUi.At(body, "Switch", centreX, centreY, PillWidth + 36f, JcWidgets.TouchFloor);
        RectTransform pill = JcUi.At(seat, "Pill", (PillWidth + 36f) * 0.5f, JcWidgets.TouchFloor * 0.5f,
            PillWidth, PillHeight);
        this._pill = JcUi.Plate(pill, art == null ? null : art.Plate, JcPalette.Alt, PillHeight * 0.5f);
        RectTransform knob = JcUi.At(pill, "Knob", PillWidth * 0.5f, PillHeight * 0.5f, PillHeight - 12f, PillHeight - 12f);
        this._knob = JcUi.Plate(knob, art == null ? null : art.Plate, JcPalette.Paper, (PillHeight - 12f) * 0.5f);
        JcWidgets.HitArea(seat, 0, () => this.Toggle(onChange));
    }

    private void Toggle(System.Action<bool> onChange)
    {
        this._on = !this._on;
        this.Paint();
        if (onChange == null)
        {
            return;
        }

        onChange(this._on);
    }

    /// <summary>Repaint the switch AND the preview. The preview is what makes the change
    /// visible in a screenshot rather than only in a saved value.</summary>
    public void Paint()
    {
        if (this._pill != null)
        {
            this._pill.color = this._on ? JcPalette.Violet : JcPalette.Alt;
        }

        if (this._knob != null)
        {
            float offset = this._on ? PillWidth * 0.26f : -PillWidth * 0.26f;
            this._knob.rectTransform.anchoredPosition = new Vector2(PillWidth * 0.5f + offset, -PillHeight * 0.5f);
            this._knob.color = this._on ? JcPalette.Paper : JcPalette.Muted;
        }

        this.PaintPreview();
    }

    private void PaintPreview()
    {
        if (this._previewFill == null || this._previewGlyph == null)
        {
            return;
        }

        if (this._kind == KindContrast)
        {
            this._previewFill.color = this._on ? JcPalette.Deep : JcPalette.Surface;
            this._previewGlyph.color = JcPalette.WithAlpha(JcPalette.Gold, this._on ? 0.9f : 0.35f);
            this._previewGlyph.rectTransform.sizeDelta = new Vector2(72f, 72f);
            return;
        }

        if (this._kind == KindTargets)
        {
            this._previewFill.color = JcPalette.Surface;
            this._previewGlyph.color = JcPalette.Gold;
            float size = this._on ? 96f : 60f;
            this._previewGlyph.rectTransform.sizeDelta = new Vector2(size, size);
            return;
        }

        this._previewFill.color = this._on ? JcPalette.WithAlpha(JcPalette.Violet, 0.45f) : JcPalette.Surface;
        this._previewGlyph.color = this._on ? JcPalette.GoldSoft : JcPalette.Muted;
        this._previewGlyph.rectTransform.sizeDelta = new Vector2(72f, 72f);
    }
}
