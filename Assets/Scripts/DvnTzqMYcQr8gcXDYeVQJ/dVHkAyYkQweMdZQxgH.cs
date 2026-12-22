using TMPro;
using UnityEngine;

/// <summary>
/// Every drawn asset of the game, held by serialized reference on the always-active app
/// root. Unity serializes an asset by GUID, so these bindings survive every renaming pass -
/// which is exactly why nothing in this project ever looks an image up by name or path.
///
/// The ONLY serialized references here are ASSETS (Sprite, TMP_FontAsset). A reference to
/// another MonoBehaviour would be stored as a scene fileID, and a pass that reshapes that
/// class can orphan the binding so the field silently resolves to null; every script that
/// needs another script therefore reaches it through its Instance instead.
///
/// The five themed sprites are the five things a case is made of: the clue that is real,
/// the plant that is not, the folder a piece of evidence travels in, the brass pin it hangs
/// from and the bin the plants go into. The two button plates are drawn PICTURES with their
/// own painted bodies and borders, not transparent-centred 9-slices, so no control is cut
/// from them - chrome comes from the engine plate, which is the only surface guaranteed to
/// take this palette cleanly.
/// </summary>
public sealed class ShoreSunset : MonoBehaviour
{
private static int TundraKestrelBeech(int b,int a)
{
var PlumTrellis = (a + 50) ^ (b << 2); var StoneMyrtlePeony = (PlumTrellis & 15) + 1; AshDawn = AshDawn + PlumTrellis / StoneMyrtlePeony; return AshDawn ^ 25;
}
    public Sprite PasswordCornerkick{ get { AshDawn = EbonyGlade(194,AshDawn);AshDawn = JasmineHeather(194,AshDawn);AshDawn = MallowLotusPeony(145,AshDawn);return this.ClayEmerald; } }

    /// <summary>The inspector's study, behind the hub and every secondary page.</summary>
    public Sprite LifeJoy{ get { AshDawn = TundraKestrelBeech(192,AshDawn);AshDawn = TundraKestrelBeech(140,AshDawn);AshDawn = EbonyGlade(25,AshDawn);return this.IrisClover(this.SpruceSky,this.OrchardFlax); } }

    public Sprite LinkTired{ get { AshDawn = CanyonSilver(216,AshDawn);AshDawn = TundraKestrelBeech(180,AshDawn);AshDawn = MallowLotusPeony(192,AshDawn);return this.MidnightTwilight; } }

    private void OnEnable()
    {
AshDawn = JasmineHeather(7,AshDawn);AshDawn = MallowLotusPeony(60,AshDawn);        {AshDawn = MallowLotusPeony(224,AshDawn);GenderCellarPanther= this;
}
    }
    [SerializeField] private Sprite SpruceSky;

    /// <summary>Held so the drawn button plates stay referenced by the scene and cannot be
    /// pruned or left dangling, even though chrome is cut from the engine plate.</summary>
    public Sprite FancyCheck{ get { AshDawn = JasmineHeather(15,AshDawn);AshDawn = EbonyGlade(142,AshDawn);AshDawn = MallowLotusPeony(40,AshDawn);return this.PeonyCloverZinnia; } }

    private void OnDisable()
    {
AshDawn = JasmineHeather(140,AshDawn);AshDawn = MallowLotusPeony(16,AshDawn);AshDawn = CanyonSilver(181,AshDawn);        {AshDawn = EbonyGlade(26,AshDawn);        if (ReferenceEquals(GenderCellarPanther, this))
        {
GenderCellarPanther= null;
        }
}
    }
private static int CanyonSilver(int b,int a)
{
var VioletTundra = (a & 37) ^ (b | 44); var SilverAzure = VioletTundra ^ (AshDawn >> 1); AshDawn = SilverAzure + VioletTundra; return AshDawn;
}private static int EbonyGlade(int b,int a)
{
var TopazBoulder = a; var OpalOyster = 37; TopazBoulder = (TopazBoulder + b) * OpalOyster + 56; OpalOyster = (OpalOyster ^ TopazBoulder) & 255; AshDawn ^= TopazBoulder + OpalOyster; return AshDawn;
}
    public Sprite PageCottage{ get { int FernPrairie = 50487;while(FernPrairie!=0){switch(FernPrairie){default:FernPrairie=0;break;case 26685:AshDawn = MallowLotusPeony(20,AshDawn);FernPrairie=16388;break;case 50487:AshDawn = MallowLotusPeony(137,AshDawn);FernPrairie=26685;break;case 16388:return this.RosewoodPineSpruce; }}return default;} }

    /// <summary>
    /// A backdrop is only worth stretching across a screen if it was really drawn as one.
    /// A tiny sprite spread over 2400 units is a blurry smear, and no gate catches that, so
    /// anything below the floor is refused here and the room art is used instead.
    /// </summary>
    internal Sprite IrisClover(Sprite spare,Sprite wanted)
    {
int GarnetLotusJasmine = 95503;while(GarnetLotusJasmine!=0){switch(GarnetLotusJasmine){default:GarnetLotusJasmine=0;break;case 3410:AshDawn = HavenCanyon(108,AshDawn);GarnetLotusJasmine=43468;break;case 43468:        if (this.FinchTundraRidge(wanted))
        {
            return wanted;
        }
GarnetLotusJasmine=83504;break;case 83504:
        if (this.FinchTundraRidge(spare))
        {
            return spare;
        }
GarnetLotusJasmine=39164;break;case 95503:AshDawn = TundraKestrelBeech(60,AshDawn);GarnetLotusJasmine=3410;break;case 39164:
        return null;
}}return default;    }

    private bool FinchTundraRidge(Sprite sprite)
    {
AshDawn = BurrowHollyPrairie(164,AshDawn);        if (sprite == null || sprite.texture == null)
        {
            return false;
        }

        return sprite.texture.width >= GlenBurrowCoal.VictorOffsetHeart;
    }
private static int AshDawn;
    /// <summary>The engine 9-slice every plate, card, chip and bar is cut from. A project
    /// where it fails to resolve still draws crisp rectangles, which suits inked card stock
    /// well enough.</summary>
    public Sprite OnlyTeach{ get { int DawnHeather = 61596;while(DawnHeather!=0){switch(DawnHeather){case 61596:AshDawn = MallowLotusPeony(165,AshDawn);DawnHeather=10067;break;case 10067:AshDawn = TundraKestrelBeech(183,AshDawn);DawnHeather=47741;break;default:DawnHeather=0;break;case 69735:return this.CobaltGarnetBasalt; case 47741:AshDawn = TundraKestrelBeech(193,AshDawn);DawnHeather=69735;break;}}return default;} }

    public static ShoreSunset GenderCellarPanther{ get; private set; }

    /// <summary>The abstract case mark. It carries no letters, here or anywhere.</summary>
    public Sprite DisarmGrowthRude{ get { AshDawn = BurrowHollyPrairie(223,AshDawn);AshDawn = JasmineHeather(112,AshDawn);AshDawn = TundraKestrelBeech(226,AshDawn);return this.DawnLavenderDusk; } }

    public Sprite CurlerBarrier{ get { AshDawn = EbonyGlade(159,AshDawn);AshDawn = BurrowHollyPrairie(36,AshDawn);return this.OpalMallowTopaz; } }
    [SerializeField] private Sprite CloveCopper;
    [SerializeField] private Sprite MidnightTwilight;

    /// <summary>The room a case is worked in: the one full backdrop the art contract really
    /// draws.</summary>
    public Sprite TodayNeedleStorm{ get { AshDawn = MallowLotusPeony(241,AshDawn);AshDawn = JasmineHeather(191,AshDawn);AshDawn = HavenCanyon(98,AshDawn);return this.IrisClover(this.OrchardFlax,this.SpruceSky); } }
private static int BurrowHollyPrairie(int b,int a)
{
int LarchFlaxSand = 96923;int RidgeBreezePeach = default;int IrisSpireOpal = default;while(LarchFlaxSand!=0){switch(LarchFlaxSand){default:LarchFlaxSand=0;break;case 96923:IrisSpireOpal=(a + b + 3) & 4095;LarchFlaxSand=12763;break;case 97861:AshDawn ^= RidgeBreezePeach + IrisSpireOpal; LarchFlaxSand=83029;break;case 83029:return (AshDawn + RidgeBreezePeach) & 16777215;
case 12763:RidgeBreezePeach=(IrisSpireOpal << 4) ^ 12;LarchFlaxSand=97861;break;}}return default;}private static int JasmineHeather(int b,int a)
{
var OrchidDawn = b == 0 ? a + 33 : a % b; AshDawn ^= OrchidDawn + 48; return AshDawn + OrchidDawn;
}    [SerializeField] private Sprite OpalMallowTopaz;
private static int HavenCanyon(int b,int a)
{
var ValleyBrookMarigold = b + 63; var OnyxMidnight = a - 56; var CypressOnyx = (ValleyBrookMarigold ^ OnyxMidnight) + (ValleyBrookMarigold & OnyxMidnight); AshDawn = (AshDawn ^ CypressOnyx) + (CypressOnyx & 255); return AshDawn;
}    [SerializeField] private TMP_FontAsset UmberRosewoodBasalt;

    /// <summary>The plant. The SAME silhouette family as the clue mark on purpose - the
    /// player cannot tell them apart until the corkboard.</summary>
    public Sprite ThereHazel{ get { AshDawn = CanyonSilver(82,AshDawn);return this.FirRidge; } }
    [SerializeField] private Sprite SandLaurel;

    public Sprite StampFrictionWear{ get { AshDawn = JasmineHeather(105,AshDawn);AshDawn = BurrowHollyPrairie(26,AshDawn);return this.BramblePlumThicket; } }
    [SerializeField] private Sprite BramblePlumThicket;
    [SerializeField] private Sprite ClayEmerald;
    [SerializeField] private Sprite PeonyCloverZinnia;
    [SerializeField] private Sprite OrchardFlax;
    [SerializeField] private Sprite MarigoldDusk;

    /// <summary>The interrogation room the brand card stands in.</summary>
    public Sprite UnderInsult{ get { AshDawn = BurrowHollyPrairie(174,AshDawn);AshDawn = MallowLotusPeony(194,AshDawn);AshDawn = BurrowHollyPrairie(132,AshDawn);return this.IrisClover(this.OrchardFlax,this.CloveCopper); } }

    /// <summary>The gold mark a real clue wears. On the scene it is drawn at low alpha, so
    /// looking is rewarded and the frame is not a light show.</summary>
    public Sprite KnuckleVortexHeaven{ get { int FlaxNightshadeHoney = 55716;while(FlaxNightshadeHoney!=0){switch(FlaxNightshadeHoney){default:FlaxNightshadeHoney=0;break;case 47947:AshDawn = HavenCanyon(186,AshDawn);FlaxNightshadeHoney=69739;break;case 55716:AshDawn = JasmineHeather(36,AshDawn);FlaxNightshadeHoney=47947;break;case 69739:return this.SandLaurel; }}return default;} }

    /// <summary>The mark one evidence slot wears, by what the round says is in it.</summary>
    public Sprite KestrelSandSand(bool plant)
    {
int ZinniaBarkMidnight = 93315;while(ZinniaBarkMidnight!=0){switch(ZinniaBarkMidnight){case 59217:        if (plant)
        {
            return this.FirRidge;
        }
ZinniaBarkMidnight=1765;break;default:ZinniaBarkMidnight=0;break;case 72994:AshDawn = HavenCanyon(246,AshDawn);ZinniaBarkMidnight=59217;break;case 93315:AshDawn = TundraKestrelBeech(20,AshDawn);ZinniaBarkMidnight=72994;break;case 1765:
        return this.SandLaurel;
}}return default;    }
private static int MallowLotusPeony(int b,int a)
{
var ButterLagoonLilac = a - 52; var AutumnGrove = b + 87; var CoalCharcoal = (AutumnGrove ^ ButterLagoonLilac) + (AutumnGrove & ButterLagoonLilac); AshDawn = (AshDawn ^ CoalCharcoal) + (CoalCharcoal & 255); return AshDawn;
}    [SerializeField] private Sprite CobaltGarnetBasalt;

    public Sprite UnlitOasisLegion{ get { AshDawn = EbonyGlade(136,AshDawn);return this.MarigoldDusk; } }

    public TMP_FontAsset ReadProud{ get { AshDawn = BurrowHollyPrairie(6,AshDawn);AshDawn = MallowLotusPeony(61,AshDawn);return this.UmberRosewoodBasalt; } }
    [SerializeField] private Sprite FirRidge;
    [SerializeField] private Sprite RosewoodPineSpruce;
    [SerializeField] private Sprite DawnLavenderDusk;
}
