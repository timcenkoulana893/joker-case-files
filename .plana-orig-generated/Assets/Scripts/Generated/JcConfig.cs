/// <summary>
/// Every number and every user-visible word of the app, in one place. A caption written
/// twice is a caption spelled two ways, and a balance figure tuned in two files is a
/// balance figure that disagrees with itself.
///
/// These are static PROPERTIES, not constants: a const is folded into every file that
/// reads it, and a later declaration-moving pass can leave one of those copies behind. A
/// property is read through the type and survives that untouched.
///
/// The canvas figures are the backbone of the layout. The CanvasScaler matches on HEIGHT
/// at 1080 x 2400, so the canvas is EXACTLY 2400 units tall on every device and exactly
/// 1080 x 2400 on the review capture phone. Vertical positions are therefore absolute and
/// identical everywhere, and the design column is a fixed 1080-wide frame centred in the
/// canvas while the backdrop still fills whatever the device is. That is what lets
/// screenshot-scenario.json be solved out of these numbers rather than estimated from a
/// picture.
/// </summary>
public static class JcConfig
{
    // -- canvas -------------------------------------------------------------
    public static float CanvasWidth { get; } = 1080f;

    public static float CanvasHeight { get; } = 2400f;

    public static float CanvasHalf { get; } = 540f;

    /// <summary>The status bar stays visible, so nothing is drawn above this line.</summary>
    public static float SafeTop { get; } = 96f;

    /// <summary>The navigation bar lives below this one.</summary>
    public static float SafeBottom { get; } = 2240f;

    /// <summary>A 21:9 phone makes the canvas only 1028 units wide, so a full-width page
    /// keeps clear of the outer edge by this much and is never clipped.</summary>
    public static float SideGuard { get; } = 54f;

    public static float PageWidth
    {
        get { return CanvasWidth - SideGuard * 2f; }
    }

    /// <summary>A backdrop below this width was never drawn as one: stretching a thumbnail
    /// across 2400 units is a blurry smear and no gate catches it.</summary>
    public static int BackdropFloorPx { get; } = 400;

    // -- type ---------------------------------------------------------------
    /// <summary>Autosize shrinks a line that does not fit to exactly this, so this is the
    /// size that actually ships. A line that will not fit at it gets a hand-placed break
    /// instead of a smaller minimum.</summary>
    public static float FontMin { get; } = 30f;

    public static float HeroSize { get; } = 80f;

    public static float StampSize { get; } = 104f;

    public static float TitleSize { get; } = 58f;

    public static float CtaSize { get; } = 52f;

    public static float ValueSize { get; } = 48f;

    public static float CaptionSize { get; } = 40f;

    public static float BodySize { get; } = 36f;

    public static float LabelSize { get; } = 30f;

    /// <summary>Line breaks are placed by hand, never by the engine.</summary>
    public static string Br { get; } = "\n";

    // -- splash -------------------------------------------------------------
    /// <summary>The worst case the template start-up is given before the card hands the
    /// decision back to it. It is a backstop, never a wait.</summary>
    public static float SplashBackstop { get; } = 120f;

    // -- hub geometry (canvas units, y measured DOWN from the top) ----------
    public static float EvidenceChipY { get; } = 180f;

    public static float EvidenceChipWidth { get; } = 640f;

    public static float EvidenceChipHeight { get; } = 120f;

    public static float MenuMarkY { get; } = 500f;

    public static float MenuMarkSize { get; } = 320f;

    public static float ObjectiveY { get; } = 712f;

    public static float BriefCardY { get; } = 900f;

    public static float BriefCardHeight { get; } = 300f;

    public static float StatRowY { get; } = 1180f;

    public static float StatRowHeight { get; } = 160f;

    public static float StatPitch { get; } = 324f;

    public static float StatWidth { get; } = 300f;

    public static float MenuSheetHeight { get; } = 1000f;

    public static float PlayY { get; } = 1560f;

    public static float PlayWidth { get; } = 700f;

    public static float PlayHeight { get; } = 172f;

    public static float MenuRowAY { get; } = 1760f;

    public static float MenuRowBY { get; } = 1900f;

    public static float MenuRowCY { get; } = 2040f;

    public static float HalfKeyWidth { get; } = 420f;

    public static float HalfKeyOffset { get; } = 222f;

    public static float KeyHeight { get; } = 128f;

    public static float MenuHintY { get; } = 2170f;

    // -- shared page chrome (every secondary screen) ------------------------
    public static float HeadingY { get; } = 190f;

    public static float PageBackKeyX { get; } = 122f;

    public static float IconKeySize { get; } = 128f;

    public static float PageBodyTop { get; } = 330f;

    public static float FooterKeyY { get; } = 2140f;

    public static float WideKeyWidth { get; } = 760f;

    /// <summary>The 2 x 3 grid the case list and the vault are both laid out on, so the
    /// two screens are the same shape and a reader learns one of them once. Every number is
    /// read back out of here by the offline layout mirror.</summary>
    public static float GridWidth { get; } = 460f;

    public static float GridHeight { get; } = 440f;

    public static float GridLeftX { get; } = 290f;

    public static float GridRightX { get; } = 790f;

    public static float GridRowPitch { get; } = 480f;

    public static float GridFirstRowY { get; } = 600f;

    public static float GridRowY(int row)
    {
        return GridFirstRowY + GridRowPitch * row;
    }

    public static float GridColumnX(int column)
    {
        return column == 0 ? GridLeftX : GridRightX;
    }

    public static float PagerY { get; } = 1950f;

    public static float PagerWidth { get; } = 300f;

    public static float PagerOffset { get; } = 320f;

    /// <summary>The caption under the case grid, and the rows of the dossier.</summary>
    public static float GridNoteY { get; } = 1830f;

    public static float RowHeight { get; } = 170f;

    public static float RowPitch { get; } = 190f;

    public static float DossierFirstRowY { get; } = 760f;

    public static float SummaryCardY { get; } = 480f;

    public static float SummaryCardHeight { get; } = 300f;

    public static float OptionRowHeight { get; } = 240f;

    public static float OptionFirstRowY { get; } = 480f;

    public static float OptionRowPitch { get; } = 300f;

    // -- case screen geometry ----------------------------------------------
    public static float TopRowY { get; } = 170f;

    public static float BackKeyX { get; } = 122f;

    public static float PauseKeyX { get; } = 958f;

    public static float HudCardY { get; } = 390f;

    public static float HudCardHeight { get; } = 230f;

    public static float HintBandY { get; } = 560f;

    public static float HintBandWidth { get; } = 972f;

    public static float HintBandHeight { get; } = 76f;

    /// <summary>The playfield band. Everything a case draws - the room, the markers, the
    /// corkboard - lives inside exactly this rect, so a phase change swaps the contents of
    /// one box and never moves the chrome around it.</summary>
    public static float FieldY { get; } = 1270f;

    public static float FieldWidth { get; } = 972f;

    public static float FieldHeight { get; } = 1300f;

    /// <summary>The frame the playfield art is inset by, on every side.</summary>
    public static float FieldInset { get; } = 24f;

    public static float FieldTop
    {
        get { return FieldY - FieldHeight * 0.5f; }
    }

    public static float InnerWidth
    {
        get { return FieldWidth - FieldInset * 2f; }
    }

    public static float InnerHeight
    {
        get { return FieldHeight - FieldInset * 2f; }
    }

    public static float DeckHeight { get; } = 420f;

    public static float DeckKeyY { get; } = 2060f;

    public static float DeckKeyWidth { get; } = 440f;

    public static float DeckKeyHeight { get; } = 136f;

    public static float DeckLeftX { get; } = 280f;

    public static float DeckRightX { get; } = 800f;

    public static float TrayY { get; } = 2185f;

    public static float TrayWidth { get; } = 960f;

    public static float TrayHeight { get; } = 96f;

    // -- sweep --------------------------------------------------------------
    public static int SweepColumns { get; } = 3;

    public static int SweepRows { get; } = 5;

    public static int SweepCells
    {
        get { return SweepColumns * SweepRows; }
    }

    public static float MarkerSize { get; } = 132f;

    /// <summary>How far from a marker centre a tap still counts. 110 units is 110 px on a
    /// 1080-wide phone, comfortably over the 48 dp floor, and far inside the cell.</summary>
    public static float TapRadius { get; } = 110f;

    public static float TapRadiusLarge { get; } = 150f;

    /// <summary>The share of a cell a marker may be jittered by, so the grid cannot be
    /// read off the screen after two cases.</summary>
    public static float MarkerJitter { get; } = 0.18f;

    public static float CellWidth
    {
        get { return InnerWidth / SweepColumns; }
    }

    public static float CellHeight
    {
        get { return InnerHeight / SweepRows; }
    }

    // -- board --------------------------------------------------------------
    public static float LegendY { get; } = 700f;

    public static float LegendWidth { get; } = 920f;

    public static float LegendHeight { get; } = 112f;

    public static float BoardCentreY { get; } = 1360f;

    public static float BoardRadiusX { get; } = 300f;

    public static float BoardRadiusY { get; } = 390f;

    public static float CardWidth { get; } = 190f;

    public static float CardHeight { get; } = 250f;

    /// <summary>A drop this far from a pin still connects when LINK ASSIST is on.</summary>
    public static float SnapRadius { get; } = 70f;

    // -- balance ------------------------------------------------------------
    /// <summary>The whole take of a sweep tap that hit nothing: three seconds of clock, one
    /// suspicion pip and a lens that will not answer for 1.8 s. That lock is the floor of
    /// the C.5 proof - the fastest possible drain of a 120 s case is (120 / 3) * 1.8 = 72 s
    /// - so it must not be shortened without re-deriving that line.</summary>
    public static float MissPenalty { get; } = 3f;

    public static float MissLock { get; } = 1.8f;

    public static float WrongLinkPenalty { get; } = 3f;

    public static float WrongLinkLock { get; } = 1.2f;

    public static float LensCost { get; } = 10f;

    public static float LensRevealSeconds { get; } = 4f;

    public static int SuspicionMax { get; } = 5;

    /// <summary>Idle seconds before the inspector has a hunch, then the gap between hunches.
    /// The first arm is deliberately longer than the capture harness's first-shot window,
    /// so the backstop is an accessibility floor and never the thing the album records.</summary>
    public static float AssistArmSeconds { get; } = 24f;

    public static float AssistStepSeconds { get; } = 6f;

    // -- scoring ------------------------------------------------------------
    public static int ScoreClue { get; } = 120;

    public static int ScoreLink { get; } = 200;

    public static int ScoreBinned { get; } = 150;

    public static int ScoreClockUnit { get; } = 8;

    public static int ScoreSuspicion { get; } = 100;

    public static float StreakStep { get; } = 0.15f;

    public static float StreakCeiling { get; } = 1.6f;

    public static int RankSScore { get; } = 4400;

    public static int RankAScore { get; } = 3600;

    public static int RankBScore { get; } = 2700;

    // -- words --------------------------------------------------------------
    public static string Loading { get; } = "CASE FILE OPENING";

    public static string Play { get; } = "PLAY";

    public static string SolveAgain { get; } = "SOLVE AGAIN";

    public static string TryAgain { get; } = "TRY AGAIN";

    public static string Menu { get; } = "MENU";

    public static string Back { get; } = "BACK";

    public static string Cases { get; } = "CASE FILES";

    public static string Vault { get; } = "COLLECTION";

    public static string Dossier { get; } = "PROGRESS";

    public static string Results { get; } = "RESULTS";

    public static string Settings { get; } = "SETTINGS";

    public static string HowTo { get; } = "CASE RULES";

    public static string Lens { get; } = "LENS";

    public static string Legend { get; } = "LEGEND";

    public static string Accuse { get; } = "ACCUSE";

    public static string Bin { get; } = "DISCARD";

    public static string Resume { get; } = "RESUME";

    public static string Restart { get; } = "RESTART";

    public static string Evidence { get; } = "EVIDENCE";

    public static string SweepHint { get; } = "TAP THE SCENE TO MARK A CLUE";

    public static string BoardHint { get; } = "DRAG PIN TO PIN TO LINK EVIDENCE";

    public static string BinHint { get; } = "DRAG A PLANT ONTO DISCARD";

    public static string MenuHint { get; } = "SIX ROOMS  ·  THIRTY CLUES  ·  ONE CHAIN THAT HOLDS";

    public static string Objective { get; } = "FIND THE FIVE REAL CLUES, THEN STRING THE CHAIN";
}
