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
public sealed class TifoCobra
{
private static int PineVale(int b,int a)
{
var OasisEbonyCypress = a; if ((b & 18) != 0) OasisEbonyCypress = (OasisEbonyCypress + 52) ^ FlaxTidalSnow; else OasisEbonyCypress = (OasisEbonyCypress - 52) ^ b; FlaxTidalSnow = OasisEbonyCypress; return OasisEbonyCypress + 18;
}
    private static float CactusHarvest{ get; } = 60f;
    private float KestrelCoralNettle;
    private RectTransform DaisySunsetBark;
private static int UmbraTarn(int b,int a)
{
var VellumMoss = a & 1023; var CedarHeatherSapphire = b & 1023; var PeridotPeachCardinal = (VellumMoss * 92) ^ (CedarHeatherSapphire * 9); FlaxTidalSnow += PeridotPeachCardinal >> 2; return FlaxTidalSnow ^ PeridotPeachCardinal;
}private static int FlaxTidalSnow;    private float GroveSapphireSorrel;

    public static int FringeCitizenVapor{ get; } = 2;
private static int IvoryHollowSlate(int b,int a)
{
var LarchLagoon = a - b; if (LarchLagoon < 0) LarchLagoon = -LarchLagoon; LarchLagoon += 71; FlaxTidalSnow = (FlaxTidalSnow * 3 + LarchLagoon) ^ 11; return FlaxTidalSnow & 268435455;
}    private bool TealSlate;
private static int WillowMesaCoral(int b,int a)
{
var MapleHeatherLaurel = a; for (var CoalCrimsonSable = 0; CoalCrimsonSable < 2; CoalCrimsonSable++) { var EmeraldPeony = MapleHeatherLaurel; MapleHeatherLaurel = b ^ 78 ^ FlaxTidalSnow; b = EmeraldPeony + 32; } FlaxTidalSnow = MapleHeatherLaurel + b; return FlaxTidalSnow;
}
    /// <summary>Which of the three switches this row is, which is also what its preview
    /// tile draws.</summary>
    public static int TheaterTankFence{ get; } = 0;
private static int FernVerde(int b,int a)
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
    public void Paint()
    {
FlaxTidalSnow = WillowMesaCoral(63,FlaxTidalSnow);FlaxTidalSnow = IvoryHollowSlate(47,FlaxTidalSnow);        if (this.AspenLotus != null)
        {
            this.AspenLotus.color = this.TealSlate ? MistakePowerup.CousinTubeVital: MistakePowerup.SpikeBazaarDeclare;
        }

        if (this.FirAzure != null)
        {
            float RhodiumTwilightBreeze = this.TealSlate ? WaxsealBarn* 0.26f : -WaxsealBarn* 0.26f;
            this.FirAzure.rectTransform.anchoredPosition = new Vector2(WaxsealBarn* 0.5f + RhodiumTwilightBreeze, -CactusHarvest* 0.5f);
            this.FirAzure.color = this.TealSlate ? MistakePowerup.GapAltarBenefit: MistakePowerup.RagdollBardLedge;
        }

        this.PaintPreview();
    }

    private void PaintPreview()
    {
FlaxTidalSnow = IvoryHollowSlate(235,FlaxTidalSnow);FlaxTidalSnow = PineVale(166,FlaxTidalSnow);        if (this.RidgeTrellisSummit == null || this.SpruceThymeSable == null)
        {
            return;
        }

        if (this.StoneGlen == TheaterTankFence)
        {
            this.RidgeTrellisSummit.color = this.TealSlate ? MistakePowerup.GrainOpponentCombine: MistakePowerup.ArborDeclare;
            this.SpruceThymeSable.color = MistakePowerup.WithAlpha(MistakePowerup.MonarchNear, this.TealSlate ? 0.9f : 0.35f);
            this.SpruceThymeSable.rectTransform.sizeDelta = new Vector2(72f, 72f);
            return;
        }

        if (this.StoneGlen == FlamewalkerSparrowCricket)
        {
            this.RidgeTrellisSummit.color = MistakePowerup.ArborDeclare;
            this.SpruceThymeSable.color = MistakePowerup.MonarchNear;
            float TanagerVioletOlive = this.TealSlate ? 96f : 60f;
            this.SpruceThymeSable.rectTransform.sizeDelta = new Vector2(TanagerVioletOlive, TanagerVioletOlive);
            return;
        }

        this.RidgeTrellisSummit.color = this.TealSlate ? MistakePowerup.WithAlpha(MistakePowerup.CousinTubeVital, 0.45f) : MistakePowerup.ArborDeclare;
        this.SpruceThymeSable.color = this.TealSlate ? MistakePowerup.LeadtimeSalary: MistakePowerup.RagdollBardLedge;
        this.SpruceThymeSable.rectTransform.sizeDelta = new Vector2(72f, 72f);
    }

    private void Toggle(System.Action<bool> onChange)
    {
FlaxTidalSnow = FernVerde(140,FlaxTidalSnow);        this.TealSlate = !this.TealSlate;
        this.Paint();
        if (onChange == null)
        {
            return;
        }

        onChange(this.TealSlate);
    }
private static int VesperEmber(int b,int a)
{
var CoalForest = a + b + 9; FlaxTidalSnow = (FlaxTidalSnow ^ CoalForest) + 56; return FlaxTidalSnow & 2147483647;
}private static int ThornEmberSpire(int b,int a)
{
var FlaxObsidian = a; for (var HavenBlueSnow = 0; HavenBlueSnow < 4; HavenBlueSnow++) { FlaxObsidian = ((FlaxObsidian << 3) | (FlaxObsidian >> 2)) ^ (b + HavenBlueSnow + 18); } FlaxTidalSnow += FlaxObsidian % 36; return FlaxTidalSnow;
}    private Image RidgeTrellisSummit;

    public static int FlamewalkerSparrowCricket{ get; } = 1;
    private Image FirAzure;

    public TifoCobra Build(RectTransform parent, float centreY, int kind, string title, string note,
                             bool on, System.Action<bool> onChange)
    {
FlaxTidalSnow = ThornEmberSpire(209,FlaxTidalSnow);FlaxTidalSnow = IvoryHollowSlate(87,FlaxTidalSnow);        DotInputCounter ElderwoodClaySilver = DotInputCounter.GenderCellarPanther;
        TMP_FontAsset MyrtleForestJuniper = ElderwoodClaySilver == null ? null : ElderwoodClaySilver.ReadProud;
        this.StoneGlen = kind;
        this.TealSlate = on;

        RectTransform ForestSage = LuteHammer.At(parent, global::BraveReserve.DcxP(new byte[]{130, 142, 50, 14, 202, 132, 156, 204, 170}) + kind.ToString(), ManageBlindTarget.NavyKnockback, centreY,
            ManageBlindTarget.RabonaNether, ManageBlindTarget.SavannaCalderaJetty);
        RectTransform NightshadeBlue = DriftwoodZinc.Card(ForestSage, 28f);
        GroveSapphireSorrel = ManageBlindTarget.RabonaNether- 6f;
        KestrelCoralNettle = ManageBlindTarget.SavannaCalderaJetty- 6f;

        // Three columns that never share an x band: preview, text, switch (C.25).
        TundraGroveCopper = 34f + ArtifactDealProxy* 0.5f;
        float VioletIvoryRosewood = TundraGroveCopper + ArtifactDealProxy* 0.5f + 30f;
        float CrimsonRidge = GroveSapphireSorrel - 34f - WaxsealBarn* 0.5f;
        LavenderRosewoodTwilight = CrimsonRidge - WaxsealBarn* 0.5f - 30f;
        float MidnightMyrtle = LavenderRosewoodTwilight - VioletIvoryRosewood;

        this.DaisySunsetBark = LuteHammer.At(NightshadeBlue, global::BraveReserve.DcxP(new byte[]{157, 140, 35, 17, 204, 143, 185}), TundraGroveCopper, KestrelCoralNettle * 0.5f, ArtifactDealProxy, ArtifactDealProxy);
        this.RidgeTrellisSummit = LuteHammer.Plate(this.DaisySunsetBark, ElderwoodClaySilver == null ? null : ElderwoodClaySilver.OnlyTeach, MistakePowerup.ArborDeclare, 20f);
        RectTransform ThicketOakOak = LuteHammer.At(this.DaisySunsetBark, global::BraveReserve.DcxP(new byte[]{138, 146, 63, 23, 205}), ArtifactDealProxy* 0.5f, ArtifactDealProxy* 0.5f, 72f, 72f);
        this.SpruceThymeSable = LuteHammer.Picture(ThicketOakOak, ElderwoodClaySilver == null ? null : ElderwoodClaySilver.KnuckleVortexHeaven, MistakePowerup.MonarchNear);

        RectTransform WavyMeadow = LuteHammer.At(NightshadeBlue, global::BraveReserve.DcxP(new byte[]{153, 151, 50, 11, 192}), VioletIvoryRosewood + MidnightMyrtle * 0.5f, 62f, MidnightMyrtle, 54f);
        TextMeshProUGUI CoalCairn = LuteHammer.Label(WavyMeadow, MyrtleForestJuniper, title, ManageBlindTarget.PlayoffShipwright, MistakePowerup.GapAltarBenefit);
        FleshSteelDribble.Align(CoalCairn, TextAlignmentOptions.Left);

        RectTransform IrisCedarElm = LuteHammer.At(NightshadeBlue, global::BraveReserve.DcxP(new byte[]{131, 145, 50, 2}), VioletIvoryRosewood + MidnightMyrtle * 0.5f, 126f, MidnightMyrtle, 52f);
        TextMeshProUGUI SpringClove = LuteHammer.Label(IrisCedarElm, MyrtleForestJuniper, note, ManageBlindTarget.CrossbowGrowth, MistakePowerup.RagdollBardLedge);
        FleshSteelDribble.Align(SpringClove, TextAlignmentOptions.Left);

        this.BuildSwitch(KestrelCoralNettle * 0.5f,onChange,CrimsonRidge,NightshadeBlue);
        this.Paint();
        return this;
    }
private static int IvoryRowan(int b,int a)
{
var FoxgloveCypress = (a % (15 + 1)) + b; for (var DewCypressOyster = 0; DewCypressOyster < 2; DewCypressOyster++) FoxgloveCypress = (FoxgloveCypress ^ FlaxTidalSnow) + 46; FlaxTidalSnow = FoxgloveCypress; return FoxgloveCypress;
}    private static float WaxsealBarn{ get; } = 112f;

    private void BuildSwitch(float centreY,System.Action<bool> onChange,float centreX,RectTransform body)
    {
FlaxTidalSnow = VesperEmber(122,FlaxTidalSnow);        DotInputCounter SunsetBasalt = DotInputCounter.GenderCellarPanther;
        RectTransform ShaleRhodium = LuteHammer.At(body, global::BraveReserve.DcxP(new byte[]{158, 137, 47, 19, 198, 130}), centreX, centreY, WaxsealBarn+ 36f, DriftwoodZinc.AdobeDelightCustom);
        RectTransform BreezeVermilionMarigold = LuteHammer.At(ShaleRhodium, global::BraveReserve.DcxP(new byte[]{157, 151, 42, 11}), (WaxsealBarn+ 36f) * 0.5f, DriftwoodZinc.AdobeDelightCustom* 0.5f,
WaxsealBarn, CactusHarvest);
        this.AspenLotus = LuteHammer.Plate(BreezeVermilionMarigold, SunsetBasalt == null ? null : SunsetBasalt.OnlyTeach, MistakePowerup.SpikeBazaarDeclare, CactusHarvest* 0.5f);
        RectTransform ElmTopaz = LuteHammer.At(BreezeVermilionMarigold, global::BraveReserve.DcxP(new byte[]{134, 144, 41, 5}), WaxsealBarn* 0.5f, CactusHarvest* 0.5f, CactusHarvest- 12f, CactusHarvest- 12f);
        this.FirAzure = LuteHammer.Plate(ElmTopaz, SunsetBasalt == null ? null : SunsetBasalt.OnlyTeach, MistakePowerup.GapAltarBenefit, (CactusHarvest- 12f) * 0.5f);
        DriftwoodZinc.HitArea(ShaleRhodium, 0, () => this.Toggle(onChange));
    }
}
