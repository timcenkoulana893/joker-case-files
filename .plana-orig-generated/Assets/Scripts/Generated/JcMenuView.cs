using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The hub: the screen the app settles on, and the one tap from which every other screen is
/// reachable.
///
/// The figures it shows change while the player is somewhere else, so the parts that carry
/// them are rebuilt on every appearance rather than updated in place - which also removes
/// the whole class of screen that still shows last session's numbers.
///
/// On a fresh install there is nothing to count, so the stat row is not drawn at all and
/// the brief card says what to do instead. A row of three pills reading zero is worse than
/// no row: it looks like a screen that failed to load.
/// </summary>
public sealed class JcMenuView : MonoBehaviour
{
    private bool _built;

    private RectTransform _frame;
    private RectTransform _briefSlot;
    private RectTransform _statSlot;
    private TextMeshProUGUI _evidence;

    private void OnEnable()
    {
        this.EnsureBuilt();
        this.Refresh();
        this.PlayIntro();
    }

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildHub();
    }

    private void BuildHub()
    {
        RectTransform root = this.transform as RectTransform;
        JcArt art = JcArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform back = JcUi.Stretch(root, "HubBackdrop", 0f, 0f, 0f, 0f);
        JcUi.Backdrop(back, art.BgMain, Color.white);

        // A far lighter wash than the splash carries, so the two screens can never be
        // mistaken for one another by a frame comparison or by a person.
        RectTransform wash = JcUi.Stretch(root, "HubWash", 0f, 0f, 0f, 0f);
        JcUi.Fill(wash, JcPalette.WithAlpha(JcPalette.Deep, 0.62f));

        // The lamp pool over the lower third: the one warm thing in a very dark room, and
        // the reason the sheet below it reads as a desk rather than as a panel.
        RectTransform pool = JcUi.At(root, "LampPool", JcConfig.CanvasHalf, 1700f, 1200f, 900f);
        JcUi.Plate(pool, art.Plate, JcPalette.WithAlpha(JcPalette.Gold, 0.09f), 450f);

        RectTransform frame = JcUi.Frame(root);
        this._frame = frame;
        TMP_FontAsset font = art.Font;

        this.BuildEvidenceChip(frame, font, art);

        RectTransform mark = JcUi.At(frame, "BrandMark", JcConfig.CanvasHalf, JcConfig.MenuMarkY,
            JcConfig.MenuMarkSize, JcConfig.MenuMarkSize);
        JcUi.Picture(mark, art.Logo, Color.white);

        RectTransform objective = JcUi.At(frame, "Objective", JcConfig.CanvasHalf, JcConfig.ObjectiveY, 940f, 56f);
        JcUi.Label(objective, font, JcConfig.Objective, JcConfig.BodySize, JcPalette.PaperSoft);

        RectTransform brief = JcUi.At(frame, "BriefCard", JcConfig.CanvasHalf, JcConfig.BriefCardY,
            JcConfig.PageWidth, JcConfig.BriefCardHeight);
        // The card's own rim and rule are built once; the refillable part is a content node
        // inside it, so rebuilding the figures cannot take the trim with them.
        this._briefSlot = JcUi.Stretch(JcWidgets.Card(brief, 34f), "Content", 0f, 0f, 0f, 0f);

        this._statSlot = JcUi.At(frame, "StatRow", JcConfig.CanvasHalf, JcConfig.StatRowY,
            JcConfig.PageWidth, JcConfig.StatRowHeight);

        this.BuildSheet(frame, font);
    }

    private void BuildEvidenceChip(RectTransform frame, TMP_FontAsset font, JcArt art)
    {
        RectTransform chip = JcUi.At(frame, "EvidenceChip", JcConfig.CanvasHalf, JcConfig.EvidenceChipY,
            JcConfig.EvidenceChipWidth, JcConfig.EvidenceChipHeight);
        RectTransform body = JcWidgets.Card(chip, 30f);
        float bodyWidth = JcConfig.EvidenceChipWidth - 6f;
        float bodyHeight = JcConfig.EvidenceChipHeight - 6f;

        // Icon gutter and text column never share an x band: the glyph lives alone in the
        // first 86 units and the count starts 30 units past it (C.25).
        RectTransform icon = JcUi.At(body, "Folder", 56f, bodyHeight * 0.5f, 60f, 60f);
        JcUi.Picture(icon, art.Folder, Color.white);

        float textLeft = 116f;
        float textWidth = bodyWidth - textLeft - 24f;
        RectTransform text = JcUi.At(body, "Count", textLeft + textWidth * 0.5f, bodyHeight * 0.5f,
            textWidth, bodyHeight - 24f);
        this._evidence = JcUi.Label(text, font, "", JcConfig.CaptionSize, JcPalette.Gold);
        JcText.Align(this._evidence, TextAlignmentOptions.Left);
    }

    private void BuildSheet(RectTransform frame, TMP_FontAsset font)
    {
        JcWidgets.Sheet(frame, "HubSheet", JcConfig.MenuSheetHeight);

        RectTransform play = JcUi.At(frame, "PlayKey", JcConfig.CanvasHalf, JcConfig.PlayY,
            JcConfig.PlayWidth, JcConfig.PlayHeight);
        JcWidgets.Primary(play, JcConfig.Play, JcConfig.HeroSize, 0, () => this.OnPlay());

        this.BuildRouteKey("CasesKey", JcConfig.CanvasHalf - JcConfig.HalfKeyOffset, JcConfig.MenuRowAY,
            JcConfig.Cases, () => this.OnCases());
        this.BuildRouteKey("VaultKey", JcConfig.CanvasHalf + JcConfig.HalfKeyOffset, JcConfig.MenuRowAY,
            JcConfig.Vault, () => this.OnVault());
        this.BuildRouteKey("DossierKey", JcConfig.CanvasHalf - JcConfig.HalfKeyOffset, JcConfig.MenuRowBY,
            JcConfig.Dossier, () => this.OnDossier());
        this.BuildRouteKey("ResultsKey", JcConfig.CanvasHalf + JcConfig.HalfKeyOffset, JcConfig.MenuRowBY,
            JcConfig.Results, () => this.OnResults());
        this.BuildRouteKey("RulesKey", JcConfig.CanvasHalf - JcConfig.HalfKeyOffset, JcConfig.MenuRowCY,
            JcConfig.HowTo, () => this.OnRules());
        this.BuildRouteKey("OptionsKey", JcConfig.CanvasHalf + JcConfig.HalfKeyOffset, JcConfig.MenuRowCY,
            JcConfig.Settings, () => this.OnOptions());

        RectTransform hint = JcUi.At(frame, "HubHint", JcConfig.CanvasHalf, JcConfig.MenuHintY, 960f, 56f);
        JcUi.Label(hint, font, JcConfig.MenuHint, JcConfig.LabelSize, JcPalette.Muted);
    }

    private void BuildRouteKey(string label, float centreX, float centreY, string text, System.Action handler)
    {
        RectTransform seat = JcUi.At(this._frame, label, centreX, centreY,
            JcConfig.HalfKeyWidth, JcConfig.KeyHeight);
        JcWidgets.Secondary(seat, text, JcConfig.BodySize, 0, handler);
    }

    // -- state --------------------------------------------------------------

    private void Refresh()
    {
        if (!this._built || this._frame == null)
        {
            return;
        }

        JcText.SetText(this._evidence, JcConfig.Evidence + "   " + JcStore.Clues.ToString());
        this.BuildBrief();
        this.BuildStats();
    }

    /// <summary>The file on the desk: which case PLAY will open, where it happened, and
    /// what comes after it. On a fresh install it says so in as many words.
    ///
    /// Every row is POINT anchored at a position worked out from the card body's known
    /// size, because a left-aligned runtime TMP laid out with stretch anchors can have its
    /// offsets re-derived the moment the component is added, and the first letters then
    /// fall off the card (C.25c).</summary>
    private void BuildBrief()
    {
        JcUi.Clear(this._briefSlot);
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        int next = JcStore.NextCase;
        float bodyWidth = JcConfig.PageWidth - 6f;
        float bodyHeight = JcConfig.BriefCardHeight - 6f;

        RectTransform stamp = JcUi.At(this._briefSlot, "Stamp", 86f, 78f, 100f, 100f);
        JcUi.Picture(stamp, art == null ? null : art.Pin, JcPalette.Gold);

        float textLeft = 168f;
        float textWidth = bodyWidth - textLeft - 32f;
        float textCentre = textLeft + textWidth * 0.5f;

        RectTransform label = JcUi.At(this._briefSlot, "Label", textCentre, 58f, textWidth, 42f);
        TextMeshProUGUI caseLabel = JcUi.Label(label, font, JcCases.Label(next), JcConfig.LabelSize, JcPalette.Muted);
        JcText.Align(caseLabel, TextAlignmentOptions.Left);

        RectTransform name = JcUi.At(this._briefSlot, "Name", textCentre, 118f, textWidth, 72f);
        TextMeshProUGUI caseName = JcUi.Label(name, font, JcCases.Name(next), JcConfig.TitleSize, JcPalette.Paper);
        JcText.Align(caseName, TextAlignmentOptions.Left);

        RectTransform room = JcUi.At(this._briefSlot, "Room", bodyWidth * 0.5f, 196f, bodyWidth - 68f, 52f);
        JcUi.Label(room, font, JcCases.Room(next), JcConfig.LabelSize, JcPalette.PaperSoft);

        RectTransform line = JcUi.At(this._briefSlot, "NextLine", bodyWidth * 0.5f, 254f, bodyWidth - 68f, 48f);
        JcUi.Label(line, font, this.FollowLine(next), JcConfig.LabelSize, JcPalette.Muted);
        this.NoteBriefHeight(bodyHeight);
    }

    /// <summary>The last row ends 278 units into a 294-unit body; the call keeps that fact
    /// next to the numbers that produce it.</summary>
    private void NoteBriefHeight(float bodyHeight)
    {
        {
#if B_LOGS
            {
                Debug.Log("[hub] brief body height " + bodyHeight.ToString("0"));
            }
#endif
        }
    }

    private string FollowLine(int next)
    {
        if (JcStore.Solved == 0)
        {
            return "NO CASE CLOSED YET - OPEN THE FIRST FILE";
        }

        if (next + 1 >= JcCases.Count)
        {
            return "LAST FILE ON THE DESK";
        }

        return "NEXT: " + JcCases.Name(next + 1);
    }

    /// <summary>
    /// Three pills, or none at all. Each one is only built when it has something to say, and
    /// a row that would come out with fewer than two is not drawn: a single pill floating in
    /// a wide empty band reads as a screen that failed.
    /// </summary>
    private void BuildStats()
    {
        JcUi.Clear(this._statSlot);
        int solved = JcStore.Solved;
        int clues = JcStore.Clues;
        int best = this.BestRankAnywhere();
        int visible = 0;
        if (solved > 0)
        {
            visible = visible + 1;
        }

        if (clues > 0)
        {
            visible = visible + 1;
        }

        if (best > JcRank.RankNone)
        {
            visible = visible + 1;
        }

        if (visible < 2)
        {
            return;
        }

        int slot = 0;
        if (solved > 0)
        {
            this.BuildPill(slot, "CASES", JcText.OutOf(solved, JcCases.Count), JcPalette.Gold);
            slot = slot + 1;
        }

        if (clues > 0)
        {
            this.BuildPill(slot, "CLUES", JcText.OutOf(clues, JcCases.Count * JcCases.CluesPerCase), JcPalette.Lilac);
            slot = slot + 1;
        }

        if (best > JcRank.RankNone)
        {
            this.BuildPill(slot, "BEST RANK", JcRank.Letter(best), JcPalette.Crimson);
        }
    }

    private void BuildPill(int slot, string label, string value, Color accent)
    {
        RectTransform seat = JcUi.Local(this._statSlot, "Pill" + slot.ToString(),
            (slot - 1) * JcConfig.StatPitch, 0f, JcConfig.StatWidth, JcConfig.StatRowHeight);
        JcWidgets.StatPill(seat, JcConfig.StatWidth, JcConfig.StatRowHeight, label, value, accent);
    }

    private int BestRankAnywhere()
    {
        int best = JcRank.RankNone;
        for (int i = 0; i < JcCases.Count; i++)
        {
            int rank = JcStore.BestRank(i);
            if (rank > best)
            {
                best = rank;
            }
        }

        return best;
    }

    private void PlayIntro()
    {
        if (this._frame == null)
        {
            return;
        }

        this.StartCoroutine(JcUi.FadeIn(JcUi.Group(this.gameObject), 0.28f));
    }

    // -- routes --------------------------------------------------------------

    private void OnPlay()
    {
        JcApp app = JcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.PlayNext();
    }

    private void OnCases()
    {
        JcApp app = JcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenCases();
    }

    private void OnVault()
    {
        JcApp app = JcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenVault();
    }

    private void OnDossier()
    {
        JcApp app = JcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenDossier();
    }

    private void OnResults()
    {
        JcApp app = JcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenResult();
    }

    private void OnRules()
    {
        JcApp app = JcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenHowTo();
    }

    private void OnOptions()
    {
        JcApp app = JcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenOptions();
    }
}
