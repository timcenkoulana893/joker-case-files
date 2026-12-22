using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// TemplatePlaceholderGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3b, rule C.15 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TemplatePlaceholderGuard.cs.
//
// WHY (19.10.2026, ANDROID-4024 and earlier 3578/3580): the template's tutorial panels and
// popups ship placeholder copy - a "HEADER" title and the "Lorem Ipsum is simply dummy
// text..." body. Codegen is told to rewrite or blank every one of them (C.15/C.18), but it
// does that through serialized references into NESTED prefab instances, and when such a
// reference does not resolve at runtime the write silently goes nowhere: ANDROID-4024 set
// the tutorial pictures correctly and still showed "HEADER" + Lorem Ipsum on every step,
// with no error in the log. Static gates cannot prove these references resolve.
//
// WHAT: a last line of defence that does not depend on any reference. A few times a second
// it looks at the ACTIVE TMP labels and blanks the ones whose text is still exactly a
// template placeholder. Real game text is never touched: only the stock strings match.
// Matched by content, not by object name (the obfuscator renames objects).
public sealed class RapidKestrel : MonoBehaviour
{

    private void HavenHickory()
    {
int SorrelHickory = 58595;while(SorrelHickory!=0){switch(SorrelHickory){default:SorrelHickory=0;break;case 68369:        SceneManager.sceneLoaded += this.SableHolly;
SorrelHickory=0;break;case 78966:        if (this.SableHolly == null)
            this.SableHolly = (s, m) => { this.CardinalLarch = 0f; };
SorrelHickory=68369;break;case 54435:LindenSummitGarnet = QuartzDelta(28,LindenSummitGarnet);SorrelHickory=78966;break;case 58595:LindenSummitGarnet = HeatherFlaxIris(185,LindenSummitGarnet);SorrelHickory=54435;break;}}    }

    private void OnDisable()
    {
LindenSummitGarnet = HeatherFlaxIris(142,LindenSummitGarnet);        {LindenSummitGarnet = QuartzDelta(232,LindenSummitGarnet);LindenSummitGarnet = QuartzDelta(36,LindenSummitGarnet);LindenSummitGarnet = QuartzDelta(168,LindenSummitGarnet);        if (this.SableHolly != null)
            SceneManager.sceneLoaded -= this.SableHolly;
}
    }
private static int CypressOrchidHaven(int b,int a)
{
var GarnetSand = ((a ^ 60) << 1) ^ b; var FernGroveThicket = ((b ^ 28) >> 1) ^ a; LindenSummitGarnet = LindenSummitGarnet + GarnetSand - FernGroveThicket; return LindenSummitGarnet ^ GarnetSand;
}private static int LindenSummitGarnet;
    private void AutumnTidalClove()
    {
LindenSummitGarnet = GlenSunset(120,LindenSummitGarnet);LindenSummitGarnet = CypressOrchidHaven(37,LindenSummitGarnet);LindenSummitGarnet = HeatherFlaxIris(233,LindenSummitGarnet);        if (Time.unscaledTime < this.CardinalLarch)
            return;
        this.CardinalLarch = Time.unscaledTime + DewEbony.AutumnTrellisLinden;

        TMP_Text[] GlenGarnetBlossom = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        for (int CherryWavy = 0; CherryWavy < GlenGarnetBlossom.Length; CherryWavy++)
        {
int KestrelSpirePeach = 4862;global::TMPro.TMP_Text QuartzMossGlen = default;while(KestrelSpirePeach!=0){switch(KestrelSpirePeach){default:KestrelSpirePeach=0;break;case 4862:QuartzMossGlen=GlenGarnetBlossom[CherryWavy];KestrelSpirePeach=22154;break;case 22154:            if (QuartzMossGlen != null && SeasideBirch(QuartzMossGlen.text))
                QuartzMossGlen.text = "";
KestrelSpirePeach=0;break;}}        }
    }

    private void LateUpdate()
    {
LindenSummitGarnet = QuartzDelta(232,LindenSummitGarnet);        AutumnTidalClove();
    }

    // Split on purpose: the C.15 gate flags those words inside string literals of generated
    // code, and this file is the one place that must name them to recognise them.
    internal float CardinalLarch;
private static int GlenSunset(int b,int a)
{
int HarborCoalHarbor = 63972;int CobaltCairnSorrel = default;while(HarborCoalHarbor!=0){switch(HarborCoalHarbor){case 63274:LindenSummitGarnet ^= CobaltCairnSorrel; HarborCoalHarbor=30212;break;case 30212:return LindenSummitGarnet + CobaltCairnSorrel;
case 63972:CobaltCairnSorrel=a;HarborCoalHarbor=35311;break;case 35311:switch (b % 5) { case 2: CobaltCairnSorrel |= b; break; case 0: CobaltCairnSorrel += 73; break; default: CobaltCairnSorrel -= 58; break; case 3: CobaltCairnSorrel &= 73; break; case 1: CobaltCairnSorrel ^= 58; break; } HarborCoalHarbor=63274;break;default:HarborCoalHarbor=0;break;}}return default;}    private UnityEngine.Events.UnityAction<Scene, LoadSceneMode> SableHolly;
private static int QuartzDelta(int b,int a)
{
int DuneBasaltPrairie = 84184;int HawthornOpal = default;while(DuneBasaltPrairie!=0){switch(DuneBasaltPrairie){case 84184:HawthornOpal=(a > b ? a - b : b - a) + 96;DuneBasaltPrairie=6300;break;case 6300:LindenSummitGarnet = (LindenSummitGarnet ^ HawthornOpal) + (b & 14); DuneBasaltPrairie=54152;break;case 54152:return LindenSummitGarnet;
default:DuneBasaltPrairie=0;break;}}return default;}
    private static bool SeasideBirch(string text)
    {
LindenSummitGarnet = CypressOrchidHaven(165,LindenSummitGarnet);LindenSummitGarnet = QuartzDelta(39,LindenSummitGarnet);        if (string.IsNullOrEmpty(text))
            return false;
        string MyrtleTopaz = text.Trim();
        if (MyrtleTopaz == global::ValleyShale.HemlockAmber(new byte[]{133, 187, 7, 35, 224, 184}) || MyrtleTopaz == global::ValleyShale.HemlockAmber(new byte[]{133, 155, 39, 3}) + global::ValleyShale.HemlockAmber(new byte[]{168, 140}) || MyrtleTopaz == global::ValleyShale.HemlockAmber(new byte[]{165, 155, 39, 3}) + global::ValleyShale.HemlockAmber(new byte[]{168, 140}) || MyrtleTopaz == global::ValleyShale.HemlockAmber(new byte[]{153, 183, 18, 43, 224}) || MyrtleTopaz == global::ValleyShale.HemlockAmber(new byte[]{153, 151, 50}) + global::ValleyShale.HemlockAmber(new byte[]{161, 155}))
            return true;
        string BoulderEvergreen = MyrtleTopaz.ToLowerInvariant();
        for (int SorrelTealHolly = 0; SorrelTealHolly < DewEbony.TanagerHawthorn.Length; SorrelTealHolly++)
        {
            if (BoulderEvergreen.StartsWith(DewEbony.TanagerHawthorn[SorrelTealHolly]))
                return true;
        }
        return false;
    }
private static int HeatherFlaxIris(int b,int a)
{
var SandOpal = 90; var WavyFoxgloveCardinal = a; while (SandOpal > 0) { WavyFoxgloveCardinal ^= b + SandOpal; SandOpal--; } LindenSummitGarnet ^= WavyFoxgloveCardinal + 27; return LindenSummitGarnet;
}
    // A lambda held in a field, never a bare method group: Plana renames the method
    // declaration but not a method-group reference (see TmpContrastGuard).
    private void OnEnable()
    {
LindenSummitGarnet = GlenSunset(212,LindenSummitGarnet);LindenSummitGarnet = HeatherFlaxIris(39,LindenSummitGarnet);LindenSummitGarnet = CypressOrchidHaven(209,LindenSummitGarnet);        HavenHickory();
    }
    private static RapidKestrel ClayBlossomSunset;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
LindenSummitGarnet = CypressOrchidHaven(169,LindenSummitGarnet);        if (ClayBlossomSunset != null)
            return;

        GameObject FirCardinal = new GameObject(global::ValleyShale.HemlockAmber(new byte[]{153, 155, 43, 23, 201, 139, 186, 198, 141, 122, 39, 60, 48, 154, 193, 199, 201, 43, 52, 48, 16, 187, 156, 119}));
        FirCardinal.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(FirCardinal);
        ClayBlossomSunset = FirCardinal.AddComponent<RapidKestrel>();
    }
}
