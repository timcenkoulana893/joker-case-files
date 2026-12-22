using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The case file: what the last case was worth, term by term, and what it opened.
///
/// The breakdown is a sum the player can check. Every line is one of the terms the score
/// formula really uses, the multiplier is printed as itself, and the total is the figure
/// the win card showed - so a number that looks wrong can be traced to the line that made
/// it rather than argued with.
///
/// Reached from the win and lose cards, from the hub, and from a row of the dossier. With
/// nothing closed yet it says so instead of drawing an empty card.
/// </summary>
public sealed class JcResultView : MonoBehaviour
{
    private static float StampY { get; } = 420f;

    private static float NameY { get; } = 606f;

    private static float CardY { get; } = 980f;

    private static float CardHeight { get; } = 600f;

    private static float RecapY { get; } = 1380f;

    private static float RecapHeight { get; } = 130f;

    private static float UnlockY { get; } = 1520f;

    private static float NextCardY { get; } = 1760f;

    private static float NextCardHeight { get; } = 200f;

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

        this._frame = JcWidgets.PageShell(root, JcConfig.Results, () => this.OnBack());
        this._body = JcUi.Stretch(this._frame, "Body", 0f, 0f, 0f, 0f);
        this.BuildFooter();
    }

    private void BuildFooter()
    {
        RectTransform again = JcUi.At(this._frame, "AgainKey", JcConfig.CanvasHalf - JcConfig.HalfKeyOffset,
            JcConfig.FooterKeyY, JcConfig.HalfKeyWidth, JcConfig.KeyHeight);
        JcWidgets.Primary(again, JcConfig.SolveAgain, JcConfig.BodySize, 0, () => this.OnAgain());

        RectTransform menu = JcUi.At(this._frame, "MenuKey", JcConfig.CanvasHalf + JcConfig.HalfKeyOffset,
            JcConfig.FooterKeyY, JcConfig.HalfKeyWidth, JcConfig.KeyHeight);
        JcWidgets.Secondary(menu, JcConfig.Menu, JcConfig.BodySize, 0, () => this.OnBack());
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
        JcApp app = JcApp.Instance;
        if (app == null || !app.HasResult)
        {
            this.BuildEmpty();
            return;
        }

        this.BuildStamp(app);
        this.BuildBreakdown(app);
        this.BuildRecap(app);
        this.BuildUnlock(app);
        this.BuildNextCard(app);
        this.StartCoroutine(JcUi.FadeIn(JcUi.Group(this.gameObject), 0.26f));
    }

    private void BuildEmpty()
    {
        RectTransform seat = JcUi.At(this._body, "EmptyCard", JcConfig.CanvasHalf, 1040f,
            JcConfig.PageWidth, 320f);
        RectTransform body = JcWidgets.Card(seat, 32f);
        JcWidgets.EmptyNote(body, JcText.Lines("NO CASE CLOSED YET",
            "PLAY TO OPEN A FILE AND THIS PAGE FILLS IN"));
    }

    private void BuildStamp(JcApp app)
    {
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        Color tint = JcPalette.RankTint(app.LastRank);

        RectTransform stamp = JcUi.At(this._body, "RankStamp", JcConfig.CanvasHalf, StampY, 260f, 260f);
        JcUi.Plate(stamp, art == null ? null : art.Plate, JcPalette.WithAlpha(tint, 0.18f), 130f);
        RectTransform ring = JcUi.At(stamp, "Ring", 130f, 130f, 210f, 210f);
        JcUi.Picture(ring, art == null ? null : art.Pin, tint);
        RectTransform letter = JcUi.At(stamp, "Letter", 130f, 130f, 160f, 130f);
        JcUi.Label(letter, font, JcRank.Letter(app.LastRank), JcConfig.StampSize, tint);

        RectTransform name = JcUi.At(this._body, "CaseName", JcConfig.CanvasHalf, NameY, JcConfig.PageWidth, 70f);
        JcUi.Label(name, font, JcCases.Name(app.LastCase), JcConfig.TitleSize, JcPalette.Paper);

        this.StartCoroutine(JcUi.Punch(stamp, 0.22f, 0.36f));
    }

    private void BuildBreakdown(JcApp app)
    {
        RectTransform seat = JcUi.At(this._body, "Breakdown", JcConfig.CanvasHalf, CardY,
            JcConfig.PageWidth, CardHeight);
        RectTransform body = JcWidgets.Card(seat, 32f);
        float width = JcConfig.PageWidth - 6f;

        this.BuildTerm(body, width, 0, "CLUES FOUND",
            app.LastClues.ToString() + " x " + JcConfig.ScoreClue.ToString(),
            app.LastClues * JcConfig.ScoreClue, JcPalette.Gold);
        this.BuildTerm(body, width, 1, "LINKS CORRECT",
            app.LastLinks.ToString() + " x " + JcConfig.ScoreLink.ToString(),
            app.LastLinks * JcConfig.ScoreLink, JcPalette.Lilac);
        this.BuildTerm(body, width, 2, "PLANTS DISCARDED",
            app.LastBinned.ToString() + " x " + JcConfig.ScoreBinned.ToString(),
            app.LastBinned * JcConfig.ScoreBinned, JcPalette.Lilac);
        this.BuildTerm(body, width, 3, "CLOCK LEFT",
            app.LastClockLeft.ToString() + " x " + JcConfig.ScoreClockUnit.ToString(),
            app.LastClockLeft * JcConfig.ScoreClockUnit, JcPalette.Paper);
        this.BuildTerm(body, width, 4, "SUSPICION",
            app.LastSuspicion.ToString() + " x " + JcConfig.ScoreSuspicion.ToString(),
            -app.LastSuspicion * JcConfig.ScoreSuspicion, JcPalette.Crimson);

        RectTransform rule = JcUi.At(body, "Rule", width * 0.5f, 408f, width - 60f, 4f);
        JcUi.Fill(rule, JcPalette.WithAlpha(JcPalette.Gold, 0.8f));

        this.BuildChainLine(body, width, app);
        this.BuildTotal(body, width, app);
    }

    private void BuildTerm(RectTransform body, float width, int row, string label, string working,
                           int value, Color accent)
    {
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        float y = 54f + row * 68f;
        float left = 36f;
        float labelWidth = width * 0.44f;
        RectTransform labelRect = JcUi.At(body, "Label" + row.ToString(), left + labelWidth * 0.5f, y, labelWidth, 52f);
        TextMeshProUGUI labelText = JcUi.Label(labelRect, font, label, JcConfig.LabelSize, JcPalette.PaperSoft);
        JcText.Align(labelText, TextAlignmentOptions.Left);

        float workWidth = width * 0.24f;
        RectTransform workRect = JcUi.At(body, "Work" + row.ToString(),
            left + labelWidth + workWidth * 0.5f, y, workWidth, 52f);
        JcUi.Label(workRect, font, working, JcConfig.LabelSize, JcPalette.Muted);

        float valueWidth = width - left * 2f - labelWidth - workWidth;
        RectTransform valueRect = JcUi.At(body, "Value" + row.ToString(),
            left + labelWidth + workWidth + valueWidth * 0.5f, y, valueWidth, 54f);
        TextMeshProUGUI valueText = JcUi.Label(valueRect, font, value.ToString(), JcConfig.BodySize, accent);
        JcText.Align(valueText, TextAlignmentOptions.Right);
    }

    private void BuildChainLine(RectTransform body, float width, JcApp app)
    {
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        RectTransform labelRect = JcUi.At(body, "ChainLabel", 36f + width * 0.34f, 462f, width * 0.68f, 52f);
        TextMeshProUGUI label = JcUi.Label(labelRect, font, "CHAIN BONUS", JcConfig.LabelSize, JcPalette.PaperSoft);
        JcText.Align(label, TextAlignmentOptions.Left);

        RectTransform valueRect = JcUi.At(body, "ChainValue", width - 36f - width * 0.14f, 462f, width * 0.28f, 54f);
        TextMeshProUGUI value = JcUi.Label(valueRect, font, JcText.Multiplier(app.LastChain),
            JcConfig.BodySize, JcPalette.Gold);
        JcText.Align(value, TextAlignmentOptions.Right);
    }

    private void BuildTotal(RectTransform body, float width, JcApp app)
    {
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        RectTransform labelRect = JcUi.At(body, "TotalLabel", 36f + width * 0.3f, 538f, width * 0.6f, 66f);
        TextMeshProUGUI label = JcUi.Label(labelRect, font, "TOTAL", JcConfig.CaptionSize, JcPalette.Paper);
        JcText.Align(label, TextAlignmentOptions.Left);

        RectTransform valueRect = JcUi.At(body, "TotalValue", width - 36f - width * 0.17f, 538f, width * 0.34f, 70f);
        TextMeshProUGUI value = JcUi.Label(valueRect, font, app.LastScore.ToString(), JcConfig.TitleSize, JcPalette.Gold);
        JcText.Align(value, TextAlignmentOptions.Right);
    }

    /// <summary>The five tags of the chain as chips, with the links that were really strung
    /// drawn gold between them - so the recap shows the deduction, and where it broke.</summary>
    private void BuildRecap(JcApp app)
    {
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        RectTransform seat = JcUi.At(this._body, "Recap", JcConfig.CanvasHalf, RecapY,
            JcConfig.PageWidth, RecapHeight);
        RectTransform body = JcWidgets.Well(seat, 22f);
        int[] chain = app.LastChainTags;
        if (chain == null)
        {
            return;
        }

        float width = JcConfig.PageWidth - 6f;
        float height = RecapHeight - 6f;
        float slot = 142f;
        float gap = 22f;
        float span = chain.Length * slot + (chain.Length - 1) * gap;
        float first = (width - span) * 0.5f + slot * 0.5f;

        for (int i = 0; i < chain.Length - 1; i++)
        {
            bool strung = app.LastChainLinks != null && i < app.LastChainLinks.Length && app.LastChainLinks[i];
            RectTransform link = JcUi.At(body, "Thread" + i.ToString(),
                first + (slot + gap) * i + (slot + gap) * 0.5f, height * 0.5f, gap + 10f, 6f);
            JcUi.Fill(link, strung ? JcPalette.Gold : JcPalette.WithAlpha(JcPalette.Crimson, 0.7f));
        }

        for (int i = 0; i < chain.Length; i++)
        {
            RectTransform chip = JcUi.At(body, "Chip" + i.ToString(),
                first + (slot + gap) * i, height * 0.5f, slot, height - 24f);
            JcUi.Plate(chip, art == null ? null : art.Plate, JcTags.Tint(chain[i]), 14f);
            RectTransform label = JcUi.Stretch(chip, "Letter", 8f, 6f, 8f, 6f);
            JcUi.Label(label, font, (i + 1).ToString() + " " + JcTags.Letter(chain[i]),
                JcConfig.LabelSize, JcPalette.Paper);
        }
    }

    private void BuildUnlock(JcApp app)
    {
        JcArt art = JcArt.Instance;
        RectTransform line = JcUi.At(this._body, "Unlock", JcConfig.CanvasHalf, UnlockY, JcConfig.PageWidth, 58f);
        JcUi.Label(line, art == null ? null : art.Font,
            JcRank.UnlockLine(app.LastCase, app.LastRank), JcConfig.BodySize, JcPalette.GoldSoft);
    }

    /// <summary>What is on the desk after this one. A result page that only looks backwards
    /// leaves the player with nowhere to go but the footer.</summary>
    private void BuildNextCard(JcApp app)
    {
        JcArt art = JcArt.Instance;
        TMP_FontAsset font = art == null ? null : art.Font;
        int next = JcStore.NextCase;
        RectTransform seat = JcUi.At(this._body, "NextCard", JcConfig.CanvasHalf, NextCardY,
            JcConfig.PageWidth, NextCardHeight);
        RectTransform body = JcWidgets.Card(seat, 28f);
        float width = JcConfig.PageWidth - 6f;
        float height = NextCardHeight - 6f;

        RectTransform stamp = JcUi.At(body, "Stamp", 76f, height * 0.5f, 84f, 84f);
        JcUi.Picture(stamp, art == null ? null : art.Folder, JcPalette.Gold);

        float textLeft = 148f;
        float textWidth = width - textLeft - 40f;
        RectTransform label = JcUi.At(body, "NextLabel", textLeft + textWidth * 0.5f, 62f, textWidth, 46f);
        TextMeshProUGUI labelText = JcUi.Label(label, font, this.NextLabel(app, next),
            JcConfig.LabelSize, JcPalette.Muted);
        JcText.Align(labelText, TextAlignmentOptions.Left);

        RectTransform name = JcUi.At(body, "NextName", textLeft + textWidth * 0.5f, 124f, textWidth, 64f);
        TextMeshProUGUI nameText = JcUi.Label(name, font, JcCases.Name(next), JcConfig.BodySize, JcPalette.Paper);
        JcText.Align(nameText, TextAlignmentOptions.Left);
    }

    private string NextLabel(JcApp app, int next)
    {
        if (JcStore.Solved >= JcCases.Count)
        {
            return "EVERY FILE IS CLOSED - REPLAY FOR A BETTER RANK";
        }

        if (next == app.LastCase)
        {
            return "STILL OPEN";
        }

        return "NEXT ON THE DESK";
    }

    private void OnAgain()
    {
        JcApp app = JcApp.Instance;
        if (app == null)
        {
            return;
        }

        if (!app.HasResult)
        {
            app.PlayNext();
            return;
        }

        app.OpenCase(app.LastCase);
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
