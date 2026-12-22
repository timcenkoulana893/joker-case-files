using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The six files on the desk: which are closed, how well, and which are still shut.
///
/// A locked card says in as many words what will open it. It is also not clickable, so it
/// is not a dead button - a card that does nothing when tapped and never explains itself is
/// the thing this screen exists to avoid.
/// </summary>
public sealed class JcCasesView : MonoBehaviour
{
    private bool _built;
    private RectTransform _frame;
    private RectTransform _grid;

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

        this._frame = JcWidgets.PageShell(root, JcConfig.Cases, () => this.OnBack());
        this._grid = JcUi.Stretch(this._frame, "Grid", 0f, 0f, 0f, 0f);
        JcWidgets.Footer(this._frame, JcConfig.Menu, () => this.OnBack());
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
        for (int i = 0; i < JcCases.Count; i++)
        {
            this.BuildCard(i);
        }

        this.BuildNote();
        this.StartCoroutine(JcUi.FadeIn(JcUi.Group(this.gameObject), 0.26f));
    }

    private void BuildCard(int index)
    {
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        bool unlocked = JcStore.IsUnlocked(index);
        if (art == null)
        {
            return;
        }

        RectTransform seat = JcUi.At(this._grid, "Case" + index.ToString(),
            JcConfig.GridColumnX(index % 2), JcConfig.GridRowY(index / 2),
            JcConfig.GridWidth, JcConfig.GridHeight);
        RectTransform body = JcWidgets.Card(seat, 30f);
        float width = JcConfig.GridWidth - 6f;
        float height = JcConfig.GridHeight - 6f;

        RectTransform stamp = JcUi.At(body, "Stamp", width * 0.5f, 92f, 108f, 108f);
        JcUi.Picture(stamp, unlocked ? art.Pin : art.PlantMark, unlocked ? JcPalette.Gold : JcPalette.Muted);

        RectTransform label = JcUi.At(body, "Label", width * 0.5f, 178f, width - 24f, 42f);
        JcUi.Label(label, font, JcCases.Label(index), JcConfig.LabelSize, JcPalette.Muted);

        RectTransform name = JcUi.At(body, "Name", width * 0.5f, 244f, width - 20f, 72f);
        JcUi.Label(name, font, unlocked ? JcCases.Name(index) : "SEALED", JcConfig.BodySize,
            unlocked ? JcPalette.Paper : JcPalette.Muted);

        RectTransform state = JcUi.At(body, "State", width * 0.5f, 318f, width - 20f, 52f);
        JcUi.Label(state, font, this.StateLine(index, unlocked), JcConfig.LabelSize,
            unlocked ? JcPalette.Gold : JcPalette.Muted);

        RectTransform note = JcUi.At(body, "Note", width * 0.5f, 382f, width - 20f, 52f);
        JcUi.Label(note, font, this.NoteLine(index, unlocked), JcConfig.LabelSize, JcPalette.PaperSoft);

        if (!unlocked)
        {
            return;
        }

        int captured = index;
        JcWidgets.HitArea(seat, 0, () => this.OnCase(captured));
    }

    private string StateLine(int index, bool unlocked)
    {
        if (!unlocked)
        {
            return "LOCKED";
        }

        int rank = JcStore.BestRank(index);
        if (rank <= JcRank.RankNone)
        {
            return "UNSOLVED";
        }

        return "RANK " + JcRank.Letter(rank);
    }

    private string NoteLine(int index, bool unlocked)
    {
        if (!unlocked)
        {
            return "CLOSE CASE " + index.ToString() + " TO OPEN";
        }

        int best = JcStore.BestScore(index);
        if (best <= 0)
        {
            return "OPEN THE FILE";
        }

        return "BEST " + best.ToString();
    }

    private void BuildNote()
    {
        JcArt art = JcArt.Instance;
        RectTransform note = JcUi.At(this._grid, "GridNote", JcConfig.CanvasHalf, JcConfig.GridNoteY,
            JcConfig.PageWidth, 56f);
        JcUi.Label(note, art == null ? null : art.Font,
            "CASES CLOSED  " + JcText.OutOf(JcStore.Solved, JcCases.Count),
            JcConfig.BodySize, JcPalette.PaperSoft);
    }

    private void OnCase(int index)
    {
        JcApp app = JcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenCase(index);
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
