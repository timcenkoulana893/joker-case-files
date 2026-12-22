using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The vault: the twelve things a closed case can leave behind - six artefacts taken from
/// the rooms, six dossier pages written about them.
///
/// It is paged six at a time rather than scrolled. A scroll rect would be one more thing to
/// get wrong and would photograph as a half-cut grid; two pages and a pair of keys show the
/// whole collection in two frames.
///
/// On a fresh install it says so in as many words. An empty grid with nothing written on it
/// reads as a screen that failed to load.
/// </summary>
public sealed class JcVaultView : MonoBehaviour
{
    private static int PerPage { get; } = 6;

    private bool _built;
    private int _page;
    private RectTransform _frame;
    private RectTransform _grid;
    private TextMeshProUGUI _pageLabel;
    private JcKey _prev;
    private JcKey _next;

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

        this._frame = JcWidgets.PageShell(root, JcConfig.Vault, () => this.OnBack());
        this._grid = JcUi.Stretch(this._frame, "Grid", 0f, 0f, 0f, 0f);
        this.BuildPager();
        JcWidgets.Footer(this._frame, JcConfig.Menu, () => this.OnBack());
    }

    private void BuildPager()
    {
        JcArt art = JcArt.Instance;
        RectTransform prevSeat = JcUi.At(this._frame, "PrevKey", JcConfig.CanvasHalf - JcConfig.PagerOffset,
            JcConfig.PagerY, JcConfig.PagerWidth, JcConfig.KeyHeight);
        this._prev = JcWidgets.Secondary(prevSeat, "PREV", JcConfig.BodySize, 0, () => this.OnPage(-1));

        RectTransform nextSeat = JcUi.At(this._frame, "NextKey", JcConfig.CanvasHalf + JcConfig.PagerOffset,
            JcConfig.PagerY, JcConfig.PagerWidth, JcConfig.KeyHeight);
        this._next = JcWidgets.Secondary(nextSeat, "NEXT", JcConfig.BodySize, 0, () => this.OnPage(1));

        RectTransform caption = JcUi.At(this._frame, "PageLabel", JcConfig.CanvasHalf, JcConfig.PagerY, 300f, 60f);
        this._pageLabel = JcUi.Label(caption, art == null ? null : art.Font, "", JcConfig.BodySize, JcPalette.PaperSoft);
    }

    private void Refresh()
    {
        if (this._grid == null)
        {
            return;
        }

        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this._grid);
        }

        JcUi.Clear(this._grid);
        this.PaintPager();
        if (JcStore.VaultCount == 0)
        {
            this.BuildEmpty();
            return;
        }

        for (int slot = 0; slot < PerPage; slot++)
        {
            this.BuildTile(slot, this._page * PerPage + slot);
        }

        this.BuildCount();
        this.StartCoroutine(JcUi.FadeIn(JcUi.Group(this.gameObject), 0.26f));
    }

    private void BuildEmpty()
    {
        RectTransform seat = JcUi.At(this._grid, "EmptyCard", JcConfig.CanvasHalf, 1040f,
            JcConfig.PageWidth, 320f);
        RectTransform body = JcWidgets.Card(seat, 32f);
        JcWidgets.EmptyNote(body, JcText.Lines("THE VAULT IS EMPTY",
            "CLOSE A CASE AT RANK B OR BETTER TO FILL IT"));
    }

    /// <summary>One vault entry. Slots 0 to 5 are the artefacts of the six cases, 6 to 11
    /// the dossier pages, so page one is what the rooms gave up and page two is what was
    /// written about them.</summary>
    private void BuildTile(int slot, int entry)
    {
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        bool artefact = entry < JcCases.Count;
        if (art == null)
        {
            return;
        }

        int caseIndex = artefact ? entry : entry - JcCases.Count;
        bool held = artefact ? JcStore.HasArtefact(caseIndex) : JcStore.HasPage(caseIndex);

        RectTransform seat = JcUi.At(this._grid, "Tile" + slot.ToString(),
            JcConfig.GridColumnX(slot % 2), JcConfig.GridRowY(slot / 2),
            JcConfig.GridWidth, JcConfig.GridHeight);
        RectTransform body = JcWidgets.Card(seat, 30f);
        float width = JcConfig.GridWidth - 6f;

        RectTransform glyph = JcUi.At(body, "Glyph", width * 0.5f, 118f, 150f, 150f);
        JcUi.Picture(glyph, artefact ? art.Folder : art.ClueMark,
            held ? (artefact ? JcPalette.Gold : JcPalette.Lilac) : JcPalette.Alt);

        RectTransform name = JcUi.At(body, "Name", width * 0.5f, 244f, width - 20f, 74f);
        JcUi.Label(name, font, held ? this.EntryName(artefact, caseIndex) : "SEALED",
            JcConfig.BodySize, held ? JcPalette.Paper : JcPalette.Muted);

        RectTransform note = JcUi.At(body, "Note", width * 0.5f, 330f, width - 16f, 96f);
        JcUi.Label(note, font, this.EntryNote(artefact, caseIndex, held), JcConfig.LabelSize, JcPalette.PaperSoft);
    }

    private string EntryName(bool artefact, int caseIndex)
    {
        return artefact ? JcCases.Artefact(caseIndex) : JcCases.Page(caseIndex);
    }

    private string EntryNote(bool artefact, int caseIndex, bool held)
    {
        if (held)
        {
            return JcCases.Label(caseIndex) + JcConfig.Br + (artefact ? "TAKEN AT RANK A" : "FILED AT RANK B");
        }

        return JcText.Lines(artefact ? "REACH RANK A" : "REACH RANK B", "ON " + JcCases.Label(caseIndex));
    }

    private void BuildCount()
    {
        JcArt art = JcArt.Instance;
        RectTransform note = JcUi.At(this._grid, "VaultCount", JcConfig.CanvasHalf, JcConfig.GridNoteY,
            JcConfig.PageWidth, 56f);
        JcUi.Label(note, art == null ? null : art.Font,
            "IN THE VAULT  " + JcText.OutOf(JcStore.VaultCount, JcStore.VaultTotal),
            JcConfig.BodySize, JcPalette.PaperSoft);
    }

    private void PaintPager()
    {
        JcText.SetText(this._pageLabel, "PAGE " + (this._page + 1).ToString() + " / 2");
        if (this._prev != null)
        {
            this._prev.SetUsable(this._page > 0);
        }

        if (this._next != null)
        {
            this._next.SetUsable(this._page < 1);
        }
    }

    private void OnPage(int step)
    {
        int wanted = Mathf.Clamp(this._page + step, 0, 1);
        if (wanted == this._page)
        {
            return;
        }

        this._page = wanted;
        this.Refresh();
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
