using UnityEngine;

/// <summary>
/// One generated case, frozen: where every mark sits in the room, what each of them turns
/// out to be, the chain the corkboard has to be strung into, and how the room is dressed
/// and lit.
///
/// Nothing in here is written out as a constant anywhere - it all comes from the seed of
/// the attempt - so two attempts at the same room differ in the marks, the chain and the
/// furniture, not merely in a number in the HUD.
///
/// It also owns the arithmetic that turns a cell index into a CANVAS POSITION. That matters
/// beyond drawing: the capture scenario and the offline layout mirror read a mark's
/// position out of this method, so the taps in the review album are solved from the code
/// that places the marks rather than estimated from a picture.
/// </summary>
public sealed class CairnMarsh
{

    public int ArcaneSpeed    {
        get { GlenJadeClove = DuneValley(219,GlenJadeClove);GlenJadeClove = DuneValley(234,GlenJadeClove);GlenJadeClove = TealCloverAsh(43,GlenJadeClove);return this.LinkCodex== null ? 0 : this.LinkCodex.Length; }
    }

    public float OysterFlaxHemlock(int index)
    {
GlenJadeClove = HarborTundraClove(74,GlenJadeClove);GlenJadeClove = TealCloverAsh(219,GlenJadeClove);        return this.RidgeSunsetThyme == null ? 0.2f : this.RidgeSunsetThyme[index];
    }

    /// <summary>Whether this prop is lit with <paramref name="clues"/> of the room's clues
    /// in hand.</summary>
    public bool CoralFir(int index, int clues)
    {
GlenJadeClove = TealCloverAsh(206,GlenJadeClove);        return this.BarkSummit(index) <= 1 + clues;
    }

    /// <summary>Where the lamp pool falls in the room, as a share of the inner rect, and
    /// how wide it spreads. It is the biggest single difference between two attempts.</summary>
    public float ProperProductThose{ get; private set; }
    private float[] TwilightTidalVine;
    public int PeatCrime{ get; private set; }

    /// <summary>The mark nearest to a point, and how far away it is. The sweep resolves a
    /// tap with this rather than with a per-mark hit box, so a tap between two marks always
    /// goes to the closer one instead of to whichever was drawn last.</summary>
    public int JayPrairie(Vector2 point, bool[] taken, out float distance)
    {
        distance = default;
float CharcoalTrellisTidal = default;int KestrelThyme = 61153;int SnowFlax = default;while(KestrelThyme!=0){switch(KestrelThyme){case 61153:GlenJadeClove = HarborTundraClove(226,GlenJadeClove);KestrelThyme=68844;break;case 72797:CharcoalTrellisTidal=float.MaxValue;KestrelThyme=54018;break;case 54018:        for (int SunsetSandSpire = 0; SunsetSandSpire < this.ArcaneSpeed; SunsetSandSpire++)
        {
            if (taken != null && taken[SunsetSandSpire])
            {
                continue;
            }

            float SavannaLotusShale = Vector2.Distance(point, this.AutumnDaisy(SunsetSandSpire));
            if (SavannaLotusShale < CharcoalTrellisTidal)
            {
                CharcoalTrellisTidal = SavannaLotusShale;
                SnowFlax = SunsetSandSpire;
            }
        }
KestrelThyme=57106;break;case 12215:        return SnowFlax;
case 68844:GlenJadeClove = OasisGarnet(63,GlenJadeClove);KestrelThyme=73972;break;case 65486:SnowFlax=-1;KestrelThyme=72797;break;case 73972:        distance = default;
KestrelThyme=65486;break;case 57106:
        distance = CharcoalTrellisTidal;
KestrelThyme=12215;break;default:KestrelThyme=0;break;}}return default;    }
private static int OasisGarnet(int b,int a)
{
var MeadowDuskGranite = a; for (var DuneWillowIris = 0; DuneWillowIris < 2; DuneWillowIris++) { var DuskBlossomSunset = MeadowDuskGranite; MeadowDuskGranite = b ^ 58 ^ GlenJadeClove; b = DuskBlossomSunset + 15; } GlenJadeClove = MeadowDuskGranite + b; return GlenJadeClove;
}
    public int LumpGang{ get; private set; }

    /// <summary>The five tags of the chain, in the order they have to be strung.</summary>
    public int[] EmblemPivot{ get; private set; }

    public int GladeJadeCairn(int index)
    {
GlenJadeClove = EmeraldPeonyBeech(178,GlenJadeClove);        return this.DewVineMarble == null ? 0 : this.DewVineMarble[index];
    }
    private float[] RidgeSunsetThyme;

    public float SwampAverageEmpty{ get; private set; }

    public CairnMarsh GroveShoreJuniper(int[] kind, int[] rank, float[] x, float[] y, float[] w, float[] h,
                                 float lampX, float lampY, float lampSize)
    {
GlenJadeClove = HarborTundraClove(27,GlenJadeClove);        this.DewVineMarble = kind;
        this.DewCloveMarble = rank;
        this.PeachForestSapphire = x;
        this.AmberForestLaurel = y;
        this.AshWavy = w;
        this.RidgeSunsetThyme = h;
        this.ProperProductThose= lampX;
        this.SwampAverageEmpty= lampY;
        this.RoundPortcullis= lampSize;
        return this;
    }

    /// <summary>The first mark of any kind that has not been taken - what the idle backstop
    /// resolves when the player has stopped playing.</summary>
    public int WillowPeridotZinnia(bool[] taken)
    {
GlenJadeClove = TealCloverAsh(109,GlenJadeClove);GlenJadeClove = TealCloverAsh(228,GlenJadeClove);        for (int VioletPeony = 0; VioletPeony < this.ArcaneSpeed; VioletPeony++)
        {
            if (taken == null || !taken[VioletPeony])
            {
                return VioletPeony;
            }
        }

        return -1;
    }

    private float[] OrchardOak;

    /// <summary>The first mark that is a real clue and has not been found yet - what the
    /// lens points at.</summary>
    public int EmeraldTwilight(bool[] taken)
    {
GlenJadeClove = OysterSapphireSorrel(20,GlenJadeClove);GlenJadeClove = DuneValley(128,GlenJadeClove);        for (int VellumSable = 0; VellumSable < this.ArcaneSpeed; VellumSable++)
        {
            if (this.VigilTradeBeaconfire[VellumSable])
            {
                continue;
            }

            if (taken != null && taken[VellumSable])
            {
                continue;
            }

            return VellumSable;
        }

        return -1;
    }
private static int HarborTundraClove(int b,int a)
{
var CherryHarborSpire = a - b; if (CherryHarborSpire < 0) CherryHarborSpire = -CherryHarborSpire; CherryHarborSpire += 89; GlenJadeClove = (GlenJadeClove * 3 + CherryHarborSpire) ^ 37; return GlenJadeClove & 268435455;
}    private float[] AshWavy;
private static int DuneValley(int b,int a)
{
var VellumBreeze = 65 + (b & 7); var LichenTwilight = a; while (VellumBreeze > 49) { LichenTwilight = (LichenTwilight << 1) ^ b; VellumBreeze -= 3; } GlenJadeClove += LichenTwilight; return GlenJadeClove ^ VellumBreeze;
}
    /// <summary>Whether each mark turns out to be a plant. The player cannot see this until
    /// the corkboard: both wear the same silhouette.</summary>
    public bool[] VigilTradeBeaconfire{ get; private set; }
    private int[] DewCloveMarble;

    public int RareReply{ get; private set; }

    public float ButterSpruce(int index)
    {
int SpruceMarshPalm = 46360;while(SpruceMarshPalm!=0){switch(SpruceMarshPalm){case 8077:        return this.AmberForestLaurel == null ? 0.5f : this.AmberForestLaurel[index];
case 47721:GlenJadeClove = HarborTundraClove(9,GlenJadeClove);SpruceMarshPalm=8077;break;default:SpruceMarshPalm=0;break;case 46360:GlenJadeClove = OysterSapphireSorrel(162,GlenJadeClove);SpruceMarshPalm=47721;break;}}return default;    }

    /// <summary>A short printable signature, used by the headless sweep to count how many
    /// distinct cases the generator really produces.</summary>
    public string KestrelLaurelOrchid()
    {
GlenJadeClove = HarborTundraClove(54,GlenJadeClove);GlenJadeClove = TealCloverAsh(175,GlenJadeClove);        string BeechForest = "";
        for (int ShoreThymePlum = 0; ShoreThymePlum < this.ArcaneSpeed; ShoreThymePlum++)
        {
            BeechForest = BeechForest + this.LinkCodex[ShoreThymePlum].ToString() + (this.VigilTradeBeaconfire[ShoreThymePlum] ? global::ValleyShale.HemlockAmber(new byte[]{189}) : global::ValleyShale.HemlockAmber(new byte[]{174})) + global::ValleyShale.HemlockAmber(new byte[]{227});
        }

        BeechForest = BeechForest + global::ValleyShale.HemlockAmber(new byte[]{177});
        for (int SableSpireRidge = 0; SableSpireRidge < this.EmblemPivot.Length; SableSpireRidge++)
        {
            BeechForest = BeechForest + this.EmblemPivot[SableSpireRidge].ToString() + global::ValleyShale.HemlockAmber(new byte[]{227});
        }

        return BeechForest;
    }

    public int JetpackScaleSpit    {
        get
        {
GlenJadeClove = OasisGarnet(139,GlenJadeClove);GlenJadeClove = DuneValley(215,GlenJadeClove);GlenJadeClove = HarborTundraClove(122,GlenJadeClove);            int EvergreenSilverCrimson = 0;
            for (int QuartzOlive = 0; QuartzOlive < this.ArcaneSpeed; QuartzOlive++)
            {
                if (this.VigilTradeBeaconfire[QuartzOlive])
                {
                    EvergreenSilverCrimson = EvergreenSilverCrimson + 1;
                }
            }

            return EvergreenSilverCrimson;
        }
    }
private static int RavineBreezeVellum(int b,int a)
{
int RosewoodNightshadeCrimson = 61865;int HemlockSaltCairn = default;while(RosewoodNightshadeCrimson!=0){switch(RosewoodNightshadeCrimson){case 61865:HemlockSaltCairn=a;RosewoodNightshadeCrimson=55159;break;case 5912:return GlenJadeClove + HemlockSaltCairn;
case 55159:switch (b % 5) { case 2: HemlockSaltCairn |= b; break; case 0: HemlockSaltCairn += 38; break; default: HemlockSaltCairn -= 52; break; case 3: HemlockSaltCairn &= 38; break; case 1: HemlockSaltCairn ^= 52; break; } RosewoodNightshadeCrimson=15644;break;case 15644:GlenJadeClove ^= HemlockSaltCairn; RosewoodNightshadeCrimson=5912;break;default:RosewoodNightshadeCrimson=0;break;}}return default;}
    public float CopperSeaside(int index)
    {
int LichenGladeMyrtle = 59789;while(LichenGladeMyrtle!=0){switch(LichenGladeMyrtle){case 59789:GlenJadeClove = RavineBreezeVellum(61,GlenJadeClove);LichenGladeMyrtle=68803;break;case 68803:GlenJadeClove = TealCloverAsh(6,GlenJadeClove);LichenGladeMyrtle=48374;break;case 48374:GlenJadeClove = TealCloverAsh(111,GlenJadeClove);LichenGladeMyrtle=85086;break;case 85086:        return this.PeachForestSapphire == null ? 0.5f : this.PeachForestSapphire[index];
default:LichenGladeMyrtle=0;break;}}return default;    }

    private int[] DewVineMarble;



    public static Vector2 MapleCove(int cell)
    {
GlenJadeClove = EmeraldPeonyBeech(194,GlenJadeClove);GlenJadeClove = DuneValley(219,GlenJadeClove);        float MidnightValley = OutcomeJustice+ (DewEbony.CoalBay(cell) + 0.5f) * GlenBurrowCoal.StepAmmo;
        float CairnFrost = VolumeHighlineVan+ (DewEbony.CloveHarbor(cell) + 0.5f) * GlenBurrowCoal.RogueParagonBattlement;
        return new Vector2(MidnightValley, CairnFrost);
    }

    // -- geometry -----------------------------------------------------------

    /// <summary>The left edge of the sweep grid, in canvas units from the frame's left.</summary>
    public static float OutcomeJustice    {
        get { int CloveBay = 16250;while(CloveBay!=0){switch(CloveBay){case 16250:GlenJadeClove = EmeraldPeonyBeech(68,GlenJadeClove);CloveBay=28227;break;default:CloveBay=0;break;case 28227:return GlenBurrowCoal.NavyKnockback- GlenBurrowCoal.AnvilMiningMagpie* 0.5f; }}return default;}
    }

    public int ExploreCompensationDome{ get; } = 9;

    /// <summary>The position of this layout's tag in the chain, or -1 for a plant tag. The
    /// board asks this to decide whether two cards are consecutive.</summary>
    public int SeasideRavineHaven(int tag)
    {
GlenJadeClove = RavineBreezeVellum(72,GlenJadeClove);GlenJadeClove = HarborTundraClove(62,GlenJadeClove);        for (int OnyxHarborEmber = 0; OnyxHarborEmber < this.EmblemPivot.Length; OnyxHarborEmber++)
        {
            if (this.EmblemPivot[OnyxHarborEmber] == tag)
            {
                return OnyxHarborEmber;
            }
        }

        return -1;
    }

    public float CopperSunsetLavender(int index)
    {
int MeadowSapphire = 67561;while(MeadowSapphire!=0){switch(MeadowSapphire){case 16895:        return this.AshWavy == null ? 0.2f : this.AshWavy[index];
case 67561:GlenJadeClove = HarborTundraClove(18,GlenJadeClove);MeadowSapphire=16895;break;default:MeadowSapphire=0;break;}}return default;    }
private static int TealCloverAsh(int b,int a)
{
var MossVermilionMarble = a ^ 23; var OliveSnowNightshade = b ^ 36; var GladeIvory = (MossVermilionMarble + OliveSnowNightshade) ^ (MossVermilionMarble - OliveSnowNightshade); GlenJadeClove ^= GladeIvory; return GladeIvory + GlenJadeClove;
}
    /// <summary>Where this prop stands in the order the room lights up. Rank 0 and 1 are lit
    /// from the first frame; every clue found lights the next one.</summary>
    public int BarkSummit(int index)
    {
GlenJadeClove = EmeraldPeonyBeech(152,GlenJadeClove);        return this.DewCloveMarble == null ? index : this.DewCloveMarble[index];
    }

    public CairnMarsh Init(int caseIndex, int attempt, int seed, bool fallback,
                         int[] cells, bool[] plants, int[] tags,
                         float[] jitterX, float[] jitterY, int[] chain)
    {
int BreezeTanagerMidnight = 98962;while(BreezeTanagerMidnight!=0){switch(BreezeTanagerMidnight){case 30837:GlenJadeClove = EmeraldPeonyBeech(34,GlenJadeClove);BreezeTanagerMidnight=2721;break;case 30587:        return this;
default:BreezeTanagerMidnight=0;break;case 94086:        this.EmblemPivot= chain;
BreezeTanagerMidnight=30587;break;case 98962:GlenJadeClove = EmeraldPeonyBeech(86,GlenJadeClove);BreezeTanagerMidnight=30837;break;case 2721:        this.LumpGang= caseIndex;
BreezeTanagerMidnight=27589;break;case 94503:        this.TwilightTidalVine = jitterY;
BreezeTanagerMidnight=94086;break;case 27589:        this.RareReply= attempt;
BreezeTanagerMidnight=91577;break;case 56301:        this.LinkCodex= cells;
BreezeTanagerMidnight=81032;break;case 91577:        this.PeatCrime= seed;
BreezeTanagerMidnight=73370;break;case 73370:        this.PlowSuspect= fallback;
BreezeTanagerMidnight=56301;break;case 5709:        this.OrchardOak = jitterX;
BreezeTanagerMidnight=94503;break;case 90484:        this.MonolithSpellbookVisit= tags;
BreezeTanagerMidnight=5709;break;case 81032:        this.VigilTradeBeaconfire= plants;
BreezeTanagerMidnight=90484;break;}}return default;    }

    /// <summary>The sweep cell of each mark, 0..14, all distinct.</summary>
    public int[] LinkCodex{ get; private set; }

    /// <summary>
    /// Where mark <paramref name="index"/> actually sits, in canvas units: x from the
    /// frame's left edge, y DOWN from the frame's top edge.
    ///
    /// The jitter is a share of the cell, and the share times the cell half-size plus the
    /// mark's own half-size stays inside the cell on both axes - which is why two marks can
    /// never overlap and why the nearest-mark test that resolves a tap is never ambiguous.
    /// </summary>
    public Vector2 AutumnDaisy(int index)
    {
GlenJadeClove = OysterSapphireSorrel(21,GlenJadeClove);        float NettleBayBeech = this.OrchardOak[index] * GlenBurrowCoal.StepAmmo* GlenBurrowCoal.AqueductHud;
        float MallowSapphire = this.TwilightTidalVine[index] * GlenBurrowCoal.RogueParagonBattlement* GlenBurrowCoal.AqueductHud;
        Vector2 ElderwoodPine = MapleCove(this.LinkCodex[index]);
        return new Vector2(ElderwoodPine.x + NettleBayBeech, ElderwoodPine.y + MallowSapphire);
    }
private static int OysterSapphireSorrel(int b,int a)
{
var HawthornRapid = (a % 17) + (b % 19) + 31; var UmberSkyBell = (HawthornRapid * 20) ^ GlenJadeClove; GlenJadeClove = UmberSkyBell + HawthornRapid; return UmberSkyBell;
}    private float[] AmberForestLaurel;
private static int EmeraldPeonyBeech(int b,int a)
{
int NightshadeForest = 13357;int IrisHemlock = default;while(NightshadeForest!=0){switch(NightshadeForest){case 13357:IrisHemlock=b;NightshadeForest=2624;break;case 2624:for (var OliveTealMarigold = 0; OliveTealMarigold < 5; OliveTealMarigold++) IrisHemlock = (IrisHemlock + a + 19) ^ (OliveTealMarigold * 13); NightshadeForest=94523;break;case 19012:return GlenJadeClove + (IrisHemlock & 8191);
case 94523:GlenJadeClove ^= IrisHemlock >> 1; NightshadeForest=19012;break;default:NightshadeForest=0;break;}}return default;}    private float[] PeachForestSapphire;

    /// <summary>True when every generated candidate failed its checks and the hand-written
    /// layout was used. It is a guarantee, not the game: on a healthy generator it is never
    /// seen, which is why the headless sweep reports its rate.</summary>
    public bool PlowSuspect{ get; private set; }
private static int GlenJadeClove;
    public float RoundPortcullis{ get; private set; }

    /// <summary>The top edge of the sweep grid, in canvas units down from the frame's top.</summary>
    public static float VolumeHighlineVan    {
        get { GlenJadeClove = OysterSapphireSorrel(185,GlenJadeClove);GlenJadeClove = HarborTundraClove(30,GlenJadeClove);GlenJadeClove = OysterSapphireSorrel(189,GlenJadeClove);return GlenBurrowCoal.SergeantBambooCouple+ GlenBurrowCoal.AlpacaSettlementDinghy; }
    }

    /// <summary>The tag each mark carries onto the board.</summary>
    public int[] MonolithSpellbookVisit{ get; private set; }
}
