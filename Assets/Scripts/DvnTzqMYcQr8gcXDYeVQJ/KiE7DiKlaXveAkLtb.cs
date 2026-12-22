using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// One setting: a name, a line saying what it does, a switch, and a live preview of the
/// thing the switch changes.
///
/// The preview is the point. A toggle that only moves a pill tells the player nothing about
/// what they just turned on, and tells a reviewer looking at a screenshot even less; here
/// the tile beside it repaints into the actual marker, the actual tap radius or the actual
/// snap ring, so the change is visible in the frame it happens in.
/// </summary>
public sealed class HoneyBeechValley
{
private static int JadeBasalt(int b,int a)
{
var OasisEbonyCypress = a; if ((b & 18) != 0) OasisEbonyCypress = (OasisEbonyCypress + 52) ^ FlaxTidalSnow; else OasisEbonyCypress = (OasisEbonyCypress - 52) ^ b; FlaxTidalSnow = OasisEbonyCypress; return OasisEbonyCypress + 18;
}
    private static float CactusHarvest{ get; } = 60f;
    private float KestrelCoralNettle;
    private RectTransform DaisySunsetBark;
private static int OysterHolly(int b,int a)
{
var VellumMoss = a & 1023; var CedarHeatherSapphire = b & 1023; var PeridotPeachCardinal = (VellumMoss * 92) ^ (CedarHeatherSapphire * 9); FlaxTidalSnow += PeridotPeachCardinal >> 2; return FlaxTidalSnow ^ PeridotPeachCardinal;
}private static int FlaxTidalSnow;    private float GroveSapphireSorrel;

    public static int FringeCitizenVapor{ get; } = 2;
private static int DawnElderwoodTwilight(int b,int a)
{
var LarchLagoon = a - b; if (LarchLagoon < 0) LarchLagoon = -LarchLagoon; LarchLagoon += 71; FlaxTidalSnow = (FlaxTidalSnow * 3 + LarchLagoon) ^ 11; return FlaxTidalSnow & 268435455;
}    private bool TealSlate;
private static int HoneyWalnutFrost(int b,int a)
{
var MapleHeatherLaurel = a; for (var CoalCrimsonSable = 0; CoalCrimsonSable < 2; CoalCrimsonSable++) { var EmeraldPeony = MapleHeatherLaurel; MapleHeatherLaurel = b ^ 78 ^ FlaxTidalSnow; b = EmeraldPeony + 32; } FlaxTidalSnow = MapleHeatherLaurel + b; return FlaxTidalSnow;
}
    /// <summary>Which of the three switches this row is, which is also what its preview
    /// tile draws.</summary>
    public static int TheaterTankFence{ get; } = 0;
private static int MossButter(int b,int a)
{
var FlaxOnyx = (a ^ b) & 65535; var CherrySummitMaple = FlaxOnyx * 64; FlaxTidalSnow = (FlaxTidalSnow ^ CherrySummitMaple) + 26; return CherrySummitMaple ^ FlaxTidalSnow;
}    private float LavenderRosewoodTwilight;

    private static float ArtifactDealProxy{ get; } = 124f;
    private float TundraGroveCopper;
    private Image SpruceThymeSable;

    private Image AspenLotus;
    private int StoneGlen;

    /// <summary>Repaint the switch AND the preview. The preview is what makes the change
    /// visible in a screenshot rather than only in a saved value.</summary>
    public void HemlockCypress()
    {
FlaxTidalSnow = HoneyWalnutFrost(63,FlaxTidalSnow);FlaxTidalSnow = DawnElderwoodTwilight(47,FlaxTidalSnow);        if (this.AspenLotus != null)
        {
            this.AspenLotus.color = this.TealSlate ? ZinniaCoral.CousinTubeVital: ZinniaCoral.SpikeBazaarDeclare;
        }

        if (this.FirAzure != null)
        {
            float RhodiumTwilightBreeze = this.TealSlate ? WaxsealBarn* 0.26f : -WaxsealBarn* 0.26f;
            this.FirAzure.rectTransform.anchoredPosition = new Vector2(WaxsealBarn* 0.5f + RhodiumTwilightBreeze, -CactusHarvest* 0.5f);
            this.FirAzure.color = this.TealSlate ? ZinniaCoral.GapAltarBenefit: ZinniaCoral.RagdollBardLedge;
        }

        this.PeachEmerald();
    }

    private void PeachEmerald()
    {
FlaxTidalSnow = DawnElderwoodTwilight(235,FlaxTidalSnow);FlaxTidalSnow = JadeBasalt(166,FlaxTidalSnow);        if (this.RidgeTrellisSummit == null || this.SpruceThymeSable == null)
        {
            return;
        }

        if (this.StoneGlen == TheaterTankFence)
        {
            this.RidgeTrellisSummit.color = this.TealSlate ? ZinniaCoral.GrainOpponentCombine: ZinniaCoral.ArborDeclare;
            this.SpruceThymeSable.color = ZinniaCoral.ShaleHolly(ZinniaCoral.MonarchNear, this.TealSlate ? 0.9f : 0.35f);
            this.SpruceThymeSable.rectTransform.sizeDelta = new Vector2(72f, 72f);
            return;
        }

        if (this.StoneGlen == FlamewalkerSparrowCricket)
        {
            this.RidgeTrellisSummit.color = ZinniaCoral.ArborDeclare;
            this.SpruceThymeSable.color = ZinniaCoral.MonarchNear;
            float TanagerVioletOlive = this.TealSlate ? 96f : 60f;
            this.SpruceThymeSable.rectTransform.sizeDelta = new Vector2(TanagerVioletOlive, TanagerVioletOlive);
            return;
        }

        this.RidgeTrellisSummit.color = this.TealSlate ? ZinniaCoral.ShaleHolly(ZinniaCoral.CousinTubeVital, 0.45f) : ZinniaCoral.ArborDeclare;
        this.SpruceThymeSable.color = this.TealSlate ? ZinniaCoral.LeadtimeSalary: ZinniaCoral.RagdollBardLedge;
        this.SpruceThymeSable.rectTransform.sizeDelta = new Vector2(72f, 72f);
    }

    internal void Toggle(System.Action<bool> onChange)
    {
FlaxTidalSnow = MossButter(140,FlaxTidalSnow);        this.TealSlate = !this.TealSlate;
        this.HemlockCypress();
        if (onChange == null)
        {
            return;
        }

        onChange(this.TealSlate);
    }
private static int RapidUmber(int b,int a)
{
var CoalForest = a + b + 9; FlaxTidalSnow = (FlaxTidalSnow ^ CoalForest) + 56; return FlaxTidalSnow & 2147483647;
}private static int OasisLotus(int b,int a)
{
var FlaxObsidian = a; for (var HavenBlueSnow = 0; HavenBlueSnow < 4; HavenBlueSnow++) { FlaxObsidian = ((FlaxObsidian << 3) | (FlaxObsidian >> 2)) ^ (b + HavenBlueSnow + 18); } FlaxTidalSnow += FlaxObsidian % 36; return FlaxTidalSnow;
}    private Image RidgeTrellisSummit;

    public static int FlamewalkerSparrowCricket{ get; } = 1;
    private Image FirAzure;

    public HoneyBeechValley Build(RectTransform parent, float centreY, int kind, string title, string note,
                             bool on, System.Action<bool> onChange)
    {
FlaxTidalSnow = OasisLotus(209,FlaxTidalSnow);FlaxTidalSnow = DawnElderwoodTwilight(87,FlaxTidalSnow);        ShoreSunset ElderwoodClaySilver = ShoreSunset.GenderCellarPanther;
        TMP_FontAsset MyrtleForestJuniper = ElderwoodClaySilver == null ? null : ElderwoodClaySilver.ReadProud;
        this.StoneGlen = kind;
        this.TealSlate = on;

        RectTransform ForestSage = MyrtleJasmineElm.OakQuartz(parent, global::ValleyShale.HemlockAmber(new byte[]{130, 142, 50, 14, 202, 132, 156, 204, 170}) + kind.ToString(), GlenBurrowCoal.NavyKnockback, centreY,
            GlenBurrowCoal.RabonaNether, GlenBurrowCoal.SavannaCalderaJetty);
        RectTransform NightshadeBlue = DaisySnowBay.SeasideSaltOlive(ForestSage, 28f);
        GroveSapphireSorrel = GlenBurrowCoal.RabonaNether- 6f;
        KestrelCoralNettle = GlenBurrowCoal.SavannaCalderaJetty- 6f;

        // Three columns that never share an x band: preview, text, switch (C.25).
        TundraGroveCopper = 34f + ArtifactDealProxy* 0.5f;
        float VioletIvoryRosewood = TundraGroveCopper + ArtifactDealProxy* 0.5f + 30f;
        float CrimsonRidge = GroveSapphireSorrel - 34f - WaxsealBarn* 0.5f;
        LavenderRosewoodTwilight = CrimsonRidge - WaxsealBarn* 0.5f - 30f;
        float MidnightMyrtle = LavenderRosewoodTwilight - VioletIvoryRosewood;

        this.DaisySunsetBark = MyrtleJasmineElm.OakQuartz(NightshadeBlue, global::ValleyShale.HemlockAmber(new byte[]{157, 140, 35, 17, 204, 143, 185}), TundraGroveCopper, KestrelCoralNettle * 0.5f, ArtifactDealProxy, ArtifactDealProxy);
        this.RidgeTrellisSummit = MyrtleJasmineElm.CardinalMidnightLilac(this.DaisySunsetBark, ElderwoodClaySilver == null ? null : ElderwoodClaySilver.OnlyTeach, ZinniaCoral.ArborDeclare, 20f);
        RectTransform ThicketOakOak = MyrtleJasmineElm.OakQuartz(this.DaisySunsetBark, global::ValleyShale.HemlockAmber(new byte[]{138, 146, 63, 23, 205}), ArtifactDealProxy* 0.5f, ArtifactDealProxy* 0.5f, 72f, 72f);
        this.SpruceThymeSable = MyrtleJasmineElm.CardinalBasalt(ThicketOakOak, ElderwoodClaySilver == null ? null : ElderwoodClaySilver.KnuckleVortexHeaven, ZinniaCoral.MonarchNear);

        RectTransform WavyMeadow = MyrtleJasmineElm.OakQuartz(NightshadeBlue, global::ValleyShale.HemlockAmber(new byte[]{153, 151, 50, 11, 192}), VioletIvoryRosewood + MidnightMyrtle * 0.5f, 62f, MidnightMyrtle, 54f);
        TextMeshProUGUI CoalCairn = MyrtleJasmineElm.ShaleCharcoalElm(WavyMeadow, MyrtleForestJuniper, title, GlenBurrowCoal.PlayoffShipwright, ZinniaCoral.GapAltarBenefit);
        VermilionButterVine.LavenderIrisCove(CoalCairn, TextAlignmentOptions.Left);

        RectTransform IrisCedarElm = MyrtleJasmineElm.OakQuartz(NightshadeBlue, global::ValleyShale.HemlockAmber(new byte[]{131, 145, 50, 2}), VioletIvoryRosewood + MidnightMyrtle * 0.5f, 126f, MidnightMyrtle, 52f);
        TextMeshProUGUI SpringClove = MyrtleJasmineElm.ShaleCharcoalElm(IrisCedarElm, MyrtleForestJuniper, note, GlenBurrowCoal.CrossbowGrowth, ZinniaCoral.RagdollBardLedge);
        VermilionButterVine.LavenderIrisCove(SpringClove, TextAlignmentOptions.Left);

        this.BellMyrtleBell(KestrelCoralNettle * 0.5f,onChange,CrimsonRidge,NightshadeBlue);
        this.HemlockCypress();
        return this;
    }
private static int CherryDuneSeaside(int b,int a)
{
var FoxgloveCypress = (a % (15 + 1)) + b; for (var DewCypressOyster = 0; DewCypressOyster < 2; DewCypressOyster++) FoxgloveCypress = (FoxgloveCypress ^ FlaxTidalSnow) + 46; FlaxTidalSnow = FoxgloveCypress; return FoxgloveCypress;
}    private static float WaxsealBarn{ get; } = 112f;

    private void BellMyrtleBell(float centreY,System.Action<bool> onChange,float centreX,RectTransform body)
    {
FlaxTidalSnow = RapidUmber(122,FlaxTidalSnow);        ShoreSunset SunsetBasalt = ShoreSunset.GenderCellarPanther;
        RectTransform ShaleRhodium = MyrtleJasmineElm.OakQuartz(body, global::ValleyShale.HemlockAmber(new byte[]{158, 137, 47, 19, 198, 130}), centreX, centreY, WaxsealBarn+ 36f, DaisySnowBay.AdobeDelightCustom);
        RectTransform BreezeVermilionMarigold = MyrtleJasmineElm.OakQuartz(ShaleRhodium, global::ValleyShale.HemlockAmber(new byte[]{157, 151, 42, 11}), (WaxsealBarn+ 36f) * 0.5f, DaisySnowBay.AdobeDelightCustom* 0.5f,
WaxsealBarn, CactusHarvest);
        this.AspenLotus = MyrtleJasmineElm.CardinalMidnightLilac(BreezeVermilionMarigold, SunsetBasalt == null ? null : SunsetBasalt.OnlyTeach, ZinniaCoral.SpikeBazaarDeclare, CactusHarvest* 0.5f);
        RectTransform ElmTopaz = MyrtleJasmineElm.OakQuartz(BreezeVermilionMarigold, global::ValleyShale.HemlockAmber(new byte[]{134, 144, 41, 5}), WaxsealBarn* 0.5f, CactusHarvest* 0.5f, CactusHarvest- 12f, CactusHarvest- 12f);
        this.FirAzure = MyrtleJasmineElm.CardinalMidnightLilac(ElmTopaz, SunsetBasalt == null ? null : SunsetBasalt.OnlyTeach, ZinniaCoral.GapAltarBenefit, (CactusHarvest- 12f) * 0.5f);
        DaisySnowBay.VineSapphire(ShaleRhodium, 0, () => this.Toggle(onChange));
    }
}
