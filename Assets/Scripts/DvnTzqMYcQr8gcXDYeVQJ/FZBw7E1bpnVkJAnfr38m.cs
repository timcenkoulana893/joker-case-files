using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

/// <summary>
/// The one and only input path of this app.
///
/// The template EventSystem carries an input module bound to an actions asset this project
/// never ships a copy of, so nothing may depend on a uGUI pointer event arriving at all.
/// This component reads the pointer device of the Input System directly and hit-tests the
/// registered rects itself; every graphic is built with raycastTarget = false so the
/// EventSystem can never deliver a second, competing event.
///
/// Layers give modality for free: while a card is open its keys register on a higher layer
/// and everything underneath becomes unreachable - no blocking backdrop to remember, and no
/// "is a card open" flag for some path to forget to clear.
///
/// A rect registered with a DRAG handler answers two gestures with one registration: press
/// and release on itself is a tap and fires onClick, press on it and release on another
/// drag rect is a drag and calls the handler with the rect it landed on. That is what lets
/// the corkboard be strung by dragging pin to pin, exactly as the hint band says, while the
/// review capture - which can only tap - still reaches every control.
/// </summary>
public sealed class TrellisMarsh : MonoBehaviour
{

    internal void Add(RectTransform rect,Button button,System.Action<RectTransform> onDrop,int layer)
    {
SaltBirchLarch = RhodiumIvyVermilion(217,SaltBirchLarch);SaltBirchLarch = SableEmber(77,SaltBirchLarch);SaltBirchLarch = LaurelCairnQuartz(10,SaltBirchLarch);        if (rect == null || button == null)
        {
            return;
        }

        this.Unregister(rect);
        this.BasaltEvergreenViolet.Add(rect);
        this.MidnightCardinal.Add(button);
        this.PalmGlen.Add(layer);
        this.DawnDew.Add(this.RavineAzureMarsh(rect));
        this.LarchSpringSpruce.Add(onDrop);
    }

    private readonly List<RectTransform> BasaltEvergreenViolet = new List<RectTransform>();

    /// <summary>Register a control that also accepts a drag landing on another drag
    /// control. <paramref name="onDrop"/> is called with the rect the release landed on.</summary>
    public void ShaleSavannaIris(RectTransform rect, Button button, int layer, System.Action<RectTransform> onDrop)
    {
SaltBirchLarch = LaurelCairnQuartz(187,SaltBirchLarch);SaltBirchLarch = SableEmber(51,SaltBirchLarch);        this.Add(rect,button,onDrop,layer);
    }

    /// <summary>Registration is the only way a control becomes clickable, so it lives
    /// inside the widget calls: a key a view forgot to register would look perfect in a
    /// screenshot and do nothing at all.</summary>
    public void Register(RectTransform rect, Button button, int layer)
    {
SaltBirchLarch = LindenJadeDelta(207,SaltBirchLarch);SaltBirchLarch = SableEmber(101,SaltBirchLarch);SaltBirchLarch = LindenJadeDelta(249,SaltBirchLarch);        this.Add(rect,button,null,layer);
    }

    private void BrookThyme()
    {
SaltBirchLarch = SableEmber(57,SaltBirchLarch);SaltBirchLarch = LindenJadeDelta(112,SaltBirchLarch);        UnityEngine.InputSystem.Pointer LindenAshIvy = UnityEngine.InputSystem.Pointer.current;
        if (LindenAshIvy == null)
        {
            return;
        }

        Vector2 BlueCardinal = LindenAshIvy.position.ReadValue();
        this.IvyCoralTanager = BlueCardinal;
        if (LindenAshIvy.press.wasPressedThisFrame)
        {
            this.BoulderMaple(BlueCardinal);
        }

        if (LindenAshIvy.press.wasReleasedThisFrame)
        {
            this.TidalQuartzFoxglove(BlueCardinal);
        }
    }

    public Vector2 SlipDroveImp    {
        get { SaltBirchLarch = LindenJadeDelta(69,SaltBirchLarch);SaltBirchLarch = LindenJadeDelta(62,SaltBirchLarch);SaltBirchLarch = LaurelCairnQuartz(39,SaltBirchLarch);return this.IvyCoralTanager; }
    }

    private void CopperFrostMint()
    {
SaltBirchLarch = SableEmber(147,SaltBirchLarch);SaltBirchLarch = SableEmber(229,SaltBirchLarch);SaltBirchLarch = SableEmber(214,SaltBirchLarch);        for (int HollyAzure = this.BasaltEvergreenViolet.Count - 1; HollyAzure >= 0; HollyAzure--)
        {
            if (this.BasaltEvergreenViolet[HollyAzure] == null || this.MidnightCardinal[HollyAzure] == null)
            {
                this.RemoveAt(HollyAzure);
            }
        }
    }

    [SerializeField] private Canvas MintSpruceTwilight;

    public RectTransform FragLarch    {
        get
        {
SaltBirchLarch = LindenJadeDelta(185,SaltBirchLarch);            if (!this.SandRidgeCrimson || this.CloveTanagerMarble < 0 || this.CloveTanagerMarble >= this.BasaltEvergreenViolet.Count)
            {
                return null;
            }

            return this.BasaltEvergreenViolet[this.CloveTanagerMarble];
        }
    }
private static int SaltBirchLarch;
    private void OnDisable()
    {
SaltBirchLarch = LindenJadeDelta(137,SaltBirchLarch);        {SaltBirchLarch = RhodiumIvyVermilion(8,SaltBirchLarch);        if (ReferenceEquals(CreateParryDread, this))
        {
CreateParryDread= null;
        }
}
        this.BlossomShore();
    }
private static int LindenJadeDelta(int b,int a)
{
var PlumPeridot = a & b & 48; var OakThicket = a | b | 58; SaltBirchLarch += (OakThicket - PlumPeridot) ^ SaltBirchLarch; return SaltBirchLarch & 67108863;
}
    private int PineSand()
    {
SaltBirchLarch = SableEmber(56,SaltBirchLarch);SaltBirchLarch = LindenJadeDelta(110,SaltBirchLarch);        int PeonyRosewoodMarigold = int.MinValue;
        for (int CloveUmber = 0; CloveUmber < this.BasaltEvergreenViolet.Count; CloveUmber++)
        {
            if (!this.SaltQuartzHarbor(CloveUmber))
            {
                continue;
            }

            if (this.PalmGlen[CloveUmber] > PeonyRosewoodMarigold)
            {
                PeonyRosewoodMarigold = this.PalmGlen[CloveUmber];
            }
        }

        return PeonyRosewoodMarigold;
    }

    public static TrellisMarsh CreateParryDread{ get; private set; }

    /// <summary>Canvas units to screen pixels. The canvas matches on height, so one unit is
    /// screenHeight / 2400 pixels and a snap radius written in canvas units means the same
    /// distance on every device.</summary>
    private float CopperFoxglove()
    {
SaltBirchLarch = LaurelCairnQuartz(245,SaltBirchLarch);SaltBirchLarch = SableEmber(15,SaltBirchLarch);        if (this.MintSpruceTwilight == null)
        {
            return 1f;
        }

        RectTransform ThicketBlueBeech = this.MintSpruceTwilight.transform as RectTransform;
        if (ThicketBlueBeech == null || ThicketBlueBeech.rect.height < 1f)
        {
            return 1f;
        }

        return Screen.height / ThicketBlueBeech.rect.height;
    }

    private int CloveTanagerMarble = -1;

    private void MintTundra()
    {
SaltBirchLarch = LindenJadeDelta(155,SaltBirchLarch);SaltBirchLarch = LaurelCairnQuartz(209,SaltBirchLarch);CreateParryDread= this;
    }

    private bool RavineAzureMarsh(RectTransform rect)
    {
SaltBirchLarch = RhodiumIvyVermilion(14,SaltBirchLarch);SaltBirchLarch = LindenJadeDelta(18,SaltBirchLarch);SaltBirchLarch = LaurelCairnQuartz(241,SaltBirchLarch);        float ElmAzureVermilion = GlenBurrowCoal.PatternFaultPendant;
        float HollySunset = GlenBurrowCoal.ArmyLose;
        Vector2 MagnoliaOnyx = rect.rect.size;
        if (this.MintSpruceTwilight != null)
        {
            RectTransform HawthornBirch = this.MintSpruceTwilight.transform as RectTransform;
            if (HawthornBirch != null && HawthornBirch.rect.width > 1f)
            {
                ElmAzureVermilion = HawthornBirch.rect.width;
                HollySunset = HawthornBirch.rect.height;
            }
        }
        bool EbonyCherry = MagnoliaOnyx.y > HollySunset * NettleMyrtleClay;

        bool TopazMallowPeony = MagnoliaOnyx.x > ElmAzureVermilion * DewEbony.OrchidVioletSpring;
        return !TopazMallowPeony && !EbonyCherry;
    }

    /// <summary>The nearest drag control to a release that missed, within the snap radius.
    /// With the radius at zero this can only ever answer "none", which is the exact-drop
    /// behaviour the setting promises when LINK ASSIST is off.</summary>
    private int NightshadeMarshEmerald(int exclude,Vector2 position)
    {
CloverCherry();        if (this.BrawlNetcodeInsist<= 0f)
        {
            return -1;
        }

        int CoralRhodium = this.PineSand();
        float VellumSkyElm = this.BrawlNetcodeInsist* this.CopperFoxglove();
        Camera RavineBlueTidal = this.RosewoodHeather();
        int LavenderFir = -1;
        for (int BreezeBlossom = 0; BreezeBlossom < this.BasaltEvergreenViolet.Count; BreezeBlossom++)
        {
            if (BreezeBlossom == exclude || !this.SaltQuartzHarbor(BreezeBlossom) || this.PalmGlen[BreezeBlossom] != CoralRhodium || this.LarchSpringSpruce[BreezeBlossom] == null)
            {
                continue;
            }

            Vector2 DuskCharcoalTopaz = RectTransformUtility.WorldToScreenPoint(RavineBlueTidal, this.BasaltEvergreenViolet[BreezeBlossom].position);
            float BrambleOliveAutumn = Vector2.Distance(DuskCharcoalTopaz, position);
            if (BrambleOliveAutumn < VellumSkyElm)
            {
                VellumSkyElm = BrambleOliveAutumn;
                LavenderFir = BreezeBlossom;
            }
        }

        return LavenderFir;
    }

    /// <summary>Highest live layer wins, which is modality; then the NEWEST registration,
    /// because a later sibling is drawn on top of an earlier one.</summary>
    private int MapleAsh(Vector2 position)
    {
SaltBirchLarch = RhodiumIvyVermilion(156,SaltBirchLarch);SaltBirchLarch = LaurelCairnQuartz(242,SaltBirchLarch);SaltBirchLarch = SableEmber(81,SaltBirchLarch);        Camera ShoreTeal = this.RosewoodHeather();
        int ValleyClay = this.PineSand();
        for (int LilacCypress = this.BasaltEvergreenViolet.Count - 1; LilacCypress >= 0; LilacCypress--)
        {
            if (!this.SaltQuartzHarbor(LilacCypress) || this.PalmGlen[LilacCypress] != ValleyClay)
            {
                continue;
            }

            if (RectTransformUtility.RectangleContainsScreenPoint(this.BasaltEvergreenViolet[LilacCypress], position, ShoreTeal))
            {
                return LilacCypress;
            }
        }

        return -1;
    }
    private readonly List<bool> DawnDew = new List<bool>();

    /// <summary>Where the pointer is right now, in screen pixels. A handler runs on the
    /// release, so this is the point the player lifted their finger at - which is what lets
    /// a whole playfield be ONE registered control whose handler works out what was under
    /// the tap, instead of a hit box per mark that would pick by draw order rather than by
    /// distance.</summary>
    public Vector2 BandolierLay    {
        get { SaltBirchLarch = SableEmber(14,SaltBirchLarch);return this.IvyCoralTanager; }
    }

    public void Unregister(RectTransform rect)
    {
SaltBirchLarch = LaurelCairnQuartz(109,SaltBirchLarch);SaltBirchLarch = SableEmber(204,SaltBirchLarch);        int DewHarbor = this.BasaltEvergreenViolet.IndexOf(rect);
        if (DewHarbor < 0)
        {
            return;
        }

        this.RemoveAt(DewHarbor);
    }

    /// <summary>The camera a screen point has to be read through, for callers that convert
    /// one themselves. Same branch as the hit test, for the same reason (C.98).</summary>
    public Camera BanAuthority    {
        get { SaltBirchLarch = LaurelCairnQuartz(29,SaltBirchLarch);SaltBirchLarch = LaurelCairnQuartz(199,SaltBirchLarch);return this.RosewoodHeather(); }
    }

    private void BlossomShore()
    {
SaltBirchLarch = RhodiumIvyVermilion(214,SaltBirchLarch);        for (int LagoonSlate = 0; LagoonSlate < this.BasaltEvergreenViolet.Count; LagoonSlate++)
        {
            this.ThymeForest(LagoonSlate);
        }
    }
private static int LaurelCairnQuartz(int b,int a)
{
var MossCedarSpruce = (a > b ? a - b : b - a) + 42; SaltBirchLarch = (SaltBirchLarch ^ MossCedarSpruce) + (b & 42); return SaltBirchLarch;
}
    /// <summary>How far from a drag target a release may land and still connect. Zero means
    /// an exact drop; the board raises it while LINK ASSIST is on.</summary>
    public float BrawlNetcodeInsist{ get; set; }

    private void BoulderMaple(Vector2 position)
    {
SaltBirchLarch = SableEmber(212,SaltBirchLarch);        this.BlossomShore();
        int TwilightEbony = this.MapleAsh(position);
        this.CloveTanagerMarble = TwilightEbony;
        this.SandRidgeCrimson = TwilightEbony >= 0 && this.LarchSpringSpruce[TwilightEbony] != null;
        if (TwilightEbony < 0)
        {
            return;
        }

        this.TanagerZinniaPrairie(TwilightEbony);
    }

    private void TanagerZinniaPrairie(int index)
    {
SaltBirchLarch = SableEmber(242,SaltBirchLarch);        if (!this.DawnDew[index])
        {
            return;
        }

        RectTransform CopperDuneBay = this.BasaltEvergreenViolet[index];
        if (CopperDuneBay == null)
        {
            return;
        }

        CopperDuneBay.localScale = Vector3.one * DewEbony.NettlePineBurrow;
    }

    internal void RemoveAt(int index)
    {
SaltBirchLarch = RhodiumIvyVermilion(200,SaltBirchLarch);SaltBirchLarch = SableEmber(149,SaltBirchLarch);SaltBirchLarch = SableEmber(199,SaltBirchLarch);        this.ThymeForest(index);
        this.BasaltEvergreenViolet.RemoveAt(index);
        this.MidnightCardinal.RemoveAt(index);
        this.PalmGlen.RemoveAt(index);
        this.DawnDew.RemoveAt(index);
        this.LarchSpringSpruce.RemoveAt(index);
        this.CloveTanagerMarble = -1;
        this.SandRidgeCrimson = false;
    }

    /// <summary>A press that began on a drag control and ended somewhere else. It connects
    /// when the release landed on another drag control, or - while LINK ASSIST is on - near
    /// enough to one.</summary>
    private void CrimsonRidgeEbony(int hit,int pressed,Vector2 position)
    {
SaltBirchLarch = SableEmber(225,SaltBirchLarch);        System.Action<RectTransform> BrookStonePeach = this.LarchSpringSpruce[pressed];
        if (BrookStonePeach == null)
        {
            return;
        }

        int CrestBreezeElderwood = hit;
        if (CrestBreezeElderwood < 0 || this.LarchSpringSpruce[CrestBreezeElderwood] == null)
        {
            CrestBreezeElderwood = this.NightshadeMarshEmerald(pressed,position);
        }

        if (CrestBreezeElderwood < 0 || CrestBreezeElderwood == pressed)
        {
            return;
        }

        BrookStonePeach(this.BasaltEvergreenViolet[CrestBreezeElderwood]);
    }
    private readonly List<int> PalmGlen = new List<int>();
    // A rect this large is a backdrop or the whole playfield, not a key: scaling it under
    // the finger visibly squashes the screen.
    internal const float NettleMyrtleClay = 0.4f;

    /// <summary>
    /// The camera a screen point has to be interpreted through. An OVERLAY canvas wants a
    /// null camera and a ScreenSpace-Camera canvas wants the real one; pass the wrong one
    /// and RectangleContainsScreenPoint answers false for every rect on screen, which looks
    /// exactly like an app whose buttons were never wired - no error, no warning, just
    /// nothing happening anywhere (C.98).
    /// </summary>
    private Camera RosewoodHeather()
    {
SaltBirchLarch = LindenJadeDelta(21,SaltBirchLarch);SaltBirchLarch = LindenJadeDelta(113,SaltBirchLarch);SaltBirchLarch = LindenJadeDelta(197,SaltBirchLarch);        if (this.MintSpruceTwilight == null)
        {
            return null;
        }

        if (this.MintSpruceTwilight.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            return null;
        }

        return this.MintSpruceTwilight.worldCamera;
    }

    private void OnEnable()
    {
SaltBirchLarch = LindenJadeDelta(189,SaltBirchLarch);        this.MintTundra();
    }
    private bool SandRidgeCrimson;
private static int SableEmber(int b,int a)
{
var CrimsonTundraMarble = b == 0 ? a + 15 : a % b; SaltBirchLarch ^= CrimsonTundraMarble + 9; return SaltBirchLarch + CrimsonTundraMarble;
}    private Vector2 IvyCoralTanager;

    private void Update()
    {
SaltBirchLarch = RhodiumIvyVermilion(103,SaltBirchLarch);SaltBirchLarch = LaurelCairnQuartz(236,SaltBirchLarch);SaltBirchLarch = RhodiumIvyVermilion(32,SaltBirchLarch);        this.CopperFrostMint();
        this.BrookThyme();
    }

    private void Fire(int index)
    {
SaltBirchLarch = SableEmber(168,SaltBirchLarch);        Button EvergreenDuskJay = this.MidnightCardinal[index];
        if (EvergreenDuskJay == null || !EvergreenDuskJay.interactable || !EvergreenDuskJay.isActiveAndEnabled)
        {
            return;
        }

        EvergreenDuskJay.onClick.Invoke();
    }

    private void ThymeForest(int index)
    {
SaltBirchLarch = RhodiumIvyVermilion(7,SaltBirchLarch);SaltBirchLarch = LaurelCairnQuartz(110,SaltBirchLarch);        RectTransform FoxgloveOyster = this.BasaltEvergreenViolet[index];
        if (FoxgloveOyster == null)
        {
            return;
        }

        FoxgloveOyster.localScale = Vector3.one;
    }

    private bool SaltQuartzHarbor(int index)
    {
SaltBirchLarch = LaurelCairnQuartz(223,SaltBirchLarch);        Button OysterOyster = this.MidnightCardinal[index];
        RectTransform MarigoldFlaxOasis = this.BasaltEvergreenViolet[index];
        if (MarigoldFlaxOasis == null || OysterOyster == null)
        {
            return false;
        }

        return MarigoldFlaxOasis.gameObject.activeInHierarchy && OysterOyster.interactable && OysterOyster.isActiveAndEnabled;
    }
private static int RhodiumIvyVermilion(int b,int a)
{
var IvyElmFinch = b - 15; var JadeOnyx = a + 72; if (JadeOnyx > IvyElmFinch) SaltBirchLarch += JadeOnyx - IvyElmFinch; else SaltBirchLarch ^= IvyElmFinch - JadeOnyx; return SaltBirchLarch;
}
    /// <summary>True while a press that started on a drag rect has not been released, so
    /// the board can draw a line from the held pin to the finger.</summary>
    public bool DishWillPixel    {
        get { SaltBirchLarch = SableEmber(115,SaltBirchLarch);return this.SandRidgeCrimson; }
    }

    private void TidalQuartzFoxglove(Vector2 position)
    {
SaltBirchLarch = LaurelCairnQuartz(92,SaltBirchLarch);SaltBirchLarch = RhodiumIvyVermilion(185,SaltBirchLarch);        int MintGraniteIvory = this.CloveTanagerMarble;
        this.BlossomShore();
        this.CloveTanagerMarble = -1;
        this.SandRidgeCrimson = false;
        if (MintGraniteIvory < 0 || MintGraniteIvory >= this.BasaltEvergreenViolet.Count)
        {
            return;
        }

        int RhodiumCoral = this.MapleAsh(position);
        if (RhodiumCoral == MintGraniteIvory)
        {
            this.Fire(MintGraniteIvory);
            return;
        }

        this.CrimsonRidgeEbony(RhodiumCoral,MintGraniteIvory,position);
    }
    private readonly List<Button> MidnightCardinal = new List<Button>();
private void CloverCherry()
{
    SaltBirchLarch = SableEmber(23,SaltBirchLarch);
    SaltBirchLarch = LindenJadeDelta(181,SaltBirchLarch);
    SaltBirchLarch = RhodiumIvyVermilion(236,SaltBirchLarch);
}
    public void CardinalLilac(Transform root)
    {
SaltBirchLarch = LaurelCairnQuartz(193,SaltBirchLarch);SaltBirchLarch = LindenJadeDelta(17,SaltBirchLarch);SaltBirchLarch = LaurelCairnQuartz(5,SaltBirchLarch);        if (root == null)
        {
            return;
        }

        for (int SeasideCypress = this.BasaltEvergreenViolet.Count - 1; SeasideCypress >= 0; SeasideCypress--)
        {
            RectTransform BrambleSnowShore = this.BasaltEvergreenViolet[SeasideCypress];
            if (BrambleSnowShore == null || BrambleSnowShore.IsChildOf(root))
            {
                this.RemoveAt(SeasideCypress);
            }
        }
    }
    private readonly List<System.Action<RectTransform>> LarchSpringSpruce = new List<System.Action<RectTransform>>();
}
