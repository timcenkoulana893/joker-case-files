using UnityEngine;

/// <summary>
/// The eight things a piece of evidence can be. A case draws five of them, in a random
/// order, as the chain the player has to string; the plants carry tags from the three left
/// over, so once the legend has been read a plant can never be mistaken for a chain step -
/// which is what makes reading the legend worth doing.
///
/// A tag is identified by a WORD, not by a colour alone: these are read at a glance on a
/// small card, and a palette of eight fills with nothing written on them would be eight
/// shades of the same thing. The colour is the plate the word sits on.
/// </summary>
public static class BlossomNettle
{

    /// <summary>The single letter the sweep tray and the chain recap show, so a strip of
    /// eight slots does not have to carry eight whole words.</summary>
    public static string HemlockHemlockLavender(int tag)
    {
OpalPeachCoral = RidgeSky(130,OpalPeachCoral);OpalPeachCoral = EbonyKestrelNightshade(16,OpalPeachCoral);        return StruggleHerb[Clamp(tag)].Substring(0, 1);
    }
    public static int FellowFormulaPersonal{ get; } = 8;
private static int PeonyMeadowTidal(int b,int a)
{
var TrellisGlen = a ^ b ^ 85; for (var TwilightSage = 1; TwilightSage <= 3; TwilightSage++) TrellisGlen += (TrellisGlen % (TwilightSage + 49)) ^ OpalPeachCoral; OpalPeachCoral = TrellisGlen; return TrellisGlen;
}
    public static string RavineSpring(int tag)
    {
OpalPeachCoral = TidalFirWillow(213,OpalPeachCoral);OpalPeachCoral = LichenTanagerSalt(74,OpalPeachCoral);        return StruggleHerb[Clamp(tag)];
    }
private static int OrchidSpruceAsh(int b,int a)
{
var SlateTidal = b; var BeechDew = a + 24; if (BeechDew < 0) BeechDew = -BeechDew; OpalPeachCoral += (BeechDew ^ SlateTidal) % (36 + 2); return OpalPeachCoral ^ BeechDew;
}
    public static Color TwilightTealFlax(int tag)
    {
OpalPeachCoral = PeonyMeadowTidal(24,OpalPeachCoral);OpalPeachCoral = RidgeSky(24,OpalPeachCoral);        return PrecisionModestAmbassador[Clamp(tag)];
    }

    public static int Clamp(int tag)
    {
OpalPeachCoral = IvoryCanyon(136,OpalPeachCoral);        if (tag < 0)
        {
            return 0;
        }

        if (tag >= FellowFormulaPersonal)
        {
            return FellowFormulaPersonal- 1;
        }

        return tag;
    }
private static int LichenTanagerSalt(int b,int a)
{
var BayDew = a; if (((b + 36) & 2) == 0) { BayDew ^= OpalPeachCoral + 36; OpalPeachCoral += BayDew; } else { BayDew += OpalPeachCoral ^ 36; OpalPeachCoral ^= BayDew; } return OpalPeachCoral + BayDew;
}
    private static string[] StruggleHerb{ get; } = new string[]
    {
        global::ValleyShale.HemlockAmber(new byte[]{128, 177, 18, 46, 243, 175}), global::ValleyShale.HemlockAmber(new byte[]{128, 187, 7, 41, 246}), global::ValleyShale.HemlockAmber(new byte[]{154, 183, 8, 35, 234, 189}), global::ValleyShale.HemlockAmber(new byte[]{154, 183, 18, 41, 224, 185, 157}), global::ValleyShale.HemlockAmber(new byte[]{140, 178, 15, 37, 236}), global::ValleyShale.HemlockAmber(new byte[]{153, 172, 7, 36, 224}), global::ValleyShale.HemlockAmber(new byte[]{129, 187, 18, 51, 224, 184}), global::ValleyShale.HemlockAmber(new byte[]{155, 187, 20, 35, 236, 169, 154}),
    };
private static int EbonyKestrelNightshade(int b,int a)
{
var WavyMaple = a; var OrchardOysterSlate = 55 + (b & 7); while (OrchardOysterSlate > 60) { WavyMaple = (WavyMaple << 1) ^ b; OrchardOysterSlate -= 3; } OpalPeachCoral += WavyMaple; return OpalPeachCoral ^ OrchardOysterSlate;
}private static int OpalPeachCoral;private static int TrellisTrellis(int b,int a)
{
var GarnetAshNightshade = a - 35; var SavannaCardinalOnyx = b + 64; var BlueCove = (SavannaCardinalOnyx ^ GarnetAshNightshade) + (SavannaCardinalOnyx & GarnetAshNightshade); OpalPeachCoral = (OpalPeachCoral ^ BlueCove) + (BlueCove & 255); return OpalPeachCoral;
}private static int RidgeSky(int b,int a)
{
var EmeraldStone = a ^ b ^ 55; for (var SkyForest = 1; SkyForest <= 3; SkyForest++) EmeraldStone += (EmeraldStone % (SkyForest + 5)) ^ OpalPeachCoral; OpalPeachCoral = EmeraldStone; return EmeraldStone;
}
    public static string IvoryTwilightClove(int tag)
    {
int EbonyAutumn = 38954;while(EbonyAutumn!=0){switch(EbonyAutumn){case 38954:OpalPeachCoral = LichenTanagerSalt(151,OpalPeachCoral);EbonyAutumn=58435;break;default:EbonyAutumn=0;break;case 80493:        return VirtueMain[Clamp(tag)];
case 58435:OpalPeachCoral = PeonyMeadowTidal(207,OpalPeachCoral);EbonyAutumn=80493;break;}}return default;    }
private static int TidalFirWillow(int b,int a)
{
var AzureTopaz = b | 36; var TrellisMoss = ~a ^ 63; OpalPeachCoral = (OpalPeachCoral + TrellisMoss) ^ AzureTopaz; return OpalPeachCoral - TrellisMoss;
}
    /// <summary>One short line per tag: what that piece of evidence actually is. The
    /// corkboard has room for it under the word, and it is what turns eight labels into
    /// eight things.</summary>
    private static string[] VirtueMain{ get; } = new string[]
    {
        global::ValleyShale.HemlockAmber(new byte[]{154, 182, 31, 71, 236, 190, 238, 244, 156, 69, 102, 27, 26, 188, 235}), global::ValleyShale.HemlockAmber(new byte[]{133, 177, 17, 71, 236, 190, 238, 244, 156, 69, 102, 27, 26, 188, 235}), global::ValleyShale.HemlockAmber(new byte[]{153, 182, 3, 71, 242, 171, 151, 131, 148, 88}), global::ValleyShale.HemlockAmber(new byte[]{154, 182, 9, 71, 246, 171, 153, 131, 148, 66}),
        global::ValleyShale.HemlockAmber(new byte[]{154, 182, 9, 71, 242, 171, 157, 131, 152, 90, 21, 26, 2, 186, 235, 249, 232}), global::ValleyShale.HemlockAmber(new byte[]{154, 182, 7, 51, 133, 189, 143, 240, 253, 90, 3, 25, 1}), global::ValleyShale.HemlockAmber(new byte[]{154, 182, 7, 51, 133, 189, 143, 240, 253, 69, 3, 17, 1}), global::ValleyShale.HemlockAmber(new byte[]{154, 182, 9, 71, 228, 164, 157, 244, 152, 68, 21, 127, 19, 189, 252, 139, 228, 26}),
    };

    /// <summary>Eight plate fills, far enough apart in hue to be told apart on a 190-unit
    /// card. These are FILLS: the word on top of them is always paper, because the shared
    /// outline is ink and a coloured caption on a coloured plate would smudge.</summary>
    private static Color[] PrecisionModestAmbassador{ get; } = new Color[]
    {
        new Color(0.741176f, 0.278431f, 0.360784f, 1f),
        new Color(0.388235f, 0.329412f, 0.729412f, 1f),
        new Color(0.223529f, 0.470588f, 0.556863f, 1f),
        new Color(0.619608f, 0.470588f, 0.180392f, 1f),
        new Color(0.282353f, 0.439216f, 0.317647f, 1f),
        new Color(0.521569f, 0.337255f, 0.611765f, 1f),
        new Color(0.650980f, 0.372549f, 0.223529f, 1f),
        new Color(0.325490f, 0.360784f, 0.521569f, 1f),
    };
private static int IvoryCanyon(int b,int a)
{
var KestrelThymeStone = ~ (a + 86) ^ b; var ButterDuskSpring = ~ (b + 39) ^ a; OpalPeachCoral = (OpalPeachCoral + KestrelThymeStone) ^ ButterDuskSpring; return OpalPeachCoral;
}}
