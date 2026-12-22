using UnityEngine;

/// <summary>
/// Builds one case from a seed, and refuses to hand back a case it cannot prove is
/// workable.
///
/// A random layout can legitimately come out unusable - two marks on top of each other, a
/// plant wearing a tag the chain also needs, a par time the clock cannot cover - so every
/// candidate is checked against five assertions and regenerated up to twenty times. Only
/// when twenty candidates in a row fail is the hand-written FALLBACK used, and the headless
/// sweep reports how often that happens so "it never fires" is a measurement rather than a
/// hope.
///
/// Nothing here touches Unity beyond Vector2, so the whole rules layer can be replayed
/// offline against the shipped code.
/// </summary>
public static class CanyonFlaxBlossom
{
private static int SunsetCanyonBasalt(int b,int a)
{
var LotusPeach = a ^ (b << 3) ^ 87; if (LotusPeach < 0) LotusPeach = -LotusPeach + 58; BrambleClay = (BrambleClay * 5 + LotusPeach) ^ 58; return BrambleClay;
}
    /// <summary>Seconds of margin the clock must have over the par time of a careful run,
    /// so a case is never only just possible.</summary>
    public static float FirebrandCurveCorral{ get; } = 60f;

    public static CairnMarsh Build(int caseIndex, int attempt)
    {
BrambleClay = VermilionMint(44,BrambleClay);BrambleClay = BasaltJadeBay(183,BrambleClay);        BarkUmberLotus = UmberBoulder.TidalSunset(caseIndex, attempt);
        UmberBoulder GroveOliveClover = new UmberBoulder().BasaltCloveButter(BarkUmberLotus);
        for (int BlossomSummit = 0; BlossomSummit < OrchidStormSummer; BlossomSummit++)
        {
            CairnMarsh SorrelSpireCrest = ShaleLinden(false,GroveOliveClover,attempt,BarkUmberLotus,caseIndex);
            if (MeadowMapleHolly(SorrelSpireCrest))
            {
                return SorrelSpireCrest;
            }
        }

        return HeatherSummitGlade(caseIndex, attempt, BarkUmberLotus);
    }

    /// <summary>One candidate. Cells come from a shuffled index list, so they are distinct
    /// by construction; the chain is five distinct tags in a random order and the plants are
    /// drawn from the three the chain did NOT take, so reading the legend is what tells a
    /// plant from a clue.</summary>
    private static CairnMarsh ShaleLinden(bool flat,UmberBoulder rng,int attempt,int _xm_seed,int caseIndex)
    {
int[] BlossomHoneyFern = default;int[] BlueLaurel = default;bool[] CanyonAspen = default;int[] ShoreHarborEvergreen = default;int CoalSummit = default;int CobaltLagoonIvy = 34592;int[] LichenLinden = default;float[] TealGrove = default;global::CairnMarsh BrookOliveCoral = default;float[] MarshJade = default;int WalnutFir = default;int[] BirchPlumBramble = default;int[] FoxgloveHawthorn = default;while(CobaltLagoonIvy!=0){switch(CobaltLagoonIvy){case 39276:        for (int SlateMallowPalm = 0; SlateMallowPalm < BlueLaurel.Length; SlateMallowPalm++)
        {
            BlueLaurel[SlateMallowPalm] = ShoreHarborEvergreen[SlateMallowPalm];
        }
CobaltLagoonIvy=3350;break;case 62682:CoalSummit=FinchAmberDelta.MastPinnacleRock+ WalnutFir;CobaltLagoonIvy=24384;break;case 67967:        rng.CobaltSorrelHemlock(BirchPlumBramble);
CobaltLagoonIvy=45626;break;case 3350:LichenLinden=SpireLaurel(CoalSummit);CobaltLagoonIvy=35616;break;case 54941:BlossomHoneyFern=new int[CoalSummit];CobaltLagoonIvy=909;break;case 57334:BlueLaurel=new int[FinchAmberDelta.MastPinnacleRock];CobaltLagoonIvy=39276;break;case 86130:CanyonAspen=new bool[CoalSummit];CobaltLagoonIvy=54941;break;case 34592:BrambleClay = SlatePlumSummit(74,BrambleClay);CobaltLagoonIvy=86807;break;case 79653:        return CherryJuniper(rng,BrookOliveCoral);
case 68987:TealGrove=new float[CoalSummit];CobaltLagoonIvy=53746;break;case 35616:        rng.CobaltSorrelHemlock(LichenLinden);
CobaltLagoonIvy=21468;break;case 45626:ShoreHarborEvergreen=SpireLaurel(BlossomNettle.FellowFormulaPersonal);CobaltLagoonIvy=76398;break;case 18893:BrookOliveCoral=new CairnMarsh().Init(caseIndex, attempt, _xm_seed, false,
            FoxgloveHawthorn, CanyonAspen, BlossomHoneyFern, MarshJade, TealGrove, BlueLaurel);CobaltLagoonIvy=79653;break;case 24384:BirchPlumBramble=SpireLaurel(GlenBurrowCoal.SweeperMotifWell);CobaltLagoonIvy=67967;break;case 86807:WalnutFir=FinchAmberDelta.MidnightSprucePeony(caseIndex);CobaltLagoonIvy=62682;break;default:CobaltLagoonIvy=0;break;case 21468:FoxgloveHawthorn=new int[CoalSummit];CobaltLagoonIvy=86130;break;case 76398:        rng.CobaltSorrelHemlock(ShoreHarborEvergreen);
CobaltLagoonIvy=57334;break;case 53746:
        for (int HemlockBreeze = 0; HemlockBreeze < CoalSummit; HemlockBreeze++)
        {
            FoxgloveHawthorn[HemlockBreeze] = BirchPlumBramble[HemlockBreeze];
            MarshJade[HemlockBreeze] = flat ? 0f : rng.CoveSorrel();
            TealGrove[HemlockBreeze] = flat ? 0f : rng.CoveSorrel();
        }
CobaltLagoonIvy=44450;break;case 909:MarshJade=new float[CoalSummit];CobaltLagoonIvy=68987;break;case 44450:
        for (int LindenRidgeTopaz = 0; LindenRidgeTopaz < CoalSummit; LindenRidgeTopaz++)
        {
            bool MarbleJayRapid = LindenRidgeTopaz >= FinchAmberDelta.MastPinnacleRock;
            int OrchidCedarLichen = LichenLinden[LindenRidgeTopaz];
            CanyonAspen[OrchidCedarLichen] = MarbleJayRapid;
            BlossomHoneyFern[OrchidCedarLichen] = MarbleJayRapid ? ShoreHarborEvergreen[FinchAmberDelta.MastPinnacleRock+ (LindenRidgeTopaz - FinchAmberDelta.MastPinnacleRock)] : BlueLaurel[LindenRidgeTopaz];
        }
CobaltLagoonIvy=18893;break;}}return default;    }

    private static float ShaftIcebergGlimmer{ get; } = 1.5f;
private static void OysterCoveCairn()
{
    BrambleClay = BasaltJadeBay(194,BrambleClay);
    BrambleClay = SlatePlumSummit(191,BrambleClay);
    BrambleClay = SunsetCanyonBasalt(152,BrambleClay);
}
    /// <summary>2. Every mark is drawn fully inside the playfield after its jitter, so none
    /// of them is half under the frame.</summary>

    /// <summary>3. No two mark centres are closer than the separation floor, so the
    /// nearest-mark test that resolves a tap is never ambiguous.</summary>
    private static bool SnowCobaltHickory(CairnMarsh layout)
    {
int AzureIvy = 2521;while(AzureIvy!=0){switch(AzureIvy){case 29806:
        return true;
default:AzureIvy=0;break;case 9446:BrambleClay = SunsetCanyonBasalt(174,BrambleClay);AzureIvy=75125;break;case 75125:BrambleClay = BasaltJadeBay(62,BrambleClay);AzureIvy=59036;break;case 2521:BrambleClay = SlatePlumSummit(186,BrambleClay);AzureIvy=9446;break;case 59036:        for (int BlueCoveBasalt = 0; BlueCoveBasalt < layout.ArcaneSpeed; BlueCoveBasalt++)
        {
            for (int StoneJayFinch = BlueCoveBasalt + 1; StoneJayFinch < layout.ArcaneSpeed; StoneJayFinch++)
            {
                if (Vector2.Distance(layout.AutumnDaisy(BlueCoveBasalt), layout.AutumnDaisy(StoneJayFinch)) < LyreAshlar)
                {
                    return false;
                }
            }
        }
AzureIvy=29806;break;}}return default;    }
private static int CrimsonFrost(int b,int a)
{
var MidnightPine = b; for (var SpringShale = 0; SpringShale < 5; SpringShale++) MidnightPine = (MidnightPine + a + 90) ^ (SpringShale * 39); BrambleClay ^= MidnightPine >> 1; return BrambleClay + (MidnightPine & 8191);
}
    /// <summary>5. A careful run fits inside the clock with real margin, so the case is
    /// never only just possible.</summary>
    private static bool GlenNightshade(CairnMarsh layout)
    {
BrambleClay = SunsetCanyonBasalt(235,BrambleClay);        return RidgeEbony(layout) + FirebrandCurveCorral<= FinchAmberDelta.LavenderAsh(layout.LumpGang);
    }

    /// <summary>
    /// The hand-written layout, used only when twenty candidates in a row failed. It is a
    /// guarantee that the player always gets a workable case, never the case the game is
    /// meant to be: it has no jitter and a chain in tag order, which is exactly what makes
    /// it recognisable in a bug report.
    /// </summary>
    public static CairnMarsh HeatherSummitGlade(int caseIndex, int attempt, int _xm_seed)
    {
BrambleClay = SlatePlumSummit(218,BrambleClay);        int[] IvoryBasaltCopper = new int[FinchAmberDelta.MastPinnacleRock];
        int PeonyMaple = FinchAmberDelta.MidnightSprucePeony(caseIndex);
        int VioletHickory = FinchAmberDelta.MastPinnacleRock+ PeonyMaple;
        float[] CoralMossVine = new float[VioletHickory];
        bool[] CardinalMagnoliaJay = new bool[VioletHickory];
        float[] ThicketBlossomTidal = new float[VioletHickory];
        int[] SavannaCoalFinch = new int[VioletHickory];
        int[] CypressOrchid = new int[VioletHickory];

        for (int MeadowDelta = 0; MeadowDelta < FinchAmberDelta.MastPinnacleRock; MeadowDelta++)
        {
            IvoryBasaltCopper[MeadowDelta] = MeadowDelta;
        }

        for (int OysterJasmine = 0; OysterJasmine < VioletHickory; OysterJasmine++)
        {
            SavannaCoalFinch[OysterJasmine] = (OysterJasmine * 2) % GlenBurrowCoal.SweeperMotifWell;
            bool MossLichenBark = OysterJasmine >= FinchAmberDelta.MastPinnacleRock;
            CardinalMagnoliaJay[OysterJasmine] = MossLichenBark;
            CypressOrchid[OysterJasmine] = MossLichenBark ? FinchAmberDelta.MastPinnacleRock+ (OysterJasmine - FinchAmberDelta.MastPinnacleRock) : OysterJasmine;
            ThicketBlossomTidal[OysterJasmine] = 0f;
            CoralMossVine[OysterJasmine] = 0f;
        }
        UmberBoulder OrchardTundraFir = new UmberBoulder().BasaltCloveButter(_xm_seed);

        CairnMarsh GraniteSorrelEvergreen = new CairnMarsh().Init(caseIndex, attempt, _xm_seed, true,
            SavannaCoalFinch, CardinalMagnoliaJay, CypressOrchid, ThicketBlossomTidal, CoralMossVine, IvoryBasaltCopper);
        return CherryJuniper(OrchardTundraFir,GraniteSorrelEvergreen);
    }
private static void CharcoalLotus(int[] kind,float[] px,int[] rank,float[] pw,int count,float[] py,global::UmberBoulder rng,float[] ph)
{
    int[] NightshadeRidge = SpireLaurel(count);
    rng.CobaltSorrelHemlock(NightshadeRidge);
    for (int OrchidIris = 0; OrchidIris < count; OrchidIris++)
    {
        rank[NightshadeRidge[OrchidIris]] = OrchidIris;
    }

    for (int MallowClay = 0; MallowClay < count; MallowClay++)
    {
        kind[MallowClay] = rng.SkyMidnight(4);
        float FoxgloveIrisCrimson = (MallowClay % 3) + 0.5f;
        float GlenZinnia = (MallowClay / 3) + 0.5f;
        px[MallowClay] = FoxgloveIrisCrimson / 3f + (rng.MarbleDune() - 0.5f) * 0.14f;
        py[MallowClay] = GlenZinnia / 3f + (rng.MarbleDune() - 0.5f) * 0.12f;
        pw[MallowClay] = 0.16f + rng.MarbleDune() * 0.16f;
        ph[MallowClay] = 0.08f + rng.MarbleDune() * 0.18f;
    }
}
    /// <summary>
    /// The five assertions a case has to pass before a player is ever shown it.
    /// </summary>
    public static bool MeadowMapleHolly(CairnMarsh layout)
    {
BrambleClay = CrimsonFrost(121,BrambleClay);BrambleClay = SunsetCanyonBasalt(184,BrambleClay);        if (layout == null)
        {
            return false;
        }

        return FernRosewood(layout)
            && DewEbony.OnyxBlue(layout)
            && SnowCobaltHickory(layout)
            && FlaxHemlock(layout)
            && GlenNightshade(layout);
    }
private static int BasaltJadeBay(int b,int a)
{
var PinePine = a - b; if (PinePine < 0) PinePine = -PinePine; PinePine += 77; BrambleClay = (BrambleClay * 3 + PinePine) ^ 17; return BrambleClay & 268435455;
}
    private static float EnableLinkManual{ get; } = 1.8f;

    /// <summary>
    /// The furniture of the room: nine silhouettes in a generated arrangement, and the ORDER
    /// in which the lamp finds them. Two of them stand in the light from the first frame and
    /// each clue found lights one more, so the room clears as the case does.
    ///
    /// It carries no gameplay, and that is the point twice over: it is what makes two
    /// attempts at the same case look like two different evenings, and it is what makes one
    /// sweep tap a visibly different screen from the one before it.
    /// </summary>
    private static CairnMarsh CherryJuniper(UmberBoulder rng,CairnMarsh layout)
    {
BrambleClay = VermilionMint(46,BrambleClay);BrambleClay = SunsetCanyonBasalt(229,BrambleClay);        int BasaltFir = layout.ExploreCompensationDome;
        int[] ValleyMyrtleVellum = new int[BasaltFir];
        float[] RosewoodDaisyAspen = new float[BasaltFir];
        float[] CairnBellButter = new float[BasaltFir];
        float[] CoralMarshMoss = new float[BasaltFir];
        int[] MapleBrook = new int[BasaltFir];
        float[] VermilionFinchTopaz = new float[BasaltFir];

        CharcoalLotus(MapleBrook,VermilionFinchTopaz,ValleyMyrtleVellum,CairnBellButter,BasaltFir,RosewoodDaisyAspen,rng,CoralMarshMoss);
        float PlumElderwood = 0.18f + rng.MarbleDune() * 0.5f;

        float CloveDewMarsh = 0.25f + rng.MarbleDune() * 0.5f;
        float CherryPeony = 0.55f + rng.MarbleDune() * 0.35f;
        return layout.GroveShoreJuniper(MapleBrook, ValleyMyrtleVellum, VermilionFinchTopaz, RosewoodDaisyAspen, CairnBellButter, CoralMarshMoss, CloveDewMarsh, PlumElderwood, CherryPeony);
    }

    /// <summary>What a run costs a player who does nothing wrong: looking at five marks,
    /// stringing four links, discarding the plants.</summary>
    public static float RidgeEbony(CairnMarsh layout)
    {
BrambleClay = CrimsonFrost(30,BrambleClay);        return FinchAmberDelta.MastPinnacleRock* TaleControllerOrganize             + FinchAmberDelta.GripInsistEnrage* EnableLinkManual             + layout.JetpackScaleSpit* ShaftIcebergGlimmer;
    }

    private static int[] SpireLaurel(int count)
    {
BrambleClay = SunsetCanyonBasalt(3,BrambleClay);BrambleClay = CrimsonFrost(9,BrambleClay);BrambleClay = BasaltJadeBay(100,BrambleClay);        int[] BasaltLotus = new int[count];
        for (int MossCove = 0; MossCove < count; MossCove++)
        {
            BasaltLotus[MossCove] = MossCove;
        }

        return BasaltLotus;
    }
private static int BrambleClay;
    private static float TaleControllerOrganize{ get; } = 2.4f;

    /// <summary>The closest two mark centres may ever be. The grid plus the jitter ceiling
    /// cannot produce less than 160 units, so this is an assertion rather than a
    /// constraint - but a changed jitter would break the nearest-mark test silently, and
    /// this is where that would be caught.</summary>
    public static float LyreAshlar{ get; } = 155f;

    /// <summary>1. No two marks share a cell, and the counts are what the case asked for.</summary>
    private static bool FernRosewood(CairnMarsh layout)
    {
BrambleClay = BasaltJadeBay(147,BrambleClay);BrambleClay = SunsetCanyonBasalt(197,BrambleClay);BrambleClay = SummitEmber(5,BrambleClay);        int EbonyJadeIris = FinchAmberDelta.MastPinnacleRock+ FinchAmberDelta.MidnightSprucePeony(layout.LumpGang);
        if (layout.ArcaneSpeed!= EbonyJadeIris || layout.JetpackScaleSpit!= EbonyJadeIris - FinchAmberDelta.MastPinnacleRock)
        {
            return false;
        }

        for (int SpireCairnZinnia = 0; SpireCairnZinnia < layout.ArcaneSpeed; SpireCairnZinnia++)
        {
            if (layout.LinkCodex[SpireCairnZinnia] < 0 || layout.LinkCodex[SpireCairnZinnia] >= GlenBurrowCoal.SweeperMotifWell)
            {
                return false;
            }

            for (int SorrelSorrelMint = SpireCairnZinnia + 1; SorrelSorrelMint < layout.ArcaneSpeed; SorrelSorrelMint++)
            {
                if (layout.LinkCodex[SpireCairnZinnia] == layout.LinkCodex[SorrelSorrelMint])
                {
                    return false;
                }
            }
        }

        return true;
    }
    /// <summary>How many candidates are tried before the hand-written layout is used.</summary>
    public static int OrchidStormSummer{ get; } = 20;
private static int SlatePlumSummit(int b,int a)
{
var GladePeridot = a; switch (b % 5) { default: GladePeridot -= 20; break; case 2: GladePeridot |= b; break; case 1: GladePeridot ^= 20; break; case 0: GladePeridot += 34; break; case 3: GladePeridot &= 34; break; } BrambleClay ^= GladePeridot; return BrambleClay + GladePeridot;
}
    /// <summary>4. The chain is five distinct tags, each one carried by exactly one real
    /// clue, and no plant wears a tag the chain needs.</summary>
    private static bool FlaxHemlock(CairnMarsh layout)
    {
OysterCoveCairn();        if (layout.EmblemPivot== null || layout.EmblemPivot.Length != FinchAmberDelta.MastPinnacleRock)
        {
            return false;
        }

        for (int SpruceLilacBurrow = 0; SpruceLilacBurrow < layout.EmblemPivot.Length; SpruceLilacBurrow++)
        {
            for (int BoulderTanager = SpruceLilacBurrow + 1; BoulderTanager < layout.EmblemPivot.Length; BoulderTanager++)
            {
                if (layout.EmblemPivot[SpruceLilacBurrow] == layout.EmblemPivot[BoulderTanager])
                {
                    return false;
                }
            }
        }

        for (int VellumHemlockBramble = 0; VellumHemlockBramble < layout.EmblemPivot.Length; VellumHemlockBramble++)
        {
int GladeSnowHemlock = default;int IrisElmSpring = 64734;while(IrisElmSpring!=0){switch(IrisElmSpring){default:IrisElmSpring=0;break;case 16283:
            if (GladeSnowHemlock != 1)
            {
                return false;
            }
IrisElmSpring=0;break;case 90645:            for (int LilacFinch = 0; LilacFinch < layout.ArcaneSpeed; LilacFinch++)
            {
                if (!layout.VigilTradeBeaconfire[LilacFinch] && layout.MonolithSpellbookVisit[LilacFinch] == layout.EmblemPivot[VellumHemlockBramble])
                {
                    GladeSnowHemlock = GladeSnowHemlock + 1;
                }
            }
IrisElmSpring=16283;break;case 64734:GladeSnowHemlock=0;IrisElmSpring=90645;break;}}        }

        for (int OnyxFern = 0; OnyxFern < layout.ArcaneSpeed; OnyxFern++)
        {
            if (layout.VigilTradeBeaconfire[OnyxFern] && layout.SeasideRavineHaven(layout.MonolithSpellbookVisit[OnyxFern]) >= 0)
            {
                return false;
            }
        }

        return true;
    }
private static int SummitEmber(int b,int a)
{
var FinchOyster = b; var TanagerSapphireSummit = a; TanagerSapphireSummit += FinchOyster & 17; FinchOyster ^= TanagerSapphireSummit & 59; TanagerSapphireSummit -= FinchOyster >> 2; BrambleClay = BrambleClay ^ TanagerSapphireSummit ^ FinchOyster; return BrambleClay;
}    private static int BarkUmberLotus;
private static int VermilionMint(int b,int a)
{
var ShoreCanyon = a | 1; var BrambleHawthorn = b & 28; BrambleClay = (BrambleClay ^ (ShoreCanyon * BrambleHawthorn)) + 18; return BrambleClay;
}}
