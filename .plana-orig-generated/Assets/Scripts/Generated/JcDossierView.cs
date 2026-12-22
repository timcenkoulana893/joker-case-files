using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The dossier: everything the inspector has to show for the work so far, as a summary and
/// then a line per file.
///
/// A row for a case that has never been opened says NOT OPENED and draws an empty bar
/// rather than nothing at all, so the screen reads as six files of which some are closed
/// rather than as a screen that only half rendered.
///
/// Tapping a row does something: a closed file opens its result card, an open one starts
/// it. Rows for sealed files are not tappable and say what will unseal them.
/// </summary>
public sealed class JcDossierView : MonoBehaviour
{
    private bool _built;
    private RectTransform _frame;
    private RectTransform _body;

    private void OnEnable()
    {
        this.EnsureBuilt();
        this.Refresh();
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
        if (root == null)
        {
            return;
        }

        this._frame = JcWidgets.PageShell(root, JcConfig.Dossier, () => this.OnBack());
        this._body = JcUi.Stretch(this._frame, "Body", 0f, 0f, 0f, 0f);
        JcWidgets.Footer(this._frame, JcConfig.Menu, () => this.OnBack());
    }

    private void Refresh()
    {
        if (this._body == null)
        {
            return;
        }

        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this._body);
        }

        JcUi.Clear(this._body);
        this.BuildSummary();
        for (int i = 0; i < JcCases.Count; i++)
        {
            this.BuildRow(i);
        }

        this.StartCoroutine(JcUi.FadeIn(JcUi.Group(this.gameObject), 0.26f));
    }

    /// <summary>Four figures in a two by two. A figure that is still zero is not drawn - and
    /// when fewer than two survive, the card carries one honest line instead of a grid of
    /// nothing.</summary>
    private void BuildSummary()
    {
        RectTransform seat = JcUi.At(this._body, "Summary", JcConfig.CanvasHalf, JcConfig.SummaryCardY,
            JcConfig.PageWidth, JcConfig.SummaryCardHeight);
        RectTransform body = JcWidgets.Card(seat, 30f);
        float width = JcConfig.PageWidth - 6f;
        float height = JcConfig.SummaryCardHeight - 6f;

        int solved = JcStore.Solved;
        int clues = JcStore.Clues;
        int fastest = JcStore.Fastest;
        float chain = JcStore.BestChain;
        int shown = 0;

        if (solved > 0)
        {
            this.BuildFigure(body, width, height, shown, "CASES CLOSED",
                JcText.OutOf(solved, JcCases.Count), JcPalette.Gold);
            shown = shown + 1;
        }

        if (clues > 0)
        {
            this.BuildFigure(body, width, height, shown, "CLUES FOUND",
                JcText.OutOf(clues, JcCases.Count * JcCases.CluesPerCase), JcPalette.Lilac);
            shown = shown + 1;
        }

        if (chain > 1.0f)
        {
            this.BuildFigure(body, width, height, shown, "BEST CHAIN",
                JcText.Multiplier(chain), JcPalette.Crimson);
            shown = shown + 1;
        }

        if (fastest > 0)
        {
            this.BuildFigure(body, width, height, shown, "FASTEST CLOSE",
                JcText.Clock(fastest), JcPalette.Paper);
            shown = shown + 1;
        }

        if (shown >= 2)
        {
            return;
        }

        JcUi.Clear(body);
        JcWidgets.EmptyNote(body, JcText.Lines("NOTHING ON FILE YET",
            "CLOSE A CASE AND THE DOSSIER FILLS ITSELF"));
    }

    private void BuildFigure(RectTransform body, float width, float height, int slot,
                             string label, string value, Color accent)
    {
        float x = slot % 2 == 0 ? width * 0.25f : width * 0.75f;
        float y = slot < 2 ? height * 0.3f : height * 0.74f;
        RectTransform seat = JcUi.At(body, "Figure" + slot.ToString(), x, y, width * 0.44f, height * 0.4f);
        JcWidgets.Readout(seat, width * 0.44f, height * 0.4f, label, value, accent);
    }

    private void BuildRow(int index)
    {
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        bool unlocked = JcStore.IsUnlocked(index);
        bool solved = JcStore.IsSolved(index);
        if (art == null)
        {
            return;
        }


        RectTransform seat = JcUi.At(this._body, "Row" + index.ToString(), JcConfig.CanvasHalf,
            JcConfig.DossierFirstRowY + JcConfig.RowPitch * index, JcConfig.PageWidth, JcConfig.RowHeight);
        RectTransform body = JcWidgets.Card(seat, 24f);
        float width = JcConfig.PageWidth - 6f;
        float height = JcConfig.RowHeight - 6f;

        RectTransform stamp = JcUi.At(body, "Stamp", 72f, height * 0.5f, 76f, 76f);
        JcUi.Picture(stamp, solved ? art.Pin : art.PlantMark, solved ? JcPalette.Gold : JcPalette.Alt);

        float textLeft = 136f;
        float textWidth = width - textLeft - 220f;
        RectTransform name = JcUi.At(body, "Name", textLeft + textWidth * 0.5f, 52f, textWidth, 50f);
        TextMeshProUGUI nameLabel = JcUi.Label(name, font, unlocked ? JcCases.Name(index) : "SEALED FILE",
            JcConfig.BodySize, unlocked ? JcPalette.Paper : JcPalette.Muted);
        JcText.Align(nameLabel, TextAlignmentOptions.Left);

        RectTransform note = JcUi.At(body, "Note", textLeft + textWidth * 0.5f, 108f, textWidth, 46f);
        TextMeshProUGUI noteLabel = JcUi.Label(note, font, this.RowNote(index, unlocked, solved),
            JcConfig.LabelSize, JcPalette.Muted);
        JcText.Align(noteLabel, TextAlignmentOptions.Left);

        RectTransform rank = JcUi.At(body, "Rank", width - 110f, height * 0.5f, 180f, 70f);
        JcUi.Label(rank, font, solved ? "RANK " + JcRank.Letter(JcStore.BestRank(index)) : "UNSOLVED",
            JcConfig.LabelSize, solved ? JcPalette.Gold : JcPalette.Muted);

        this.BuildRowBar(body, width, index);

        if (!unlocked)
        {
            return;
        }

        int captured = index;
        JcWidgets.HitArea(seat, 0, () => this.OnRow(captured));
    }

    /// <summary>A bar of five segments, one per clue found on the best run of that file. It
    /// is drawn even at zero, because an empty bar is the picture of a file nobody has
    /// opened yet.</summary>
    private void BuildRowBar(RectTransform body, float width, int index)
    {
        JcArt art = JcArt.Instance;
        bool solved = JcStore.IsSolved(index);
        float barWidth = width - 360f;
        RectTransform bar = JcUi.At(body, "Bar", 136f + barWidth * 0.5f, 142f, barWidth, 14f);
        JcUi.Plate(bar, art == null ? null : art.Plate, JcPalette.Surface, 7f);
        if (!solved)
        {
            return;
        }

        RectTransform fill = JcUi.Node(bar, "Fill");
        fill.anchorMin = new Vector2(0f, 0f);
        fill.anchorMax = new Vector2(1f, 1f);
        fill.pivot = new Vector2(0f, 0.5f);
        fill.offsetMin = new Vector2(0f, 0f);
        fill.offsetMax = new Vector2(0f, 0f);
        Image image = JcUi.Plate(fill, art == null ? null : art.Plate, JcPalette.Gold, 7f);
        JcUi.SetMeter(image, this.RankShare(JcStore.BestRank(index)));
    }

    private float RankShare(int rank)
    {
        if (rank >= JcRank.RankS)
        {
            return 1f;
        }

        if (rank == JcRank.RankA)
        {
            return 0.8f;
        }

        if (rank == JcRank.RankB)
        {
            return 0.6f;
        }

        return 0.4f;
    }

    private string RowNote(int index, bool unlocked, bool solved)
    {
        if (!unlocked)
        {
            return "CLOSE CASE " + index.ToString() + " TO OPEN";
        }

        if (!solved)
        {
            return "NOT OPENED - TAP TO START";
        }

        return "BEST " + JcStore.BestScore(index).ToString() + "   ·   TAP FOR THE FILE";
    }

    /// <summary>A closed file opens its result card; an open one starts. Either way the tap
    /// changes the screen, which is what a row has to do to be worth drawing as a
    /// control.</summary>
    private void OnRow(int index)
    {
        JcApp app = JcApp.Instance;
        if (app == null)
        {
            return;
        }

        if (!JcStore.IsSolved(index))
        {
            app.OpenCase(index);
            return;
        }

        app.OpenResult();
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
