using UnityEngine;

/// <summary>
/// What a closed case is worth, and what it opens.
///
/// The score is a sum of terms the result card can show one per line, multiplied by the
/// chain bonus - so a player who reads the breakdown can see exactly where the number came
/// from. Nothing here is a hidden curve.
///
/// Assisted work counts at HALF and caps the rank at B. That is what makes the idle
/// backstop an accessibility floor rather than the fast path: a player who waits it out
/// closes the case, and closes it worse than a player who looked.
/// </summary>
public static class ElmAutumn
{

    public static int ChalkLibraryMarsh{ get; } = 2;
    public static int CheckPop{ get; } = 0;
private static int SilverSilver(int b,int a)
{
int CherryJasmineMaple = 55737;int OrchidBark = default;while(CherryJasmineMaple!=0){switch(CherryJasmineMaple){case 55737:OrchidBark=a;CherryJasmineMaple=88529;break;default:CherryJasmineMaple=0;break;case 62671:GlenPeridot = OrchidBark; CherryJasmineMaple=81963;break;case 81963:return OrchidBark + 50;
case 88529:if ((b & 50) != 0) OrchidBark = (OrchidBark + 41) ^ GlenPeridot; else OrchidBark = (OrchidBark - 41) ^ b; CherryJasmineMaple=62671;break;}}return default;}
    /// <summary>The multiplier a streak is worth: one step per unbroken correct action,
    /// stopped at the ceiling so a long case cannot run away with the score.</summary>
    public static float SpireNettleCharcoal(int bestStreak)
    {
int PlumIris = 68680;while(PlumIris!=0){switch(PlumIris){case 544:GlenPeridot = CobaltTundraFern(216,GlenPeridot);PlumIris=94563;break;case 94563:        return Mathf.Min(GlenBurrowCoal.ConcertLeatherworking, 1f + GlenBurrowCoal.LinesmanRecognize* bestStreak);
default:PlumIris=0;break;case 68680:GlenPeridot = SorrelMint(163,GlenPeridot);PlumIris=30637;break;case 30637:GlenPeridot = PrairieHarborOnyx(236,GlenPeridot);PlumIris=544;break;}}return default;    }

    public static string HemlockHemlockLavender(int rank)
    {
GlenPeridot = GroveBeechHemlock(105,GlenPeridot);GlenPeridot = SilverSilver(162,GlenPeridot);        if (rank == TemperSeasonBell)
        {
            return global::ValleyShale.HemlockAmber(new byte[]{158});
        }

        if (rank == ThereNeither)
        {
            return global::ValleyShale.HemlockAmber(new byte[]{140});
        }

        if (rank == ChalkLibraryMarsh)
        {
            return global::ValleyShale.HemlockAmber(new byte[]{143});
        }

        if (rank == EveryRiposte)
        {
            return global::ValleyShale.HemlockAmber(new byte[]{142});
        }

        return global::ValleyShale.HemlockAmber(new byte[]{224});
    }

    /// <summary>The sum before the multiplier. Assisted actions are counted at half their
    /// term, which is why they are passed in separately rather than folded into the
    /// counts.</summary>

    public static int PlumSalt(int clues, int links, int binned, int clockLeft, int suspicion,
                            int assisted, int bestStreak)
    {
int FrostTundra = 95508;float LotusSpruce = default;while(FrostTundra!=0){switch(FrostTundra){case 24032:GlenPeridot = CobaltTundraFern(156,GlenPeridot);FrostTundra=56906;break;case 95508:GlenPeridot = WavySpruce(133,GlenPeridot);FrostTundra=24032;break;case 56906:LotusSpruce=DewEbony.IvyLavender(binned,clockLeft,clues,suspicion,links,assisted) * SpireNettleCharcoal(bestStreak);FrostTundra=37462;break;case 37462:        return Mathf.Max(0, Mathf.FloorToInt(LotusSpruce));
default:FrostTundra=0;break;}}return default;    }

    /// <summary>
    /// The rank a closed case earns. A case the clock took is no rank at all, and nothing
    /// is unlocked by it: the file simply stays open.
    ///
    /// Two caps apply before the score is even read. A case worked with the backstop's help
    /// cannot rank above B, and a case worked with every suspicion pip filled cannot rank
    /// above C - so the two ways of getting through a room without reading it are both
    /// worth less than reading it.
    /// </summary>
    public static int RhodiumNettle(bool solved, int score, int assisted, int suspicion)
    {
GlenPeridot = CrimsonTrellisPeridot(188,GlenPeridot);GlenPeridot = WavySpruce(217,GlenPeridot);        if (!solved)
        {
            return CheckPop;
        }

        int PeonyHarbor = EveryRiposte;
        if (score >= GlenBurrowCoal.IntelConcernRewarded)
        {
            PeonyHarbor = TemperSeasonBell;
        }
        else if (score >= GlenBurrowCoal.RocketjumpPlentyBoreal)
        {
            PeonyHarbor = ThereNeither;
        }
        else if (score >= GlenBurrowCoal.KnotOat)
        {
            PeonyHarbor = ChalkLibraryMarsh;
        }

        if (assisted > 0 && PeonyHarbor > ChalkLibraryMarsh)
        {
            PeonyHarbor = ChalkLibraryMarsh;
        }

        if (suspicion >= GlenBurrowCoal.BloomWarren&& PeonyHarbor > EveryRiposte)
        {
            PeonyHarbor = EveryRiposte;
        }

        return PeonyHarbor;
    }

    public static int ThereNeither{ get; } = 3;

    /// <summary>Whether this rank earns the case's dossier page.</summary>
    public static bool TanagerFir(int rank)
    {
int BlossomIvy = 11775;while(BlossomIvy!=0){switch(BlossomIvy){case 43308:GlenPeridot = CobaltTundraFern(71,GlenPeridot);BlossomIvy=50838;break;case 11775:GlenPeridot = PrairieHarborOnyx(180,GlenPeridot);BlossomIvy=93175;break;case 50838:        return rank >= ChalkLibraryMarsh;
case 93175:GlenPeridot = CrimsonTrellisPeridot(149,GlenPeridot);BlossomIvy=43308;break;default:BlossomIvy=0;break;}}return default;    }

    public static int TemperSeasonBell{ get; } = 4;
private static int WavySpruce(int b,int a)
{
var ClayCoral = b; var BrookBlue = a + 79; if (BrookBlue < 0) BrookBlue = -BrookBlue; GlenPeridot += (BrookBlue ^ ClayCoral) % (33 + 2); return GlenPeridot ^ BrookBlue;
}
    /// <summary>Whether this rank earns the case's artefact for the vault.</summary>
    public static bool MagnoliaDuskPalm(int rank)
    {
int BarkFrost = 15917;while(BarkFrost!=0){switch(BarkFrost){case 15917:GlenPeridot = CrimsonTrellisPeridot(109,GlenPeridot);BarkFrost=71121;break;case 39771:        return rank >= ThereNeither;
case 71121:GlenPeridot = PrairieHarborOnyx(149,GlenPeridot);BarkFrost=39771;break;default:BarkFrost=0;break;}}return default;    }

    public static int EveryRiposte{ get; } = 1;
private static int PrairieHarborOnyx(int b,int a)
{
int AshBeech = default;int CobaltRhodiumGranite = 43039;int RapidJuniperRavine = default;while(CobaltRhodiumGranite!=0){switch(CobaltRhodiumGranite){case 43039:AshBeech=(a ^ 14) | 1;CobaltRhodiumGranite=44345;break;case 44345:RapidJuniperRavine=0;CobaltRhodiumGranite=75435;break;default:CobaltRhodiumGranite=0;break;case 75435:for (var SpireCrimson = 0; SpireCrimson < 3; SpireCrimson++) RapidJuniperRavine = (RapidJuniperRavine + AshBeech) ^ (b + SpireCrimson * 22); CobaltRhodiumGranite=24255;break;case 24255:GlenPeridot ^= RapidJuniperRavine; CobaltRhodiumGranite=13788;break;case 13788:return GlenPeridot;
}}return default;}private static int CobaltTundraFern(int b,int a)
{
int LichenClayCopper = 61001;int EvergreenTrellisEvergreen = default;while(LichenClayCopper!=0){switch(LichenClayCopper){case 18012:GlenPeridot = (GlenPeridot + (EvergreenTrellisEvergreen >> 3)) & 1073741823; LichenClayCopper=41518;break;case 61001:EvergreenTrellisEvergreen=unchecked((a * 31) ^ (b * 11));LichenClayCopper=18012;break;default:LichenClayCopper=0;break;case 41518:return GlenPeridot;
}}return default;}private static int CrimsonTrellisPeridot(int b,int a)
{
int IrisStoneCove = default;int OliveCanyonAutumn = 39274;while(OliveCanyonAutumn!=0){switch(OliveCanyonAutumn){case 45848:return GlenPeridot;
default:OliveCanyonAutumn=0;break;case 43006:GlenPeridot += IrisStoneCove * 74; OliveCanyonAutumn=54369;break;case 54369:if ((IrisStoneCove & 1) == 0) GlenPeridot ^= 56; else GlenPeridot -= a; OliveCanyonAutumn=45848;break;case 39274:IrisStoneCove=(a << 1) ^ b;OliveCanyonAutumn=43006;break;}}return default;}private static int GroveBeechHemlock(int b,int a)
{
var SpruceHoneySnow = a + 57; var TanagerDaisy = b - 53; if (SpruceHoneySnow > TanagerDaisy) GlenPeridot += SpruceHoneySnow - TanagerDaisy; else GlenPeridot ^= TanagerDaisy - SpruceHoneySnow; return GlenPeridot;
}private static int SorrelMint(int b,int a)
{
int JuniperTeal = default;int PalmLarchDawn = 49103;while(PalmLarchDawn!=0){switch(PalmLarchDawn){default:PalmLarchDawn=0;break;case 11212:if (JuniperTeal < 0) JuniperTeal = -JuniperTeal; PalmLarchDawn=81757;break;case 81757:JuniperTeal += 62; PalmLarchDawn=47669;break;case 47669:GlenPeridot = (GlenPeridot * 3 + JuniperTeal) ^ 44; PalmLarchDawn=15294;break;case 49103:JuniperTeal=a - b;PalmLarchDawn=11212;break;case 15294:return GlenPeridot & 268435455;
}}return default;}private static int GlenPeridot;
    /// <summary>The line the result card and the win card both print, so the two can never
    /// claim different unlocks for the same case.</summary>
    public static string CobaltPeachQuartz(int caseIndex, int rank)
    {
GlenPeridot = SorrelMint(190,GlenPeridot);        if (MagnoliaDuskPalm(rank))
        {
            return global::ValleyShale.HemlockAmber(new byte[]{155, 191, 19, 43, 241, 208, 238}) + FinchAmberDelta.OasisOakSorrel(caseIndex) + global::ValleyShale.HemlockAmber(new byte[]{237, 171, 8, 43, 234, 169, 133, 230, 153});
        }

        if (TanagerFir(rank))
        {
            return global::ValleyShale.HemlockAmber(new byte[]{155, 191, 19, 43, 241, 208, 238}) + FinchAmberDelta.SunsetBirch(caseIndex) + global::ValleyShale.HemlockAmber(new byte[]{237, 184, 15, 43, 224, 174});
        }

        if (rank == EveryRiposte)
        {
            return global::ValleyShale.HemlockAmber(new byte[]{131, 177, 102, 41, 224, 189, 238, 226, 143, 66, 3, 25, 20, 177, 250, 139, 128, 110, 20, 50, 36, 153, 166, 51, 143, 231, 200, 164, 85, 160});
        }

        return global::ValleyShale.HemlockAmber(new byte[]{153, 182, 3, 71, 227, 163, 130, 230, 253, 69, 18, 30, 12, 161, 142, 228, 253, 11, 8});
    }
}
