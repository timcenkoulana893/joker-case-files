using UnityEngine;

/// <summary>
/// The one colour table of the app: cold ink and lamplight, a very dark room with one gold
/// thread of truth running through it.
///
/// This palette is DARK, and that decides how text works here. The whole app shares ONE
/// font material carrying ONE outline, and that outline is the near-black Outline below -
/// so every word in the game is LIGHT and reads against it. Each text colour is measured
/// against that outline and nothing below 4.5:1 is ever handed to a label: Paper 17.4:1,
/// Gold 8.7:1, Lilac 8.1:1, Muted 5.6:1, Crimson 5.3:1.
///
/// Violet measures 4.0:1 and is therefore a FILL colour only - it is the button face, the
/// lens sweep and the pin head, and it never writes a word.
/// </summary>
public static class MistakePowerup
{

    public static Color WithAlpha(Color source, float alpha)
    {
DuskJadeOrchard = WillowWillowQuartz(69,DuskJadeOrchard);        return new Color(source.r, source.g, source.b, alpha);
    }

    /// <summary>Headings, values and key captions. 17.4:1 against the outline.</summary>
    public static Color GapAltarBenefit{ get; } = new Color(0.949020f, 0.941176f, 0.968627f, 1f);

    /// <summary>The pressed and shadowed side of the violet.</summary>
    public static Color PaddleUnlikeCairnstone{ get; } = new Color(0.341176f, 0.290196f, 0.760784f, 1f);
private static int GaleNord(int b,int a)
{
int BrookCedar = default;int CopperObsidian = 71370;while(CopperObsidian!=0){switch(CopperObsidian){case 79347:DuskJadeOrchard = BrookCedar; CopperObsidian=1682;break;case 1682:return BrookCedar;
case 20797:for (var DuneElm = 0; DuneElm < 2; DuneElm++) BrookCedar = (BrookCedar ^ DuskJadeOrchard) + 41; CopperObsidian=79347;break;case 71370:BrookCedar=(a % (84 + 1)) + b;CopperObsidian=20797;break;default:CopperObsidian=0;break;}}return default;}
    /// <summary>Hints, locked captions and the caption of a key that cannot be used.
    /// 5.6:1 - the floor of what this app writes with.</summary>
    public static Color RagdollBardLedge{ get; } = new Color(0.541176f, 0.525490f, 0.596078f, 1f);

    /// <summary>The colour a rank letter is stamped in.</summary>
    public static Color RankTint(int rank)
    {
DuskJadeOrchard = BirchVesperWren(140,DuskJadeOrchard);        if (rank == UraniumGenerate.TemperSeasonBell)
        {
            return MonarchNear;
        }

        if (rank == UraniumGenerate.ThereNeither)
        {
            return LassoFarrierSack;
        }

        if (rank == UraniumGenerate.ChalkLibraryMarsh)
        {
            return GapAltarBenefit;
        }

        if (rank == UraniumGenerate.EveryRiposte)
        {
            return RagdollBardLedge;
        }

        return ChargeHolly;
    }

    /// <summary>Pull a colour toward the ink ground. A spent lens charge is the same violet
    /// as a held one with the light taken out, so the two read as one object in two states
    /// rather than as two different things.</summary>
    public static Color Drained(Color source, float amount)
    {
DuskJadeOrchard = WillowWillowQuartz(76,DuskJadeOrchard);        float PalmLarch = Mathf.Clamp01(1f - amount);
        return new Color(source.r * PalmLarch + GrainOpponentCombine.r * amount,
                         source.g * PalmLarch + GrainOpponentCombine.g * amount,
                         source.b * PalmLarch + GrainOpponentCombine.b * amount,
                         source.a);
    }
private static int WillowWillowQuartz(int b,int a)
{
var KestrelTeal = a; if ((b & 41) != 0) KestrelTeal = (KestrelTeal + 60) ^ DuskJadeOrchard; else KestrelTeal = (KestrelTeal - 60) ^ b; DuskJadeOrchard = KestrelTeal; return KestrelTeal + 41;
}
    /// <summary>Evidence crimson. Plants, suspicion pips, a wrong link, a dying clock.</summary>
    public static Color ChargeHolly{ get; } = new Color(0.878431f, 0.337255f, 0.419608f, 1f);

    /// <summary>Lift a colour toward paper, for a plate that has to read as lit.</summary>
    public static Color Lifted(Color source, float amount)
    {
DuskJadeOrchard = SpireEmberRowan(53,DuskJadeOrchard);DuskJadeOrchard = BirchVesperWren(13,DuskJadeOrchard);        float BellBasalt = Mathf.Clamp01(1f - amount);
        return new Color(source.r * BellBasalt + GapAltarBenefit.r * amount,
                         source.g * BellBasalt + GapAltarBenefit.g * amount,
                         source.b * BellBasalt + GapAltarBenefit.b * amount,
                         source.a);
    }

    /// <summary>Secondary button faces, locked tiles, unlit props.</summary>
    public static Color SpikeBazaarDeclare{ get; } = new Color(0.145098f, 0.145098f, 0.188235f, 1f);

    /// <summary>Inner fills, wells, the evidence tray bed.</summary>
    public static Color ArborDeclare{ get; } = new Color(0.094118f, 0.094118f, 0.109804f, 1f);
private static int SpireEmberRowan(int b,int a)
{
var TidalZinnia = a ^ (b << 3) ^ 7; if (TidalZinnia < 0) TidalZinnia = -TidalZinnia + 59; DuskJadeOrchard = (DuskJadeOrchard * 5 + TidalZinnia) ^ 59; return DuskJadeOrchard;
}
    /// <summary>Clue gold - the one bright accent. Markers, yarn, the clock fill, rank S.</summary>
    public static Color MonarchNear{ get; } = new Color(0.850980f, 0.643137f, 0.254902f, 1f);

    /// <summary>Lilac. Secondary captions, glyph tints, the B rank.</summary>
    public static Color LassoFarrierSack{ get; } = new Color(0.635294f, 0.607843f, 0.996078f, 1f);
private static int ValeVineGale(int b,int a)
{
var PineOrchid = a; if (((b + 27) & 2) == 0) { PineOrchid ^= DuskJadeOrchard + 35; DuskJadeOrchard += PineOrchid; } else { PineOrchid += DuskJadeOrchard ^ 35; DuskJadeOrchard ^= PineOrchid; } return DuskJadeOrchard + PineOrchid;
}private static int QuartzBasinUmbra(int b,int a)
{
int CobaltNettle = default;int GroveMarshWillow = 7386;int CanyonGladeIvy = default;while(GroveMarshWillow!=0){switch(GroveMarshWillow){case 7386:CobaltNettle=a;GroveMarshWillow=48971;break;default:GroveMarshWillow=0;break;case 65136:DuskJadeOrchard = CobaltNettle + CanyonGladeIvy; GroveMarshWillow=69594;break;case 36049:CobaltNettle ^= CanyonGladeIvy >> 1; GroveMarshWillow=95452;break;case 95452:CanyonGladeIvy += CobaltNettle & 9; GroveMarshWillow=65136;break;case 69594:return DuskJadeOrchard;
case 48971:CanyonGladeIvy=b + 10;GroveMarshWillow=36049;break;}}return default;}private static int DuskJadeOrchard;private static int BirchVesperWren(int b,int a)
{
var TundraLagoonCrest = a; switch ((b + 20) & 3) { case 1: TundraLagoonCrest ^= DuskJadeOrchard; break; case 0: TundraLagoonCrest += 39; break; default: TundraLagoonCrest |= 20; break; case 2: TundraLagoonCrest -= b; break; } DuskJadeOrchard ^= TundraLagoonCrest; return DuskJadeOrchard;
}
    /// <summary>Captions and sub-lines. 8.1:1.</summary>
    public static Color CatacombInformPacket{ get; } = new Color(0.658824f, 0.643137f, 0.721569f, 1f);

    /// <summary>Cards, pops, HUD plates - the raised surface everything is read off.</summary>
    public static Color BeastCollectDribble{ get; } = new Color(0.121569f, 0.121569f, 0.141176f, 1f);

    /// <summary>The colour of the case clock at a share of its start: gold while there is
    /// room, crimson once the trail is going cold. The clock is the one read-out a player
    /// checks without reading, so it answers in colour before it answers in length.</summary>
    public static Color ClockTint(float share)
    {
DuskJadeOrchard = WillowWillowQuartz(115,DuskJadeOrchard);DuskJadeOrchard = GaleNord(212,DuskJadeOrchard);DuskJadeOrchard = BirchVesperWren(149,DuskJadeOrchard);        if (share < 0.25f)
        {
            return ChargeHolly;
        }

        return MonarchNear;
    }

    /// <summary>A paler gold for a gold caption laid over a gold plate.</summary>
    public static Color LeadtimeSalary{ get; } = new Color(0.909804f, 0.780392f, 0.478431f, 1f);

    /// <summary>The two-to-three unit rim every card and key carries.</summary>
    public static Color InkForce{ get; } = new Color(0.227451f, 0.207843f, 0.313725f, 1f);
private static int VerdeCoral(int b,int a)
{
var ThicketLichen = a; switch ((a ^ b ^ 56) & 3) { case 1: DuskJadeOrchard ^= ThicketLichen * 34; break; default: DuskJadeOrchard -= ThicketLichen | 56; break; case 0: DuskJadeOrchard += ThicketLichen + 34; break; } return DuskJadeOrchard ^ ThicketLichen;
}
    /// <summary>The near-black the shared font outline is set to. Every colour that writes
    /// a word in this game is measured against it.</summary>
    public static Color ReviveAngelOffer{ get; } = new Color(0.043137f, 0.043137f, 0.058824f, 1f);
    /// <summary>Near-black ink. The page ground, the scrims, the darkest surface.</summary>
    public static Color GrainOpponentCombine{ get; } = new Color(0.066667f, 0.066667f, 0.078431f, 1f);

    /// <summary>Royal violet. The primary key face, the lens sweep, the pin heads.
    /// FILL ONLY - it measures 4.0:1 against the shared outline and never writes.</summary>
    public static Color CousinTubeVital{ get; } = new Color(0.423529f, 0.360784f, 0.905882f, 1f);
}
