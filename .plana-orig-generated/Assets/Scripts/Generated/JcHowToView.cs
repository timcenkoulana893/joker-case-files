using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// What a case asks of the player, in five rows: read the room, mark what is staged, string
/// the chain the legend names, throw out what was planted, and watch the clock that every
/// one of those buys or costs.
///
/// Each row carries the real art of the thing it describes, so the page teaches the picture
/// as well as the rule - the gold mark here is the same gold mark the room hides.
/// </summary>
public sealed class JcHowToView : MonoBehaviour
{
    private static float FirstRowY { get; } = 440f;

    private static float RowPitch { get; } = 290f;

    private static float RowHeight { get; } = 250f;

    private static float ClosingY { get; } = 1820f;

    private bool _built;

    private void OnEnable()
    {
        this.EnsureBuilt();
        this.PlayIntro();
    }

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildPage();
    }

    private void BuildPage()
    {
        RectTransform root = this.transform as RectTransform;
        JcArt art = JcArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform frame = JcWidgets.PageShell(root, JcConfig.HowTo, () => this.OnBack());

        this.BuildRow(frame, 0, art.ClueMark, JcPalette.Gold, "MARK WHAT IS STAGED",
            "TAP THE ROOM. FIVE OF THE EIGHT MARKS" + JcConfig.Br + "ARE REAL CLUES, AND EACH ONE BUYS TIME.");
        this.BuildRow(frame, 1, art.PlantMark, JcPalette.Crimson, "THREE WERE PLANTED",
            "A PLANT WEARS THE SAME SHAPE AS A CLUE." + JcConfig.Br + "ONLY THE CORKBOARD TELLS THEM APART.");
        this.BuildRow(frame, 2, art.Pin, JcPalette.Lilac, "STRING THE CHAIN",
            "DRAG PIN TO PIN IN THE ORDER THE LEGEND" + JcConfig.Br + "GIVES. FOUR LINKS CLOSE THE CASE.");
        this.BuildRow(frame, 3, art.Folder, JcPalette.GoldSoft, "THROW OUT THE PLANTS",
            "DRAG A PLANT ONTO DISCARD FOR TIME." + JcConfig.Br + "A REAL CLUE IS ALWAYS HANDED BACK.");
        this.BuildRow(frame, 4, art.IconPause, JcPalette.Paper, "THE CLOCK IS THE ONLY LOSS",
            "A WRONG TAP COSTS THREE SECONDS AND A PIP." + JcConfig.Br + "AT FIVE PIPS IT COSTS NO MORE TIME - ONLY RANK.");

        RectTransform closing = JcUi.At(frame, "Closing", JcConfig.CanvasHalf, ClosingY,
            JcConfig.PageWidth, 60f);
        JcUi.Label(closing, art.Font,
            "EVERY CASE IS DEALT FRESH - THE MARKS, THE CHAIN AND THE ROOM ALL MOVE",
            JcConfig.LabelSize, JcPalette.Muted);

        JcWidgets.Footer(frame, JcConfig.Menu, () => this.OnBack());
    }

    /// <summary>One rule. The icon lives alone in its gutter and the text column starts well
    /// clear of it, so no glyph can ever run under the picture (C.25).</summary>
    private void BuildRow(RectTransform frame, int index, Sprite icon, Color tint, string title, string note)
    {
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        RectTransform seat = JcUi.At(frame, "RuleRow" + index.ToString(), JcConfig.CanvasHalf,
            FirstRowY + RowPitch * index, JcConfig.PageWidth, RowHeight);
        RectTransform body = JcWidgets.Card(seat, 28f);
        float width = JcConfig.PageWidth - 6f;
        float height = RowHeight - 6f;

        float gutterCentre = 96f;
        float gutterWidth = 120f;
        RectTransform tile = JcUi.At(body, "Tile", gutterCentre, height * 0.5f, gutterWidth, gutterWidth);
        JcUi.Plate(tile, art == null ? null : art.Plate, JcPalette.Surface, 22f);
        RectTransform glyph = JcUi.At(tile, "Glyph", gutterWidth * 0.5f, gutterWidth * 0.5f, 76f, 76f);
        JcUi.Picture(glyph, icon, tint);

        float textLeft = gutterCentre + gutterWidth * 0.5f + 34f;
        float textWidth = width - textLeft - 32f;
        RectTransform titleRect = JcUi.At(body, "Title", textLeft + textWidth * 0.5f, 68f, textWidth, 56f);
        TextMeshProUGUI titleLabel = JcUi.Label(titleRect, font, title, JcConfig.BodySize, tint);
        JcText.Align(titleLabel, TextAlignmentOptions.Left);

        RectTransform noteRect = JcUi.At(body, "Note", textLeft + textWidth * 0.5f, 150f, textWidth, 110f);
        TextMeshProUGUI noteLabel = JcUi.Label(noteRect, font, note, JcConfig.LabelSize, JcPalette.PaperSoft);
        JcText.Align(noteLabel, TextAlignmentOptions.Left);
    }

    private void PlayIntro()
    {
        this.StartCoroutine(JcUi.FadeIn(JcUi.Group(this.gameObject), 0.26f));
    }

    private void OnBack()
    {
        JcApp app = JcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
    }
}
