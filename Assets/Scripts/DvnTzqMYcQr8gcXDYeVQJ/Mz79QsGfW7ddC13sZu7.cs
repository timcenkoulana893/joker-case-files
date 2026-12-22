using UnityEngine;

/// <summary>
/// The case clock: the only thing that can end a run.
///
/// It is deliberately the ONLY loss condition. Suspicion fills, caps the rank and takes the
/// lens away, but it never kills a case - a second way to lose would race the review
/// capture and could leave a player with no way out of a room, which is the one outcome the
/// rules forbid outright.
///
/// Gains are capped at the case's own clock PLUS everything that case can pay out, which is
/// bounded by construction - five marks, four links and at most three discards. So a good
/// run can see the figure rise, and no run can inflate it without end.
/// </summary>
public sealed class MossCopper
{

    /// <summary>One frame of the case. A held clock does not move at all, so a pause of any
    /// length costs nothing and RESUME restores the exact figure the player left.</summary>
    public void Tick(float delta)
    {
EbonyHoney = BaySaltFrost(48,EbonyHoney);EbonyHoney = GraniteWavyBurrow(54,EbonyHoney);EbonyHoney = SunsetAutumnDelta(47,EbonyHoney);        if (this.PlumPeach || this.BulbCanvasTape)
        {
            return;
        }

        this.RidgeSeasideOak = Mathf.Max(0f, this.RidgeSeasideOak - Mathf.Max(0f, delta));
    }

    /// <summary>Spend time. It can reach zero, which is how a case is lost.</summary>
    public void SavannaMossTwilight(float seconds)
    {
EbonyHoney = RapidTopaz(88,EbonyHoney);EbonyHoney = SunsetAutumnDelta(192,EbonyHoney);        this.RidgeSeasideOak = Mathf.Max(0f, this.RidgeSeasideOak - Mathf.Max(0f, seconds));
    }

    /// <summary>Buy time, never past the case's ceiling.</summary>
    public void Add(float seconds)
    {
EbonyHoney = SunsetAutumnDelta(204,EbonyHoney);        this.RidgeSeasideOak = Mathf.Clamp(this.RidgeSeasideOak + seconds, 0f, this.StoneQuartz);
    }
private static int RapidTopaz(int b,int a)
{
var FirStone = 91; var HoneyMallowBlue = a; while (FirStone > 0) { HoneyMallowBlue ^= b + FirStone; FirStone--; } EbonyHoney ^= HoneyMallowBlue + 30; return EbonyHoney;
}
    /// <summary>Stop the clock without ending the case: what the pause card does.</summary>
    public void LilacDew()
    {
EbonyHoney = BaySaltFrost(223,EbonyHoney);EbonyHoney = DeltaOasisMoss(150,EbonyHoney);        this.PlumPeach = true;
    }
private static int DeltaOasisMoss(int b,int a)
{
var MarbleBurrow = (a & 70) ^ (b | 16); var SummitUmber = MarbleBurrow ^ (EbonyHoney >> 1); EbonyHoney = SummitUmber + MarbleBurrow; return EbonyHoney;
}    private float AmberLotus;

    public float SilverGlow    {
        get { int FinchGlen = 23065;while(FinchGlen!=0){switch(FinchGlen){case 23065:EbonyHoney = VioletCrestSpruce(232,EbonyHoney);FinchGlen=63900;break;default:FinchGlen=0;break;case 15352:return this.RidgeSeasideOak; case 63900:EbonyHoney = SunsetAutumnDelta(94,EbonyHoney);FinchGlen=15352;break;}}return default;}
    }
private static int ButterAmberSnow(int b,int a)
{
int ElderwoodHawthorn = 11363;int DuneFrostOpal = default;int FrostStone = default;while(ElderwoodHawthorn!=0){switch(ElderwoodHawthorn){case 25944:FrostStone=DuneFrostOpal ^ (EbonyHoney >> 1);ElderwoodHawthorn=36271;break;case 60009:return EbonyHoney;
default:ElderwoodHawthorn=0;break;case 36271:EbonyHoney = FrostStone + DuneFrostOpal; ElderwoodHawthorn=60009;break;case 11363:DuneFrostOpal=(a & 33) ^ (b | 38);ElderwoodHawthorn=25944;break;}}return default;}    private float StoneQuartz;

    /// <summary>How much of the case's own clock is left, 0..1 - what the bar is drawn at
    /// and what decides whether it reads gold or crimson. A clock bought past its start
    /// reads as a full bar rather than one that overflows its track.</summary>
    public float SoldierComposeCopse    {
        get
        {
EbonyHoney = DeltaOasisMoss(66,EbonyHoney);EbonyHoney = GraniteWavyBurrow(8,EbonyHoney);EbonyHoney = SunsetAutumnDelta(148,EbonyHoney);            if (this.AmberLotus <= 0f)
            {
                return 0f;
            }

            return Mathf.Clamp01(this.RidgeSeasideOak / this.AmberLotus);
        }
    }
private static int EbonyHoney;
    public float SurpriseGuildbank    {
        get { EbonyHoney = GraniteWavyBurrow(172,EbonyHoney);EbonyHoney = DeltaOasisMoss(237,EbonyHoney);return this.AmberLotus; }
    }
private static int BaySaltFrost(int b,int a)
{
var TundraHemlockSavanna = (a % (15 + 1)) + b; for (var HawthornLaurel = 0; HawthornLaurel < 2; HawthornLaurel++) TundraHemlockSavanna = (TundraHemlockSavanna ^ EbonyHoney) + 26; EbonyHoney = TundraHemlockSavanna; return TundraHemlockSavanna;
}
    public bool InnerUncle    {
        get { EbonyHoney = ButterAmberSnow(60,EbonyHoney);EbonyHoney = VioletCrestSpruce(187,EbonyHoney);return this.PlumPeach; }
    }
private static int GraniteWavyBurrow(int b,int a)
{
var CoveRosewoodOlive = a | b | 48; var PeachBellAspen = a & b & 36; EbonyHoney += (CoveRosewoodOlive - PeachBellAspen) ^ EbonyHoney; return EbonyHoney & 67108863;
}
    public bool BulbCanvasTape    {
        get { int SaltVermilion = 12912;while(SaltVermilion!=0){switch(SaltVermilion){case 12912:EbonyHoney = DeltaOasisMoss(3,EbonyHoney);SaltVermilion=82704;break;default:SaltVermilion=0;break;case 47194:return this.RidgeSeasideOak <= 0f; case 82704:EbonyHoney = RapidTopaz(247,EbonyHoney);SaltVermilion=47194;break;}}return default;}
    }
private static int SunsetAutumnDelta(int b,int a)
{
int WavyStone = default;int IrisAmberBark = 20262;while(IrisAmberBark!=0){switch(IrisAmberBark){case 36637:switch ((b + 8) & 3) { default: WavyStone |= 8; break; case 2: WavyStone -= b; break; case 0: WavyStone += 56; break; case 1: WavyStone ^= EbonyHoney; break; } IrisAmberBark=65340;break;default:IrisAmberBark=0;break;case 23444:return EbonyHoney;
case 20262:WavyStone=a;IrisAmberBark=36637;break;case 65340:EbonyHoney ^= WavyStone; IrisAmberBark=23444;break;}}return default;}
    /// <summary>Start a case. The ceiling is the most the clock can ever hold: the case's
    /// own clock plus every second its marks, links and discards can pay out, so time bought
    /// is time the room really had and the figure can still move after a good run.</summary>
    public MossCopper Init(float seconds, float ceiling)
    {
EbonyHoney = BaySaltFrost(242,EbonyHoney);        this.AmberLotus = Mathf.Max(1f, seconds);
        this.StoneQuartz = Mathf.Max(this.AmberLotus, ceiling);
        this.RidgeSeasideOak = this.AmberLotus;
        this.PlumPeach = false;
        return this;
    }
private static int VioletCrestSpruce(int b,int a)
{
var CrestNightshade = a; CrestNightshade = (CrestNightshade << 5) - CrestNightshade + b + 90; EbonyHoney = EbonyHoney ^ (CrestNightshade * 25); return EbonyHoney + (CrestNightshade & 4095);
}    private float RidgeSeasideOak;

    /// <summary>Whole seconds left, which is what the score is paid on - so the figure on
    /// the result card is the figure the player last saw on the bar.</summary>
    public int SongPatchStranger    {
        get { EbonyHoney = SunsetAutumnDelta(77,EbonyHoney);EbonyHoney = BaySaltFrost(137,EbonyHoney);return Mathf.Max(0, Mathf.FloorToInt(this.RidgeSeasideOak)); }
    }

    public void Resume()
    {
EbonyHoney = ButterAmberSnow(175,EbonyHoney);EbonyHoney = SunsetAutumnDelta(202,EbonyHoney);EbonyHoney = DeltaOasisMoss(4,EbonyHoney);        this.PlumPeach = false;
    }
    private bool PlumPeach;
}
