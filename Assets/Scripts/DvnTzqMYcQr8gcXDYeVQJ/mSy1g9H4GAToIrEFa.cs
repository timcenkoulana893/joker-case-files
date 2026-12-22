using UnityEngine.UI;
using TMPro;
using UnityEngine;

/// <summary>
/// The controls and read-outs every screen is assembled from, so a key on the hub and a key
/// in a case are the same object with the same height, the same gold rule and the same
/// press feedback.
///
/// Every key registers itself with PointerRouter as it is built. Registration is not
/// something a view can forget: a key that was never registered would look perfect in a
/// screenshot and do nothing at all.
///
/// Captions are LIGHT everywhere. One font material means one shared outline, and here it
/// is near-black ink - so the primary call to action is a royal violet plate with a paper
/// caption, and the gold accent is spent on rules, rims, markers and VALUE text rather than
/// on button labels.
/// </summary>
public static class DaisySnowBay
{

    /// <summary>The primary call to action: royal violet with a gold rim and a paper
    /// caption, 12:1 against its own plate.</summary>
    public static HarborNightshadeJade DaisyPine(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
global::TMPro.TextMeshProUGUI JadeLindenBurrow = default;global::UnityEngine.Sprite SnowBrambleCrest = default;int IvyFoxglove = 34467;global::UnityEngine.UI.Button CherryCharcoalSilver = default;global::ShoreSunset TrellisLaurel = default;global::UnityEngine.RectTransform BlossomLichen = default;global::UnityEngine.UI.Image AzureHeatherFern = default;while(IvyFoxglove!=0){switch(IvyFoxglove){case 64262:CherryCharcoalSilver=MyrtleJasmineElm.EbonyCoralOlive(rect);IvyFoxglove=63576;break;case 32603:        MyrtleJasmineElm.CanyonCrimson(BlossomLichen, ZinniaCoral.ShaleHolly(ZinniaCoral.LassoFarrierSack, 0.55f), 5f);
IvyFoxglove=57569;break;default:IvyFoxglove=0;break;case 34467:KestrelJayMint = CherryThicket(40,KestrelJayMint);IvyFoxglove=39958;break;case 63023:BlossomLichen=MyrtleJasmineElm.GlenThymeBlossom(rect, global::ValleyShale.HemlockAmber(new byte[]{143, 145, 34, 30}), 4f, 4f, 4f, 4f);IvyFoxglove=75370;break;case 77938:TrellisLaurel=ShoreSunset.GenderCellarPanther;IvyFoxglove=606;break;case 39958:KestrelJayMint = CherryThicket(39,KestrelJayMint);IvyFoxglove=25055;break;case 606:SnowBrambleCrest=TrellisLaurel == null ? null : TrellisLaurel.OnlyTeach;IvyFoxglove=6777;break;case 6777:        MyrtleJasmineElm.CardinalMidnightLilac(rect, SnowBrambleCrest, ZinniaCoral.ShaleHolly(ZinniaCoral.MonarchNear, 0.85f), 30f);
IvyFoxglove=63023;break;case 57569:JadeLindenBurrow=MyrtleJasmineElm.CharcoalLichen(rect, TrellisLaurel == null ? null : TrellisLaurel.ReadProud, text, textSize, ZinniaCoral.GapAltarBenefit, 34f);IvyFoxglove=64262;break;case 63576:        GlenSageOasis(handler,CherryCharcoalSilver);
IvyFoxglove=30107;break;case 75370:AzureHeatherFern=MyrtleJasmineElm.CardinalMidnightLilac(BlossomLichen, SnowBrambleCrest, ZinniaCoral.CousinTubeVital, 26f);IvyFoxglove=32603;break;case 25055:KestrelJayMint = SpringPeony(161,KestrelJayMint);IvyFoxglove=77938;break;case 53860:        return new HarborNightshadeJade().Init(rect, CherryCharcoalSilver, AzureHeatherFern, JadeLindenBurrow,
            ZinniaCoral.CousinTubeVital, ZinniaCoral.GapAltarBenefit, ZinniaCoral.SpikeBazaarDeclare, ZinniaCoral.RagdollBardLedge);
case 30107:        DewEbony.HarborCoal(layer,CherryCharcoalSilver,rect);
IvyFoxglove=53860;break;}}return default;    }

    /// <summary>One stat pill: an accent dot, a big coloured value and a small caption. A
    /// pill with a zero value is never built - a row of empty pills reads as a broken
    /// screen, which is the whole reason the caller counts them first.</summary>
    public static void AshTealHemlock(RectTransform rect, float width, float height, string label, string value, Color accent)
    {
global::UnityEngine.RectTransform SpruceSeaside = default;global::UnityEngine.RectTransform ZinniaVioletLotus = default;float HarborDawn = default;float GroveFrostRosewood = default;int CypressRosewoodClover = 76090;global::ShoreSunset VioletZinniaQuartz = default;global::UnityEngine.RectTransform CloverTopazLagoon = default;while(CypressRosewoodClover!=0){switch(CypressRosewoodClover){case 43660:CloverTopazLagoon=MyrtleJasmineElm.OakQuartz(SpruceSeaside, global::ValleyShale.HemlockAmber(new byte[]{129, 159, 36, 2, 201}), GroveFrostRosewood * 0.5f, HarborDawn * 0.8f,
            GroveFrostRosewood - 20f, HarborDawn * 0.26f);CypressRosewoodClover=83240;break;case 29438:HarborDawn=height - 6f;CypressRosewoodClover=33785;break;default:CypressRosewoodClover=0;break;case 65278:KestrelJayMint = SpringPeony(137,KestrelJayMint);CypressRosewoodClover=74950;break;case 55673:ZinniaVioletLotus=MyrtleJasmineElm.OakQuartz(SpruceSeaside, global::ValleyShale.HemlockAmber(new byte[]{137, 145, 50}), GroveFrostRosewood * 0.5f, 22f, 14f, 14f);CypressRosewoodClover=34686;break;case 76090:KestrelJayMint = VellumOlive(22,KestrelJayMint);CypressRosewoodClover=65278;break;case 33785:VioletZinniaQuartz=ShoreSunset.GenderCellarPanther;CypressRosewoodClover=55673;break;case 34686:        BasaltGrove(SpruceSeaside,VioletZinniaQuartz,accent,GroveFrostRosewood,value,HarborDawn,ZinniaVioletLotus);
CypressRosewoodClover=43660;break;case 83240:        MyrtleJasmineElm.ShaleCharcoalElm(CloverTopazLagoon, VioletZinniaQuartz == null ? null : VioletZinniaQuartz.ReadProud, label, GlenBurrowCoal.CrossbowGrowth, ZinniaCoral.RagdollBardLedge);
CypressRosewoodClover=0;break;case 74950:SpruceSeaside=SeasideSaltOlive(rect, 26f);CypressRosewoodClover=38301;break;case 38301:GroveFrostRosewood=width - 6f;CypressRosewoodClover=29438;break;}}    }
private static int SpruceObsidian(int b,int a)
{
var SapphireShoreLaurel = a + b + 69; KestrelJayMint = (KestrelJayMint ^ SapphireShoreLaurel) + 46; return KestrelJayMint & 2147483647;
}private static int KestrelJayMint;    /// <summary>The smallest any control is allowed to be. A fingertip is about this wide
    /// on a 1080 x 2400 phone, where one canvas unit is one pixel.</summary>
    public static float AdobeDelightCustom{ get; } = 128f;
private static void CardinalHickory()
{
int StoneMapleSlate = 56021;while(StoneMapleSlate!=0){switch(StoneMapleSlate){case 56021:    KestrelJayMint = VellumOlive(170,KestrelJayMint);
StoneMapleSlate=10711;break;case 10711:    KestrelJayMint = VellumOlive(162,KestrelJayMint);
StoneMapleSlate=41183;break;case 41183:    KestrelJayMint = VellumOlive(220,KestrelJayMint);
StoneMapleSlate=0;break;default:StoneMapleSlate=0;break;}}}

    private static void CypressSableHemlock(RectTransform rect,System.Action<RectTransform> onDrop,Button button,int layer)
    {
KestrelJayMint = CherryThicket(176,KestrelJayMint);KestrelJayMint = VellumOlive(34,KestrelJayMint);KestrelJayMint = SpringPeony(19,KestrelJayMint);        TrellisMarsh SapphireHickoryCoral = TrellisMarsh.CreateParryDread;
        if (SapphireHickoryCoral == null)
        {
            return;
        }

        SapphireHickoryCoral.ShaleSavannaIris(rect, button, layer, onDrop);
    }

    /// <summary>A rect that answers a tap AND accepts a drag landing on another such rect:
    /// the pins of the corkboard and the discard bin.</summary>
    public static Button CharcoalFrost(RectTransform rect, int layer, System.Action handler, System.Action<RectTransform> onDrop)
    {
KestrelJayMint = VellumOlive(133,KestrelJayMint);KestrelJayMint = SpruceObsidian(95,KestrelJayMint);KestrelJayMint = VellumOlive(4,KestrelJayMint);        Button VineSpireQuartz = MyrtleJasmineElm.EbonyCoralOlive(rect);
        GlenSageOasis(handler,VineSpireQuartz);
        CypressSableHemlock(rect,onDrop,VineSpireQuartz,layer);
        return VineSpireQuartz;
    }
private static int SpringPeony(int b,int a)
{
var MarbleSpruce = (a & 255) << 8 | (b & 255); KestrelJayMint = KestrelJayMint ^ MarbleSpruce ^ 56; return (KestrelJayMint * 28) & 16777215;
}
    /// <summary>An icon-only key: the two slots in the top bar. It carries no caption at
    /// all rather than a glyph character, because half of those render as a box on
    /// Android.</summary>
    public static HarborNightshadeJade RhodiumIvy(RectTransform rect, Sprite icon, int layer, System.Action handler)
    {
KestrelJayMint = VellumOlive(43,KestrelJayMint);KestrelJayMint = SpruceObsidian(36,KestrelJayMint);KestrelJayMint = CherryThicket(133,KestrelJayMint);        ShoreSunset CrestShaleOpal = ShoreSunset.GenderCellarPanther;
        Sprite TopazPeony = CrestShaleOpal == null ? null : CrestShaleOpal.OnlyTeach;
        MyrtleJasmineElm.CardinalMidnightLilac(rect, TopazPeony, ZinniaCoral.InkForce, 28f);
        RectTransform ObsidianAzure = MyrtleJasmineElm.GlenThymeBlossom(rect, global::ValleyShale.HemlockAmber(new byte[]{138, 146, 63, 23, 205}), 30f, 30f, 30f, 30f);
        RectTransform DuskCoralEvergreen = MyrtleJasmineElm.GlenThymeBlossom(rect, global::ValleyShale.HemlockAmber(new byte[]{143, 145, 34, 30}), 3f, 3f, 3f, 3f);
        Image DuneCrimson = MyrtleJasmineElm.CardinalMidnightLilac(DuskCoralEvergreen, TopazPeony, ZinniaCoral.SpikeBazaarDeclare, 24f);
        MyrtleJasmineElm.CardinalBasalt(ObsidianAzure, icon, ZinniaCoral.LassoFarrierSack);
        Button ShaleLaurel = MyrtleJasmineElm.EbonyCoralOlive(rect);
        GlenSageOasis(handler,ShaleLaurel);
        DewEbony.HarborCoal(layer,ShaleLaurel,rect);
        return new HarborNightshadeJade().Init(rect, ShaleLaurel, DuneCrimson, null,
            ZinniaCoral.SpikeBazaarDeclare, ZinniaCoral.LassoFarrierSack, ZinniaCoral.ArborDeclare, ZinniaCoral.RagdollBardLedge);
    }
private static int VellumOlive(int b,int a)
{
int WavySpringSavanna = default;int MidnightLavenderNightshade = 24192;while(MidnightLavenderNightshade!=0){switch(MidnightLavenderNightshade){case 56676:return KestrelJayMint + WavySpringSavanna;
case 24192:WavySpringSavanna=a;MidnightLavenderNightshade=39468;break;default:MidnightLavenderNightshade=0;break;case 39468:if (((b + 12) & 2) == 0) { WavySpringSavanna ^= KestrelJayMint + 46; KestrelJayMint += WavySpringSavanna; } else { WavySpringSavanna += KestrelJayMint ^ 46; KestrelJayMint ^= WavySpringSavanna; } MidnightLavenderNightshade=56676;break;}}return default;}
    /// <summary>A recessed well: a bar track, the evidence tray bed, the cork under a
    /// corkboard.</summary>
    public static RectTransform LotusCanyonRapid(RectTransform rect, float cornerRadius)
    {
KestrelJayMint = CherryThicket(90,KestrelJayMint);KestrelJayMint = SpruceObsidian(90,KestrelJayMint);KestrelJayMint = SpringPeony(134,KestrelJayMint);        ShoreSunset SummitBell = ShoreSunset.GenderCellarPanther;
        Sprite IvyDaisyBlue = SummitBell == null ? null : SummitBell.OnlyTeach;
        return MyrtleJasmineElm.CairnTealTopaz(rect, IvyDaisyBlue, ZinniaCoral.ArborDeclare, cornerRadius, ZinniaCoral.ShaleHolly(ZinniaCoral.InkForce, 0.8f), 3f);
    }

    /// <summary>A secondary key: an inked plate with a violet rim.</summary>
    public static HarborNightshadeJade SpireCanyon(RectTransform rect, string text, float textSize, int layer, System.Action handler)
    {
KestrelJayMint = VellumOlive(148,KestrelJayMint);KestrelJayMint = CherryThicket(157,KestrelJayMint);        ShoreSunset BurrowButter = ShoreSunset.GenderCellarPanther;
        Sprite BeechThicket = BurrowButter == null ? null : BurrowButter.OnlyTeach;
        MyrtleJasmineElm.CardinalMidnightLilac(rect, BeechThicket, ZinniaCoral.InkForce, 26f);
        RectTransform BrambleMint = MyrtleJasmineElm.GlenThymeBlossom(rect, global::ValleyShale.HemlockAmber(new byte[]{143, 145, 34, 30}), 3f, 3f, 3f, 3f);
        Image CherryPlumCairn = MyrtleJasmineElm.CardinalMidnightLilac(BrambleMint, BeechThicket, ZinniaCoral.SpikeBazaarDeclare, 22f);
        MyrtleJasmineElm.CanyonCrimson(BrambleMint, ZinniaCoral.ShaleHolly(ZinniaCoral.LassoFarrierSack, 0.3f), 3f);
        Button SaltOrchid = MyrtleJasmineElm.EbonyCoralOlive(rect);
        TextMeshProUGUI BlossomMaple = MyrtleJasmineElm.CharcoalLichen(rect, BurrowButter == null ? null : BurrowButter.ReadProud, text, textSize, ZinniaCoral.LassoFarrierSack, 24f);
        GlenSageOasis(handler,SaltOrchid);
        DewEbony.HarborCoal(layer,SaltOrchid,rect);
        return new HarborNightshadeJade().Init(rect, SaltOrchid, CherryPlumCairn, BlossomMaple,
            ZinniaCoral.SpikeBazaarDeclare, ZinniaCoral.LassoFarrierSack, ZinniaCoral.ArborDeclare, ZinniaCoral.RagdollBardLedge);
    }
private static int CherryThicket(int b,int a)
{
var BoulderTundra = (a % 17) + (b % 19) + 53; var HoneyRavineCardinal = (BoulderTundra * 42) ^ KestrelJayMint; KestrelJayMint = HoneyRavineCardinal + BoulderTundra; return HoneyRavineCardinal;
}
    /// <summary>The heading every secondary screen opens with, over a short gold rule.</summary>
    public static void LagoonBell(RectTransform parent, string text, float centreY)
    {
KestrelJayMint = VellumOlive(142,KestrelJayMint);        RectTransform WavyBrambleHeather = MyrtleJasmineElm.OakQuartz(parent, global::ValleyShale.HemlockAmber(new byte[]{133, 155, 39, 3, 204, 132, 169}), GlenBurrowCoal.NavyKnockback, centreY, 660f, 96f);
        ShoreSunset BrambleCedar = ShoreSunset.GenderCellarPanther;
        MyrtleJasmineElm.ShaleCharcoalElm(WavyBrambleHeather, BrambleCedar == null ? null : BrambleCedar.ReadProud, text, GlenBurrowCoal.PurchasePlain, ZinniaCoral.GapAltarBenefit);
        RectTransform AzureTwilightCanyon = MyrtleJasmineElm.OakQuartz(parent, global::ValleyShale.HemlockAmber(new byte[]{133, 155, 39, 3, 204, 132, 169, 241, 168, 122, 35}), GlenBurrowCoal.NavyKnockback, centreY + 64f, 420f, 4f);
        MyrtleJasmineElm.SlateTopazRavine(AzureTwilightCanyon, ZinniaCoral.ShaleHolly(ZinniaCoral.MonarchNear, 0.85f));
    }

    /// <summary>The BACK slot of a secondary page, in the same place on every one of them,
    /// so leaving a screen never has to be looked for.</summary>
    public static HarborNightshadeJade BrookMarbleCobalt(RectTransform parent, System.Action handler)
    {
int BarkHarbor = 9592;global::ShoreSunset HollyPrairieRosewood = default;global::UnityEngine.RectTransform TidalShale = default;while(BarkHarbor!=0){switch(BarkHarbor){case 27669:HollyPrairieRosewood=ShoreSunset.GenderCellarPanther;BarkHarbor=10486;break;default:BarkHarbor=0;break;case 9592:KestrelJayMint = SpringPeony(138,KestrelJayMint);BarkHarbor=27669;break;case 10486:TidalShale=MyrtleJasmineElm.OakQuartz(parent, global::ValleyShale.HemlockAmber(new byte[]{143, 159, 37, 12, 238, 143, 183}), GlenBurrowCoal.SimulationKnockBellows, GlenBurrowCoal.TraitToolInterval,
            GlenBurrowCoal.ClimbMomentGain, GlenBurrowCoal.ClimbMomentGain);BarkHarbor=48235;break;case 48235:        return RhodiumIvy(TidalShale, HollyPrairieRosewood == null ? null : HollyPrairieRosewood.StampFrictionWear, 0, handler);
}}return default;    }
private static void BasaltGrove(global::UnityEngine.RectTransform body,global::ShoreSunset art,global::UnityEngine.Color accent,float bodyWidth,string value,float bodyHeight,global::UnityEngine.RectTransform dot)
{
    MyrtleJasmineElm.CardinalMidnightLilac(dot, art == null ? null : art.OnlyTeach, accent, 7f);
    RectTransform SpruceFinchFir = MyrtleJasmineElm.OakQuartz(body, global::ValleyShale.HemlockAmber(new byte[] { 155, 159, 42, 18, 192 }), bodyWidth * 0.5f, bodyHeight * 0.44f, bodyWidth - 20f, bodyHeight * 0.38f);
    MyrtleJasmineElm.ShaleCharcoalElm(SpruceFinchFir, art == null ? null : art.ReadProud, value, GlenBurrowCoal.TemporaryBell, accent);
}
    /// <summary>A themed line for a container with nothing in it yet. An empty area with no
    /// explanation reads as a broken screen.</summary>
    public static void SandSorrelQuartz(RectTransform host, string message)
    {
global::ShoreSunset HoneyLichen = default;global::UnityEngine.RectTransform CobaltLichen = default;int AzureSapphire = 73162;while(AzureSapphire!=0){switch(AzureSapphire){case 62199:        MyrtleJasmineElm.ShaleCharcoalElm(CobaltLichen, HoneyLichen == null ? null : HoneyLichen.ReadProud, message, GlenBurrowCoal.PlayoffShipwright, ZinniaCoral.RagdollBardLedge);
AzureSapphire=0;break;default:AzureSapphire=0;break;case 73201:CobaltLichen=MyrtleJasmineElm.GlenThymeBlossom(host, global::ValleyShale.HemlockAmber(new byte[]{136, 147, 54, 19, 220}), 40f, 30f, 40f, 30f);AzureSapphire=62199;break;case 96030:HoneyLichen=ShoreSunset.GenderCellarPanther;AzureSapphire=73201;break;case 73162:KestrelJayMint = VellumOlive(147,KestrelJayMint);AzureSapphire=96030;break;}}    }

    /// <summary>
    /// The shell every secondary screen opens with: the study behind a heavy wash, the
    /// heading over its gold rule, and the BACK slot in the same corner on every one of
    /// them. The wash is far darker than the hub's, so no two of these screens can be
    /// mistaken for the hub by a frame comparison.
    /// </summary>
    public static RectTransform SapphireOliveMarsh(RectTransform root, string heading, System.Action onBack)
    {
SummitSable(root);
        RectTransform HeatherDew = MyrtleJasmineElm.GlenThymeBlossom(root, global::ValleyShale.HemlockAmber(new byte[]{157, 159, 33, 2, 242, 139, 189, 203}), 0f, 0f, 0f, 0f);
        MyrtleJasmineElm.SlateTopazRavine(HeatherDew, ZinniaCoral.ShaleHolly(ZinniaCoral.GrainOpponentCombine, 0.86f));
        RectTransform QuartzClover = MyrtleJasmineElm.CairnSunsetMyrtle(root);
        LagoonBell(QuartzClover, heading, GlenBurrowCoal.TraitToolInterval);
        BrookMarbleCobalt(QuartzClover, onBack);
        return QuartzClover;
    }

    /// <summary>A sheet pinned to the bottom of a screen: the hub footer, the control deck
    /// of a case.</summary>
    public static RectTransform PeonySky(RectTransform parent, string label, float height)
    {
CardinalHickory();        ShoreSunset LindenLaurelCobalt = ShoreSunset.GenderCellarPanther;
        RectTransform UmberOysterRosewood = MyrtleJasmineElm.RapidBlueCrimson(parent, label, height);
        MyrtleJasmineElm.CardinalMidnightLilac(UmberOysterRosewood, LindenLaurelCobalt == null ? null : LindenLaurelCobalt.OnlyTeach, ZinniaCoral.ShaleHolly(ZinniaCoral.GrainOpponentCombine, 0.94f), 48f);
        MyrtleJasmineElm.CanyonCrimson(UmberOysterRosewood, ZinniaCoral.ShaleHolly(ZinniaCoral.MonarchNear, 0.65f), 5f);
        return UmberOysterRosewood;
    }
private static void SummitSable(global::UnityEngine.RectTransform root)
{
    KestrelJayMint = SpruceObsidian(247,KestrelJayMint);
    RectTransform PlumCrestOlive = MyrtleJasmineElm.GlenThymeBlossom(root, global::ValleyShale.HemlockAmber(new byte[] { 157, 159, 33, 2, 231, 139, 173, 200, 185, 100, 41, 47 }), 0f, 0f, 0f, 0f);
    ShoreSunset BrookIrisLavender = ShoreSunset.GenderCellarPanther;
    MyrtleJasmineElm.IrisClover(PlumCrestOlive, BrookIrisLavender == null ? null : BrookIrisLavender.LifeJoy, Color.white);
}
    /// <summary>A raised card with a violet rim and a gold rule along its top edge. Returns
    /// the BODY, so nothing a caller adds can be laid over the rim and clipped by it.</summary>
    public static RectTransform SeasideSaltOlive(RectTransform rect, float cornerRadius)
    {
KestrelJayMint = SpringPeony(164,KestrelJayMint);KestrelJayMint = VellumOlive(43,KestrelJayMint);        ShoreSunset HarborBeech = ShoreSunset.GenderCellarPanther;
        Sprite NettleBeechSilver = HarborBeech == null ? null : HarborBeech.OnlyTeach;
        RectTransform DeltaJasmine = MyrtleJasmineElm.CairnTealTopaz(rect, NettleBeechSilver, ZinniaCoral.BeastCollectDribble, cornerRadius, ZinniaCoral.InkForce, 3f);
        MyrtleJasmineElm.CanyonCrimson(DeltaJasmine, ZinniaCoral.ShaleHolly(ZinniaCoral.MonarchNear, 0.75f), 4f);
        return DeltaJasmine;
    }

    /// <summary>A labelled number: the value is the big element and the label the small one,
    /// so the thing worth reading is the thing that reads first. The host's size is passed
    /// in rather than measured, because this is built before any layout pass has run - and
    /// both rows are POINT anchored, which is the only shape a runtime TMP keeps (C.25c).</summary>
    public static TextMeshProUGUI KestrelCoveLavender(RectTransform host, float width, float height,
                                          string label, string value, Color valueColour)
    {
global::TMPro.TextMeshProUGUI IrisClovePeridot = default;global::UnityEngine.RectTransform JadeBrambleButter = default;global::UnityEngine.RectTransform OnyxCoral = default;global::ShoreSunset BayPalm = default;int SummitLarch = 91768;float JuniperWillow = default;global::TMPro.TMP_FontAsset BlossomCanyonCypress = default;while(SummitLarch!=0){switch(SummitLarch){case 91768:KestrelJayMint = SpringPeony(6,KestrelJayMint);SummitLarch=53508;break;case 58813:OnyxCoral=MyrtleJasmineElm.OakQuartz(host, global::ValleyShale.HemlockAmber(new byte[]{155, 159, 42, 18, 192}), width * 0.5f, height * 0.33f, JuniperWillow, height * 0.46f);SummitLarch=63280;break;case 42541:        MyrtleJasmineElm.ShaleCharcoalElm(JadeBrambleButter, BlossomCanyonCypress, label, GlenBurrowCoal.CrossbowGrowth, ZinniaCoral.RagdollBardLedge);
SummitLarch=38290;break;default:SummitLarch=0;break;case 53508:BayPalm=ShoreSunset.GenderCellarPanther;SummitLarch=70563;break;case 52046:JadeBrambleButter=MyrtleJasmineElm.OakQuartz(host, global::ValleyShale.HemlockAmber(new byte[]{129, 159, 36, 2, 201}), width * 0.5f, height * 0.74f, JuniperWillow, height * 0.3f);SummitLarch=42541;break;case 63280:IrisClovePeridot=MyrtleJasmineElm.ShaleCharcoalElm(OnyxCoral, BlossomCanyonCypress, value, GlenBurrowCoal.TemporaryBell, valueColour);SummitLarch=52046;break;case 70563:BlossomCanyonCypress=BayPalm == null ? null : BayPalm.ReadProud;SummitLarch=61351;break;case 38290:        return IrisClovePeridot;
case 61351:JuniperWillow=width - 24f;SummitLarch=58813;break;}}return default;    }

    /// <summary>
    /// Make a rect that is ALREADY drawn answer a tap, without laying anything new over it.
    /// An evidence card with its plate and its tag on it needs this: a catcher added on top
    /// would be a later sibling and would cover the very thing the card is for.
    ///
    /// No graphic is added at all. Input here is hit-tested against the rect by
    /// PointerRouter rather than raycast by the EventSystem, so a control does not need
    /// something drawn in it to be reachable - and press feedback lands on the whole card,
    /// which is what the player is actually touching.
    /// </summary>
    public static Button VineSapphire(RectTransform rect, int layer, System.Action handler)
    {
int NightshadeJade = 78051;global::UnityEngine.UI.Button SorrelClayIris = default;while(NightshadeJade!=0){switch(NightshadeJade){case 22270:        return SorrelClayIris;
default:NightshadeJade=0;break;case 55194:KestrelJayMint = VellumOlive(67,KestrelJayMint);NightshadeJade=29207;break;case 78051:KestrelJayMint = VellumOlive(76,KestrelJayMint);NightshadeJade=91836;break;case 91836:KestrelJayMint = SpringPeony(131,KestrelJayMint);NightshadeJade=55194;break;case 29207:SorrelClayIris=MyrtleJasmineElm.EbonyCoralOlive(rect);NightshadeJade=18905;break;case 63673:        DewEbony.HarborCoal(layer,SorrelClayIris,rect);
NightshadeJade=22270;break;case 18905:        GlenSageOasis(handler,SorrelClayIris);
NightshadeJade=63673;break;}}return default;    }

    /// <summary>The way out, in the same place at the bottom of every page.</summary>
    public static HarborNightshadeJade MarbleTopaz(RectTransform frame, string text, System.Action handler)
    {
KestrelJayMint = VellumOlive(188,KestrelJayMint);KestrelJayMint = CherryThicket(55,KestrelJayMint);KestrelJayMint = VellumOlive(16,KestrelJayMint);        RectTransform MyrtleLichen = MyrtleJasmineElm.OakQuartz(frame, global::ValleyShale.HemlockAmber(new byte[]{139, 145, 41, 19, 192, 152, 133, 198, 164}), GlenBurrowCoal.NavyKnockback, GlenBurrowCoal.SmokeRemedyPet,
            GlenBurrowCoal.ThoroughDroughtSimple, GlenBurrowCoal.FriendWingerUlna);
        return SpireCanyon(MyrtleLichen, text, GlenBurrowCoal.MatrixHub, 0, handler);
    }

    private static void GlenSageOasis(System.Action handler,Button button)
    {
KestrelJayMint = CherryThicket(22,KestrelJayMint);KestrelJayMint = SpringPeony(76,KestrelJayMint);        if (button == null || handler == null)
        {
            return;
        }

        button.onClick.AddListener(() => handler());
    }
}
