using UnityEngine;

/// <summary>
/// One case being worked: the rules of it, with nothing drawn.
///
/// The view asks this class what a tap did and then shows it; it never decides anything
/// itself. That split is what lets the whole balance be replayed offline against the code
/// that ships - the headless harness runs this exact class on the exact seed a fresh
/// install opens, which is how the capture scenario below becomes a prediction rather than
/// a hope.
///
/// Two phases, one clock. In the SWEEP the room is read and every mark in it is collected;
/// in the BOARD the collected evidence is strung into the chain the legend names and the
/// plants are discarded. The clock runs through both and is the only thing that can end the
/// case.
/// </summary>
public sealed class JcRound
{
    // -- phases -------------------------------------------------------------
    public static int PhaseSweep { get; } = 0;

    public static int PhaseBoard { get; } = 1;

    public static int PhaseClosed { get; } = 2;

    // -- outcomes -----------------------------------------------------------
    public static int Running { get; } = 0;

    public static int Won { get; } = 1;

    public static int Lost { get; } = 2;

    // -- what a sweep tap did -----------------------------------------------
    public static int TapLocked { get; } = 0;

    public static int TapMiss { get; } = 1;

    public static int TapMark { get; } = 2;

    /// <summary>A mark was taken AND it was the last real clue in the room, so the case
    /// moves to the corkboard.</summary>
    public static int TapLastClue { get; } = 3;

    // -- what a board action did --------------------------------------------
    public static int ActLocked { get; } = 0;

    public static int ActWrong { get; } = 1;

    public static int ActLinked { get; } = 2;

    public static int ActBinned { get; } = 3;

    /// <summary>A real clue was dragged onto the discard. Nothing happens to it - the
    /// board refuses, and refusing costs the player nothing.</summary>
    public static int ActRefused { get; } = 4;

    public static int ActNothing { get; } = 5;

    // -- what the backstop wants doing ---------------------------------------
    public static int AssistIdle { get; } = 0;

    public static int AssistMark { get; } = 1;

    public static int AssistLink { get; } = 2;

    public static int AssistBin { get; } = 3;

    public JcLayout Layout { get; private set; }

    public JcClock Clock { get; private set; }

    public int Phase { get; private set; }

    public int Outcome { get; private set; }

    public int CluesFound { get; private set; }

    public int Suspicion { get; private set; }

    public int Streak { get; private set; }

    public int BestStreak { get; private set; }

    public int LensLeft { get; private set; }

    public int Assisted { get; private set; }

    /// <summary>The mark the last call touched, so the view knows what to animate without
    /// working it out a second time.</summary>
    public int LastMark { get; private set; }

    /// <summary>The chain position the last link filled, or -1.</summary>
    public int LastLink { get; private set; }

    /// <summary>The mark the lens is pointing at while its reveal runs, or -1.</summary>
    public int LensTarget { get; private set; }

    public float LensRevealLeft { get; private set; }

    /// <summary>Seconds of input lock left after a miss or a wrong link. This is the floor
    /// of the C.5 proof and the reason a case of nothing but misses still outlasts the
    /// review capture - it must not be shortened without re-deriving that line.</summary>
    public float Lock { get; private set; }

    /// <summary>The card the player has picked up by tapping, or -1. Tap-and-tap and
    /// drag-and-drop are the same action through the same method, so the review capture,
    /// which can only tap, reaches everything a finger can.</summary>
    public int Selected { get; private set; }

    private bool[] _taken;
    private bool[] _binned;
    private bool[] _linkDone;
    private int[] _cardOrder;
    private float _idle;
    private float _assistWait;

    public int MarkCount
    {
        get { return this.Layout == null ? 0 : this.Layout.MarkCount; }
    }

    public bool Locked
    {
        get { return this.Lock > 0f; }
    }

    public int LinksMade
    {
        get
        {
            int count = 0;
            for (int i = 0; i < this._linkDone.Length; i++)
            {
                if (this._linkDone[i])
                {
                    count = count + 1;
                }
            }

            return count;
        }
    }

    public int BinnedCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < this._binned.Length; i++)
            {
                if (this._binned[i])
                {
                    count = count + 1;
                }
            }

            return count;
        }
    }

    public int PlantsLeft
    {
        get
        {
            int count = 0;
            for (int i = 0; i < this.MarkCount; i++)
            {
                if (this.Layout.MarkPlant[i] && !this._binned[i])
                {
                    count = count + 1;
                }
            }

            return count;
        }
    }

    public bool CanAccuse
    {
        get { return this.Phase == PhaseBoard && this.LinksMade >= JcCases.LinksPerCase; }
    }

    /// <summary>The lens is spent, or suspicion has filled and the inspector is no longer
    /// trusted with it.</summary>
    public bool LensUsable
    {
        get { return this.Phase == PhaseSweep && this.LensLeft > 0 && this.Suspicion < JcConfig.SuspicionMax; }
    }

    public bool IsTaken(int mark)
    {
        return this._taken != null && mark >= 0 && mark < this._taken.Length && this._taken[mark];
    }

    public bool IsBinned(int mark)
    {
        return this._binned != null && mark >= 0 && mark < this._binned.Length && this._binned[mark];
    }

    public bool IsLinked(int place)
    {
        return this._linkDone != null && place >= 0 && place < this._linkDone.Length && this._linkDone[place];
    }

    /// <summary>Which mark hangs from pin <paramref name="pin"/> of the corkboard. The order
    /// is shuffled on the case's own seed, so the plants are not always in the same
    /// corner.</summary>
    public int MarkAtPin(int pin)
    {
        return this._cardOrder[pin];
    }

    public float Multiplier
    {
        get { return JcRank.Multiplier(this.BestStreak); }
    }

    public JcRound Init(int caseIndex, int attempt)
    {
        this.Layout = JcCaseGen.Build(caseIndex, attempt);
        this.Clock = new JcClock().Init(JcCases.Clock(caseIndex), JcCases.ClockCeiling(caseIndex));
        this.Phase = PhaseSweep;
        this.Outcome = Running;
        this.LensLeft = JcCases.LensCharges(caseIndex);
        this.LastMark = -1;
        this.LastLink = -1;
        this.LensTarget = -1;
        this.Selected = -1;
        this._taken = new bool[this.Layout.MarkCount];
        this._binned = new bool[this.Layout.MarkCount];
        this._linkDone = new bool[JcCases.LinksPerCase];
        this.BuildPinOrder();
        return this;
    }

    private void BuildPinOrder()
    {
        int count = this.Layout.MarkCount;
        int[] order = new int[count];
        for (int i = 0; i < count; i++)
        {
            order[i] = i;
        }

        JcRng rng = new JcRng().InitWithSeed(this.Layout.Seed ^ 31337);
        rng.Shuffle(order);
        this._cardOrder = order;
    }

    // -- the clock ----------------------------------------------------------

    /// <summary>One frame of the case. The lock, the lens reveal and the idle backstop all
    /// run on the same clock as the case itself, so a held clock holds everything - a pause
    /// of any length costs the player nothing at all.</summary>
    public void Tick(float delta)
    {
        if (this.Outcome != Running || this.Clock.Held)
        {
            return;
        }

        this.Clock.Tick(delta);
        this.Lock = Mathf.Max(0f, this.Lock - delta);
        this.LensRevealLeft = Mathf.Max(0f, this.LensRevealLeft - delta);
        if (this.LensRevealLeft <= 0f)
        {
            this.LensTarget = -1;
        }

        this._idle = this._idle + delta;
        this._assistWait = Mathf.Max(0f, this._assistWait - delta);
        this.CheckExpiry();
    }

    private void CheckExpiry()
    {
        if (!this.Clock.Expired || this.Outcome != Running)
        {
            return;
        }

        this.Outcome = Lost;
        this.Phase = PhaseClosed;
    }

    // -- the sweep ----------------------------------------------------------

    /// <summary>
    /// A tap somewhere in the room, in the same canvas units the layout places marks in.
    /// The nearest untaken mark inside the radius wins; everything else is a miss.
    /// </summary>
    public int Sweep(Vector2 point, float radius)
    {
        this.LastMark = -1;
        if (this.Phase != PhaseSweep || this.Outcome != Running)
        {
            return TapLocked;
        }

        if (this.Locked)
        {
            return TapLocked;
        }

        float distance;
        int mark = this.Layout.NearestMark(point, this._taken, out distance);
        if (mark < 0 || distance > radius)
        {
            return this.RegisterMiss();
        }

        return this.TakeMark(mark, false);
    }

    private int RegisterMiss()
    {
        this.ChargeWrongAction(JcConfig.MissPenalty);
        this.Lock = JcConfig.MissLock;
        this.AddSuspicion();
        this.BreakStreak();
        this.CheckExpiry();
        return TapMiss;
    }

    /// <summary>Collect one mark. A real clue advances the counter and buys time; a plant
    /// buys the same time, because a mark cannot be told from a clue until the corkboard -
    /// charging for it here would give the answer away.</summary>
    private int TakeMark(int mark, bool assisted)
    {
        this._taken[mark] = true;
        this.LastMark = mark;
        this.Clock.Add(JcCases.ClueGain(this.Layout.CaseIndex));
        if (!this.Layout.MarkPlant[mark])
        {
            this.CluesFound = this.CluesFound + 1;
        }

        if (assisted)
        {
            this.Assisted = this.Assisted + 1;
        }
        else
        {
            this.AdvanceStreak();
            this.StandDown();
        }

        if (this.CluesFound < JcCases.CluesPerCase)
        {
            return TapMark;
        }

        this.OpenBoard();
        return TapLastClue;
    }

    /// <summary>
    /// The sweep ends the moment the five real clues are in hand, and everything else the
    /// room was staged with is bagged with them - so the corkboard always carries the whole
    /// scene and the plants are always there to be told apart from the clues.
    ///
    /// A mark bagged this way earns NO clock, which is the entire difference between finding
    /// a thing and being handed it. It is not counted as assisted either: the player did
    /// finish the sweep, they simply left part of the room unread.
    /// </summary>
    private void OpenBoard()
    {
        this.BagTheRest();
        this.Phase = PhaseBoard;
        this.Selected = -1;
        this.LensTarget = -1;
        this.LensRevealLeft = 0f;
    }

    private void BagTheRest()
    {
        for (int i = 0; i < this.MarkCount; i++)
        {
            this._taken[i] = true;
        }
    }

    /// <summary>Spend a lens charge: it points at the cell holding the nearest clue still
    /// in the room, and takes ten seconds for the privilege. Its cost is what makes it a
    /// decision rather than a button.</summary>
    public bool UseLens()
    {
        if (!this.LensUsable || this.Locked || this.Outcome != Running)
        {
            return false;
        }

        int target = this.Layout.FirstUnfoundClue(this._taken);
        if (target < 0)
        {
            return false;
        }

        this.LensLeft = this.LensLeft - 1;
        this.LensTarget = target;
        this.LensRevealLeft = JcConfig.LensRevealSeconds;
        this.Clock.Spend(JcConfig.LensCost);
        this.StandDown();
        this.CheckExpiry();
        return true;
    }

    // -- the board ----------------------------------------------------------

    /// <summary>Pick a card up, put it down, or - with one already in hand - act on the two
    /// of them. It is the tap half of the same action the drag performs.</summary>
    public int Touch(int mark)
    {
        if (this.Phase != PhaseBoard || this.Outcome != Running || this.Locked)
        {
            return ActLocked;
        }

        if (this.IsBinned(mark))
        {
            return ActNothing;
        }

        if (this.Selected < 0 || this.Selected == mark)
        {
            this.Selected = this.Selected == mark ? -1 : mark;
            return ActNothing;
        }

        int from = this.Selected;
        this.Selected = -1;
        return this.Link(from, mark);
    }

    /// <summary>Drop the card in hand on the discard, or tap the discard with one picked
    /// up. A plant burns and buys time; a real clue is refused, and refusing is free.</summary>
    public int TouchBin()
    {
        if (this.Phase != PhaseBoard || this.Outcome != Running || this.Locked)
        {
            return ActLocked;
        }

        if (this.Selected < 0)
        {
            return ActNothing;
        }

        int mark = this.Selected;
        this.Selected = -1;
        return this.Discard(mark);
    }

    /// <summary>
    /// String a length of yarn from one card to another. It holds when the two tags are
    /// consecutive in the legend chain AND in that order - the legend is numbered, and
    /// stringing it forwards is the whole reason reading it is worth the seconds.
    /// </summary>
    public int Link(int from, int to)
    {
        this.LastLink = -1;
        if (this.Phase != PhaseBoard || this.Outcome != Running || this.Locked)
        {
            return ActLocked;
        }

        if (from == to || this.IsBinned(from) || this.IsBinned(to))
        {
            return ActNothing;
        }

        int placeFrom = this.Layout.ChainPlace(this.Layout.MarkTag[from]);
        int placeTo = this.Layout.ChainPlace(this.Layout.MarkTag[to]);
        if (placeFrom < 0 || placeTo < 0 || placeTo != placeFrom + 1)
        {
            return this.RegisterWrongLink();
        }

        if (this._linkDone[placeFrom])
        {
            return ActNothing;
        }

        this._linkDone[placeFrom] = true;
        this.LastLink = placeFrom;
        this.Clock.Add(JcCases.LinkGain(this.Layout.CaseIndex));
        this.AdvanceStreak();
        this.StandDown();
        return ActLinked;
    }

    private int RegisterWrongLink()
    {
        this.ChargeWrongAction(JcConfig.WrongLinkPenalty);
        this.Lock = JcConfig.WrongLinkLock;
        this.AddSuspicion();
        this.BreakStreak();
        this.CheckExpiry();
        return ActWrong;
    }

    /// <summary>Send a card to the discard. Only a plant goes; a real clue is handed back,
    /// because a game that can destroy the thing the player needs is a game that can dead
    /// end.</summary>
    public int Discard(int mark)
    {
        if (this.Phase != PhaseBoard || this.Outcome != Running || this.Locked)
        {
            return ActLocked;
        }

        if (this.IsBinned(mark))
        {
            return ActNothing;
        }

        if (!this.Layout.MarkPlant[mark])
        {
            this.LastMark = mark;
            return ActRefused;
        }

        this._binned[mark] = true;
        this.LastMark = mark;
        this.Clock.Add(JcCases.BinGain(this.Layout.CaseIndex));
        this.AdvanceStreak();
        this.StandDown();
        return ActBinned;
    }

    /// <summary>Name the culprit. Only reachable with the chain strung, which is what makes
    /// it the end of a case rather than a way out of one.</summary>
    public bool Accuse()
    {
        if (!this.CanAccuse || this.Outcome != Running)
        {
            return false;
        }

        this.Outcome = Won;
        this.Phase = PhaseClosed;
        this.Clock.Hold();
        return true;
    }

    // -- streak and suspicion -----------------------------------------------

    /// <summary>
    /// What a wrong action costs the clock - and nothing, once every suspicion pip is
    /// already filled.
    ///
    /// Suspicion IS the price of being wrong: at five pips the lens is gone and the rank is
    /// capped at C, which is punishment enough. Charging the clock beyond that would also
    /// break the floor this game is built on: the clock keeps running THROUGH the input
    /// lock, so an uncapped penalty lets a player who only ever taps badly lose a 120 s case
    /// in 45 s - sooner than a player who does nothing at all, and sooner than the review
    /// capture finishes.
    /// </summary>
    private void ChargeWrongAction(float seconds)
    {
        if (this.Suspicion >= JcConfig.SuspicionMax)
        {
            return;
        }

        this.Clock.Spend(seconds);
    }

    private void AdvanceStreak()
    {
        this.Streak = this.Streak + 1;
        if (this.Streak > this.BestStreak)
        {
            this.BestStreak = this.Streak;
        }
    }

    private void BreakStreak()
    {
        this.Streak = 0;
    }

    /// <summary>Suspicion fills, takes the lens away at the top and caps the rank - and
    /// never, at any value, ends the case.</summary>
    private void AddSuspicion()
    {
        if (this.Suspicion < JcConfig.SuspicionMax)
        {
            this.Suspicion = this.Suspicion + 1;
        }
    }

    // -- the idle backstop ---------------------------------------------------

    private void StandDown()
    {
        this._idle = 0f;
        this._assistWait = 0f;
    }

    /// <summary>
    /// What the inspector's hunch would resolve right now, or nothing.
    ///
    /// It arms only after a long silence, and the first arm is deliberately longer than the
    /// window the review capture takes its first frames in, so the album records a player
    /// playing rather than a game playing itself. A held clock holds it too, so a pause can
    /// never be solved from underneath the card.
    /// </summary>
    public int AssistDue()
    {
        if (this.Outcome != Running || this.Clock.Held || this.Locked)
        {
            return AssistIdle;
        }

        if (this._idle < JcConfig.AssistArmSeconds || this._assistWait > 0f)
        {
            return AssistIdle;
        }

        if (this.Phase == PhaseSweep)
        {
            return this.Layout.FirstUntakenMark(this._taken) >= 0 ? AssistMark : AssistIdle;
        }

        if (this.Phase != PhaseBoard)
        {
            return AssistIdle;
        }

        if (this.LinksMade < JcCases.LinksPerCase)
        {
            return AssistLink;
        }

        if (this.PlantsLeft > 0)
        {
            return AssistBin;
        }

        return AssistIdle;
    }

    /// <summary>Carry out the hunch the call above named, and wait a few seconds before the
    /// next one. Everything it does is scored at half and caps the rank at B.</summary>
    public int RunAssist(int kind)
    {
        this._assistWait = JcConfig.AssistStepSeconds;
        if (kind == AssistMark)
        {
            int mark = this.Layout.FirstUntakenMark(this._taken);
            if (mark < 0)
            {
                return TapLocked;
            }

            return this.TakeMark(mark, true);
        }

        if (kind == AssistLink)
        {
            return this.RunAssistLink();
        }

        if (kind == AssistBin)
        {
            return this.RunAssistBin();
        }

        return ActNothing;
    }

    private int RunAssistLink()
    {
        for (int place = 0; place < this._linkDone.Length; place++)
        {
            if (this._linkDone[place])
            {
                continue;
            }

            int from = this.MarkOfTag(this.Layout.Chain[place]);
            int to = this.MarkOfTag(this.Layout.Chain[place + 1]);
            if (from < 0 || to < 0)
            {
                continue;
            }

            this._linkDone[place] = true;
            this.LastLink = place;
            this.Assisted = this.Assisted + 1;
            this.Clock.Add(JcCases.LinkGain(this.Layout.CaseIndex));
            return ActLinked;
        }

        return ActNothing;
    }

    private int RunAssistBin()
    {
        for (int mark = 0; mark < this.MarkCount; mark++)
        {
            if (!this.Layout.MarkPlant[mark] || this._binned[mark])
            {
                continue;
            }

            this._binned[mark] = true;
            this.LastMark = mark;
            this.Assisted = this.Assisted + 1;
            this.Clock.Add(JcCases.BinGain(this.Layout.CaseIndex));
            return ActBinned;
        }

        return ActNothing;
    }

    /// <summary>Which card carries a tag. Every chain tag is carried by exactly one real
    /// clue - the generator asserts it - so this can only ever answer one card.</summary>
    public int MarkOfTag(int tag)
    {
        for (int i = 0; i < this.MarkCount; i++)
        {
            if (this.Layout.MarkTag[i] == tag && !this._binned[i])
            {
                return i;
            }
        }

        return -1;
    }

    // -- the books ----------------------------------------------------------

    public int Score
    {
        get
        {
            return JcRank.Score(this.CluesFound, this.LinksMade, this.BinnedCount,
                this.Clock.WholeLeft, this.Suspicion, this.Assisted, this.BestStreak);
        }
    }

    public int Rank
    {
        get { return JcRank.Of(this.Outcome == Won, this.Score, this.Assisted, this.Suspicion); }
    }
}
