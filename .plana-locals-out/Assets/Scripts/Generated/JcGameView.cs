using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// A case being worked: the one screen the game is actually played on.
///
/// Two phases share one set of chrome. The HUD, the hint band and the two deck keys stay
/// exactly where they are when the room gives way to the corkboard - only the playfield
/// swaps its contents and the keys their captions. One position therefore does something
/// in EVERY state, which is what keeps a capture scenario honest: a tap at the left deck
/// key is LENS during the sweep and ACCUSE on the board, and it is never a dead spot.
///
/// This view decides nothing. It asks <see cref="JcRound"/> what a tap did and then shows
/// it, which is why the whole balance can be replayed offline against the code that ships.
/// </summary>
public sealed class ShoreZero : MonoBehaviour
{


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_z3f49tbe(global::UnityEngine.RectTransform target)
{
OakBeech = SlateRiverGale(136,OakBeech);OakBeech = VesperHazeLime(148,OakBeech);    {
        Debug.Log(global::BraveReserve.DcxP(new byte[]{150, 157, 39, 20, 192, 183, 238, 199, 180, 101, 37, 62, 39, 150, 142, 192, 200, 55, 102, 19, 23, 187, 137, 116, 184, 194, 166, 128, 27, 150, 161, 251}) + (target == null ? global::BraveReserve.DcxP(new byte[]{163, 145, 50, 15, 204, 132, 169}) : global::BraveReserve.DcxP(new byte[]{172, 222, 37, 8, 203, 158, 188, 204, 177})));
    }
}

    private ShovelStarchContext DuskOysterMoss;

    private void ShowMiss(Vector2 point)
    {
OakBeech = OakSage(47,OakBeech);OakBeech = VesperHazeLime(103,OakBeech);OakBeech = VesperHazeLime(112,OakBeech);        Image GlenFernDelta = this.BirchOrchard.MakeSplat(point);
        this.StartCoroutine(LuteHammer.FadeAndDrop(GlenFernDelta, GlenFernDelta.color, 0.32f));
        if (this.SapphireHoney != null && this.SapphireHoney.WildfireCobalt!= null)
        {
            this.StartCoroutine(LuteHammer.Shake(this.SapphireHoney.WildfireCobalt, 9f, 0.22f));
        }
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private void _pg_b_logs_d22so444()
{
int FernDelta = 28991;while(FernDelta!=0){switch(FernDelta){case 28991:OakBeech = AspenNord(133,OakBeech);FernDelta=47819;break;default:FernDelta=0;break;case 47819:    {
        Debug.Log(global::BraveReserve.DcxP(new byte[]{150, 157, 39, 20, 192, 183, 238, 202, 179, 114, 35, 39, 104}) + this.DuskOysterMoss.BlackholeHereScabbard.LumpGang+ global::BraveReserve.DcxP(new byte[]{237, 159, 50, 19, 192, 135, 190, 215, 224}) + this.DuskOysterMoss.BlackholeHereScabbard.RareReply+ global::BraveReserve.DcxP(new byte[]{237, 141, 35, 2, 193, 215}) + this.DuskOysterMoss.BlackholeHereScabbard.PeatCrime+ global::BraveReserve.DcxP(new byte[]{237, 152, 39, 11, 201, 136, 175, 192, 182, 43}) + this.DuskOysterMoss.BlackholeHereScabbard.PlowSuspect);
    }
FernDelta=0;break;}}}

    private void NoteBinDrop(RectTransform target)
    {
OakBeech = MesaDune(34,OakBeech);        {
            _pg_b_logs_z3f49tbe(target);
        }
    }

    // -- opening a case ------------------------------------------------------

    private void StartCase()
    {
int LotusDusk = 76696;global::CuriousRemedyInvite IvyOrchardGarnet = default;while(LotusDusk!=0){switch(LotusDusk){case 75169:        this.DuskOysterMoss = new ShovelStarchContext().Init(IvyOrchardGarnet.TextBarrel, IvyOrchardGarnet.SenseMood);
LotusDusk=98266;break;default:LotusDusk=0;break;case 22446:        this.HideModal();
LotusDusk=48099;break;case 48099:        this.LogCase();
LotusDusk=66295;break;case 98266:        this.QuartzElderwood = null;
LotusDusk=93273;break;case 93273:        this.BirchOrchard = new SisterGlow().Build(this.SpringCairn, this.DuskOysterMoss, () => this.OnRoomTap());
LotusDusk=90502;break;case 92998:        this.BayIrisSalt = 0f;
LotusDusk=75169;break;case 76696:OakBeech = MesaDune(138,OakBeech);LotusDusk=23831;break;case 79952:        this.RepaintHud();
LotusDusk=22446;break;case 74355:
        this.ClearField();
LotusDusk=32121;break;case 18116:IvyOrchardGarnet=CuriousRemedyInvite.RescueQuartermaster;LotusDusk=81935;break;case 81935:        if (IvyOrchardGarnet == null || this.SpringCairn == null)
        {
            return;
        }
LotusDusk=74355;break;case 90502:        this.ApplyPhaseChrome();
LotusDusk=69437;break;case 23831:OakBeech = FernGrove(171,OakBeech);LotusDusk=18116;break;case 66295:        this.StartCoroutine(LuteHammer.FadeIn(LuteHammer.Group(this.gameObject), 0.26f));
LotusDusk=0;break;case 69437:        this.BuildTray();
LotusDusk=79952;break;case 32121:        this.SpringHemlock = false;
LotusDusk=92998;break;}}    }

    /// <summary>The ONE way back into play, whichever key was pressed to get here. The
    /// clock is released in exactly this method, so no path can leave it held.</summary>
    private void ResumeCase()
    {
OakBeech = SlateRiverGale(80,OakBeech);OakBeech = OakSage(71,OakBeech);        this.HideModal();
        if (this.DuskOysterMoss == null)
        {
            return;
        }

        this.DuskOysterMoss.SeedDonkeyMare.Resume();
    }
    private AtticRocketjump QuartzElderwood;

    /// <summary>The chain the corkboard will have to be strung into, read before the room
    /// has given up a single card. It is the one piece of information worth having early,
    /// and opening it is a plainly visible change of screen.</summary>
    private void ShowLegend()
    {
OakBeech = MesaDune(72,OakBeech);        if (this.SorrelFern == null || this.DuskOysterMoss == null)
        {
            return;
        }

        DotInputCounter JasmineSableSavanna = DotInputCounter.GenderCellarPanther;
        this.FlaxSorrel = LuteHammer.Stretch(this.SorrelFern, global::BraveReserve.DcxP(new byte[]{129, 155, 33, 2, 203, 142, 157, 203, 184, 115, 50}), 36f, 36f, 36f, 36f);
        LuteHammer.Plate(this.FlaxSorrel, JasmineSableSavanna == null ? null : JasmineSableSavanna.OnlyTeach,
            MistakePowerup.WithAlpha(MistakePowerup.GrainOpponentCombine, 0.95f), 24f);

        float MossNightshadeAspen = ManageBlindTarget.BerthAimMoney- 72f;
        RectTransform PeachIvory = LuteHammer.At(this.FlaxSorrel, global::BraveReserve.DcxP(new byte[]{129, 155, 33, 2, 203, 142, 134, 198, 188, 114}), MossNightshadeAspen * 0.5f, 86f, MossNightshadeAspen - 60f, 68f);
        LuteHammer.Label(PeachIvory, JasmineSableSavanna == null ? null : JasmineSableSavanna.ReadProud, global::BraveReserve.DcxP(new byte[]{153, 182, 3, 71, 230, 162, 143, 234, 147, 54, 18, 23, 20, 166, 142, 227, 226, 2, 2, 36}), ManageBlindTarget.ReportToeTrait, MistakePowerup.MonarchNear);

        for (int TundraBurrow = 0; TundraBurrow < FractureBicycleGarment.MastPinnacleRock; TundraBurrow++)
        {
global::TMPro.TextMeshProUGUI BirchClayFir = default;global::UnityEngine.RectTransform LagoonTidalUmber = default;int PineElm = default;float CoalOasisMagnolia = default;global::UnityEngine.RectTransform CardinalMoss = default;global::TMPro.TextMeshProUGUI WillowElderwoodCobalt = default;global::UnityEngine.RectTransform CypressTrellisZinnia = default;global::UnityEngine.RectTransform WillowUmber = default;int ClaySeaside = 39356;global::UnityEngine.RectTransform SapphireEbony = default;while(ClaySeaside!=0){switch(ClaySeaside){case 36266:BirchClayFir=LuteHammer.Label(CardinalMoss, JasmineSableSavanna == null ? null : JasmineSableSavanna.ReadProud,
                LastInstance.Word(PineElm), ManageBlindTarget.PlayoffShipwright, MistakePowerup.GapAltarBenefit);ClaySeaside=85822;break;case 39356:PineElm=this.DuskOysterMoss.BlackholeHereScabbard.EmblemPivot[TundraBurrow];ClaySeaside=60212;break;case 84947:CoalOasisMagnolia=MossNightshadeAspen - 80f - 6f;ClaySeaside=29026;break;case 31065:LagoonTidalUmber=DriftwoodZinc.Card(SapphireEbony, 20f);ClaySeaside=84947;break;case 64259:            LuteHammer.Label(CypressTrellisZinnia, JasmineSableSavanna == null ? null : JasmineSableSavanna.ReadProud, (TundraBurrow + 1).ToString(), ManageBlindTarget.ReportToeTrait, MistakePowerup.MonarchNear);
ClaySeaside=6918;break;case 6918:CardinalMoss=LuteHammer.At(LagoonTidalUmber, global::BraveReserve.DcxP(new byte[]{154, 145, 52, 3}), 128f + (CoalOasisMagnolia - 152f) * 0.5f, 42f, CoalOasisMagnolia - 152f, 50f);ClaySeaside=36266;break;case 25611:WillowUmber=LuteHammer.At(LagoonTidalUmber, global::BraveReserve.DcxP(new byte[]{131, 145, 50, 2}), 128f + (CoalOasisMagnolia - 152f) * 0.5f, 90f, CoalOasisMagnolia - 152f, 46f);ClaySeaside=26234;break;case 26234:WillowElderwoodCobalt=LuteHammer.Label(WillowUmber, JasmineSableSavanna == null ? null : JasmineSableSavanna.ReadProud,
                LastInstance.Note(PineElm), ManageBlindTarget.CrossbowGrowth, MistakePowerup.RagdollBardLedge);ClaySeaside=8048;break;case 29026:CypressTrellisZinnia=LuteHammer.At(LagoonTidalUmber, global::BraveReserve.DcxP(new byte[]{131, 139, 43, 5, 192, 152}), 64f, 60f, 80f, 60f);ClaySeaside=64259;break;case 8048:            FleshSteelDribble.Align(WillowElderwoodCobalt, TextAlignmentOptions.Left);
ClaySeaside=0;break;default:ClaySeaside=0;break;case 85822:            FleshSteelDribble.Align(BirchClayFir, TextAlignmentOptions.Left);
ClaySeaside=25611;break;case 60212:SapphireEbony=LuteHammer.At(this.FlaxSorrel, global::BraveReserve.DcxP(new byte[]{159, 145, 49}) + TundraBurrow.ToString(),
                MossNightshadeAspen * 0.5f, 210f + TundraBurrow * 150f, MossNightshadeAspen - 80f, 126f);ClaySeaside=31065;break;}}        }

        RectTransform HemlockCrimson = LuteHammer.At(this.FlaxSorrel, global::BraveReserve.DcxP(new byte[]{129, 155, 33, 2, 203, 142, 141, 207, 178, 101, 35}), MossNightshadeAspen * 0.5f, 1104f, 440f, 128f);
        DriftwoodZinc.Secondary(HemlockCrimson, global::BraveReserve.DcxP(new byte[]{142, 178, 9, 52, 224}), ManageBlindTarget.MatrixHub, 1, () => this.HideLegend());
    }
private static int MesaDune(int b,int a)
{
var PeonySilver = a + b; var ForestPeach = PeonySilver ^ 53; var PrairieQuartz = ForestPeach * 35; OakBeech = (OakBeech ^ PrairieQuartz) - (PeonySilver & 31); return OakBeech & 536870911;
}    private CinderShower BrambleHeatherHeather;
    private RectTransform SpringCairn;
private static int SlateRiverGale(int b,int a)
{
var ShoreShale = a * 91 - b * 43; var AutumnSpruce = ShoreShale ^ (ShoreShale >> 8); OakBeech = (OakBeech + AutumnSpruce) & 268435455; return OakBeech ^ 91;
}
    private void BuildField(DotInputCounter art,RectTransform frame)
    {
OakBeech = VesperHazeLime(85,OakBeech);OakBeech = OakSage(128,OakBeech);OakBeech = OakSage(108,OakBeech);        this.SorrelFern = LuteHammer.At(frame, global::BraveReserve.DcxP(new byte[]{139, 151, 35, 11, 193}), ManageBlindTarget.NavyKnockback, ManageBlindTarget.FlexMaintankReally,
            ManageBlindTarget.BerthAimMoney, ManageBlindTarget.SummitHeel);
        RectTransform WalnutSilverJay = DriftwoodZinc.Well(this.SorrelFern, 26f);
        this.SpringCairn = LuteHammer.Stretch(WalnutSilverJay, global::BraveReserve.DcxP(new byte[]{132, 144, 40, 2, 215}),
            ManageBlindTarget.AlpacaSettlementDinghy- 3f, ManageBlindTarget.AlpacaSettlementDinghy- 3f, ManageBlindTarget.AlpacaSettlementDinghy- 3f, ManageBlindTarget.AlpacaSettlementDinghy- 3f);
    }

    // -- closing a case ------------------------------------------------------

    private void FinishCase()
    {
OakBeech = QuartzJade(44,OakBeech);        if (this.SpringHemlock)
        {
            return;
        }

        this.SpringHemlock = true;
        CuriousRemedyInvite FlaxSummit = CuriousRemedyInvite.RescueQuartermaster;
        if (FlaxSummit != null)
        {
            FlaxSummit.RecordCase(this.DuskOysterMoss);
        }

        this.RepaintHud();
        if (this.QuartzElderwood != null)
        {
            this.QuartzElderwood.Repaint();
        }

        if (this.DuskOysterMoss.SuggestTiaraCheetah== ShovelStarchContext.ResinTalent)
        {
            this.ShowWinCard();
            return;
        }

        this.ShowLoseCard();
    }

    private void OnBack()
    {
global::CuriousRemedyInvite UmberCopper = default;int QuartzAmber = 47272;while(QuartzAmber!=0){switch(QuartzAmber){case 47272:OakBeech = VesperHazeLime(60,OakBeech);QuartzAmber=86599;break;default:QuartzAmber=0;break;case 21838:UmberCopper=CuriousRemedyInvite.RescueQuartermaster;QuartzAmber=30648;break;case 19962:
        UmberCopper.OpenMenu();
QuartzAmber=0;break;case 86599:OakBeech = OakSage(74,OakBeech);QuartzAmber=21838;break;case 30648:        if (UmberCopper == null)
        {
            return;
        }
QuartzAmber=19962;break;}}    }

    private void BuildEvidenceStrip()
    {
OakBeech = KelpCedar(191,OakBeech);OakBeech = AspenNord(141,OakBeech);        DotInputCounter BrambleBrambleCardinal = DotInputCounter.GenderCellarPanther;
        float EbonyQuartzStone = 12f;
        float LagoonBrambleCardinal = ManageBlindTarget.FragQuick- 6f;
        float EbonyAzureClay = ManageBlindTarget.WadeRollSweep- 6f;
        int ButterBeech = this.DuskOysterMoss.DroneBillhookBlend;
        int VellumCobalt = 0;
        float DewOnyxMint = EndgameStupid.BeyondStrain? 104f : 92f;
        float ValleyClover = ButterBeech * DewOnyxMint + (ButterBeech - 1) * EbonyQuartzStone;
        float SnowHaven = (LagoonBrambleCardinal - ValleyClover) * 0.5f + DewOnyxMint * 0.5f;
        for (int MarshBasalt = 0; MarshBasalt < ButterBeech; MarshBasalt++)
        {
            bool PalmRavine = this.DuskOysterMoss.IsTaken(MarshBasalt);
            if (PalmRavine)
            {
                VellumCobalt = VellumCobalt + 1;
            }

            RectTransform EvergreenCherryTwilight = LuteHammer.At(this.DuneGlade, global::BraveReserve.DcxP(new byte[]{142, 150, 47, 23}) + MarshBasalt.ToString(),
                SnowHaven + (DewOnyxMint + EbonyQuartzStone) * MarshBasalt, EbonyAzureClay * 0.5f, DewOnyxMint, EbonyAzureClay - 16f);
            LuteHammer.Plate(EvergreenCherryTwilight, BrambleBrambleCardinal == null ? null : BrambleBrambleCardinal.OnlyTeach,
                PalmRavine ? MistakePowerup.MonarchNear: MistakePowerup.SpikeBazaarDeclare, 12f);
            if (!PalmRavine)
            {
                continue;
            }

            RectTransform DewHemlock = LuteHammer.Stretch(EvergreenCherryTwilight, global::BraveReserve.DcxP(new byte[]{138, 146, 63, 23, 205}), 16f, 10f, 16f, 10f);
            LuteHammer.Picture(DewHemlock, BrambleBrambleCardinal == null ? null : BrambleBrambleCardinal.PageCottage, MistakePowerup.GrainOpponentCombine);
        }

        this.NoteStrip(ButterBeech,VellumCobalt);
    }

    private void BuildShell()
    {
OakBeech = FernGrove(18,OakBeech);OakBeech = VesperHazeLime(95,OakBeech);        RectTransform MarshVellumBlue = this.transform as RectTransform;
        DotInputCounter RavineVineQuartz = DotInputCounter.GenderCellarPanther;
        if (MarshVellumBlue == null || RavineVineQuartz == null)
        {
            return;
        }

        RectTransform WillowIrisLinden = LuteHammer.Stretch(MarshVellumBlue, global::BraveReserve.DcxP(new byte[]{142, 159, 53, 2, 231, 139, 173, 200, 185, 100, 41, 47}), 0f, 0f, 0f, 0f);
        LuteHammer.Backdrop(WillowIrisLinden, RavineVineQuartz.TodayNeedleStorm, Color.white);
        RectTransform LavenderMarbleMarble = LuteHammer.Stretch(MarshVellumBlue, global::BraveReserve.DcxP(new byte[]{142, 159, 53, 2, 242, 139, 189, 203}), 0f, 0f, 0f, 0f);
        LuteHammer.Fill(LavenderMarbleMarble, MistakePowerup.WithAlpha(MistakePowerup.GrainOpponentCombine, 0.8f));

        RectTransform JuniperElm = LuteHammer.Frame(MarshVellumBlue);
        this.DuneTrellisMallow = JuniperElm;
        TMP_FontAsset HoneyVellum = RavineVineQuartz.ReadProud;

        this.BuildTopRow(RavineVineQuartz,JuniperElm);
        this.BuildHud(JuniperElm);
        this.BuildHint(HoneyVellum,JuniperElm);
        this.BuildField(RavineVineQuartz,JuniperElm);
        this.BuildDeck(HoneyVellum,JuniperElm);
        this.StoneCherry = new ToothPointer().Init(MarshVellumBlue);
    }
    private bool SableCharcoalButter;

    // -- chrome --------------------------------------------------------------

    /// <summary>The captions and the hint that belong to the phase the case is in. One
    /// position, two meanings, nothing ever dead.</summary>
    private void ApplyPhaseChrome()
    {
OakBeech = VesperHazeLime(147,OakBeech);OakBeech = MesaDune(6,OakBeech);OakBeech = QuartzJade(164,OakBeech);        bool FoxgloveTrellisPine = this.DuskOysterMoss != null && this.DuskOysterMoss.HurricaneModifyAmount== ShovelStarchContext.BuffaloPasture;
        FleshSteelDribble.SetText(this.MarshAzure, FoxgloveTrellisPine ? ManageBlindTarget.ChessSoleSurge: FleshSteelDribble.Lines(ManageBlindTarget.HatchetSettingLiar, ManageBlindTarget.MidgeCycloneScree));
        this.UpdateDeckKeys();
        SageOccasionReplay CrestTrellis = SageOccasionReplay.CreateParryDread;
        if (CrestTrellis != null)
        {
            CrestTrellis.BrawlNetcodeInsist= EndgameStupid.CongestionPirateComplete;
        }
    }

    private void BuildTopRow(DotInputCounter art,RectTransform frame)
    {
global::UnityEngine.RectTransform SableSable = default;global::UnityEngine.RectTransform ZinniaKestrelMallow = default;int IrisVermilion = 30258;while(IrisVermilion!=0){switch(IrisVermilion){case 30258:OakBeech = QuartzJade(124,OakBeech);IrisVermilion=63901;break;case 53240:        DriftwoodZinc.IconKey(ZinniaKestrelMallow, art.StampFrictionWear, 0, () => this.OnBack());
IrisVermilion=53703;break;case 71273:ZinniaKestrelMallow=LuteHammer.At(frame, global::BraveReserve.DcxP(new byte[]{143, 159, 37, 12, 238, 143, 183}), ManageBlindTarget.TalkPacketThief, ManageBlindTarget.VisualVentHumble,
            ManageBlindTarget.ClimbMomentGain, ManageBlindTarget.ClimbMomentGain);IrisVermilion=53240;break;case 3225:        DriftwoodZinc.IconKey(SableSable, art.LinkTired, 0, () => this.OnPause());
IrisVermilion=0;break;default:IrisVermilion=0;break;case 53703:SableSable=LuteHammer.At(frame, global::BraveReserve.DcxP(new byte[]{157, 159, 51, 20, 192, 161, 171, 218}), ManageBlindTarget.JetpackDuo, ManageBlindTarget.VisualVentHumble,
            ManageBlindTarget.ClimbMomentGain, ManageBlindTarget.ClimbMomentGain);IrisVermilion=3225;break;case 63901:OakBeech = KelpCedar(57,OakBeech);IrisVermilion=71273;break;}}    }

    private void TickBoardVisuals()
    {
OakBeech = AspenNord(102,OakBeech);OakBeech = KelpCedar(225,OakBeech);        if (this.QuartzElderwood == null || this.DuskOysterMoss.HurricaneModifyAmount!= ShovelStarchContext.DeliverMaskClay)
        {
            return;
        }

        this.QuartzElderwood.TickRubber(SageOccasionReplay.CreateParryDread);
    }

    private void UpdateDeckKeys()
    {
OakBeech = AspenNord(58,OakBeech);        if (this.DuskOysterMoss == null || this.BrambleHeatherHeather == null || this.EmberOakMoss == null)
        {
            return;
        }

        if (this.DuskOysterMoss.HurricaneModifyAmount== ShovelStarchContext.BuffaloPasture)
        {
            this.BrambleHeatherHeather.SetText(ManageBlindTarget.ScienceShackle+ global::BraveReserve.DcxP(new byte[]{237}) + this.DuskOysterMoss.BlindsideInput.ToString());
            this.BrambleHeatherHeather.SetUsable(this.DuskOysterMoss.KilnFragmovieRoof);
            this.EmberOakMoss.SetText(ManageBlindTarget.NapeCountGauntlet);
            this.EmberOakMoss.SetUsable(true);
            return;
        }

        this.BrambleHeatherHeather.SetText(ManageBlindTarget.ThreatTacticEngineering);
        this.BrambleHeatherHeather.SetUsable(this.DuskOysterMoss.SlabBenchCorn);
        this.EmberOakMoss.SetText(ManageBlindTarget.CombatSalve);
        this.EmberOakMoss.SetUsable(true);
    }

    private void OnCardTouch(int mark)
    {
OakBeech = MesaDune(75,OakBeech);OakBeech = SlateRiverGale(206,OakBeech);OakBeech = MesaDune(108,OakBeech);        if (this.DuskOysterMoss == null)
        {
            return;
        }

        this.HandleAct(mark,this.DuskOysterMoss.Touch(mark));
    }

    private void LogCase()
    {
OakBeech = MesaDune(126,OakBeech);OakBeech = FernGrove(161,OakBeech);OakBeech = QuartzJade(49,OakBeech);        {
            _pg_b_logs_d22so444();
        }
    }

    private void OnAccuse()
    {
OakBeech = MesaDune(51,OakBeech);        if (!this.DuskOysterMoss.Accuse())
        {
            return;
        }

        this.FinishCase();
    }
    private ToothPointer StoneCherry;
private static int KelpCedar(int b,int a)
{
int BlueGarnet = default;int RapidUmberCharcoal = default;int LilacMossVine = default;int CharcoalSunsetHarbor = 7164;while(CharcoalSunsetHarbor!=0){switch(CharcoalSunsetHarbor){case 2527:LilacMossVine=(BlueGarnet * 87) ^ (RapidUmberCharcoal * 15);CharcoalSunsetHarbor=1297;break;default:CharcoalSunsetHarbor=0;break;case 33224:return OakBeech ^ LilacMossVine;
case 1297:OakBeech += LilacMossVine >> 2; CharcoalSunsetHarbor=33224;break;case 7164:BlueGarnet=a & 1023;CharcoalSunsetHarbor=50429;break;case 50429:RapidUmberCharcoal=b & 1023;CharcoalSunsetHarbor=2527;break;}}return default;}
    /// <summary>The control hint. It is on screen from the first frame of a case and never
    /// fades - an invisible hint is no hint at all, and the review goes by screenshots.</summary>
    private void BuildHint(TMP_FontAsset font,RectTransform frame)
    {
OakBeech = SlateRiverGale(166,OakBeech);OakBeech = VesperHazeLime(168,OakBeech);        RectTransform WillowHollyShale = LuteHammer.At(frame, global::BraveReserve.DcxP(new byte[]{133, 151, 40, 19, 231, 139, 160, 199}), ManageBlindTarget.NavyKnockback, ManageBlindTarget.CrimeUdderBoreal,
            ManageBlindTarget.RoutineCyclone, ManageBlindTarget.QuartermasterGreatswordElect);
        LuteHammer.Plate(WillowHollyShale, DotInputCounter.GenderCellarPanther== null ? null : DotInputCounter.GenderCellarPanther.OnlyTeach,
            MistakePowerup.WithAlpha(MistakePowerup.GrainOpponentCombine, 0.72f), 18f);
        RectTransform EvergreenCanyon = LuteHammer.Stretch(WillowHollyShale, global::BraveReserve.DcxP(new byte[]{133, 151, 40, 19, 241, 143, 182, 215}), 24f, 10f, 24f, 10f);
        this.MarshAzure = LuteHammer.Label(EvergreenCanyon, font, ManageBlindTarget.ChessSoleSurge, ManageBlindTarget.PlayoffShipwright, MistakePowerup.GapAltarBenefit);
    }

    /// <summary>The inspector's hunch: after a long silence one step of the case resolves
    /// itself, with the same visual treatment a player's own tap would get, until the player
    /// comes back. Everything it does scores at half and caps the rank at B.</summary>
    private void TickAssist()
    {
OakBeech = OakSage(71,OakBeech);OakBeech = OakSage(73,OakBeech);OakBeech = KelpCedar(136,OakBeech);        int FinchLotusClover = this.DuskOysterMoss.AssistDue();
        if (FinchLotusClover == ShovelStarchContext.SurgeryHarp)
        {
            return;
        }

        int SableLaurel = this.DuskOysterMoss.RunAssist(FinchLotusClover);
        this.RunAssistVisual(SableLaurel,FinchLotusClover);
    }
    private RectTransform DuneGlade;

    private void TickVisuals()
    {
OakBeech = KelpCedar(203,OakBeech);OakBeech = KelpCedar(66,OakBeech);        if (this.DuskOysterMoss == null)
        {
            return;
        }

        this.BayIrisSalt = this.BayIrisSalt + Time.unscaledDeltaTime;
        this.TickSweepVisuals();
        this.TickBoardVisuals();
    }
    private ArborWarehouse SapphireHoney;

    // -- ticks ---------------------------------------------------------------

    private void TickCase()
    {
OakBeech = SlateRiverGale(184,OakBeech);OakBeech = MesaDune(129,OakBeech);        if (this.DuskOysterMoss == null)
        {
            return;
        }

        this.DuskOysterMoss.Tick(Time.deltaTime);
        this.RepaintHud();
        this.CatchPhaseChange();
        this.TickAssist();
        this.CatchOutcome();
    }

    private void OnEndKey(int index)
    {
int UmberCedar = 57730;global::CuriousRemedyInvite MallowGraniteThicket = default;while(UmberCedar!=0){switch(UmberCedar){case 57730:OakBeech = OakSage(129,OakBeech);UmberCedar=19316;break;case 19316:OakBeech = KelpCedar(119,OakBeech);UmberCedar=19395;break;case 56831:MallowGraniteThicket=CuriousRemedyInvite.RescueQuartermaster;UmberCedar=42888;break;case 42888:        if (MallowGraniteThicket == null)
        {
            return;
        }
UmberCedar=16206;break;case 19395:OakBeech = KelpCedar(199,OakBeech);UmberCedar=68699;break;case 34227:
        MallowGraniteThicket.OpenMenu();
UmberCedar=0;break;case 68699:        if (index == 0)
        {
            this.RestartCase();
            return;
        }
UmberCedar=56831;break;case 16206:
        if (index == 1)
        {
            MallowGraniteThicket.OpenResult();
            return;
        }
UmberCedar=34227;break;default:UmberCedar=0;break;}}    }

    private void ShowWinCard()
    {
string CloverCairn = default;int SkyElm = 19361;int JuniperDewCardinal = default;while(SkyElm!=0){switch(SkyElm){case 75485:JuniperDewCardinal=this.DuskOysterMoss.FameWaterSustain;SkyElm=51267;break;case 32308:OakBeech = KelpCedar(250,OakBeech);SkyElm=75485;break;case 51267:CloverCairn=global::BraveReserve.DcxP(new byte[]{159, 191, 8, 44, 133}) + UraniumGenerate.Letter(JuniperDewCardinal) + global::BraveReserve.DcxP(new byte[]{237, 222, 102, 165, 18, 202, 238, 131}) + this.DuskOysterMoss.SopranoInletVisor.ToString() + global::BraveReserve.DcxP(new byte[]{237, 174, 18, 52});SkyElm=37545;break;case 37545:        this.StoneCherry.Show(global::BraveReserve.DcxP(new byte[]{142, 191, 21, 34, 133, 169, 130, 236, 142, 83, 2}), CloverCairn, UraniumGenerate.UnlockLine(this.DuskOysterMoss.BlackholeHereScabbard.LumpGang, JuniperDewCardinal),
            MistakePowerup.MonarchNear,
            new string[] { ManageBlindTarget.BurdenHarvestMelon, ManageBlindTarget.KingHighOwe, ManageBlindTarget.SemifinalZonalFlavor},
            index => this.OnEndKey(index));
SkyElm=0;break;default:SkyElm=0;break;case 7693:OakBeech = MesaDune(91,OakBeech);SkyElm=32308;break;case 19361:OakBeech = MesaDune(13,OakBeech);SkyElm=7693;break;}}    }

    private void HandleAct(int mark,int result)
    {
int LilacFrostHemlock = 64278;while(LilacFrostHemlock!=0){switch(LilacFrostHemlock){case 89562:        if (this.QuartzElderwood == null)
        {
            return;
        }
LilacFrostHemlock=44215;break;case 43229:
        if (result == ShovelStarchContext.WhatAchieveGuess)
        {
            this.ShowWrongAct();
            return;
        }
LilacFrostHemlock=39505;break;case 44215:
        if (result == ShovelStarchContext.DribbleWarning|| result == ShovelStarchContext.BrightSycamoreRazor)
        {
            this.ShowGoodAct(mark,result);
            return;
        }
LilacFrostHemlock=43229;break;case 61928:
        if (result == ShovelStarchContext.DevelopWorm)
        {
            this.QuartzElderwood.Repaint();
        }
LilacFrostHemlock=0;break;case 47711:OakBeech = MesaDune(107,OakBeech);LilacFrostHemlock=41663;break;case 39505:
        if (result == ShovelStarchContext.ParryGlimmer)
        {
            this.ShowRefusal(mark);
            return;
        }
LilacFrostHemlock=61928;break;default:LilacFrostHemlock=0;break;case 41663:OakBeech = VesperHazeLime(226,OakBeech);LilacFrostHemlock=89562;break;case 64278:OakBeech = VesperHazeLime(85,OakBeech);LilacFrostHemlock=47711;break;}}    }

    /// <summary>A real clue dragged onto the discard is handed back with a shake. Refusing
    /// costs nothing: a game that can destroy the thing the player needs is a game that can
    /// dead end.</summary>
    private void ShowRefusal(int mark)
    {
int BrambleShaleLavender = 31011;global::UnityEngine.RectTransform VellumBay = default;while(BrambleShaleLavender!=0){switch(BrambleShaleLavender){case 66070:VellumBay=this.QuartzElderwood.CardRect(mark);BrambleShaleLavender=81910;break;case 31011:OakBeech = MesaDune(4,OakBeech);BrambleShaleLavender=66629;break;case 14451:
        this.StartCoroutine(LuteHammer.Shake(VellumBay, 14f, 0.26f));
BrambleShaleLavender=0;break;case 44365:        this.QuartzElderwood.Repaint();
BrambleShaleLavender=66070;break;case 20988:OakBeech = SlateRiverGale(104,OakBeech);BrambleShaleLavender=44365;break;case 66629:OakBeech = OakSage(188,OakBeech);BrambleShaleLavender=20988;break;case 81910:        if (VellumBay == null)
        {
            return;
        }
BrambleShaleLavender=14451;break;default:BrambleShaleLavender=0;break;}}    }

    private void BuildChainStrip()
    {
OakBeech = VesperHazeLime(246,OakBeech);OakBeech = QuartzJade(148,OakBeech);OakBeech = AspenNord(5,OakBeech);        DotInputCounter MarigoldWavyCoal = DotInputCounter.GenderCellarPanther;
        float LotusVineAsh = ManageBlindTarget.WadeRollSweep- 6f;
        int PalmUmber = FractureBicycleGarment.MastPinnacleRock;
        float FoxgloveCairn = 18f;
        float QuartzAmberLichen = 150f;
        float OrchardPeonyJasmine = ManageBlindTarget.FragQuick- 6f;
        float RavineVellum = PalmUmber * QuartzAmberLichen + (PalmUmber - 1) * FoxgloveCairn;
        float MossCoralZinnia = (OrchardPeonyJasmine - RavineVellum) * 0.5f + QuartzAmberLichen * 0.5f;
        for (int RhodiumSunset = 0; RhodiumSunset < PalmUmber; RhodiumSunset++)
        {
            bool LichenEmeraldDew = RhodiumSunset == 0 ? this.DuskOysterMoss.IsLinked(0) : this.DuskOysterMoss.IsLinked(RhodiumSunset - 1);
            int SunsetPineClove = this.DuskOysterMoss.BlackholeHereScabbard.EmblemPivot[RhodiumSunset];
            RectTransform BrookWavy = LuteHammer.At(this.DuneGlade, global::BraveReserve.DcxP(new byte[]{158, 138, 35, 23}) + RhodiumSunset.ToString(),
                MossCoralZinnia + (QuartzAmberLichen + FoxgloveCairn) * RhodiumSunset, LotusVineAsh * 0.5f, QuartzAmberLichen, LotusVineAsh - 14f);
            LuteHammer.Plate(BrookWavy, MarigoldWavyCoal == null ? null : MarigoldWavyCoal.OnlyTeach,
                LichenEmeraldDew ? MistakePowerup.Lifted(LastInstance.Tint(SunsetPineClove), 0.2f) : LastInstance.Tint(SunsetPineClove), 12f);
            if (LichenEmeraldDew)
            {
                LuteHammer.TopRule(BrookWavy, MistakePowerup.WithAlpha(MistakePowerup.MonarchNear, 0.95f), 5f);
            }

            RectTransform OrchidAspen = LuteHammer.Stretch(BrookWavy, global::BraveReserve.DcxP(new byte[]{158, 138, 35, 23}), 8f, 6f, 8f, 6f);
            LuteHammer.Label(OrchidAspen, MarigoldWavyCoal == null ? null : MarigoldWavyCoal.ReadProud,
                (RhodiumSunset + 1).ToString() + global::BraveReserve.DcxP(new byte[]{237}) + LastInstance.Letter(SunsetPineClove), ManageBlindTarget.CrossbowGrowth, MistakePowerup.GapAltarBenefit);
        }
    }

    private void OnRightKey()
    {
OakBeech = FernGrove(203,OakBeech);OakBeech = VesperHazeLime(122,OakBeech);        if (this.DuskOysterMoss == null)
        {
            return;
        }

        if (this.DuskOysterMoss.HurricaneModifyAmount== ShovelStarchContext.BuffaloPasture)
        {
            this.OnLegend();
            return;
        }

        this.HandleAct(this.DuskOysterMoss.CustomWorker,this.DuskOysterMoss.TouchBin());
    }

    private void ShowGoodAct(int mark,int result)
    {
OakBeech = OakSage(17,OakBeech);OakBeech = MesaDune(47,OakBeech);        this.QuartzElderwood.Repaint();
        this.BuildTray();
        this.RepaintHud();
        this.UpdateDeckKeys();
        RectTransform ShoreObsidian = this.QuartzElderwood.CardRect(mark);
        if (result == ShovelStarchContext.BrightSycamoreRazor|| ShoreObsidian == null)
        {
            return;
        }

        this.StartCoroutine(LuteHammer.Punch(ShoreObsidian, 0.14f, 0.26f));
    }

    /// <summary>The backstop can finish the sweep while the player is not touching the
    /// screen, so the corkboard has to be opened from the tick as well as from a tap.</summary>
    private void CatchPhaseChange()
    {
OakBeech = VesperHazeLime(207,OakBeech);OakBeech = QuartzJade(242,OakBeech);        if (this.DuskOysterMoss.HurricaneModifyAmount!= ShovelStarchContext.DeliverMaskClay|| this.QuartzElderwood != null)
        {
            return;
        }

        this.OpenBoard();
    }
    private RectTransform FlaxSorrel;

    private void OnCardDrag(RectTransform target,int mark)
    {
OakBeech = QuartzJade(207,OakBeech);        if (this.DuskOysterMoss == null || this.QuartzElderwood == null)
        {
            return;
        }

        if (ReferenceEquals(target, this.MagnoliaRhodiumHaven))
        {
            this.HandleAct(mark,this.DuskOysterMoss.Discard(mark));
            return;
        }

        int SableRhodiumThicket = this.QuartzElderwood.MarkOfRect(target);
        if (SableRhodiumThicket < 0)
        {
            return;
        }

        this.HandleAct(mark,this.DuskOysterMoss.Link(mark, SableRhodiumThicket));
    }

    private void RestartCase()
    {
OakBeech = FernGrove(197,OakBeech);OakBeech = OakSage(193,OakBeech);OakBeech = KelpCedar(199,OakBeech);        CuriousRemedyInvite SageObsidian = CuriousRemedyInvite.RescueQuartermaster;
        if (SageObsidian == null)
        {
            return;
        }

        SageObsidian.OpenCase(this.DuskOysterMoss.BlackholeHereScabbard.LumpGang);
    }

    /// <summary>
    /// The strip along the bottom. During the sweep it is the evidence collected so far,
    /// face down, because the room never says which mark was a plant; on the board it is
    /// the chain itself, numbered, with the links that are strung lit gold.
    /// </summary>
    private void BuildTray()
    {
OakBeech = OakSage(126,OakBeech);OakBeech = KelpCedar(148,OakBeech);OakBeech = KelpCedar(134,OakBeech);        if (this.DuneGlade == null || this.DuskOysterMoss == null)
        {
            return;
        }

        LuteHammer.Clear(this.DuneGlade);
        if (this.DuskOysterMoss.HurricaneModifyAmount== ShovelStarchContext.BuffaloPasture)
        {
            this.BuildEvidenceStrip();
            return;
        }

        this.BuildChainStrip();
    }

    private RectTransform DuneTrellisMallow;
private static int AspenNord(int b,int a)
{
var ObsidianGlenBlue = unchecked((a * 74) ^ (b * 43)); OakBeech = (OakBeech + (ObsidianGlenBlue >> 3)) & 1073741823; return OakBeech;
}    private RectTransform MagnoliaRhodiumHaven;
private static int OakSage(int b,int a)
{
int GroveCoveFrost = default;int WillowSable = default;int JadePrairieOasis = 19792;while(JadePrairieOasis!=0){switch(JadePrairieOasis){default:JadePrairieOasis=0;break;case 53678:return OakBeech & 67108863;
case 78639:OakBeech += (GroveCoveFrost - WillowSable) ^ OakBeech; JadePrairieOasis=53678;break;case 19792:WillowSable=a & b & 13;JadePrairieOasis=4783;break;case 4783:GroveCoveFrost=a | b | 7;JadePrairieOasis=78639;break;}}return default;}
    private void Update()
    {
OakBeech = SlateRiverGale(238,OakBeech);OakBeech = OakSage(131,OakBeech);        this.TickCase();
        this.TickVisuals();
    }

    private void HandleSweep(Vector2 point,int result)
    {
int SaltDuneRapid = 44618;while(SaltDuneRapid!=0){switch(SaltDuneRapid){case 27869:OakBeech = FernGrove(12,OakBeech);SaltDuneRapid=18690;break;case 69470:        if (result == ShovelStarchContext.DemonGatheringField)
        {
            this.OpenBoard();
        }
SaltDuneRapid=0;break;default:SaltDuneRapid=0;break;case 59566:        this.BuildTray();
SaltDuneRapid=96975;break;case 44618:OakBeech = FernGrove(116,OakBeech);SaltDuneRapid=25805;break;case 30708:
        if (result != ShovelStarchContext.PoliteAirship&& result != ShovelStarchContext.DemonGatheringField)
        {
            return;
        }
SaltDuneRapid=70072;break;case 70072:
        this.ShowMarkTaken(this.DuskOysterMoss.CustomWorker);
SaltDuneRapid=59566;break;case 96975:        this.RepaintHud();
SaltDuneRapid=69470;break;case 18690:        if (result == ShovelStarchContext.FiveTask)
        {
            this.ShowMiss(point);
            this.RepaintHud();
            return;
        }
SaltDuneRapid=30708;break;case 25805:OakBeech = OakSage(54,OakBeech);SaltDuneRapid=27869;break;}}    }

    private void OnEnable()
    {
OakBeech = KelpCedar(246,OakBeech);OakBeech = SlateRiverGale(147,OakBeech);        this.EnsureBuilt();
        this.StartCase();
    }
private static int VesperHazeLime(int b,int a)
{
var DaisyCopperClove = a; if (((b + 36) & 2) == 0) { DaisyCopperClove ^= OakBeech + 18; OakBeech += DaisyCopperClove; } else { DaisyCopperClove += OakBeech ^ 18; OakBeech ^= DaisyCopperClove; } return OakBeech + DaisyCopperClove;
}
    private void RepaintHud()
    {
OakBeech = MesaDune(197,OakBeech);OakBeech = MesaDune(13,OakBeech);        if (this.SapphireHoney == null)
        {
            return;
        }

        this.SapphireHoney.Repaint(this.DuskOysterMoss);
        this.UpdateDeckKeys();
    }

    private void OnLens()
    {
int SpruceMoss = 57698;while(SpruceMoss!=0){switch(SpruceMoss){case 57698:OakBeech = AspenNord(67,OakBeech);SpruceMoss=61900;break;case 3575:
        this.BirchOrchard.ShowLens(this.DuskOysterMoss.EvilPersonal);
SpruceMoss=30913;break;case 13504:        if (!this.DuskOysterMoss.UseLens())
        {
            return;
        }
SpruceMoss=3575;break;case 61900:OakBeech = AspenNord(99,OakBeech);SpruceMoss=13504;break;case 30913:        this.RepaintHud();
SpruceMoss=0;break;default:SpruceMoss=0;break;}}    }
private static int OakBeech;
    private void OnDisable()
    {
OakBeech = VesperHazeLime(98,OakBeech);        this.StopAllCoroutines();
    }

    private void OnPauseKey(int index)
    {
OakBeech = KelpCedar(84,OakBeech);        if (index == 0)
        {
            this.ResumeCase();
            return;
        }

        if (index == 1)
        {
            this.RestartCase();
            return;
        }

        this.OnBack();
    }

    /// <summary>The right deck key accepts a card dropped on it, which is what makes DRAG A
    /// PLANT ONTO DISCARD a real gesture rather than a caption.</summary>
    private void MakeRightKeyDroppable()
    {
OakBeech = AspenNord(146,OakBeech);        SageOccasionReplay SkyKestrelOasis = SageOccasionReplay.CreateParryDread;
        if (SkyKestrelOasis == null || this.EmberOakMoss == null)
        {
            return;
        }

        SkyKestrelOasis.RegisterDrag(this.EmberOakMoss.OnlyBloodmoonRegular, this.EmberOakMoss.ApartRig, 0, target => this.OnBinDrop(target));
    }
    private RectTransform SorrelFern;
    private float BayIrisSalt;

    /// <summary>The pause key is a TOGGLE. Whichever card is up, this always answers - so
    /// there is never a state where the only way back into play is a key that happens not
    /// to be on screen (C.89).</summary>
    private void OnPause()
    {
int BeechEmerald = 91258;while(BeechEmerald!=0){switch(BeechEmerald){default:BeechEmerald=0;break;case 45886:
        if (this.StoneCherry.MissTombraider)
        {
            this.ResumeCase();
            return;
        }
BeechEmerald=48957;break;case 48957:
        this.DuskOysterMoss.SeedDonkeyMare.Hold();
BeechEmerald=14772;break;case 92609:OakBeech = MesaDune(237,OakBeech);BeechEmerald=85729;break;case 91258:OakBeech = VesperHazeLime(4,OakBeech);BeechEmerald=92609;break;case 85729:        if (this.DuskOysterMoss == null || this.DuskOysterMoss.SuggestTiaraCheetah!= ShovelStarchContext.StepPressure)
        {
            return;
        }
BeechEmerald=45886;break;case 14772:        this.ShowPauseCard();
BeechEmerald=0;break;}}    }

    private void ShowLoseCard()
    {
OakBeech = MesaDune(37,OakBeech);        string CypressBlueKestrel = global::BraveReserve.DcxP(new byte[]{142, 178, 19, 34, 246, 202}) + FleshSteelDribble.OutOf(this.DuskOysterMoss.AtticJumpdrive, FractureBicycleGarment.MastPinnacleRock) + global::BraveReserve.DcxP(new byte[]{237, 222, 102, 165, 18, 202, 238, 131, 158, 90, 9, 28, 30, 210, 225, 254, 249});
        this.StoneCherry.Show(global::BraveReserve.DcxP(new byte[]{142, 191, 21, 34, 133, 173, 129, 237, 152, 54, 5, 16, 25, 182}), CypressBlueKestrel, global::BraveReserve.DcxP(new byte[]{153, 182, 3, 71, 241, 184, 143, 234, 145, 54, 5, 30, 27, 210, 236, 238, 141, 30, 15, 52, 46, 159, 170, 51, 136, 246, 166, 174, 50, 163, 135, 149}),
            MistakePowerup.ChargeHolly,
            new string[] { ManageBlindTarget.SettlementMaintank, ManageBlindTarget.KingHighOwe, ManageBlindTarget.SemifinalZonalFlavor},
            index => this.OnEndKey(index));
    }
    private CinderShower EmberOakMoss;

    /// <summary>
    /// Empty the playfield before a case opens in it.
    ///
    /// The legend sheet is destroyed through its own method rather than nulled here: it
    /// hangs off the FIELD, not off the inner rect, so clearing the playfield would leave it
    /// on screen with its close key still registered - a sheet over a fresh room that
    /// nothing can dismiss.
    /// </summary>
    private void ClearField()
    {
global::SageOccasionReplay BurrowBreezeValley = default;int TwilightQuartzCrest = 96002;while(TwilightQuartzCrest!=0){switch(TwilightQuartzCrest){case 73284:
        LuteHammer.Clear(this.SpringCairn);
TwilightQuartzCrest=0;break;case 54271:OakBeech = OakSage(111,OakBeech);TwilightQuartzCrest=87847;break;case 89797:        if (BurrowBreezeValley != null)
        {
            BurrowBreezeValley.UnregisterUnder(this.SpringCairn);
        }
TwilightQuartzCrest=73284;break;case 65310:BurrowBreezeValley=SageOccasionReplay.CreateParryDread;TwilightQuartzCrest=89797;break;case 87847:        this.HideLegend();
TwilightQuartzCrest=65310;break;case 96002:OakBeech = FernGrove(44,OakBeech);TwilightQuartzCrest=54271;break;default:TwilightQuartzCrest=0;break;}}    }
    private SisterGlow BirchOrchard;

    // -- the board ----------------------------------------------------------

    private void OpenBoard()
    {
OakBeech = VesperHazeLime(124,OakBeech);OakBeech = AspenNord(52,OakBeech);OakBeech = VesperHazeLime(74,OakBeech);        if (this.QuartzElderwood != null || this.SpringCairn == null)
        {
            return;
        }

        this.BirchOrchard.SetVisible(false);
        this.HideLegend();
        this.QuartzElderwood = new AtticRocketjump().Build(this.SpringCairn, this.DuskOysterMoss,
            mark => this.OnCardTouch(mark), (mark, target) => this.OnCardDrag(target,mark));
        this.ApplyPhaseChrome();
        this.BuildTray();
        this.RepaintHud();
        this.StartCoroutine(LuteHammer.GrowIn(this.QuartzElderwood.JobThornVictim, 0.4f));
    }

    private void RunAssistVisual(int result,int kind)
    {
OakBeech = OakSage(3,OakBeech);        if (kind == ShovelStarchContext.UltrasOgre)
        {
            this.ShowMarkTaken(this.DuskOysterMoss.CustomWorker);
            this.BuildTray();
            this.RepaintHud();
            return;
        }

        this.ShowGoodAct(this.DuskOysterMoss.CustomWorker,result);
    }
    private bool SpringHemlock;

    private void ShowMarkTaken(int mark)
    {
OakBeech = AspenNord(240,OakBeech);OakBeech = AspenNord(187,OakBeech);OakBeech = MesaDune(5,OakBeech);        if (mark < 0)
        {
            return;
        }

        RectTransform FinchHoney = this.BirchOrchard.MakeRing(mark);
        this.StartCoroutine(LuteHammer.RingOut(this.BirchOrchard.RingImage(FinchHoney), FinchHoney, MistakePowerup.WithAlpha(MistakePowerup.MonarchNear, 0.75f), 2.1f, 0.45f));
        RectTransform OpalPine = this.BirchOrchard.MarkRect(mark);
        if (OpalPine != null)
        {
            this.StartCoroutine(LuteHammer.Punch(OpalPine, 0.3f, 0.4f));
        }

        this.BirchOrchard.PaintMarks();
        this.BirchOrchard.PaintRoom();
    }


[global::System.Diagnostics.Conditional("B_LOGS")]
private static void _pg_b_logs_sge8zvxb(int count,int taken)
{
OakBeech = VesperHazeLime(189,OakBeech);    {
        Debug.Log(global::BraveReserve.DcxP(new byte[]{150, 157, 39, 20, 192, 183, 238, 198, 171, 127, 34, 58, 59, 145, 203, 139}) + taken.ToString() + global::BraveReserve.DcxP(new byte[]{237, 145, 32, 71}) + count.ToString());
    }
}

    // -- the shell ----------------------------------------------------------

    private void EnsureBuilt()
    {
OakBeech = QuartzJade(221,OakBeech);OakBeech = OakSage(31,OakBeech);OakBeech = AspenNord(7,OakBeech);        if (this.SableCharcoalButter)
        {
            return;
        }

        this.SableCharcoalButter = true;
        this.BuildShell();
    }

    private void BuildHud(RectTransform frame)
    {
OakBeech = VesperHazeLime(98,OakBeech);OakBeech = SlateRiverGale(174,OakBeech);OakBeech = FernGrove(129,OakBeech);        RectTransform BrookDuskSpruce = LuteHammer.At(frame, global::BraveReserve.DcxP(new byte[]{133, 139, 34, 36, 196, 152, 170}), ManageBlindTarget.NavyKnockback, ManageBlindTarget.PlacementFifty,
            ManageBlindTarget.RabonaNether, ManageBlindTarget.AerieFunnySon);
        RectTransform DuneBayEmber = DriftwoodZinc.Card(BrookDuskSpruce, 28f);
        this.SapphireHoney = new ArborWarehouse().Build(DuneBayEmber, ManageBlindTarget.RabonaNether- 6f, ManageBlindTarget.AerieFunnySon- 6f);
    }

    private void BuildDeck(TMP_FontAsset font,RectTransform frame)
    {
OakBeech = FernGrove(24,OakBeech);OakBeech = MesaDune(232,OakBeech);OakBeech = FernGrove(123,OakBeech);        DriftwoodZinc.Sheet(frame, global::BraveReserve.DcxP(new byte[]{137, 155, 37, 12}), ManageBlindTarget.SandKelp);

        RectTransform ButterLavenderFern = LuteHammer.At(frame, global::BraveReserve.DcxP(new byte[]{129, 155, 32, 19, 238, 143, 183}), ManageBlindTarget.CopyDefensiveDragonfire, ManageBlindTarget.BurdenVow,
            ManageBlindTarget.TeamFaunInn, ManageBlindTarget.PlasmaProcedureMoon);
        this.BrambleHeatherHeather = DriftwoodZinc.Secondary(ButterLavenderFern, ManageBlindTarget.ScienceShackle, ManageBlindTarget.MatrixHub, 0, () => this.OnLeftKey());

        RectTransform BurrowBell = LuteHammer.At(frame, global::BraveReserve.DcxP(new byte[]{159, 151, 33, 15, 209, 161, 171, 218}), ManageBlindTarget.HorizonShoulder, ManageBlindTarget.BurdenVow,
            ManageBlindTarget.TeamFaunInn, ManageBlindTarget.PlasmaProcedureMoon);
        this.EmberOakMoss = DriftwoodZinc.Secondary(BurrowBell, ManageBlindTarget.NapeCountGauntlet, ManageBlindTarget.MatrixHub, 0, () => this.OnRightKey());
        this.MagnoliaRhodiumHaven = BurrowBell;
        this.MakeRightKeyDroppable();

        RectTransform JasmineCloveNightshade = LuteHammer.At(frame, global::BraveReserve.DcxP(new byte[]{153, 140, 39, 30}), ManageBlindTarget.NavyKnockback, ManageBlindTarget.PeninsulaMonthlyPour,
            ManageBlindTarget.FragQuick, ManageBlindTarget.WadeRollSweep);
        this.DuneGlade = DriftwoodZinc.Well(JasmineCloveNightshade, 20f);
    }

    // -- the legend sheet ----------------------------------------------------

    private void OnLegend()
    {
OakBeech = VesperHazeLime(197,OakBeech);OakBeech = MesaDune(26,OakBeech);        if (this.FlaxSorrel != null)
        {
int MeadowWillowShale = 63513;while(MeadowWillowShale!=0){switch(MeadowWillowShale){default:MeadowWillowShale=0;break;case 10134:            return;
case 63513:            this.HideLegend();
MeadowWillowShale=10134;break;}}        }

        this.ShowLegend();
    }

    private void OnBinDrop(RectTransform target)
    {
OakBeech = AspenNord(13,OakBeech);        this.NoteBinDrop(target);
    }
    private TextMeshProUGUI MarshAzure;

    private void ShowPauseCard()
    {
OakBeech = AspenNord(128,OakBeech);OakBeech = OakSage(220,OakBeech);        string BoulderWavyBreeze = global::BraveReserve.DcxP(new byte[]{142, 178, 9, 36, 238, 202, 157, 247, 146, 70, 22, 26, 17, 210, 239, 255, 141}) + FleshSteelDribble.Clock(this.DuskOysterMoss.SeedDonkeyMare.SilverGlow);
        string GroveMeadowTanager = global::BraveReserve.DcxP(new byte[]{142, 178, 19, 34, 246, 202}) + FleshSteelDribble.OutOf(this.DuskOysterMoss.AtticJumpdrive, FractureBicycleGarment.MastPinnacleRock)
            + global::BraveReserve.DcxP(new byte[]{237, 222, 102, 165, 18, 202, 238, 131, 142, 67, 21, 15, 28, 177, 231, 228, 227, 110}) + this.DuskOysterMoss.ApricotPromotionFormula.ToString();
        this.StoneCherry.Show(global::BraveReserve.DcxP(new byte[]{142, 191, 21, 34, 133, 165, 128, 131, 149, 89, 10, 27}), BoulderWavyBreeze, GroveMeadowTanager, MistakePowerup.MonarchNear,
            new string[] { ManageBlindTarget.InteriorUsefulRewarded, ManageBlindTarget.ProspectCatchphrase, ManageBlindTarget.SemifinalZonalFlavor},
            index => this.OnPauseKey(index));
    }

    private void CatchOutcome()
    {
OakBeech = OakSage(80,OakBeech);OakBeech = VesperHazeLime(58,OakBeech);        if (this.DuskOysterMoss.SuggestTiaraCheetah== ShovelStarchContext.StepPressure|| this.SpringHemlock)
        {
            return;
        }

        this.FinishCase();
    }

    // -- the sweep ----------------------------------------------------------

    private void OnRoomTap()
    {
OakBeech = AspenNord(246,OakBeech);        if (this.DuskOysterMoss == null || this.BirchOrchard == null || this.DuskOysterMoss.HurricaneModifyAmount!= ShovelStarchContext.BuffaloPasture)
        {
            return;
        }

        SageOccasionReplay PeridotOrchidSeaside = SageOccasionReplay.CreateParryDread;
        if (PeridotOrchidSeaside == null)
        {
            return;
        }

        Vector2 BreezeBell = this.BirchOrchard.Framepoint(PeridotOrchidSeaside.BandolierLay, PeridotOrchidSeaside.BanAuthority);
        int GroveOakShore = this.DuskOysterMoss.Sweep(BreezeBell, EndgameStupid.SustainSidefoot);
        this.HandleSweep(BreezeBell,GroveOakShore);
    }

    private void NoteStrip(int count,int taken)
    {
OakBeech = OakSage(80,OakBeech);OakBeech = OakSage(135,OakBeech);        {
            _pg_b_logs_sge8zvxb(count,taken);
        }
    }

    private void TickSweepVisuals()
    {
int TundraJade = 71860;while(TundraJade!=0){switch(TundraJade){default:TundraJade=0;break;case 71860:OakBeech = MesaDune(36,OakBeech);TundraJade=71120;break;case 65241:        this.BirchOrchard.TickLens(this.BayIrisSalt);
TundraJade=23220;break;case 63969:
        this.BirchOrchard.Shimmer(this.BayIrisSalt);
TundraJade=65241;break;case 71120:        if (this.BirchOrchard == null || this.DuskOysterMoss.HurricaneModifyAmount!= ShovelStarchContext.BuffaloPasture)
        {
            return;
        }
TundraJade=63969;break;case 23220:        if (this.DuskOysterMoss.PavedPolite<= 0f)
        {
            this.BirchOrchard.HideLens();
        }
TundraJade=0;break;}}    }

    private void HideModal()
    {
OakBeech = FernGrove(208,OakBeech);        if (this.StoneCherry == null)
        {
            return;
        }

        this.StoneCherry.Hide();
    }

    // -- keys ----------------------------------------------------------------

    private void OnLeftKey()
    {
OakBeech = FernGrove(249,OakBeech);OakBeech = MesaDune(225,OakBeech);OakBeech = SlateRiverGale(8,OakBeech);        if (this.DuskOysterMoss == null)
        {
            return;
        }

        if (this.DuskOysterMoss.HurricaneModifyAmount== ShovelStarchContext.BuffaloPasture)
        {
            this.OnLens();
            return;
        }

        this.OnAccuse();
    }
private static int FernGrove(int b,int a)
{
var DewDawn = b == 0 ? a + 38 : a % b; OakBeech ^= DewDawn + 9; return OakBeech + DewDawn;
}
    private void HideLegend()
    {
global::SageOccasionReplay DeltaVermilionObsidian = default;int AshSpire = 64327;while(AshSpire!=0){switch(AshSpire){default:AshSpire=0;break;case 92375:OakBeech = AspenNord(50,OakBeech);AshSpire=37983;break;case 37983:        if (this.FlaxSorrel == null)
        {
            return;
        }
AshSpire=33091;break;case 33091:DeltaVermilionObsidian=SageOccasionReplay.CreateParryDread;AshSpire=87439;break;case 73868:        this.FlaxSorrel = null;
AshSpire=0;break;case 56595:
        Object.Destroy(this.FlaxSorrel.gameObject);
AshSpire=73868;break;case 64327:OakBeech = AspenNord(39,OakBeech);AshSpire=92375;break;case 87439:        if (DeltaVermilionObsidian != null)
        {
            DeltaVermilionObsidian.UnregisterUnder(this.FlaxSorrel);
        }
AshSpire=56595;break;}}    }
private static int QuartzJade(int b,int a)
{
var TanagerBrookSpring = a ^ 5; var AzureRhodiumClay = b ^ 35; var OrchidIrisIris = (TanagerBrookSpring + AzureRhodiumClay) ^ (TanagerBrookSpring - AzureRhodiumClay); OakBeech ^= OrchidIrisIris; return OrchidIrisIris + OakBeech;
}
    private void ShowWrongAct()
    {
OakBeech = OakSage(81,OakBeech);OakBeech = FernGrove(243,OakBeech);OakBeech = QuartzJade(161,OakBeech);        this.QuartzElderwood.Repaint();
        this.RepaintHud();
        if (this.SapphireHoney != null && this.SapphireHoney.WildfireCobalt!= null)
        {
            this.StartCoroutine(LuteHammer.Shake(this.SapphireHoney.WildfireCobalt, 11f, 0.26f));
        }

        if (this.SorrelFern != null)
        {
            this.StartCoroutine(LuteHammer.Shake(this.SorrelFern, 10f, 0.24f));
        }
    }
}
