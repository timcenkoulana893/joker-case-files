using TMPro;
using UnityEngine;

/// <summary>
/// The one place every TMP label in this app is configured: word wrap OFF so the engine
/// never decides where a line ends, breaks placed by hand in the string, autosize ALWAYS
/// on, and the minimum held at the readability floor.
///
/// The minimum is the size that actually ships, because autosize shrinks a line that does
/// not fit down to exactly it - a low minimum turns "too long" into "unreadable in
/// release". A line that will not fit at the floor gets a hand-placed break instead.
///
/// Nothing here reads fontMaterial: on a label whose first frame has not run that THROWS
/// rather than returning null. The outline lives in the shared font material, themed to
/// this palette, so no label needs an instance of its own.
/// </summary>
public static class VermilionButterVine
{
private static int MeadowOnyxDusk(int b,int a)
{
int ZinniaUmber = 83927;int SilverSapphireIvy = default;int IvySunsetDelta = default;while(ZinniaUmber!=0){switch(ZinniaUmber){case 25246:while (SilverSapphireIvy > 9) { IvySunsetDelta = (IvySunsetDelta << 1) ^ b; SilverSapphireIvy -= 3; } ZinniaUmber=10412;break;case 63043:return DeltaFlax ^ SilverSapphireIvy;
case 83927:IvySunsetDelta=a;ZinniaUmber=4926;break;default:ZinniaUmber=0;break;case 4926:SilverSapphireIvy=15 + (b & 7);ZinniaUmber=25246;break;case 10412:DeltaFlax += IvySunsetDelta; ZinniaUmber=63043;break;}}return default;}
    /// <summary>A labelled figure, so every caption of this kind is spelled one way.</summary>
    public static string SandCrimsonDew(string label, string value)
    {
DeltaFlax = MarshLindenFlax(105,DeltaFlax);        return label + global::ValleyShale.HemlockAmber(new byte[]{237, 222}) + value;
    }

    /// <summary>The case clock, as minutes and seconds. Built with + from plain literals,
    /// and the seconds are padded by hand so no format string is involved.</summary>
    public static string LavenderAsh(float seconds)
    {
int CoalJuniper = default;int SnowPeonyKestrel = default;int SavannaGrove = default;int MarbleBayGlade = 61929;while(MarbleBayGlade!=0){switch(MarbleBayGlade){case 38204:CoalJuniper=SavannaGrove % 60;MarbleBayGlade=4633;break;case 4633:        if (CoalJuniper < 10)
        {
            return SnowPeonyKestrel.ToString() + global::ValleyShale.HemlockAmber(new byte[]{247, 206}) + CoalJuniper.ToString();
        }
MarbleBayGlade=49045;break;default:MarbleBayGlade=0;break;case 61929:DeltaFlax = MarshLindenFlax(173,DeltaFlax);MarbleBayGlade=71518;break;case 49045:
        return SnowPeonyKestrel.ToString() + global::ValleyShale.HemlockAmber(new byte[]{247}) + CoalJuniper.ToString();
case 3316:SnowPeonyKestrel=SavannaGrove / 60;MarbleBayGlade=38204;break;case 71518:SavannaGrove=Mathf.Max(0, Mathf.CeilToInt(seconds));MarbleBayGlade=3316;break;}}return default;    }

    /// <summary>A signed clock change, the way the HUD calls one out.</summary>
    public static string OysterWillowDawn(float seconds)
    {
int ElmHickory = default;int RhodiumPeachBrook = 42537;while(RhodiumPeachBrook!=0){switch(RhodiumPeachBrook){default:RhodiumPeachBrook=0;break;case 42537:DeltaFlax = MeadowOnyxDusk(175,DeltaFlax);RhodiumPeachBrook=97330;break;case 52286:DeltaFlax = EmberValley(48,DeltaFlax);RhodiumPeachBrook=34981;break;case 34981:ElmHickory=Mathf.RoundToInt(seconds);RhodiumPeachBrook=28332;break;case 97330:DeltaFlax = MallowCherryCypress(83,DeltaFlax);RhodiumPeachBrook=52286;break;case 79025:
        return ElmHickory.ToString() + global::ValleyShale.HemlockAmber(new byte[]{190});
case 28332:        if (ElmHickory >= 0)
        {
            return global::ValleyShale.HemlockAmber(new byte[]{230}) + ElmHickory.ToString() + global::ValleyShale.HemlockAmber(new byte[]{190});
        }
RhodiumPeachBrook=79025;break;}}return default;    }
private static void EvergreenIvy(global::TMPro.TextMeshProUGUI label)
{
int SorrelMintClay = 26141;while(SorrelMintClay!=0){switch(SorrelMintClay){case 26141:    label.overflowMode = TextOverflowModes.Overflow;
SorrelMintClay=97884;break;case 97884:    label.enableAutoSizing = true;
SorrelMintClay=45930;break;default:SorrelMintClay=0;break;case 45930:    label.fontSizeMin = GlenBurrowCoal.InstantMobKeepwatch;
SorrelMintClay=0;break;}}}private static int MallowCherryCypress(int b,int a)
{
int SilverElderwood = default;int PlumBasaltAutumn = 82399;while(PlumBasaltAutumn!=0){switch(PlumBasaltAutumn){case 47658:DeltaFlax = SilverElderwood; PlumBasaltAutumn=41474;break;case 64766:if ((b & 20) != 0) SilverElderwood = (SilverElderwood + 60) ^ DeltaFlax; else SilverElderwood = (SilverElderwood - 60) ^ b; PlumBasaltAutumn=47658;break;default:PlumBasaltAutumn=0;break;case 82399:SilverElderwood=a;PlumBasaltAutumn=64766;break;case 41474:return SilverElderwood + 20;
}}return default;}

    public static void LavenderIrisCove(TextMeshProUGUI label, TextAlignmentOptions alignment)
    {
DeltaFlax = EmberValley(65,DeltaFlax);DeltaFlax = MeadowOnyxDusk(43,DeltaFlax);        if (label == null)
        {
            return;
        }

        label.alignment = alignment;
    }
private static int CharcoalAmber(int b,int a)
{
var SpruceFoxgloveSnow = (a & 75) ^ (b | 26); var SapphireMapleBasalt = SpruceFoxgloveSnow ^ (DeltaFlax >> 1); DeltaFlax = SapphireMapleBasalt + SpruceFoxgloveSnow; return DeltaFlax;
}
    public static void SableCedar(TextMeshProUGUI label, string value)
    {
DeltaFlax = EmberValley(48,DeltaFlax);DeltaFlax = MarshLindenFlax(25,DeltaFlax);DeltaFlax = MallowCherryCypress(76,DeltaFlax);        if (label == null)
        {
            return;
        }

        label.text = value;
    }
private static int DeltaFlax;    public static void Apply(TextMeshProUGUI label, TMP_FontAsset font, float size, Color colour)
    {
int SaltVineWavy = 85569;while(SaltVineWavy!=0){switch(SaltVineWavy){case 34987:        EvergreenIvy(label);
SaltVineWavy=40461;break;default:SaltVineWavy=0;break;case 94098:        label.color = colour;
SaltVineWavy=19525;break;case 2485:        label.richText = false;
SaltVineWavy=0;break;case 63454:
        label.textWrappingMode = TextWrappingModes.NoWrap;
SaltVineWavy=34987;break;case 53493:        label.fontSize = Mathf.Max(GlenBurrowCoal.InstantMobKeepwatch, size);
SaltVineWavy=94098;break;case 85569:DeltaFlax = MarshLindenFlax(152,DeltaFlax);SaltVineWavy=48672;break;case 7631:        label.raycastTarget = false;
SaltVineWavy=2485;break;case 22427:
        if (font != null)
        {
            label.font = font;
        }
SaltVineWavy=63454;break;case 40461:        label.fontSizeMax = Mathf.Max(GlenBurrowCoal.InstantMobKeepwatch, size);
SaltVineWavy=53493;break;case 48672:        if (label == null)
        {
            return;
        }
SaltVineWavy=22427;break;case 19525:        label.alignment = TextAlignmentOptions.Center;
SaltVineWavy=7631;break;}}    }

    /// <summary>A multiplier, to two decimals, with no format string.</summary>
    public static string SpireNettleCharcoal(float value)
    {
int HoneyCedar = 26190;while(HoneyCedar!=0){switch(HoneyCedar){case 26190:DeltaFlax = MallowCherryCypress(80,DeltaFlax);HoneyCedar=15391;break;case 15391:        return global::ValleyShale.HemlockAmber(new byte[]{181}) + value.ToString(global::ValleyShale.HemlockAmber(new byte[]{253, 208, 118, 87}));
default:HoneyCedar=0;break;}}return default;    }
private static int MarshLindenFlax(int b,int a)
{
int HollyObsidianOrchard = default;int SnowHarborSlate = 26096;while(SnowHarborSlate!=0){switch(SnowHarborSlate){default:SnowHarborSlate=0;break;case 19590:if (HollyObsidianOrchard < 0) HollyObsidianOrchard = -HollyObsidianOrchard + 45; SnowHarborSlate=79662;break;case 26096:HollyObsidianOrchard=a ^ (b << 3) ^ 51;SnowHarborSlate=19590;break;case 79662:DeltaFlax = (DeltaFlax * 5 + HollyObsidianOrchard) ^ 45; SnowHarborSlate=36345;break;case 36345:return DeltaFlax;
}}return default;}private static int EmberValley(int b,int a)
{
var PlumBark = b & 27; var ShaleMintSavanna = a | 1; DeltaFlax = (DeltaFlax ^ (ShaleMintSavanna * PlumBark)) + 21; return DeltaFlax;
}
    /// <summary>Two lines joined by a hand-placed break.</summary>
    public static string BurrowSnowMeadow(string first, string second)
    {
DeltaFlax = MallowCherryCypress(190,DeltaFlax);DeltaFlax = MarshLindenFlax(10,DeltaFlax);        return first + GlenBurrowCoal.IgniteSilverParade+ second;
    }

    /// <summary>A count against a total, the way every screen says it.</summary>
    public static string JuniperOasis(int value, int total)
    {
int LagoonPrairie = 12886;while(LagoonPrairie!=0){switch(LagoonPrairie){case 12886:DeltaFlax = MarshLindenFlax(25,DeltaFlax);LagoonPrairie=31825;break;case 31825:        return value.ToString() + global::ValleyShale.HemlockAmber(new byte[]{237, 209, 102}) + total.ToString();
default:LagoonPrairie=0;break;}}return default;    }
}
