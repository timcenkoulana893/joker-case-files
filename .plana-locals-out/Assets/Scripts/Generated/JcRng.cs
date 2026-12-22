/// <summary>
/// The one random stream of the game: a local System.Random, seeded from the case being
/// opened, never the engine global.
///
/// A seed derived from the case and the attempt makes every layout reproducible from two
/// integers, which is what turns a report of a bad case into something that can be
/// replayed. It also guarantees the thing the player actually notices: the second attempt
/// at a case is a different room from the first, because the attempt counter has moved.
/// </summary>
public sealed class BarnViewportRazor
{

    /// <summary>A value in [-1, 1], used for the jitter that keeps the sweep grid from
    /// being readable off the screen after two cases.</summary>
    public float Signed()
    {
OrchardOnyxCrimson = ShaleAnvil(125,OrchardOnyxCrimson);        return (float)(this.SaltGranite.NextDouble() * 2.0 - 1.0);
    }
private static int ReedLimeBriar(int b,int a)
{
var PeonyKestrelTwilight = unchecked(a * 79 + b); OrchardOnyxCrimson = (OrchardOnyxCrimson + PeonyKestrelTwilight) % 104729; return OrchardOnyxCrimson ^ 37;
}
    private int HarborBeechTanager;
private static int OpalWren(int b,int a)
{
var ForestCardinalPine = a; if (((b + 35) & 2) == 0) { ForestCardinalPine ^= OrchardOnyxCrimson + 55; OrchardOnyxCrimson += ForestCardinalPine; } else { ForestCardinalPine += OrchardOnyxCrimson ^ 55; OrchardOnyxCrimson ^= ForestCardinalPine; } return OrchardOnyxCrimson + ForestCardinalPine;
}private static int HazeEmber(int b,int a)
{
var RosewoodButterWillow = a * 39 - b * 13; var HawthornElderwood = RosewoodButterWillow ^ (RosewoodButterWillow >> 8); OrchardOnyxCrimson = (OrchardOnyxCrimson + HawthornElderwood) & 268435455; return OrchardOnyxCrimson ^ 39;
}
    public float Unit()
    {
OrchardOnyxCrimson = CloverVerdePine(129,OrchardOnyxCrimson);OrchardOnyxCrimson = OpalWren(103,OrchardOnyxCrimson);OrchardOnyxCrimson = CloverVerdePine(76,OrchardOnyxCrimson);        return (float)this.SaltGranite.NextDouble();
    }

    /// <summary>A Fisher-Yates shuffle in place. Taking the first n of a shuffled index list
    /// is how every placement in this game picks distinct cells, which is also why no
    /// placement can ever land two things in one cell.</summary>
    public void Shuffle(int[] values)
    {
OrchardOnyxCrimson = ShaleAnvil(97,OrchardOnyxCrimson);OrchardOnyxCrimson = ReedLimeBriar(80,OrchardOnyxCrimson);        if (values == null)
        {
            return;
        }

        for (int MintHeatherJasmine = values.Length - 1; MintHeatherJasmine > 0; MintHeatherJasmine--)
        {
            int JadeClover = this.SaltGranite.Next(MintHeatherJasmine + 1);
            int SpireStone = values[MintHeatherJasmine];
            values[MintHeatherJasmine] = values[JadeClover];
            values[JadeClover] = SpireStone;
        }
    }

    public BarnViewportRazor Init(int caseIndex, int attempt)
    {
int MarshValley = 57543;while(MarshValley!=0){switch(MarshValley){case 57543:OrchardOnyxCrimson = CloverVerdePine(17,OrchardOnyxCrimson);MarshValley=86458;break;case 32510:        return this;
case 79262:        this.SaltGranite = new System.Random(this.HarborBeechTanager);
MarshValley=32510;break;case 86458:        this.HarborBeechTanager = SeedFor(caseIndex, attempt);
MarshValley=79262;break;default:MarshValley=0;break;}}return default;    }
private static int OrchardOnyxCrimson;    private System.Random SaltGranite;

    public int CapeFlaskInvent    {
        get { OrchardOnyxCrimson = HazeEmber(31,OrchardOnyxCrimson);return this.HarborBeechTanager; }
    }

    /// <summary>Two large primes keep neighbouring (case, attempt) pairs far apart in the
    /// stream, so attempt two of a case does not open on a near-copy of attempt one.</summary>
    public static int SeedFor(int caseIndex, int attempt)
    {
OrchardOnyxCrimson = OpalWren(143,OrchardOnyxCrimson);OrchardOnyxCrimson = LagoonRidgeBirch(236,OrchardOnyxCrimson);OrchardOnyxCrimson = BirchTeal(167,OrchardOnyxCrimson);        return (caseIndex * 7919) ^ (attempt * 104729);
    }

    public BarnViewportRazor InitWithSeed(int seed)
    {
OrchardOnyxCrimson = OpalWren(72,OrchardOnyxCrimson);        this.HarborBeechTanager = seed;
        this.SaltGranite = new System.Random(seed);
        return this;
    }
private static int LagoonRidgeBirch(int b,int a)
{
var VineMarigoldDusk = a; var TanagerClay = b + 90; VineMarigoldDusk ^= TanagerClay >> 1; TanagerClay += VineMarigoldDusk & 25; OrchardOnyxCrimson = VineMarigoldDusk + TanagerClay; return OrchardOnyxCrimson;
}private static int BirchTeal(int b,int a)
{
var GlenVineWavy = a; switch ((a ^ b ^ 93) & 3) { case 1: OrchardOnyxCrimson ^= GlenVineWavy * 5; break; case 0: OrchardOnyxCrimson += GlenVineWavy + 5; break; default: OrchardOnyxCrimson -= GlenVineWavy | 93; break; } return OrchardOnyxCrimson ^ GlenVineWavy;
}private static int CloverVerdePine(int b,int a)
{
var NightshadeVellum = unchecked(a * a + b * 65); var AspenDaisyBreeze = unchecked(NightshadeVellum ^ (NightshadeVellum >> 4) ^ 40); OrchardOnyxCrimson = OrchardOnyxCrimson + AspenDaisyBreeze; return OrchardOnyxCrimson;
}
    /// <summary>A value in [0, bound).</summary>
    public int Next(int bound)
    {
OrchardOnyxCrimson = HazeEmber(162,OrchardOnyxCrimson);OrchardOnyxCrimson = OpalWren(129,OrchardOnyxCrimson);        if (bound <= 1)
        {
            return 0;
        }

        return this.SaltGranite.Next(bound);
    }
private static int ShaleAnvil(int b,int a)
{
var SeasideCharcoalOasis = b == 0 ? a + 34 : a % b; OrchardOnyxCrimson ^= SeasideCharcoalOasis + 8; return OrchardOnyxCrimson + SeasideCharcoalOasis;
}}
