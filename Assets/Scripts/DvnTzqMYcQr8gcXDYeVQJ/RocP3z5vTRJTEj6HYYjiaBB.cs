using TMPro;
using UnityEngine;

/// <summary>
/// A card raised over the screen that owns it: the case pause, the case closed, the case
/// gone cold, and the question a dossier reset asks before it erases anything.
///
/// Modality is bought with a touch LAYER rather than with a flag: the card registers its
/// keys one layer above everything under it, and PointerRouter only ever picks from the
/// highest live layer, so the screen beneath becomes unreachable the moment the card opens
/// and reachable again the moment it closes. There is no state for a path to forget to
/// clear.
///
/// The scrim is a graphic like any other and does NOT block anything by itself - it is
/// there so the card reads as being in front, which a screenshot has to show.
///
/// Every row position comes out of ONE arithmetic, exposed as statics, so the layout mirror
/// and the capture scenario read the row they tap out of the code that draws it instead of
/// out of a second copy of the same numbers.
/// </summary>
public sealed class SlateDewTwilight
{
private static int FoxgloveBark(int b,int a)
{
var SorrelDuneSlate = a + b; var IvyCloveHawthorn = SorrelDuneSlate ^ 40; var TundraGroveAspen = IvyCloveHawthorn * 48; ThymeRapid = (ThymeRapid ^ TundraGroveAspen) - (SorrelDuneSlate & 31); return ThymeRapid & 536870911;
}
    private void MapleSableCedar(RectTransform cardBody,System.Action<int> onKey,float centre,string[] keys)
    {
ThymeRapid = VioletDaisy(190,ThymeRapid);ThymeRapid = ThicketSnow(97,ThymeRapid);        float CharcoalIvyVine = TideShawlWillow- HungerGear* 1.4f;
        for (int TwilightRhodiumFrost = 0; TwilightRhodiumFrost < keys.Length; TwilightRhodiumFrost++)
        {
            RectTransform BlossomOakLilac = MyrtleJasmineElm.OakQuartz(cardBody, global::ValleyShale.HemlockAmber(new byte[]{134, 155, 63}) + TwilightRhodiumFrost.ToString(), centre,
                LagoonFernClay(StormPurse+ TwilightRhodiumFrost), CharcoalIvyVine, TabletGroveCrime);
            int CanyonDune = TwilightRhodiumFrost;
            if (TwilightRhodiumFrost == 0)
            {
                DaisySnowBay.DaisyPine(BlossomOakLilac, keys[TwilightRhodiumFrost], GlenBurrowCoal.MatrixHub, ButterPelletFlex, () => onKey(CanyonDune));
                continue;
            }

            DaisySnowBay.SpireCanyon(BlossomOakLilac, keys[TwilightRhodiumFrost], GlenBurrowCoal.MatrixHub, ButterPelletFlex, () => onKey(CanyonDune));
        }
    }

    private static float WickVioletEgg{ get; } = 3f;

    private void SageLindenWalnut()
    {
global::TrellisMarsh SummitRavineBirch = default;int ThymeZinniaPeony = 51250;while(ThymeZinniaPeony!=0){switch(ThymeZinniaPeony){case 58639:
        MyrtleJasmineElm.Clear(this.SpruceGlade);
ThymeZinniaPeony=0;break;case 51250:ThymeRapid = ThicketSnow(221,ThymeRapid);ThymeZinniaPeony=20966;break;case 20966:        if (this.SpruceGlade == null)
        {
            return;
        }
ThymeZinniaPeony=83041;break;case 49206:        if (SummitRavineBirch != null)
        {
            SummitRavineBirch.CardinalLilac(this.SpruceGlade);
        }
ThymeZinniaPeony=58639;break;default:ThymeZinniaPeony=0;break;case 83041:SummitRavineBirch=TrellisMarsh.CreateParryDread;ThymeZinniaPeony=49206;break;}}    }

    internal RectTransform SpruceGlade;
private static int ThymeRapid;
    private static float TabletGroveCrime{ get; } = 136f;

    /// <summary>
    /// Raise a card with a header, a body line, one extra line and up to three keys. The
    /// card is rebuilt each time rather than reused: a pause and a closed case are
    /// different cards, and a reused one is how a pause ends up wearing the caption of a
    /// win.
    /// </summary>
    public void Show(string header, string body, string extra, Color headerTint,
                     string[] keys, System.Action<int> onKey)
    {
global::UnityEngine.RectTransform CopperFrost = default;global::UnityEngine.RectTransform OrchidOak = default;global::TMPro.TMP_FontAsset ShaleTanager = default;float MarshMagnolia = default;global::UnityEngine.RectTransform SnowFern = default;int ObsidianPalmOnyx = 80115;global::ShoreSunset CairnRhodiumSpire = default;global::UnityEngine.RectTransform VermilionThyme = default;float SableJadeKestrel = default;global::UnityEngine.RectTransform CardinalHemlock = default;while(ObsidianPalmOnyx!=0){switch(ObsidianPalmOnyx){case 59639:        this.SpruceGlade.SetAsLastSibling();
ObsidianPalmOnyx=0;break;case 71897:        MyrtleJasmineElm.ShaleCharcoalElm(SnowFern, ShaleTanager, extra, GlenBurrowCoal.PlayoffShipwright, ZinniaCoral.RagdollBardLedge);
ObsidianPalmOnyx=61679;break;case 44657:        if (this.SpruceGlade == null || keys == null)
        {
            return;
        }
ObsidianPalmOnyx=99689;break;case 10259:CairnRhodiumSpire=ShoreSunset.GenderCellarPanther;ObsidianPalmOnyx=67604;break;case 81233:CardinalHemlock=MyrtleJasmineElm.OakQuartz(OrchidOak, global::ValleyShale.HemlockAmber(new byte[]{143, 145, 34, 30}), SableJadeKestrel, LagoonFernClay(1), MarshMagnolia, SheepLoop);ObsidianPalmOnyx=66637;break;case 99689:
        this.SageLindenWalnut();
ObsidianPalmOnyx=10259;break;case 31095:VermilionThyme=MyrtleJasmineElm.BlossomGranite(this.SpruceGlade, global::ValleyShale.HemlockAmber(new byte[]{142, 159, 52, 3}), 0f, 0f, SpeechbubbleFeed, LindenNightshade(keys.Length));ObsidianPalmOnyx=90311;break;case 61679:
        this.MapleSableCedar(OrchidOak,onKey,SableJadeKestrel,keys);
ObsidianPalmOnyx=54883;break;case 73018:SnowFern=MyrtleJasmineElm.OakQuartz(OrchidOak, global::ValleyShale.HemlockAmber(new byte[]{136, 134, 50, 21, 196}), SableJadeKestrel, LagoonFernClay(2), MarshMagnolia, SheathLotusElf);ObsidianPalmOnyx=71897;break;case 94932:        MyrtleJasmineElm.ShaleCharcoalElm(CopperFrost, ShaleTanager, header, GlenBurrowCoal.PurchasePlain, headerTint);
ObsidianPalmOnyx=81233;break;case 8228:CopperFrost=MyrtleJasmineElm.OakQuartz(OrchidOak, global::ValleyShale.HemlockAmber(new byte[]{133, 155, 39, 3, 192, 152}), SableJadeKestrel, LagoonFernClay(0), MarshMagnolia, MusicPing);ObsidianPalmOnyx=94932;break;case 5867:ThymeRapid = VioletDaisy(167,ThymeRapid);ObsidianPalmOnyx=44657;break;default:ObsidianPalmOnyx=0;break;case 54883:
        this.SpruceGlade.gameObject.SetActive(true);
ObsidianPalmOnyx=59639;break;case 66637:        MyrtleJasmineElm.ShaleCharcoalElm(CardinalHemlock, ShaleTanager, body, GlenBurrowCoal.ReportToeTrait, ZinniaCoral.GapAltarBenefit);
ObsidianPalmOnyx=73018;break;case 12284:ThymeRapid = ThicketSnow(115,ThymeRapid);ObsidianPalmOnyx=5867;break;case 67604:ShaleTanager=CairnRhodiumSpire == null ? null : CairnRhodiumSpire.ReadProud;ObsidianPalmOnyx=31095;break;case 60109:MarshMagnolia=TideShawlWillow- HungerGear;ObsidianPalmOnyx=8228;break;case 80115:ThymeRapid = FoxgloveBark(55,ThymeRapid);ObsidianPalmOnyx=12284;break;case 90311:OrchidOak=DaisySnowBay.SeasideSaltOlive(VermilionThyme, 38f);ObsidianPalmOnyx=98575;break;case 98575:SableJadeKestrel=TideShawlWillow* 0.5f;ObsidianPalmOnyx=60109;break;}}    }

    public static float TideShawlWillow    {
        get { int LichenShaleSalt = 98458;while(LichenShaleSalt!=0){switch(LichenShaleSalt){case 98458:ThymeRapid = FoxgloveBark(14,ThymeRapid);LichenShaleSalt=27112;break;default:LichenShaleSalt=0;break;case 27112:return SpeechbubbleFeed- WickVioletEgg* 2f; }}return default;}
    }

    private static float MusicPing{ get; } = 108f;
    /// <summary>Keys on a card register here; everything behind a card is on layer 0.</summary>
    public static int ButterPelletFlex{ get; } = 10;

    /// <summary>The centre of one card row, measured down from the top of the card BODY.
    /// Rows are centred on the body half width, not on the card half width less a padding,
    /// which is how a card ends up drawing every row a padding to the left of centre.</summary>
    public static float LagoonFernClay(int index)
    {
ThymeRapid = FoxgloveBark(98,ThymeRapid);ThymeRapid = VioletDaisy(240,ThymeRapid);        float GroveHaven = HungerGear;
        for (int HavenElderwood = 0; HavenElderwood < index; HavenElderwood++)
        {
            GroveHaven = GroveHaven + TwilightPeridotSlate(HavenElderwood) + SopranoTimewasting;
        }

        return GroveHaven + TwilightPeridotSlate(index) * 0.5f;
    }

    public static float SpeechbubbleFeed{ get; } = 900f;

    /// <summary>Build the card, hidden, as the last child of <paramref name="host"/> so it
    /// is drawn over everything already on that screen.</summary>
    public SlateDewTwilight Init(RectTransform host)
    {
int GladeZinnia = 80399;while(GladeZinnia!=0){switch(GladeZinnia){case 45037:        return this;
case 2021:        MyrtleJasmineElm.SlateTopazRavine(this.SpruceGlade, ZinniaCoral.ShaleHolly(ZinniaCoral.GrainOpponentCombine, 0.78f));
GladeZinnia=68874;break;case 70183:        this.SpruceGlade = MyrtleJasmineElm.GlenThymeBlossom(host, global::ValleyShale.HemlockAmber(new byte[]{128, 145, 34, 6, 201}), 0f, 0f, 0f, 0f);
GladeZinnia=2021;break;default:GladeZinnia=0;break;case 68874:        this.SpruceGlade.gameObject.SetActive(false);
GladeZinnia=45037;break;case 80399:ThymeRapid = ThicketSnow(184,ThymeRapid);GladeZinnia=70183;break;}}return default;    }

    /// <summary>The three fixed rows every card carries before its keys.</summary>
    public static int StormPurse{ get; } = 3;

    /// <summary>Where the card's row <paramref name="index"/> sits on the SCREEN, measured
    /// down from the top of the canvas. The card is centred in the panel, so this is the
    /// one number a capture scenario needs.</summary>
    public static float FinchBell(int keys, int index)
    {
ThymeRapid = OysterHeather(34,ThymeRapid);ThymeRapid = OysterHeather(17,ThymeRapid);        float TanagerHarborOrchid = GlenBurrowCoal.ArmyLose* 0.5f - LindenNightshade(keys) * 0.5f;
        return TanagerHarborOrchid + WickVioletEgg+ LagoonFernClay(index);
    }

    public void Hide()
    {
int GranitePeachCobalt = 76872;while(GranitePeachCobalt!=0){switch(GranitePeachCobalt){case 778:
        this.SageLindenWalnut();
GranitePeachCobalt=81547;break;case 54985:        if (this.SpruceGlade == null)
        {
            return;
        }
GranitePeachCobalt=778;break;case 76872:ThymeRapid = OysterHeather(71,ThymeRapid);GranitePeachCobalt=89656;break;case 89656:ThymeRapid = VioletDaisy(56,ThymeRapid);GranitePeachCobalt=82698;break;case 82698:ThymeRapid = FoxgloveBark(26,ThymeRapid);GranitePeachCobalt=54985;break;default:GranitePeachCobalt=0;break;case 81547:        this.SpruceGlade.gameObject.SetActive(false);
GranitePeachCobalt=0;break;}}    }
private static int ThicketSnow(int b,int a)
{
int RidgeFinch = default;int UmberCloverCrimson = 94295;while(UmberCloverCrimson!=0){switch(UmberCloverCrimson){case 23975:for (var DuneVermilion = 1; DuneVermilion <= 3; DuneVermilion++) RidgeFinch += (RidgeFinch % (DuneVermilion + 17)) ^ ThymeRapid; UmberCloverCrimson=37277;break;case 65405:return RidgeFinch;
default:UmberCloverCrimson=0;break;case 37277:ThymeRapid = RidgeFinch; UmberCloverCrimson=65405;break;case 94295:RidgeFinch=a ^ b ^ 17;UmberCloverCrimson=23975;break;}}return default;}
    private static float SopranoTimewasting{ get; } = 22f;
private static int VioletDaisy(int b,int a)
{
int ElmHarborEbony = 53280;int PineDawnRosewood = default;while(ElmHarborEbony!=0){switch(ElmHarborEbony){case 53280:PineDawnRosewood=b == 0 ? a + 93 : a % b;ElmHarborEbony=40888;break;default:ElmHarborEbony=0;break;case 40888:ThymeRapid ^= PineDawnRosewood + 46; ElmHarborEbony=28785;break;case 28785:return ThymeRapid + PineDawnRosewood;
}}return default;}private static int OysterHeather(int b,int a)
{
var VioletDuneAzure = (a ^ b) & 65535; var MintBoulderRidge = VioletDuneAzure * 28; ThymeRapid = (ThymeRapid ^ MintBoulderRidge) + 32; return MintBoulderRidge ^ ThymeRapid;
}
    private static float SheathLotusElf{ get; } = 86f;

    /// <summary>The height of each row of a card with this many keys, in order.</summary>
    public static float TwilightPeridotSlate(int index)
    {
int ValleyOpalSage = 69769;while(ValleyOpalSage!=0){switch(ValleyOpalSage){case 58097:        if (index == 0)
        {
            return MusicPing;
        }
ValleyOpalSage=79726;break;case 79136:ThymeRapid = FoxgloveBark(182,ThymeRapid);ValleyOpalSage=58097;break;case 60270:
        if (index == 2)
        {
            return SheathLotusElf;
        }
ValleyOpalSage=61269;break;case 69769:ThymeRapid = OysterHeather(140,ThymeRapid);ValleyOpalSage=79136;break;case 61269:
        return TabletGroveCrime;
default:ValleyOpalSage=0;break;case 79726:
        if (index == 1)
        {
            return SheepLoop;
        }
ValleyOpalSage=60270;break;}}return default;    }

    /// <summary>The height a card with this many keys comes out at.</summary>
    public static float LindenNightshade(int keys)
    {
ThymeRapid = ThicketSnow(236,ThymeRapid);ThymeRapid = VioletDaisy(171,ThymeRapid);        int WillowClove = StormPurse+ keys;
        float CopperCanyon = HungerGear* 2f + SopranoTimewasting* (WillowClove - 1);
        for (int TopazBarkElderwood = 0; TopazBarkElderwood < WillowClove; TopazBarkElderwood++)
        {
            CopperCanyon = CopperCanyon + TwilightPeridotSlate(TopazBarkElderwood);
        }

        return CopperCanyon;
    }

    private static float HungerGear{ get; } = 44f;

    public bool MissTombraider    {
        get { ThymeRapid = OysterHeather(105,ThymeRapid);return this.SpruceGlade != null && this.SpruceGlade.gameObject.activeSelf; }
    }

    private static float SheepLoop{ get; } = 110f;
}
