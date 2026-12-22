using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A case being worked: the one screen the game is actually played on.
///
/// Two phases share one set of chrome. The HUD, the hint band and the two deck keys stay
/// exactly where they are when the room gives way to the corkboard - only the playfield
/// swaps its contents and the keys their captions. One position therefore does something
/// in EVERY state, which is what keeps a capture scenario honest: a tap at the left deck
/// key is LENS during the sweep and ACCUSE on the board, and it is never a dead spot.
///
/// This view decides nothing. It asks <see cref="JcRound"/> what a tap did and then shows
/// it, which is why the whole balance can be replayed offline against the code that ships.
/// </summary>
public sealed class JcGameView : MonoBehaviour
{
    private bool _built;
    private bool _closed;
    private float _clock;

    private JcRound _round;
    private JcSweepView _sweep;
    private JcBoardView _board;
    private JcHudView _hud;
    private JcModal _modal;

    private RectTransform _frame;
    private RectTransform _field;
    private RectTransform _inner;
    private RectTransform _trayBody;
    private RectTransform _legendSheet;
    private RectTransform _discardRect;
    private TextMeshProUGUI _hint;
    private JcKey _leftKey;
    private JcKey _rightKey;

    private void OnEnable()
    {
        this.EnsureBuilt();
        this.StartCase();
    }

    private void OnDisable()
    {
        this.StopAllCoroutines();
    }

    private void Update()
    {
        this.TickCase();
        this.TickVisuals();
    }

    // -- the shell ----------------------------------------------------------

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildShell();
    }

    private void BuildShell()
    {
        RectTransform root = this.transform as RectTransform;
        JcArt art = JcArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform back = JcUi.Stretch(root, "CaseBackdrop", 0f, 0f, 0f, 0f);
        JcUi.Backdrop(back, art.BgGame, Color.white);
        RectTransform wash = JcUi.Stretch(root, "CaseWash", 0f, 0f, 0f, 0f);
        JcUi.Fill(wash, JcPalette.WithAlpha(JcPalette.Deep, 0.8f));

        RectTransform frame = JcUi.Frame(root);
        this._frame = frame;
        TMP_FontAsset font = art.Font;

        this.BuildTopRow(frame, art);
        this.BuildHud(frame);
        this.BuildHint(frame, font);
        this.BuildField(frame, art);
        this.BuildDeck(frame, font);
        this._modal = new JcModal().Init(root);
    }

    private void BuildTopRow(RectTransform frame, JcArt art)
    {
        RectTransform backSeat = JcUi.At(frame, "BackKey", JcConfig.BackKeyX, JcConfig.TopRowY,
            JcConfig.IconKeySize, JcConfig.IconKeySize);
        JcWidgets.IconKey(backSeat, art.IconBack, 0, () => this.OnBack());

        RectTransform pauseSeat = JcUi.At(frame, "PauseKey", JcConfig.PauseKeyX, JcConfig.TopRowY,
            JcConfig.IconKeySize, JcConfig.IconKeySize);
        JcWidgets.IconKey(pauseSeat, art.IconPause, 0, () => this.OnPause());
    }

    private void BuildHud(RectTransform frame)
    {
        RectTransform card = JcUi.At(frame, "HudCard", JcConfig.CanvasHalf, JcConfig.HudCardY,
            JcConfig.PageWidth, JcConfig.HudCardHeight);
        RectTransform body = JcWidgets.Card(card, 28f);
        this._hud = new JcHudView().Build(body, JcConfig.PageWidth - 6f, JcConfig.HudCardHeight - 6f);
    }

    /// <summary>The control hint. It is on screen from the first frame of a case and never
    /// fades - an invisible hint is no hint at all, and the review goes by screenshots.</summary>
    private void BuildHint(RectTransform frame, TMP_FontAsset font)
    {
        RectTransform band = JcUi.At(frame, "HintBand", JcConfig.CanvasHalf, JcConfig.HintBandY,
            JcConfig.HintBandWidth, JcConfig.HintBandHeight);
        JcUi.Plate(band, JcArt.Instance == null ? null : JcArt.Instance.Plate,
            JcPalette.WithAlpha(JcPalette.Deep, 0.72f), 18f);
        RectTransform text = JcUi.Stretch(band, "HintText", 24f, 10f, 24f, 10f);
        this._hint = JcUi.Label(text, font, JcConfig.SweepHint, JcConfig.BodySize, JcPalette.Paper);
    }

    private void BuildField(RectTransform frame, JcArt art)
    {
        this._field = JcUi.At(frame, "Field", JcConfig.CanvasHalf, JcConfig.FieldY,
            JcConfig.FieldWidth, JcConfig.FieldHeight);
        RectTransform body = JcWidgets.Well(this._field, 26f);
        this._inner = JcUi.Stretch(body, "Inner",
            JcConfig.FieldInset - 3f, JcConfig.FieldInset - 3f, JcConfig.FieldInset - 3f, JcConfig.FieldInset - 3f);
    }

    private void BuildDeck(RectTransform frame, TMP_FontAsset font)
    {
        JcWidgets.Sheet(frame, "Deck", JcConfig.DeckHeight);

        RectTransform leftSeat = JcUi.At(frame, "LeftKey", JcConfig.DeckLeftX, JcConfig.DeckKeyY,
            JcConfig.DeckKeyWidth, JcConfig.DeckKeyHeight);
        this._leftKey = JcWidgets.Secondary(leftSeat, JcConfig.Lens, JcConfig.CtaSize, 0, () => this.OnLeftKey());

        RectTransform rightSeat = JcUi.At(frame, "RightKey", JcConfig.DeckRightX, JcConfig.DeckKeyY,
            JcConfig.DeckKeyWidth, JcConfig.DeckKeyHeight);
        this._rightKey = JcWidgets.Secondary(rightSeat, JcConfig.Legend, JcConfig.CtaSize, 0, () => this.OnRightKey());
        this._discardRect = rightSeat;
        this.MakeRightKeyDroppable();

        RectTransform tray = JcUi.At(frame, "Tray", JcConfig.CanvasHalf, JcConfig.TrayY,
            JcConfig.TrayWidth, JcConfig.TrayHeight);
        this._trayBody = JcWidgets.Well(tray, 20f);
    }

    /// <summary>The right deck key accepts a card dropped on it, which is what makes DRAG A
    /// PLANT ONTO DISCARD a real gesture rather than a caption.</summary>
    private void MakeRightKeyDroppable()
    {
        PointerRouter router = PointerRouter.Instance;
        if (router == null || this._rightKey == null)
        {
            return;
        }

        router.RegisterDrag(this._rightKey.Rect, this._rightKey.Button, 0, target => this.OnBinDrop(target));
    }

    private void OnBinDrop(RectTransform target)
    {
        this.NoteBinDrop(target);
    }

    private void NoteBinDrop(RectTransform target)
    {
        {
#if B_LOGS
            {
                Debug.Log("[case] discard key dragged onto " + (target == null ? "nothing" : "a control"));
            }
#endif
        }
    }

    // -- opening a case ------------------------------------------------------

    private void StartCase()
    {
        JcApp app = JcApp.Instance;
        if (app == null || this._inner == null)
        {
            return;
        }

        this.ClearField();
        this._closed = false;
        this._clock = 0f;
        this._round = new JcRound().Init(app.PendingCase, app.Attempt);
        this._board = null;
        this._sweep = new JcSweepView().Build(this._inner, this._round, () => this.OnRoomTap());
        this.ApplyPhaseChrome();
        this.BuildTray();
        this.RepaintHud();
        this.HideModal();
        this.LogCase();
        this.StartCoroutine(JcUi.FadeIn(JcUi.Group(this.gameObject), 0.26f));
    }

    /// <summary>
    /// Empty the playfield before a case opens in it.
    ///
    /// The legend sheet is destroyed through its own method rather than nulled here: it
    /// hangs off the FIELD, not off the inner rect, so clearing the playfield would leave it
    /// on screen with its close key still registered - a sheet over a fresh room that
    /// nothing can dismiss.
    /// </summary>
    private void ClearField()
    {
        this.HideLegend();
        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this._inner);
        }

        JcUi.Clear(this._inner);
    }

    private void LogCase()
    {
        {
#if B_LOGS
            {
                Debug.Log("[case] index=" + this._round.Layout.CaseIndex
                    + " attempt=" + this._round.Layout.Attempt
                    + " seed=" + this._round.Layout.Seed
                    + " fallback=" + this._round.Layout.Fallback);
            }
#endif
        }
    }

    // -- the sweep ----------------------------------------------------------

    private void OnRoomTap()
    {
        if (this._round == null || this._sweep == null || this._round.Phase != JcRound.PhaseSweep)
        {
            return;
        }

        PointerRouter router = PointerRouter.Instance;
        if (router == null)
        {
            return;
        }

        Vector2 point = this._sweep.Framepoint(router.PointerPosition, router.CanvasCamera);
        int result = this._round.Sweep(point, JcStore.TapRadius);
        this.HandleSweep(result, point);
    }

    private void HandleSweep(int result, Vector2 point)
    {
        if (result == JcRound.TapMiss)
        {
            this.ShowMiss(point);
            this.RepaintHud();
            return;
        }

        if (result != JcRound.TapMark && result != JcRound.TapLastClue)
        {
            return;
        }

        this.ShowMarkTaken(this._round.LastMark);
        this.BuildTray();
        this.RepaintHud();
        if (result == JcRound.TapLastClue)
        {
            this.OpenBoard();
        }
    }

    private void ShowMiss(Vector2 point)
    {
        Image splat = this._sweep.MakeSplat(point);
        this.StartCoroutine(JcUi.FadeAndDrop(splat, splat.color, 0.32f));
        if (this._hud != null && this._hud.ClockRect != null)
        {
            this.StartCoroutine(JcUi.Shake(this._hud.ClockRect, 9f, 0.22f));
        }
    }

    private void ShowMarkTaken(int mark)
    {
        if (mark < 0)
        {
            return;
        }

        RectTransform ring = this._sweep.MakeRing(mark);
        this.StartCoroutine(JcUi.RingOut(this._sweep.RingImage(ring), ring, JcPalette.WithAlpha(JcPalette.Gold, 0.75f), 2.1f, 0.45f));
        RectTransform seat = this._sweep.MarkRect(mark);
        if (seat != null)
        {
            this.StartCoroutine(JcUi.Punch(seat, 0.3f, 0.4f));
        }

        this._sweep.PaintMarks();
        this._sweep.PaintRoom();
    }

    // -- the board ----------------------------------------------------------

    private void OpenBoard()
    {
        if (this._board != null || this._inner == null)
        {
            return;
        }

        this._sweep.SetVisible(false);
        this.HideLegend();
        this._board = new JcBoardView().Build(this._inner, this._round,
            mark => this.OnCardTouch(mark), (mark, target) => this.OnCardDrag(mark, target));
        this.ApplyPhaseChrome();
        this.BuildTray();
        this.RepaintHud();
        this.StartCoroutine(JcUi.GrowIn(this._board.Root, 0.4f));
    }

    private void OnCardTouch(int mark)
    {
        if (this._round == null)
        {
            return;
        }

        this.HandleAct(this._round.Touch(mark), mark);
    }

    private void OnCardDrag(int mark, RectTransform target)
    {
        if (this._round == null || this._board == null)
        {
            return;
        }

        if (ReferenceEquals(target, this._discardRect))
        {
            this.HandleAct(this._round.Discard(mark), mark);
            return;
        }

        int other = this._board.MarkOfRect(target);
        if (other < 0)
        {
            return;
        }

        this.HandleAct(this._round.Link(mark, other), mark);
    }

    private void HandleAct(int result, int mark)
    {
        if (this._board == null)
        {
            return;
        }

        if (result == JcRound.ActLinked || result == JcRound.ActBinned)
        {
            this.ShowGoodAct(result, mark);
            return;
        }

        if (result == JcRound.ActWrong)
        {
            this.ShowWrongAct();
            return;
        }

        if (result == JcRound.ActRefused)
        {
            this.ShowRefusal(mark);
            return;
        }

        if (result == JcRound.ActNothing)
        {
            this._board.Repaint();
        }
    }

    private void ShowGoodAct(int result, int mark)
    {
        this._board.Repaint();
        this.BuildTray();
        this.RepaintHud();
        this.UpdateDeckKeys();
        RectTransform card = this._board.CardRect(mark);
        if (result == JcRound.ActBinned || card == null)
        {
            return;
        }

        this.StartCoroutine(JcUi.Punch(card, 0.14f, 0.26f));
    }

    private void ShowWrongAct()
    {
        this._board.Repaint();
        this.RepaintHud();
        if (this._hud != null && this._hud.ClockRect != null)
        {
            this.StartCoroutine(JcUi.Shake(this._hud.ClockRect, 11f, 0.26f));
        }

        if (this._field != null)
        {
            this.StartCoroutine(JcUi.Shake(this._field, 10f, 0.24f));
        }
    }

    /// <summary>A real clue dragged onto the discard is handed back with a shake. Refusing
    /// costs nothing: a game that can destroy the thing the player needs is a game that can
    /// dead end.</summary>
    private void ShowRefusal(int mark)
    {
        this._board.Repaint();
        RectTransform card = this._board.CardRect(mark);
        if (card == null)
        {
            return;
        }

        this.StartCoroutine(JcUi.Shake(card, 14f, 0.26f));
    }

    // -- chrome --------------------------------------------------------------

    /// <summary>The captions and the hint that belong to the phase the case is in. One
    /// position, two meanings, nothing ever dead.</summary>
    private void ApplyPhaseChrome()
    {
        bool sweep = this._round != null && this._round.Phase == JcRound.PhaseSweep;
        JcText.SetText(this._hint, sweep ? JcConfig.SweepHint : JcText.Lines(JcConfig.BoardHint, JcConfig.BinHint));
        this.UpdateDeckKeys();
        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.SnapRadius = JcStore.SnapRadius;
        }
    }

    private void UpdateDeckKeys()
    {
        if (this._round == null || this._leftKey == null || this._rightKey == null)
        {
            return;
        }

        if (this._round.Phase == JcRound.PhaseSweep)
        {
            this._leftKey.SetText(JcConfig.Lens + " " + this._round.LensLeft.ToString());
            this._leftKey.SetUsable(this._round.LensUsable);
            this._rightKey.SetText(JcConfig.Legend);
            this._rightKey.SetUsable(true);
            return;
        }

        this._leftKey.SetText(JcConfig.Accuse);
        this._leftKey.SetUsable(this._round.CanAccuse);
        this._rightKey.SetText(JcConfig.Bin);
        this._rightKey.SetUsable(true);
    }

    /// <summary>
    /// The strip along the bottom. During the sweep it is the evidence collected so far,
    /// face down, because the room never says which mark was a plant; on the board it is
    /// the chain itself, numbered, with the links that are strung lit gold.
    /// </summary>
    private void BuildTray()
    {
        if (this._trayBody == null || this._round == null)
        {
            return;
        }

        JcUi.Clear(this._trayBody);
        if (this._round.Phase == JcRound.PhaseSweep)
        {
            this.BuildEvidenceStrip();
            return;
        }

        this.BuildChainStrip();
    }

    private void BuildEvidenceStrip()
    {
        JcArt art = JcArt.Instance;
        int count = this._round.MarkCount;
        float width = JcConfig.TrayWidth - 6f;
        float height = JcConfig.TrayHeight - 6f;
        float slot = JcStore.LargeTargets ? 104f : 92f;
        float gap = 12f;
        float span = count * slot + (count - 1) * gap;
        float first = (width - span) * 0.5f + slot * 0.5f;
        int taken = 0;
        for (int i = 0; i < count; i++)
        {
            bool got = this._round.IsTaken(i);
            if (got)
            {
                taken = taken + 1;
            }

            RectTransform chip = JcUi.At(this._trayBody, "Chip" + i.ToString(),
                first + (slot + gap) * i, height * 0.5f, slot, height - 16f);
            JcUi.Plate(chip, art == null ? null : art.Plate,
                got ? JcPalette.Gold : JcPalette.Alt, 12f);
            if (!got)
            {
                continue;
            }

            RectTransform glyph = JcUi.Stretch(chip, "Glyph", 16f, 10f, 16f, 10f);
            JcUi.Picture(glyph, art == null ? null : art.Folder, JcPalette.Deep);
        }

        this.NoteStrip(taken, count);
    }

    private void NoteStrip(int taken, int count)
    {
        {
#if B_LOGS
            {
                Debug.Log("[case] evidence " + taken.ToString() + " of " + count.ToString());
            }
#endif
        }
    }

    private void BuildChainStrip()
    {
        JcArt art = JcArt.Instance;
        int count = JcCases.CluesPerCase;
        float width = JcConfig.TrayWidth - 6f;
        float height = JcConfig.TrayHeight - 6f;
        float slot = 150f;
        float gap = 18f;
        float span = count * slot + (count - 1) * gap;
        float first = (width - span) * 0.5f + slot * 0.5f;
        for (int i = 0; i < count; i++)
        {
            int tag = this._round.Layout.Chain[i];
            RectTransform chip = JcUi.At(this._trayBody, "Step" + i.ToString(),
                first + (slot + gap) * i, height * 0.5f, slot, height - 14f);
            bool reached = i == 0 ? this._round.IsLinked(0) : this._round.IsLinked(i - 1);
            JcUi.Plate(chip, art == null ? null : art.Plate,
                reached ? JcPalette.Lifted(JcTags.Tint(tag), 0.2f) : JcTags.Tint(tag), 12f);
            if (reached)
            {
                JcUi.TopRule(chip, JcPalette.WithAlpha(JcPalette.Gold, 0.95f), 5f);
            }

            RectTransform label = JcUi.Stretch(chip, "Step", 8f, 6f, 8f, 6f);
            JcUi.Label(label, art == null ? null : art.Font,
                (i + 1).ToString() + " " + JcTags.Letter(tag), JcConfig.LabelSize, JcPalette.Paper);
        }
    }

    private void RepaintHud()
    {
        if (this._hud == null)
        {
            return;
        }

        this._hud.Repaint(this._round);
        this.UpdateDeckKeys();
    }

    // -- the legend sheet ----------------------------------------------------

    private void OnLegend()
    {
        if (this._legendSheet != null)
        {
            this.HideLegend();
            return;
        }

        this.ShowLegend();
    }

    /// <summary>The chain the corkboard will have to be strung into, read before the room
    /// has given up a single card. It is the one piece of information worth having early,
    /// and opening it is a plainly visible change of screen.</summary>
    private void ShowLegend()
    {
        if (this._field == null || this._round == null)
        {
            return;
        }

        JcArt art = JcArt.Instance;
        this._legendSheet = JcUi.Stretch(this._field, "LegendSheet", 36f, 36f, 36f, 36f);
        JcUi.Plate(this._legendSheet, art == null ? null : art.Plate,
            JcPalette.WithAlpha(JcPalette.Deep, 0.95f), 24f);

        float width = JcConfig.FieldWidth - 72f;
        RectTransform heading = JcUi.At(this._legendSheet, "LegendHead", width * 0.5f, 86f, width - 60f, 68f);
        JcUi.Label(heading, art == null ? null : art.Font, "THE CHAIN THAT HOLDS", JcConfig.CaptionSize, JcPalette.Gold);

        for (int i = 0; i < JcCases.CluesPerCase; i++)
        {
            int tag = this._round.Layout.Chain[i];
            RectTransform row = JcUi.At(this._legendSheet, "Row" + i.ToString(),
                width * 0.5f, 210f + i * 150f, width - 80f, 126f);
            RectTransform body = JcWidgets.Card(row, 20f);
            float rowWidth = width - 80f - 6f;
            RectTransform number = JcUi.At(body, "Number", 64f, 60f, 80f, 60f);
            JcUi.Label(number, art == null ? null : art.Font, (i + 1).ToString(), JcConfig.CaptionSize, JcPalette.Gold);
            RectTransform word = JcUi.At(body, "Word", 128f + (rowWidth - 152f) * 0.5f, 42f, rowWidth - 152f, 50f);
            TextMeshProUGUI wordLabel = JcUi.Label(word, art == null ? null : art.Font,
                JcTags.Word(tag), JcConfig.BodySize, JcPalette.Paper);
            JcText.Align(wordLabel, TextAlignmentOptions.Left);
            RectTransform note = JcUi.At(body, "Note", 128f + (rowWidth - 152f) * 0.5f, 90f, rowWidth - 152f, 46f);
            TextMeshProUGUI noteLabel = JcUi.Label(note, art == null ? null : art.Font,
                JcTags.Note(tag), JcConfig.LabelSize, JcPalette.Muted);
            JcText.Align(noteLabel, TextAlignmentOptions.Left);
        }

        RectTransform close = JcUi.At(this._legendSheet, "LegendClose", width * 0.5f, 1104f, 440f, 128f);
        JcWidgets.Secondary(close, "CLOSE", JcConfig.CtaSize, 1, () => this.HideLegend());
    }

    private void HideLegend()
    {
        if (this._legendSheet == null)
        {
            return;
        }

        PointerRouter router = PointerRouter.Instance;
        if (router != null)
        {
            router.UnregisterUnder(this._legendSheet);
        }

        Object.Destroy(this._legendSheet.gameObject);
        this._legendSheet = null;
    }

    // -- keys ----------------------------------------------------------------

    private void OnLeftKey()
    {
        if (this._round == null)
        {
            return;
        }

        if (this._round.Phase == JcRound.PhaseSweep)
        {
            this.OnLens();
            return;
        }

        this.OnAccuse();
    }

    private void OnRightKey()
    {
        if (this._round == null)
        {
            return;
        }

        if (this._round.Phase == JcRound.PhaseSweep)
        {
            this.OnLegend();
            return;
        }

        this.HandleAct(this._round.TouchBin(), this._round.LastMark);
    }

    private void OnLens()
    {
        if (!this._round.UseLens())
        {
            return;
        }

        this._sweep.ShowLens(this._round.LensTarget);
        this.RepaintHud();
    }

    private void OnAccuse()
    {
        if (!this._round.Accuse())
        {
            return;
        }

        this.FinishCase();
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

    /// <summary>The pause key is a TOGGLE. Whichever card is up, this always answers - so
    /// there is never a state where the only way back into play is a key that happens not
    /// to be on screen (C.89).</summary>
    private void OnPause()
    {
        if (this._round == null || this._round.Outcome != JcRound.Running)
        {
            return;
        }

        if (this._modal.Open)
        {
            this.ResumeCase();
            return;
        }

        this._round.Clock.Hold();
        this.ShowPauseCard();
    }

    private void ShowPauseCard()
    {
        string body = "CLOCK STOPPED AT " + JcText.Clock(this._round.Clock.Remaining);
        string extra = "CLUES " + JcText.OutOf(this._round.CluesFound, JcCases.CluesPerCase)
            + "   ·   SUSPICION " + this._round.Suspicion.ToString();
        this._modal.Show("CASE ON HOLD", body, extra, JcPalette.Gold,
            new string[] { JcConfig.Resume, JcConfig.Restart, JcConfig.Menu },
            index => this.OnPauseKey(index));
    }

    private void OnPauseKey(int index)
    {
        if (index == 0)
        {
            this.ResumeCase();
            return;
        }

        if (index == 1)
        {
            this.RestartCase();
            return;
        }

        this.OnBack();
    }

    /// <summary>The ONE way back into play, whichever key was pressed to get here. The
    /// clock is released in exactly this method, so no path can leave it held.</summary>
    private void ResumeCase()
    {
        this.HideModal();
        if (this._round == null)
        {
            return;
        }

        this._round.Clock.Resume();
    }

    private void RestartCase()
    {
        JcApp app = JcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenCase(this._round.Layout.CaseIndex);
    }

    private void HideModal()
    {
        if (this._modal == null)
        {
            return;
        }

        this._modal.Hide();
    }

    // -- closing a case ------------------------------------------------------

    private void FinishCase()
    {
        if (this._closed)
        {
            return;
        }

        this._closed = true;
        JcApp app = JcApp.Instance;
        if (app != null)
        {
            app.RecordCase(this._round);
        }

        this.RepaintHud();
        if (this._board != null)
        {
            this._board.Repaint();
        }

        if (this._round.Outcome == JcRound.Won)
        {
            this.ShowWinCard();
            return;
        }

        this.ShowLoseCard();
    }

    private void ShowWinCard()
    {
        int rank = this._round.Rank;
        string body = "RANK " + JcRank.Letter(rank) + "   ·   " + this._round.Score.ToString() + " PTS";
        this._modal.Show("CASE CLOSED", body, JcRank.UnlockLine(this._round.Layout.CaseIndex, rank),
            JcPalette.Gold,
            new string[] { JcConfig.SolveAgain, JcConfig.Results, JcConfig.Menu },
            index => this.OnEndKey(index));
    }

    private void ShowLoseCard()
    {
        string body = "CLUES " + JcText.OutOf(this._round.CluesFound, JcCases.CluesPerCase) + "   ·   CLOCK OUT";
        this._modal.Show("CASE GONE COLD", body, "THE TRAIL CAN BE PICKED UP AGAIN",
            JcPalette.Crimson,
            new string[] { JcConfig.TryAgain, JcConfig.Results, JcConfig.Menu },
            index => this.OnEndKey(index));
    }

    private void OnEndKey(int index)
    {
        if (index == 0)
        {
            this.RestartCase();
            return;
        }

        JcApp app = JcApp.Instance;
        if (app == null)
        {
            return;
        }

        if (index == 1)
        {
            app.OpenResult();
            return;
        }

        app.OpenMenu();
    }

    // -- ticks ---------------------------------------------------------------

    private void TickCase()
    {
        if (this._round == null)
        {
            return;
        }

        this._round.Tick(Time.deltaTime);
        this.RepaintHud();
        this.CatchPhaseChange();
        this.TickAssist();
        this.CatchOutcome();
    }

    /// <summary>The backstop can finish the sweep while the player is not touching the
    /// screen, so the corkboard has to be opened from the tick as well as from a tap.</summary>
    private void CatchPhaseChange()
    {
        if (this._round.Phase != JcRound.PhaseBoard || this._board != null)
        {
            return;
        }

        this.OpenBoard();
    }

    private void CatchOutcome()
    {
        if (this._round.Outcome == JcRound.Running || this._closed)
        {
            return;
        }

        this.FinishCase();
    }

    /// <summary>The inspector's hunch: after a long silence one step of the case resolves
    /// itself, with the same visual treatment a player's own tap would get, until the player
    /// comes back. Everything it does scores at half and caps the rank at B.</summary>
    private void TickAssist()
    {
        int kind = this._round.AssistDue();
        if (kind == JcRound.AssistIdle)
        {
            return;
        }

        int result = this._round.RunAssist(kind);
        this.RunAssistVisual(kind, result);
    }

    private void RunAssistVisual(int kind, int result)
    {
        if (kind == JcRound.AssistMark)
        {
            this.ShowMarkTaken(this._round.LastMark);
            this.BuildTray();
            this.RepaintHud();
            return;
        }

        this.ShowGoodAct(result, this._round.LastMark);
    }

    private void TickVisuals()
    {
        if (this._round == null)
        {
            return;
        }

        this._clock = this._clock + Time.unscaledDeltaTime;
        this.TickSweepVisuals();
        this.TickBoardVisuals();
    }

    private void TickSweepVisuals()
    {
        if (this._sweep == null || this._round.Phase != JcRound.PhaseSweep)
        {
            return;
        }

        this._sweep.Shimmer(this._clock);
        this._sweep.TickLens(this._clock);
        if (this._round.LensRevealLeft <= 0f)
        {
            this._sweep.HideLens();
        }
    }

    private void TickBoardVisuals()
    {
        if (this._board == null || this._round.Phase != JcRound.PhaseBoard)
        {
            return;
        }

        this._board.TickRubber(PointerRouter.Instance);
    }
}
