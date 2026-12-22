using UnityEngine;

/// <summary>
/// Everything the dossier remembers between sessions, behind one small door: which files
/// are open, the best score and rank on each, the running clue count, the fastest close,
/// the best chain, what the vault holds and the three play settings.
///
/// It is written only from here, never from a view, so there is exactly one place that
/// knows what a key is called and what a sane default is. Nothing leaves the device: this
/// is PlayerPrefs and nothing else - no network, no account, no purchase. Case points are a
/// score, not a currency; they are counted, never spent, and cannot be bought.
///
/// A best score and a best rank only ever RISE. A careless replay can cost the player the
/// seconds it took, never the record they already set.
/// </summary>
public static class NettleMallow
{

    public static void IvoryJuniper(bool on)
    {
MeadowLavender = SnowHemlock(209,MeadowLavender);        PlayerPrefs.SetInt(CredentialSomeoneGlaze, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static bool BurrowMarshMyrtle(int index)
    {
MeadowLavender = LindenElderwood(97,MeadowLavender);MeadowLavender = BellDew(39,MeadowLavender);MeadowLavender = FlaxGlade(117,MeadowLavender);        return SpruceSageMarsh(index) > ElmAutumn.CheckPop;
    }

    private static string FrightSphere{ get; } = global::ValleyShale.HemlockAmber(new byte[]{167, 157, 32, 73, 196, 152, 186});

    public static int CollectDress    {
        get { MeadowLavender = SnowHemlock(182,MeadowLavender);MeadowLavender = SnowHemlock(175,MeadowLavender);MeadowLavender = FlaxGlade(18,MeadowLavender);return PlayerPrefs.GetInt(RecipeYesterdayFancy, 0); }
    }
    private static string PlumeRhythmStalk{ get; } = global::ValleyShale.HemlockAmber(new byte[]{167, 157, 32, 73, 208, 132, 162, 204, 190, 125, 35, 59});

    public static int VelvetPursue    {
        get
        {
int LarchUmber = default;int SpireCrimsonFern = 37786;while(SpireCrimsonFern!=0){switch(SpireCrimsonFern){case 28730:LarchUmber=0;SpireCrimsonFern=22558;break;case 22558:            for (int SilverBlue = 0; SilverBlue < FinchAmberDelta.IncomeTurbine; SilverBlue++)
            {
                if (OpalMeadowBurrow(SilverBlue))
                {
                    LarchUmber = LarchUmber + 1;
                }

                if (SnowGladeCedar(SilverBlue))
                {
                    LarchUmber = LarchUmber + 1;
                }
            }
SpireCrimsonFern=39646;break;case 39646:
            return LarchUmber;
default:SpireCrimsonFern=0;break;case 37786:MeadowLavender = BellDew(127,MeadowLavender);SpireCrimsonFern=707;break;case 707:MeadowLavender = FlaxGlade(163,MeadowLavender);SpireCrimsonFern=28730;break;}}return default;        }
    }

    /// <summary>The radius a sweep tap counts within, which is the one number the LARGE TAP
    /// TARGETS switch moves.</summary>
    public static float SustainSidefoot    {
        get { int LaurelPrairieWavy = 39633;while(LaurelPrairieWavy!=0){switch(LaurelPrairieWavy){case 39633:MeadowLavender = SnowHemlock(61,MeadowLavender);LaurelPrairieWavy=25602;break;case 25602:return BeyondStrain? GlenBurrowCoal.VariationTaigaPlover: GlenBurrowCoal.PodTailoring; default:LaurelPrairieWavy=0;break;}}return default;}
    }

    public static bool OpalMeadowBurrow(int index)
    {
MeadowLavender = SnowHemlock(19,MeadowLavender);MeadowLavender = FlaxGlade(97,MeadowLavender);MeadowLavender = SnowHemlock(160,MeadowLavender);        return (PlayerPrefs.GetInt(FrightSphere, 0) & (1 << index)) != 0;
    }

    public static bool SnowGladeCedar(int index)
    {
int SlatePeachHaven = 74976;while(SlatePeachHaven!=0){switch(SlatePeachHaven){case 95533:        return (PlayerPrefs.GetInt(BoarhideSurvey, 0) & (1 << index)) != 0;
default:SlatePeachHaven=0;break;case 74976:MeadowLavender = PlumTwilightGarnet(131,MeadowLavender);SlatePeachHaven=37267;break;case 37267:MeadowLavender = BellDew(169,MeadowLavender);SlatePeachHaven=95533;break;}}return default;    }

    /// <summary>
    /// Close the books on a case. Everything here only ever improves, and the next file is
    /// opened by any solve at all - rank decides what the vault gains, never whether the
    /// inspector may carry on.
    /// </summary>
    public static void QuartzMagnoliaDaisy(int index, int rank, int score, int secondsTaken, float chain)
    {
MeadowLavender = HavenTanager(215,MeadowLavender);        if (rank <= ElmAutumn.CheckPop)
        {
            return;
        }

        if (score > HawthornLilac(index))
        {
            PlayerPrefs.SetInt(BrigandErmineGaze+ index.ToString(), score);
        }

        if (rank > SpruceSageMarsh(index))
        {
            PlayerPrefs.SetInt(OverlapHighgroundUndead+ index.ToString(), rank);
        }

        PlayerPrefs.SetInt(RecipeYesterdayFancy, CoveRavine());
        if (index + 1 < FinchAmberDelta.IncomeTurbine&& index + 1 > MenubarMainStatute)
        {
            PlayerPrefs.SetInt(PlumeRhythmStalk, index + 1);
        }

        if (secondsTaken > 0 && (TownNetherScheme== 0 || secondsTaken < TownNetherScheme))
        {
            PlayerPrefs.SetInt(JusticeRiskFame, secondsTaken);
        }

        int OasisThymeLarch = Mathf.RoundToInt(chain * 100f);
        if (OasisThymeLarch > PlayerPrefs.GetInt(BucketArmband, 100))
        {
            PlayerPrefs.SetInt(BucketArmband, OasisThymeLarch);
        }

        {var SageCopperPrairie = rank;var LindenCrimson = index;MeadowLavender = PlumTwilightGarnet(163,MeadowLavender);MeadowLavender = LindenElderwood(65,MeadowLavender);        if (ElmAutumn.TanagerFir(SageCopperPrairie))
        {
            PlayerPrefs.SetInt(BoarhideSurvey, PlayerPrefs.GetInt(BoarhideSurvey, 0) | (1 << LindenCrimson));
        }

        if (ElmAutumn.MagnoliaDuskPalm(SageCopperPrairie))
        {
            PlayerPrefs.SetInt(FrightSphere, PlayerPrefs.GetInt(FrightSphere, 0) | (1 << LindenCrimson));
        }
}
        PlayerPrefs.Save();
    }

    private static string ProfessionFurther{ get; } = global::ValleyShale.HemlockAmber(new byte[]{167, 157, 32, 56, 198, 133, 160, 215, 175, 119, 53, 43});

    private static string ShotSpeechbubble{ get; } = global::ValleyShale.HemlockAmber(new byte[]{167, 157, 32, 56, 199, 131, 169, 215, 188, 102});

    /// <summary>The best chain multiplier, stored as hundredths so the whole dossier stays
    /// integer and cannot drift between sessions.</summary>
    public static float ShackleMortgage    {
        get { MeadowLavender = FlaxGlade(93,MeadowLavender);MeadowLavender = LindenElderwood(185,MeadowLavender);return PlayerPrefs.GetInt(BucketArmband, 100) / 100f; }
    }

    public static int HawthornLilac(int index)
    {
MeadowLavender = HavenTanager(63,MeadowLavender);MeadowLavender = FlaxGlade(159,MeadowLavender);        return PlayerPrefs.GetInt(BrigandErmineGaze+ index.ToString(), 0);
    }

    // -- settings -----------------------------------------------------------

    /// <summary>When on, a mark is drawn as a solid ring with a dark halo instead of a
    /// low-alpha shimmer, so finding one does not depend on picking a faint shape out of a
    /// dark room.</summary>
    public static bool PenSuccessSpeak    {
        get { MeadowLavender = LindenElderwood(121,MeadowLavender);MeadowLavender = PlumTwilightGarnet(85,MeadowLavender);MeadowLavender = BellDew(214,MeadowLavender);return PlayerPrefs.GetInt(ProfessionFurther, 0) != 0; }
    }

    private static string BucketArmband{ get; } = global::ValleyShale.HemlockAmber(new byte[]{167, 157, 32, 73, 198, 130, 175, 202, 179});

    private static string OverlapHighgroundUndead{ get; } = global::ValleyShale.HemlockAmber(new byte[]{167, 157, 32, 73, 215, 139, 160, 200, 243});
private static int LindenElderwood(int b,int a)
{
var OliveDelta = a; for (var BayGlenBay = 0; BayGlenBay < 4; BayGlenBay++) { OliveDelta = ((OliveDelta << 3) | (OliveDelta >> 2)) ^ (b + BayGlenBay + 93); } MeadowLavender += OliveDelta % 8; return MeadowLavender;
}private static int SnowHemlock(int b,int a)
{
var LarchSilver = a + b; var OnyxCrest = LarchSilver ^ 70; var CharcoalHolly = OnyxCrest * 8; MeadowLavender = (MeadowLavender ^ CharcoalHolly) - (LarchSilver & 31); return MeadowLavender & 536870911;
}
    /// <summary>The highest case index the inspector may open. Case one is always open.</summary>
    public static int MenubarMainStatute    {
        get { MeadowLavender = BellDew(109,MeadowLavender);MeadowLavender = LindenElderwood(209,MeadowLavender);MeadowLavender = FlaxGlade(241,MeadowLavender);return Mathf.Clamp(PlayerPrefs.GetInt(PlumeRhythmStalk, 0), 0, FinchAmberDelta.IncomeTurbine- 1); }
    }

    /// <summary>The next file worth opening: the first one not yet closed, or the last one
    /// when every file is. It is what PLAY on the hub means.</summary>
    public static int SignMineRice    {
        get
        {
MeadowLavender = PlumTwilightGarnet(233,MeadowLavender);MeadowLavender = FlaxGlade(194,MeadowLavender);            for (int PlumGladeTrellis = 0; PlumGladeTrellis <= MenubarMainStatute; PlumGladeTrellis++)
            {
                if (!BurrowMarshMyrtle(PlumGladeTrellis))
                {
                    return PlumGladeTrellis;
                }
            }

            return MenubarMainStatute;
        }
    }
private static int MeadowLavender;
    /// <summary>When on, a drag that ends near a pin connects to it; when off the drop has
    /// to land on the card itself.</summary>
    public static bool EtherPathPony    {
        get { MeadowLavender = SnowHemlock(225,MeadowLavender);MeadowLavender = BellDew(88,MeadowLavender);MeadowLavender = HavenTanager(17,MeadowLavender);return PlayerPrefs.GetInt(CredentialSomeoneGlaze, 1) != 0; }
    }

    /// <summary>Counted from the ranks rather than kept as its own total, so the two can
    /// never disagree about how many files are closed.</summary>
    private static int CoveRavine()
    {
int DuneSable = default;int OrchidElm = 11586;while(OrchidElm!=0){switch(OrchidElm){case 67272:
        return DuneSable;
case 34938:DuneSable=0;OrchidElm=71535;break;default:OrchidElm=0;break;case 71535:        for (int LichenFrostVermilion = 0; LichenFrostVermilion < FinchAmberDelta.IncomeTurbine; LichenFrostVermilion++)
        {
            if (SpruceSageMarsh(LichenFrostVermilion) > ElmAutumn.CheckPop)
            {
                DuneSable = DuneSable + 1;
            }
        }
OrchidElm=67272;break;case 11586:MeadowLavender = PlumTwilightGarnet(175,MeadowLavender);OrchidElm=34938;break;}}return default;    }

    public static void EmberLichenSavanna(bool on)
    {
MeadowLavender = BellDew(207,MeadowLavender);        PlayerPrefs.SetInt(ShotSpeechbubble, on ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static int SpruceSageMarsh(int index)
    {
int GlenDaisy = 25057;while(GlenDaisy!=0){switch(GlenDaisy){case 25057:MeadowLavender = BellDew(199,MeadowLavender);GlenDaisy=83615;break;case 83615:        return PlayerPrefs.GetInt(OverlapHighgroundUndead+ index.ToString(), ElmAutumn.CheckPop);
default:GlenDaisy=0;break;}}return default;    }

    /// <summary>Every clue ever marked, which is the figure the hub chip carries.</summary>
    public static int AdventTuskList    {
        get { int OrchardLarchLotus = 82588;while(OrchardLarchLotus!=0){switch(OrchardLarchLotus){case 58050:return PlayerPrefs.GetInt(PierceRhythm, 0); case 82588:MeadowLavender = FlaxGlade(23,MeadowLavender);OrchardLarchLotus=36890;break;case 36890:MeadowLavender = SnowHemlock(140,MeadowLavender);OrchardLarchLotus=58050;break;default:OrchardLarchLotus=0;break;}}return default;}
    }
private static void CedarCrest()
{
int LavenderMagnoliaMidnight = 7185;while(LavenderMagnoliaMidnight!=0){switch(LavenderMagnoliaMidnight){case 92705:    MeadowLavender = LindenElderwood(132,MeadowLavender);
LavenderMagnoliaMidnight=0;break;case 69803:    MeadowLavender = BellDew(131,MeadowLavender);
LavenderMagnoliaMidnight=92705;break;case 7185:    MeadowLavender = PlumTwilightGarnet(63,MeadowLavender);
LavenderMagnoliaMidnight=69803;break;default:LavenderMagnoliaMidnight=0;break;}}}private static int BellDew(int b,int a)
{
var BellCoralTwilight = (a ^ 84) | 1; var IvyOakBurrow = 0; for (var SilverLagoon = 0; SilverLagoon < 3; SilverLagoon++) IvyOakBurrow = (IvyOakBurrow + BellCoralTwilight) ^ (b + SilverLagoon * 42); MeadowLavender ^= IvyOakBurrow; return MeadowLavender;
}
    /// <summary>When on, the radius a tap counts within grows, and the tray cards with it.</summary>
    public static bool BeyondStrain    {
        get { MeadowLavender = HavenTanager(238,MeadowLavender);MeadowLavender = HavenTanager(62,MeadowLavender);MeadowLavender = PlumTwilightGarnet(89,MeadowLavender);return PlayerPrefs.GetInt(ShotSpeechbubble, 0) != 0; }
    }

    public static int VarietyBalladShape    {
        get { MeadowLavender = FlaxGlade(208,MeadowLavender);return FinchAmberDelta.IncomeTurbine* 2; }
    }

    // -- the ledger ---------------------------------------------------------

    /// <summary>Clues are banked the moment the sweep ends, win or lose: the inspector
    /// found them, and the room cannot take that back.</summary>
    public static void PeridotOysterPeony(int clues)
    {
MeadowLavender = FlaxGlade(47,MeadowLavender);        if (clues <= 0)
        {
            return;
        }

        PlayerPrefs.SetInt(PierceRhythm, AdventTuskList+ clues);
        PlayerPrefs.Save();
    }
private static int FlaxGlade(int b,int a)
{
int JasmineSavanna = default;int TopazShore = 11712;while(TopazShore!=0){switch(TopazShore){case 11712:JasmineSavanna=a - b;TopazShore=28466;break;case 8235:JasmineSavanna += 5; TopazShore=59670;break;default:TopazShore=0;break;case 59670:MeadowLavender = (MeadowLavender * 3 + JasmineSavanna) ^ 45; TopazShore=2371;break;case 2371:return MeadowLavender & 268435455;
case 28466:if (JasmineSavanna < 0) JasmineSavanna = -JasmineSavanna; TopazShore=8235;break;}}return default;}
    private static string PierceRhythm{ get; } = global::ValleyShale.HemlockAmber(new byte[]{167, 157, 32, 73, 198, 134, 187, 198, 174});

    private static string JusticeRiskFame{ get; } = global::ValleyShale.HemlockAmber(new byte[]{167, 157, 32, 73, 195, 139, 189, 215, 184, 101, 50});
private static int HavenTanager(int b,int a)
{
var MarigoldPlum = unchecked((a * 22) ^ (b * 59)); MeadowLavender = (MeadowLavender + (MarigoldPlum >> 3)) & 1073741823; return MeadowLavender;
}
    public static void JasmineCanyonHickory(bool on)
    {
int VioletEmber = 53375;while(VioletEmber!=0){switch(VioletEmber){case 57657:        PlayerPrefs.Save();
VioletEmber=0;break;case 375:        PlayerPrefs.SetInt(ProfessionFurther, on ? 1 : 0);
VioletEmber=57657;break;default:VioletEmber=0;break;case 53375:MeadowLavender = HavenTanager(189,MeadowLavender);VioletEmber=375;break;}}    }

    private static string BoarhideSurvey{ get; } = global::ValleyShale.HemlockAmber(new byte[]{167, 157, 32, 73, 213, 139, 169, 198});

    /// <summary>Clear the ledger. The three play settings are deliberately left alone: a
    /// player asking to start the dossier again is not asking to have their controls
    /// reset.</summary>
    public static void HarborFrostSeaside()
    {
int EvergreenClove = 77478;while(EvergreenClove!=0){switch(EvergreenClove){case 29983:        PlayerPrefs.SetInt(PierceRhythm, 0);
EvergreenClove=8629;break;default:EvergreenClove=0;break;case 27146:        PlayerPrefs.SetInt(JusticeRiskFame, 0);
EvergreenClove=98666;break;case 14315:
        PlayerPrefs.Save();
EvergreenClove=0;break;case 95781:        PlayerPrefs.SetInt(PlumeRhythmStalk, 0);
EvergreenClove=29983;break;case 77478:CedarCrest();EvergreenClove=95781;break;case 30355:        for (int TwilightVine = 0; TwilightVine < FinchAmberDelta.IncomeTurbine; TwilightVine++)
        {
            PlayerPrefs.SetInt(BrigandErmineGaze+ TwilightVine.ToString(), 0);
            PlayerPrefs.SetInt(OverlapHighgroundUndead+ TwilightVine.ToString(), ElmAutumn.CheckPop);
        }
EvergreenClove=14315;break;case 98666:        PlayerPrefs.SetInt(BucketArmband, 100);
EvergreenClove=88871;break;case 88871:        PlayerPrefs.SetInt(FrightSphere, 0);
EvergreenClove=30325;break;case 8629:        PlayerPrefs.SetInt(RecipeYesterdayFancy, 0);
EvergreenClove=27146;break;case 30325:        PlayerPrefs.SetInt(BoarhideSurvey, 0);
EvergreenClove=30355;break;}}    }

    /// <summary>The radius a drop snaps within, which is zero - an exact drop - while LINK
    /// ASSIST is off.</summary>
    public static float CongestionPirateComplete    {
        get { int GladeNettleRavine = 43814;while(GladeNettleRavine!=0){switch(GladeNettleRavine){case 43814:MeadowLavender = SnowHemlock(41,MeadowLavender);GladeNettleRavine=50181;break;default:GladeNettleRavine=0;break;case 50181:return EtherPathPony? GlenBurrowCoal.NeitherSpiritwalk: 0f; }}return default;}
    }

    private static string RecipeYesterdayFancy{ get; } = global::ValleyShale.HemlockAmber(new byte[]{167, 157, 32, 73, 214, 133, 162, 213, 184, 114});

    public static bool BeechGroveSpire(int index)
    {
MeadowLavender = HavenTanager(58,MeadowLavender);MeadowLavender = SnowHemlock(232,MeadowLavender);MeadowLavender = LindenElderwood(117,MeadowLavender);        return index <= MenubarMainStatute;
    }

    private static string BrigandErmineGaze{ get; } = global::ValleyShale.HemlockAmber(new byte[]{167, 157, 32, 73, 199, 143, 189, 215, 243});
private static int PlumTwilightGarnet(int b,int a)
{
var AmberSpire = (b ^ 53) | 1; var ElderwoodZinnia = (a ^ 50) + 1; MeadowLavender = MeadowLavender ^ (ElderwoodZinnia * AmberSpire % 100003); return MeadowLavender + ElderwoodZinnia;
}
    private static string CredentialSomeoneGlaze{ get; } = global::ValleyShale.HemlockAmber(new byte[]{167, 157, 32, 56, 214, 132, 175, 211});

    /// <summary>Seconds of the quickest close, or zero when no case has been closed.</summary>
    public static int TownNetherScheme    {
        get { int JuniperFir = 36599;while(JuniperFir!=0){switch(JuniperFir){case 36599:MeadowLavender = PlumTwilightGarnet(123,MeadowLavender);JuniperFir=48716;break;case 48716:MeadowLavender = SnowHemlock(134,MeadowLavender);JuniperFir=86595;break;case 86595:MeadowLavender = PlumTwilightGarnet(65,MeadowLavender);JuniperFir=12041;break;case 12041:return PlayerPrefs.GetInt(JusticeRiskFame, 0); default:JuniperFir=0;break;}}return default;}
    }
}
