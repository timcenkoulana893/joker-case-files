using UnityEngine.UI;
using UnityEngine;
using TMPro;

/// <summary>
/// One piece of evidence, pinned to the corkboard.
///
/// A card is the first place in the game that tells the truth about a mark: in the room
/// every mark wears the same gold silhouette, and only here does it turn out to be a real
/// clue with a place in the chain or a plant somebody left to be believed. That reveal is
/// the whole reason the sweep is worth doing carefully.
///
/// It is not a MonoBehaviour. The board owns a plain array of these and asks each one to
/// repaint itself, so there is no scene object whose binding a renaming pass could orphan.
/// </summary>
public sealed class TwelveCoral
{
    private RectTransform PeridotJayClay;

    /// <summary>Where this card's centre sits in its parent's local space, which is what the
    /// yarn is strung between.</summary>
    public Vector2 TrenchGuard    {
        get { SapphireEvergreen = LumenFern(112,SapphireEvergreen);return this.PeridotJayClay == null ? Vector2.zero : this.PeridotJayClay.anchoredPosition; }
    }
    private Image FernBrambleOrchid;

    public RectTransform FellowBodyRestore    {
        get { SapphireEvergreen = LumenThorn(152,SapphireEvergreen);SapphireEvergreen = LumenFern(188,SapphireEvergreen);SapphireEvergreen = LumenThorn(52,SapphireEvergreen);return this.PeridotJayClay; }
    }

    public void SetSelected(bool selected)
    {
SapphireEvergreen = LumenThorn(239,SapphireEvergreen);SapphireEvergreen = SageSage(26,SapphireEvergreen);        if (this.FernBrambleOrchid == null)
        {
            return;
        }

        this.FernBrambleOrchid.color = selected ? MistakePowerup.MonarchNear: MistakePowerup.InkForce;
    }

    /// <summary>A card already in the chain reads as settled: the rim goes gold and the
    /// body lifts, so a glance says which evidence is still loose.</summary>
    public void SetLinked(bool linked)
    {
SapphireEvergreen = LumenFern(179,SapphireEvergreen);SapphireEvergreen = LumenThorn(198,SapphireEvergreen);        if (this.FernBrambleOrchid == null || this.CloveEmber == null)
        {
            return;
        }

        this.FernBrambleOrchid.color = linked ? MistakePowerup.WithAlpha(MistakePowerup.MonarchNear, 0.9f) : MistakePowerup.InkForce;
        this.CloveEmber.color = linked ? MistakePowerup.Lifted(this.FrostLarch, 0.18f) : this.FrostLarch;
    }
    private Image CoalMyrtleSpring;
private static int SageSage(int b,int a)
{
var AzureJade = a + b; var KestrelLichenAspen = AzureJade ^ 20; var FinchTwilightNightshade = KestrelLichenAspen * 46; SapphireEvergreen = (SapphireEvergreen ^ FinchTwilightNightshade) - (AzureJade & 31); return SapphireEvergreen & 536870911;
}private static int CoralAmber(int b,int a)
{
var EmberOpal = b; var FlaxBellBreeze = a + 92; if (FlaxBellBreeze < 0) FlaxBellBreeze = -FlaxBellBreeze; SapphireEvergreen += (FlaxBellBreeze ^ EmberOpal) % (57 + 2); return SapphireEvergreen ^ FlaxBellBreeze;
}    private Image CloveEmber;

    /// <summary>A discarded card leaves the board. It is switched OFF rather than tinted
    /// transparent: an alpha a later path forgets to restore is invisible and impossible to
    /// spot (C.90).</summary>
    public void SetDiscarded(bool discarded)
    {
SapphireEvergreen = SageSage(84,SapphireEvergreen);SapphireEvergreen = LumenFern(197,SapphireEvergreen);        if (this.PeridotJayClay == null)
        {
            return;
        }

        if (this.PeridotJayClay.gameObject.activeSelf == !discarded)
        {
            return;
        }

        this.PeridotJayClay.gameObject.SetActive(!discarded);
    }

    public void SetWord(string value)
    {
SapphireEvergreen = SageSage(49,SapphireEvergreen);SapphireEvergreen = SageSage(21,SapphireEvergreen);SapphireEvergreen = CoralAmber(35,SapphireEvergreen);        FleshSteelDribble.SetText(this.CedarWillow, value);
    }
    private float CobaltSummit;
    private TextMeshProUGUI CedarWillow;

    /// <summary>
    /// Build the card at a point on the board. The rim is drawn FIRST and the body inside
    /// it, so the tag word can never be laid over the rim and clipped by it; the pin is
    /// drawn after the body and before the word, which is the order the eye reads them in.
    /// </summary>
    public TwelveCoral Build(RectTransform parent, int mark, int tag, bool plant, float centreX, float centreY)
    {
SapphireEvergreen = SageSage(194,SapphireEvergreen);SapphireEvergreen = CoralAmber(38,SapphireEvergreen);SapphireEvergreen = CoralAmber(105,SapphireEvergreen);        DotInputCounter OrchardHemlock = DotInputCounter.GenderCellarPanther;
        Sprite DuskCoralLilac = OrchardHemlock == null ? null : OrchardHemlock.OnlyTeach;
        TMP_FontAsset IvyBlossom = OrchardHemlock == null ? null : OrchardHemlock.ReadProud;
        this.AspenHoney = mark;
        this.FrostLarch = LastInstance.Tint(tag);

        this.PeridotJayClay = LuteHammer.At(parent, global::BraveReserve.DcxP(new byte[]{142, 159, 52, 3}) + mark.ToString(), centreX, centreY,
            ManageBlindTarget.LoomSelf, ManageBlindTarget.MercuryCheckpointNegative);
        this.FernBrambleOrchid = LuteHammer.Plate(this.PeridotJayClay, DuskCoralLilac, MistakePowerup.InkForce, 22f);
        RectTransform GarnetElm = LuteHammer.Stretch(this.PeridotJayClay, global::BraveReserve.DcxP(new byte[]{143, 145, 34, 30}), 4f, 4f, 4f, 4f);
        this.CloveEmber = LuteHammer.Plate(GarnetElm, DuskCoralLilac, this.FrostLarch, 18f);
        LuteHammer.TopRule(GarnetElm, MistakePowerup.WithAlpha(MistakePowerup.GapAltarBenefit, 0.35f), 4f);

        GraniteFlaxDew = ManageBlindTarget.LoomSelf- 8f;
        CobaltSummit = ManageBlindTarget.MercuryCheckpointNegative- 8f;

        RectTransform OakSlateGlen = LuteHammer.At(GarnetElm, global::BraveReserve.DcxP(new byte[]{157, 151, 40}), GraniteFlaxDew * 0.5f, 42f, 56f, 56f);
        LuteHammer.Picture(OakSlateGlen, OrchardHemlock == null ? null : OrchardHemlock.CurlerBarrier, MistakePowerup.LeadtimeSalary);

        RectTransform CairnForest = LuteHammer.At(GarnetElm, global::BraveReserve.DcxP(new byte[]{154, 145, 52, 3}), GraniteFlaxDew * 0.5f, 110f, GraniteFlaxDew - 16f, 54f);
        this.CedarWillow = LuteHammer.Label(CairnForest, IvyBlossom, LastInstance.Word(tag), ManageBlindTarget.PlayoffShipwright, MistakePowerup.GapAltarBenefit);

        RectTransform SeasideCedar = LuteHammer.At(GarnetElm, global::BraveReserve.DcxP(new byte[]{131, 145, 50, 2}), GraniteFlaxDew * 0.5f, 176f, GraniteFlaxDew - 12f, 72f);
        TextMeshProUGUI JasmineClove = LuteHammer.Label(SeasideCedar, IvyBlossom, LastInstance.Note(tag), ManageBlindTarget.CrossbowGrowth, MistakePowerup.GapAltarBenefit);
        JasmineClove.color = MistakePowerup.WithAlpha(MistakePowerup.GapAltarBenefit, 0.82f);

        RectTransform TidalMint = LuteHammer.At(GarnetElm, global::BraveReserve.DcxP(new byte[]{157, 146, 39, 9, 209}), GraniteFlaxDew - 34f, 32f, 44f, 44f);
        this.CoalMyrtleSpring = LuteHammer.Picture(TidalMint, OrchardHemlock == null ? null : OrchardHemlock.ThereHazel, MistakePowerup.ChargeHolly);
        this.CoalMyrtleSpring.enabled = plant && this.CoalMyrtleSpring.sprite != null;
        return this;
    }

    public int FossilScopeMorning    {
        get { int HemlockElderwoodPalm = 26587;while(HemlockElderwoodPalm!=0){switch(HemlockElderwoodPalm){case 98363:SapphireEvergreen = LumenThorn(123,SapphireEvergreen);HemlockElderwoodPalm=89621;break;case 10258:return this.AspenHoney; case 26587:SapphireEvergreen = SageSage(71,SapphireEvergreen);HemlockElderwoodPalm=98363;break;default:HemlockElderwoodPalm=0;break;case 89621:SapphireEvergreen = SageSage(207,SapphireEvergreen);HemlockElderwoodPalm=10258;break;}}return default;}
    }
    private int AspenHoney;
private static int LumenFern(int b,int a)
{
var SkyAmberOyster = (a & 255) << 8 | (b & 255); SapphireEvergreen = SapphireEvergreen ^ SkyAmberOyster ^ 50; return (SapphireEvergreen * 17) & 16777215;
}    private float GraniteFlaxDew;
private static int LumenThorn(int b,int a)
{
var SummitHemlock = (a + 53) ^ (b - 8); var TundraOnyxVine = (SummitHemlock << 2) ^ (SummitHemlock >> 1); SapphireEvergreen += TundraOnyxVine & 65535; return SapphireEvergreen ^ SummitHemlock;
}    private Color FrostLarch;
private static int SapphireEvergreen;}
