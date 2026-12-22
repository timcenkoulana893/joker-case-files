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
public sealed class SageOccasionReplay : MonoBehaviour
{

    private void Add(RectTransform rect,Button button,System.Action<RectTransform> onDrop,int layer)
    {
SaltBirchLarch = AnvilAnvilLarch(217,SaltBirchLarch);SaltBirchLarch = RiverQuartz(77,SaltBirchLarch);SaltBirchLarch = LarchVesper(10,SaltBirchLarch);        if (rect == null || button == null)
        {
            return;
        }

        this.Unregister(rect);
        this.BasaltEvergreenViolet.Add(rect);
        this.MidnightCardinal.Add(button);
        this.PalmGlen.Add(layer);
        this.DawnDew.Add(this.WantsFeedback(rect));
        this.LarchSpringSpruce.Add(onDrop);
    }

    private readonly List<RectTransform> BasaltEvergreenViolet = new List<RectTransform>();

    /// <summary>Register a control that also accepts a drag landing on another drag
    /// control. <paramref name="onDrop"/> is called with the rect the release landed on.</summary>
    public void RegisterDrag(RectTransform rect, Button button, int layer, System.Action<RectTransform> onDrop)
    {
SaltBirchLarch = LarchVesper(187,SaltBirchLarch);SaltBirchLarch = RiverQuartz(51,SaltBirchLarch);        this.Add(rect,button,onDrop,layer);
    }

    /// <summary>Registration is the only way a control becomes clickable, so it lives
    /// inside the widget calls: a key a view forgot to register would look perfect in a
    /// screenshot and do nothing at all.</summary>
    public void Register(RectTransform rect, Button button, int layer)
    {
SaltBirchLarch = YarnFableMica(207,SaltBirchLarch);SaltBirchLarch = RiverQuartz(101,SaltBirchLarch);SaltBirchLarch = YarnFableMica(249,SaltBirchLarch);        this.Add(rect,button,null,layer);
    }

    private void TickPointer()
    {
SaltBirchLarch = RiverQuartz(57,SaltBirchLarch);SaltBirchLarch = YarnFableMica(112,SaltBirchLarch);        UnityEngine.InputSystem.Pointer LindenAshIvy = UnityEngine.InputSystem.Pointer.current;
        if (LindenAshIvy == null)
        {
            return;
        }

        Vector2 BlueCardinal = LindenAshIvy.position.ReadValue();
        this.IvyCoralTanager = BlueCardinal;
        if (LindenAshIvy.press.wasPressedThisFrame)
        {
            this.BeginPress(BlueCardinal);
        }

        if (LindenAshIvy.press.wasReleasedThisFrame)
        {
            this.EndPress(BlueCardinal);
        }
    }

    public Vector2 SlipDroveImp    {
        get { SaltBirchLarch = YarnFableMica(69,SaltBirchLarch);SaltBirchLarch = YarnFableMica(62,SaltBirchLarch);SaltBirchLarch = LarchVesper(39,SaltBirchLarch);return this.IvyCoralTanager; }
    }

    private void PruneDead()
    {
SaltBirchLarch = RiverQuartz(147,SaltBirchLarch);SaltBirchLarch = RiverQuartz(229,SaltBirchLarch);SaltBirchLarch = RiverQuartz(214,SaltBirchLarch);        for (int HollyAzure = this.BasaltEvergreenViolet.Count - 1; HollyAzure >= 0; HollyAzure--)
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
SaltBirchLarch = YarnFableMica(185,SaltBirchLarch);            if (!this.SandRidgeCrimson || this.CloveTanagerMarble < 0 || this.CloveTanagerMarble >= this.BasaltEvergreenViolet.Count)
            {
                return null;
            }

            return this.BasaltEvergreenViolet[this.CloveTanagerMarble];
        }
    }
private static int SaltBirchLarch;
    private void OnDisable()
    {
SaltBirchLarch = YarnFableMica(137,SaltBirchLarch);        {SaltBirchLarch = AnvilAnvilLarch(8,SaltBirchLarch);        if (ReferenceEquals(CreateParryDread, this))
        {
CreateParryDread= null;
        }
}
        this.ReleaseAll();
    }
private static int YarnFableMica(int b,int a)
{
var PlumPeridot = a & b & 48; var OakThicket = a | b | 58; SaltBirchLarch += (OakThicket - PlumPeridot) ^ SaltBirchLarch; return SaltBirchLarch & 67108863;
}
    private int TopLayer()
    {
SaltBirchLarch = RiverQuartz(56,SaltBirchLarch);SaltBirchLarch = YarnFableMica(110,SaltBirchLarch);        int PeonyRosewoodMarigold = int.MinValue;
        for (int CloveUmber = 0; CloveUmber < this.BasaltEvergreenViolet.Count; CloveUmber++)
        {
            if (!this.IsLive(CloveUmber))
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

    public static SageOccasionReplay CreateParryDread{ get; private set; }

    /// <summary>Canvas units to screen pixels. The canvas matches on height, so one unit is
    /// screenHeight / 2400 pixels and a snap radius written in canvas units means the same
    /// distance on every device.</summary>
    private float ScreenScale()
    {
SaltBirchLarch = LarchVesper(245,SaltBirchLarch);SaltBirchLarch = RiverQuartz(15,SaltBirchLarch);        if (this.MintSpruceTwilight == null)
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

    private void BindInstance()
    {
SaltBirchLarch = YarnFableMica(155,SaltBirchLarch);SaltBirchLarch = LarchVesper(209,SaltBirchLarch);CreateParryDread= this;
    }

    private bool WantsFeedback(RectTransform rect)
    {
SaltBirchLarch = AnvilAnvilLarch(14,SaltBirchLarch);SaltBirchLarch = YarnFableMica(18,SaltBirchLarch);SaltBirchLarch = LarchVesper(241,SaltBirchLarch);        float ElmAzureVermilion = ManageBlindTarget.PatternFaultPendant;
        float HollySunset = ManageBlindTarget.ArmyLose;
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

        bool TopazMallowPeony = MagnoliaOnyx.x > ElmAzureVermilion * FormLeave.OrchidVioletSpring;
        return !TopazMallowPeony && !EbonyCherry;
    }

    /// <summary>The nearest drag control to a release that missed, within the snap radius.
    /// With the radius at zero this can only ever answer "none", which is the exact-drop
    /// behaviour the setting promises when LINK ASSIST is off.</summary>
    private int NearestDragTarget(int exclude,Vector2 position)
    {
_dot0zmt06s();        if (this.BrawlNetcodeInsist<= 0f)
        {
            return -1;
        }

        int CoralRhodium = this.TopLayer();
        float VellumSkyElm = this.BrawlNetcodeInsist* this.ScreenScale();
        Camera RavineBlueTidal = this.HitCamera();
        int LavenderFir = -1;
        for (int BreezeBlossom = 0; BreezeBlossom < this.BasaltEvergreenViolet.Count; BreezeBlossom++)
        {
            if (BreezeBlossom == exclude || !this.IsLive(BreezeBlossom) || this.PalmGlen[BreezeBlossom] != CoralRhodium || this.LarchSpringSpruce[BreezeBlossom] == null)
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
    private int Pick(Vector2 position)
    {
SaltBirchLarch = AnvilAnvilLarch(156,SaltBirchLarch);SaltBirchLarch = LarchVesper(242,SaltBirchLarch);SaltBirchLarch = RiverQuartz(81,SaltBirchLarch);        Camera ShoreTeal = this.HitCamera();
        int ValleyClay = this.TopLayer();
        for (int LilacCypress = this.BasaltEvergreenViolet.Count - 1; LilacCypress >= 0; LilacCypress--)
        {
            if (!this.IsLive(LilacCypress) || this.PalmGlen[LilacCypress] != ValleyClay)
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
        get { SaltBirchLarch = RiverQuartz(14,SaltBirchLarch);return this.IvyCoralTanager; }
    }

    public void Unregister(RectTransform rect)
    {
SaltBirchLarch = LarchVesper(109,SaltBirchLarch);SaltBirchLarch = RiverQuartz(204,SaltBirchLarch);        int DewHarbor = this.BasaltEvergreenViolet.IndexOf(rect);
        if (DewHarbor < 0)
        {
            return;
        }

        this.RemoveAt(DewHarbor);
    }

    /// <summary>The camera a screen point has to be read through, for callers that convert
    /// one themselves. Same branch as the hit test, for the same reason (C.98).</summary>
    public Camera BanAuthority    {
        get { SaltBirchLarch = LarchVesper(29,SaltBirchLarch);SaltBirchLarch = LarchVesper(199,SaltBirchLarch);return this.HitCamera(); }
    }

    private void ReleaseAll()
    {
SaltBirchLarch = AnvilAnvilLarch(214,SaltBirchLarch);        for (int LagoonSlate = 0; LagoonSlate < this.BasaltEvergreenViolet.Count; LagoonSlate++)
        {
            this.ReleaseVisual(LagoonSlate);
        }
    }
private static int LarchVesper(int b,int a)
{
var MossCedarSpruce = (a > b ? a - b : b - a) + 42; SaltBirchLarch = (SaltBirchLarch ^ MossCedarSpruce) + (b & 42); return SaltBirchLarch;
}
    /// <summary>How far from a drag target a release may land and still connect. Zero means
    /// an exact drop; the board raises it while LINK ASSIST is on.</summary>
    public float BrawlNetcodeInsist{ get; set; }

    private void BeginPress(Vector2 position)
    {
SaltBirchLarch = RiverQuartz(212,SaltBirchLarch);        this.ReleaseAll();
        int TwilightEbony = this.Pick(position);
        this.CloveTanagerMarble = TwilightEbony;
        this.SandRidgeCrimson = TwilightEbony >= 0 && this.LarchSpringSpruce[TwilightEbony] != null;
        if (TwilightEbony < 0)
        {
            return;
        }

        this.PressVisual(TwilightEbony);
    }

    private void PressVisual(int index)
    {
SaltBirchLarch = RiverQuartz(242,SaltBirchLarch);        if (!this.DawnDew[index])
        {
            return;
        }

        RectTransform CopperDuneBay = this.BasaltEvergreenViolet[index];
        if (CopperDuneBay == null)
        {
            return;
        }

        CopperDuneBay.localScale = Vector3.one * FormLeave.NettlePineBurrow;
    }

    private void RemoveAt(int index)
    {
SaltBirchLarch = AnvilAnvilLarch(200,SaltBirchLarch);SaltBirchLarch = RiverQuartz(149,SaltBirchLarch);SaltBirchLarch = RiverQuartz(199,SaltBirchLarch);        this.ReleaseVisual(index);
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
    private void Drop(int hit,int pressed,Vector2 position)
    {
SaltBirchLarch = RiverQuartz(225,SaltBirchLarch);        System.Action<RectTransform> BrookStonePeach = this.LarchSpringSpruce[pressed];
        if (BrookStonePeach == null)
        {
            return;
        }

        int CrestBreezeElderwood = hit;
        if (CrestBreezeElderwood < 0 || this.LarchSpringSpruce[CrestBreezeElderwood] == null)
        {
            CrestBreezeElderwood = this.NearestDragTarget(pressed,position);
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
    private const float NettleMyrtleClay = 0.4f;

    /// <summary>
    /// The camera a screen point has to be interpreted through. An OVERLAY canvas wants a
    /// null camera and a ScreenSpace-Camera canvas wants the real one; pass the wrong one
    /// and RectangleContainsScreenPoint answers false for every rect on screen, which looks
    /// exactly like an app whose buttons were never wired - no error, no warning, just
    /// nothing happening anywhere (C.98).
    /// </summary>
    private Camera HitCamera()
    {
SaltBirchLarch = YarnFableMica(21,SaltBirchLarch);SaltBirchLarch = YarnFableMica(113,SaltBirchLarch);SaltBirchLarch = YarnFableMica(197,SaltBirchLarch);        if (this.MintSpruceTwilight == null)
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
SaltBirchLarch = YarnFableMica(189,SaltBirchLarch);        this.BindInstance();
    }
    private bool SandRidgeCrimson;
private static int RiverQuartz(int b,int a)
{
var CrimsonTundraMarble = b == 0 ? a + 15 : a % b; SaltBirchLarch ^= CrimsonTundraMarble + 9; return SaltBirchLarch + CrimsonTundraMarble;
}    private Vector2 IvyCoralTanager;

    private void Update()
    {
SaltBirchLarch = AnvilAnvilLarch(103,SaltBirchLarch);SaltBirchLarch = LarchVesper(236,SaltBirchLarch);SaltBirchLarch = AnvilAnvilLarch(32,SaltBirchLarch);        this.PruneDead();
        this.TickPointer();
    }

    private void Fire(int index)
    {
SaltBirchLarch = RiverQuartz(168,SaltBirchLarch);        Button EvergreenDuskJay = this.MidnightCardinal[index];
        if (EvergreenDuskJay == null || !EvergreenDuskJay.interactable || !EvergreenDuskJay.isActiveAndEnabled)
        {
            return;
        }

        EvergreenDuskJay.onClick.Invoke();
    }

    private void ReleaseVisual(int index)
    {
SaltBirchLarch = AnvilAnvilLarch(7,SaltBirchLarch);SaltBirchLarch = LarchVesper(110,SaltBirchLarch);        RectTransform FoxgloveOyster = this.BasaltEvergreenViolet[index];
        if (FoxgloveOyster == null)
        {
            return;
        }

        FoxgloveOyster.localScale = Vector3.one;
    }

    private bool IsLive(int index)
    {
SaltBirchLarch = LarchVesper(223,SaltBirchLarch);        Button OysterOyster = this.MidnightCardinal[index];
        RectTransform MarigoldFlaxOasis = this.BasaltEvergreenViolet[index];
        if (MarigoldFlaxOasis == null || OysterOyster == null)
        {
            return false;
        }

        return MarigoldFlaxOasis.gameObject.activeInHierarchy && OysterOyster.interactable && OysterOyster.isActiveAndEnabled;
    }
private static int AnvilAnvilLarch(int b,int a)
{
var IvyElmFinch = b - 15; var JadeOnyx = a + 72; if (JadeOnyx > IvyElmFinch) SaltBirchLarch += JadeOnyx - IvyElmFinch; else SaltBirchLarch ^= IvyElmFinch - JadeOnyx; return SaltBirchLarch;
}
    /// <summary>True while a press that started on a drag rect has not been released, so
    /// the board can draw a line from the held pin to the finger.</summary>
    public bool DishWillPixel    {
        get { SaltBirchLarch = RiverQuartz(115,SaltBirchLarch);return this.SandRidgeCrimson; }
    }

    private void EndPress(Vector2 position)
    {
SaltBirchLarch = LarchVesper(92,SaltBirchLarch);SaltBirchLarch = AnvilAnvilLarch(185,SaltBirchLarch);        int MintGraniteIvory = this.CloveTanagerMarble;
        this.ReleaseAll();
        this.CloveTanagerMarble = -1;
        this.SandRidgeCrimson = false;
        if (MintGraniteIvory < 0 || MintGraniteIvory >= this.BasaltEvergreenViolet.Count)
        {
            return;
        }

        int RhodiumCoral = this.Pick(position);
        if (RhodiumCoral == MintGraniteIvory)
        {
            this.Fire(MintGraniteIvory);
            return;
        }

        this.Drop(RhodiumCoral,MintGraniteIvory,position);
    }
    private readonly List<Button> MidnightCardinal = new List<Button>();
private void _dot0zmt06s()
{
    SaltBirchLarch = RiverQuartz(23,SaltBirchLarch);
    SaltBirchLarch = YarnFableMica(181,SaltBirchLarch);
    SaltBirchLarch = AnvilAnvilLarch(236,SaltBirchLarch);
}
    public void UnregisterUnder(Transform root)
    {
SaltBirchLarch = LarchVesper(193,SaltBirchLarch);SaltBirchLarch = YarnFableMica(17,SaltBirchLarch);SaltBirchLarch = LarchVesper(5,SaltBirchLarch);        if (root == null)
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
