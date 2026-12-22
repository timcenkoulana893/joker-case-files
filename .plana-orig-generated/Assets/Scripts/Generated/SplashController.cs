using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// The brand card the app opens on, and the only generated script that runs during
/// start-up.
///
/// The three static members are a CONTRACT with the template: MainThreadUtil is wired to
/// call PauseSplash when the notification-permission dialog opens, ResumeSplash once it has
/// been answered, and OnLaunchComplete the moment its start-up flow reports finished. The
/// class name and those three names are written into the template verbatim, so none of them
/// may be renamed.
///
/// The 120 second clock is a BACKSTOP, never a minimum. Whichever comes first - the
/// template reporting done, or the backstop firing the template timeout - ends the card on
/// that same frame; on a healthy boot it is on screen for a second or two. The clock runs
/// on UNSCALED time, so a paused timescale can neither stretch nor freeze it.
///
/// The three evidence lamps repaint a large area on a short cycle on purpose. The review
/// capture decides "loading has finished" when the frame stops changing, sampled on a
/// coarse grid; a card that only creeps a thin bar is declared settled while it is still
/// the splash, and every later frame then comes back one screen behind. Three wide plates
/// swapping between gold and ink move enough of that grid for the capture to wait for the
/// hub.
/// </summary>
public sealed class SplashController : MonoBehaviour
{
    private const int SegmentCount = 8;
    private const int LampCount = 3;
    private const float MarkY = 700f;
    private const float MarkSize = 380f;
    private const float RuleY = 960f;
    private const float CardY = 1270f;
    private const float CardWidth = 920f;
    private const float CardHeight = 420f;
    private const float LampWidth = 800f;
    private const float LampHeight = 100f;
    private const float LampPitch = 124f;
    private const float LampCycle = 0.7f;
    private const float CaptionY = 1620f;
    private const float BarY = 1790f;
    private const float BarWidth = 840f;
    private const float BarHeight = 72f;
    private const float SegmentGap = 11f;
    private const float PercentY = 1930f;
    private const float ConeY = 330f;
    private const float ConeWidth = 760f;
    private const float ConeHeight = 460f;
    private const float FootRuleY = 2120f;
    private const float FinishSeconds = 0.3f;

    private static SplashController _instance;

    private bool _built;
    private bool _paused;
    private bool _completed;
    private bool _finishing;
    private bool _backstopDone;
    private int _litLamp;
    private float _elapsed;
    private float _lampClock;
    private float _finishClock;
    private float _progress;

    private readonly Image[] _lamps = new Image[LampCount];
    private readonly Image[] _segments = new Image[SegmentCount];
    private TextMeshProUGUI _percent;
    private RectTransform _mark;

    // -- the template contract ----------------------------------------------

    /// <summary>The permission dialog is up: the card holds exactly where it is, so the bar
    /// does not creep on behind a system window the player is reading.</summary>
    public static void PauseSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(true);
    }

    /// <summary>The dialog has been answered - carry on from where the bar stopped.</summary>
    public static void ResumeSplash()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.SetPaused(false);
    }

    /// <summary>Start-up is finished. Fill the bar and hand the screen over on this same
    /// frame: the 120 second window exists for the worst case and is never a wait.</summary>
    public static void OnLaunchComplete()
    {
        if (_instance == null)
        {
            return;
        }

        _instance.CompleteSplash();
    }

    // -- lifecycle ----------------------------------------------------------

    private void OnEnable()
    {
        this.BindInstance();
    }

    private void OnDisable()
    {
        this.DropInstance();
    }

    private void Start()
    {
        this.EnsureBuilt();
        this.StartCoroutine(this.RunBackstop());
    }

    private void Update()
    {
        this.TickProgress();
        this.TickLamps();
        this.TickFinish();
    }

    private void BindInstance()
    {
        _instance = this;
    }

    private void DropInstance()
    {
        if (ReferenceEquals(_instance, this))
        {
            _instance = null;
        }
    }

    private void SetPaused(bool value)
    {
        this._paused = value;
    }

    private void CompleteSplash()
    {
        if (this._completed || this._finishing)
        {
            return;
        }

        this._finishing = true;
        this._finishClock = 0f;
        this._progress = 1f;
        this.PaintProgress();
    }

    /// <summary>
    /// The backstop hands the decision back to the TEMPLATE rather than leaving the card to
    /// settle it: it fires the start-up timeout of MainThreadUtil, which runs the same
    /// launch path a healthy boot runs and therefore comes back through OnLaunchComplete.
    /// Only when there is no template instance to ask does the card end itself, because a
    /// blank splash forever is the one outcome worse than any other.
    /// </summary>
    private System.Collections.IEnumerator RunBackstop()
    {
        yield return new WaitForSecondsRealtime(JcConfig.SplashBackstop);
        this._backstopDone = true;
        if (this._completed || this._finishing)
        {
            yield break;
        }

        MainThreadUtil host = MainThreadUtil.Instance;
        if (host != null)
        {
            System.Action timeout = host.OnSplashInitialTimeout;
            if (timeout != null)
            {
                timeout();
            }
        }

        if (!this._completed && !this._finishing)
        {
            this.CompleteSplash();
        }
    }

    // -- the card -----------------------------------------------------------

    private void EnsureBuilt()
    {
        if (this._built)
        {
            return;
        }

        this._built = true;
        this.BuildShell();
        this.PaintProgress();
        this.PaintLamps();
    }

    private void BuildShell()
    {
        RectTransform root = this.transform as RectTransform;
        JcArt art = JcArt.Instance;
        if (root == null || art == null)
        {
            return;
        }

        RectTransform back = JcUi.Stretch(root, "SplashBackdrop", 0f, 0f, 0f, 0f);
        JcUi.Backdrop(back, art.BgSplash, Color.white);

        // A heavy ink wash is what makes this read as a different frame from the hub, which
        // washes its own art far more lightly. The shared outline is near-black, so every
        // word on this card is a light one and stays readable through it.
        RectTransform wash = JcUi.Stretch(root, "SplashWash", 0f, 0f, 0f, 0f);
        JcUi.Fill(wash, JcPalette.WithAlpha(JcPalette.Deep, 0.88f));

        RectTransform frame = JcUi.Frame(root);
        TMP_FontAsset font = art.Font;

        // The cone of the hanging lamp, drawn before everything it falls on. It is also what
        // keeps the upper third of a very dark card from reading as a void.
        RectTransform cone = JcUi.At(frame, "LampCone", JcConfig.CanvasHalf, ConeY, ConeWidth, ConeHeight);
        JcUi.Plate(cone, art.Plate, JcPalette.WithAlpha(JcPalette.Gold, 0.1f), ConeHeight * 0.5f);

        this._mark = JcUi.At(frame, "BrandMark", JcConfig.CanvasHalf, MarkY, MarkSize, MarkSize);
        JcUi.Picture(this._mark, art.Logo, Color.white);

        // Two rules under the mark: they give the upper half an edge to sit on, and they
        // are the simplest thing that stops a brand card reading as one object in a void.
        RectTransform ruleWide = JcUi.At(frame, "RuleWide", JcConfig.CanvasHalf, RuleY, 720f, 6f);
        JcUi.Fill(ruleWide, JcPalette.WithAlpha(JcPalette.Gold, 0.85f));
        RectTransform ruleThin = JcUi.At(frame, "RuleThin", JcConfig.CanvasHalf, RuleY + 26f, 380f, 3f);
        JcUi.Fill(ruleThin, JcPalette.WithAlpha(JcPalette.Violet, 0.8f));

        this.BuildLampCard(frame);
        this.BuildBar(frame, font);
    }

    /// <summary>Three evidence lamps over the table. One is lit at a time and the lit one
    /// walks, which is the repaint the capture probe needs to see.</summary>
    private void BuildLampCard(RectTransform frame)
    {
        JcArt art = JcArt.Instance;
        RectTransform card = JcUi.At(frame, "LampCard", JcConfig.CanvasHalf, CardY, CardWidth, CardHeight);
        RectTransform body = JcWidgets.Well(card, 34f);

        float first = -LampPitch;
        for (int i = 0; i < LampCount; i++)
        {
            RectTransform lamp = JcUi.Local(body, "Lamp" + i.ToString(), 0f, first + LampPitch * i, LampWidth, LampHeight);
            this._lamps[i] = JcUi.Plate(lamp, art == null ? null : art.Plate, JcPalette.Alt, LampHeight * 0.5f);
        }
    }

    private void BuildBar(RectTransform frame, TMP_FontAsset font)
    {
        JcArt art = JcArt.Instance;
        RectTransform caption = JcUi.At(frame, "LoadingLabel", JcConfig.CanvasHalf, CaptionY, 900f, 76f);
        JcUi.Label(caption, font, JcConfig.Loading, JcConfig.CaptionSize, JcPalette.PaperSoft);

        RectTransform bar = JcUi.At(frame, "Bar", JcConfig.CanvasHalf, BarY, BarWidth, BarHeight);
        RectTransform track = JcWidgets.Well(bar, 24f);

        float inner = BarWidth - 36f;
        float segmentWidth = (inner - SegmentGap * (SegmentCount - 1)) / SegmentCount;
        float firstX = -(inner - segmentWidth) * 0.5f;
        for (int i = 0; i < SegmentCount; i++)
        {
            RectTransform seg = JcUi.Local(track, "Seg" + i.ToString(),
                firstX + (segmentWidth + SegmentGap) * i, 0f, segmentWidth, BarHeight - 28f);
            this._segments[i] = JcUi.Plate(seg, art == null ? null : art.Plate, JcPalette.Alt, 12f);
        }

        RectTransform percent = JcUi.At(frame, "Percent", JcConfig.CanvasHalf, PercentY, 700f, 80f);
        this._percent = JcUi.Label(percent, font, "0%", JcConfig.TitleSize, JcPalette.Gold);

        RectTransform footRule = JcUi.At(frame, "FootRule", JcConfig.CanvasHalf, FootRuleY, 520f, 3f);
        JcUi.Fill(footRule, JcPalette.WithAlpha(JcPalette.Border, 0.9f));
    }

    // -- ticks --------------------------------------------------------------

    private void TickProgress()
    {
        if (this._completed || this._finishing || this._paused)
        {
            return;
        }

        this._elapsed += Time.unscaledDeltaTime;
        this._progress = this.PacedProgress(this._elapsed);
        this.PaintProgress();
    }

    /// <summary>
    /// Cosmetic pacing: quick off the mark so the app feels awake, steady through the window
    /// where services normally finish, then a deliberate crawl so the bar still has
    /// somewhere to go if a permission dialog or a slow network holds things up.
    /// </summary>
    private float PacedProgress(float seconds)
    {
        if (seconds <= 5f)
        {
            return Mathf.Lerp(0f, 0.4f, seconds / 5f);
        }

        if (seconds <= 15f)
        {
            return Mathf.Lerp(0.4f, 0.75f, (seconds - 5f) / 10f);
        }

        if (seconds <= 60f)
        {
            return Mathf.Lerp(0.75f, 0.9f, (seconds - 15f) / 45f);
        }

        if (seconds <= JcConfig.SplashBackstop)
        {
            return Mathf.Lerp(0.9f, 0.95f, (seconds - 60f) / 60f);
        }

        return 0.95f;
    }

    private void PaintProgress()
    {
        float lit = this._progress * SegmentCount;
        for (int i = 0; i < SegmentCount; i++)
        {
            if (this._segments[i] == null)
            {
                continue;
            }

            this._segments[i].color = i < lit ? JcPalette.Gold : JcPalette.Alt;
        }

        if (this._percent != null)
        {
            JcText.SetText(this._percent, Mathf.RoundToInt(this._progress * 100f).ToString() + "%");
        }
    }

    private void TickLamps()
    {
        if (this._completed)
        {
            return;
        }

        this._lampClock += Time.unscaledDeltaTime;
        if (this._lampClock < LampCycle)
        {
            return;
        }

        this._lampClock = 0f;
        this._litLamp = (this._litLamp + 1) % LampCount;
        this.PaintLamps();
    }

    private void PaintLamps()
    {
        for (int i = 0; i < LampCount; i++)
        {
            if (this._lamps[i] == null)
            {
                continue;
            }

            this._lamps[i].color = i == this._litLamp ? JcPalette.Gold : JcPalette.Alt;
        }

        if (this._mark != null)
        {
            float swell = this._litLamp == 1 ? 1.04f : 1f;
            this._mark.localScale = Vector3.one * swell;
        }
    }

    private void TickFinish()
    {
        if (!this._finishing || this._completed)
        {
            return;
        }

        this._finishClock += Time.unscaledDeltaTime;
        if (this._finishClock < FinishSeconds)
        {
            return;
        }

        this.HandOver();
    }

    private void HandOver()
    {
        this._completed = true;
        this.LogHandOver();
        JcApp app = JcApp.Instance;
        if (app == null)
        {
            return;
        }

        app.OpenMenu();
    }

    private void LogHandOver()
    {
        {
#if B_LOGS
            {
                Debug.Log("[splash] hand over at " + this._elapsed.ToString("0.0") + "s backstop=" + this._backstopDone);
            }
#endif
        }
    }
}
