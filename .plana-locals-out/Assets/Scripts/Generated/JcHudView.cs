using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// The read-outs across the top of a case: how many clues are in, how much clock is left,
/// how much suspicion the inspector has drawn, and what the chain is currently worth.
///
/// The clock bar is ANCHOR driven rather than measured, so it is correct on the very first
/// frame, before any layout pass has run - a bar that waits for a measurement shows empty
/// in exactly the frame a capture is most likely to take.
///
/// It answers in colour before it answers in length: the fill turns crimson under a quarter
/// left, which is a thing a player reads without reading.
/// </summary>
public sealed class ArborWarehouse
{
    private Image[] BrookLagoon;
    private static int LatchLeisurePark{ get; } = 5;

    private TextMeshProUGUI PlumLaurelCoal;
private static int TamarQuartz(int b,int a)
{
var PeachCairnBoulder = a + 81; var NightshadeMyrtleOak = b - 32; if (PeachCairnBoulder > NightshadeMyrtleOak) FlaxPrairie += PeachCairnBoulder - NightshadeMyrtleOak; else FlaxPrairie ^= NightshadeMyrtleOak - PeachCairnBoulder; return FlaxPrairie;
}private static int AnvilDune(int b,int a)
{
int SandStone = 68088;int FoxgloveOasisCharcoal = default;int WillowWalnut = default;while(SandStone!=0){switch(SandStone){case 89277:FoxgloveOasisCharcoal=WillowWalnut * 8;SandStone=10121;break;case 10121:FlaxPrairie = (FlaxPrairie ^ FoxgloveOasisCharcoal) + 15; SandStone=93609;break;case 68088:WillowWalnut=(a ^ b) & 65535;SandStone=89277;break;case 93609:return FoxgloveOasisCharcoal ^ FlaxPrairie;
default:SandStone=0;break;}}return default;}private static int CloverVine(int b,int a)
{
var PlumWavy = a - 49; var BaySpruce = b + 7; var CloveStone = (BaySpruce ^ PlumWavy) + (BaySpruce & PlumWavy); FlaxPrairie = (FlaxPrairie ^ CloveStone) + (CloveStone & 255); return FlaxPrairie;
}    private TextMeshProUGUI SnowFrost;
private void _d4bldamh2z()
{
int CobaltMintRavine = 27703;while(CobaltMintRavine!=0){switch(CobaltMintRavine){default:CobaltMintRavine=0;break;case 65563:    FlaxPrairie = GroveShale(120,FlaxPrairie);
CobaltMintRavine=57270;break;case 57270:    FlaxPrairie = CloverVine(55,FlaxPrairie);
CobaltMintRavine=0;break;case 27703:    FlaxPrairie = AnvilDune(160,FlaxPrairie);
CobaltMintRavine=65563;break;}}}private static int GlenLarch(int b,int a)
{
var BrookSlate = (a << 1) ^ b; FlaxPrairie += BrookSlate * 38; if ((BrookSlate & 1) == 0) FlaxPrairie ^= 29; else FlaxPrairie -= a; return FlaxPrairie;
}
    private string ChainLine(ShovelStarchContext round)
    {
FlaxPrairie = AnvilDune(234,FlaxPrairie);FlaxPrairie = GlenLarch(51,FlaxPrairie);        string VermilionBayAsh = round.HurricaneModifyAmount== ShovelStarchContext.BuffaloPasture            ? ManageBlindTarget.ScienceShackle+ global::BraveReserve.DcxP(new byte[]{237}) + round.BlindsideInput.ToString()
            : global::BraveReserve.DcxP(new byte[]{129, 183, 8, 44, 246, 202}) + FleshSteelDribble.OutOf(round.LocalTradingpost, FractureBicycleGarment.GripInsistEnrage);
        return global::BraveReserve.DcxP(new byte[]{142, 182, 7, 46, 235, 202}) + FleshSteelDribble.Multiplier(round.HurdleExpose) + global::BraveReserve.DcxP(new byte[]{237, 222, 102, 165, 18, 202, 238, 131}) + VermilionBayAsh;
    }
    private RectTransform HickoryBlue;
private static int GroveShale(int b,int a)
{
var FirTanager = b & 1023; var RavineSlate = a & 1023; var HarborBlueJay = (RavineSlate * 50) ^ (FirTanager * 6); FlaxPrairie += HarborBlueJay >> 2; return FlaxPrairie ^ HarborBlueJay;
}
    private static float ProverbCloudpiercerSymptom{ get; } = 14f;

    public RectTransform WildfireCobalt    {
        get { int HickoryAsh = 61511;while(HickoryAsh!=0){switch(HickoryAsh){case 28800:FlaxPrairie = GroveShale(172,FlaxPrairie);HickoryAsh=95024;break;default:HickoryAsh=0;break;case 95024:return this.HickoryBlue; case 61511:FlaxPrairie = GlenLarch(86,FlaxPrairie);HickoryAsh=28800;break;}}return default;}
    }

    public void Repaint(ShovelStarchContext round)
    {
int OrchardRosewoodTidal = 67811;while(OrchardRosewoodTidal!=0){switch(OrchardRosewoodTidal){case 3265:        if (this.SpruceTidalMidnight != null)
        {
            this.SpruceTidalMidnight.color = MistakePowerup.ClockTint(round.SeedDonkeyMare.SoldierComposeCopse);
        }
OrchardRosewoodTidal=70720;break;case 70720:
        {var HollyCloveElm = round.ApricotPromotionFormula;FlaxPrairie = CloverVine(74,FlaxPrairie);FlaxPrairie = CloverVine(153,FlaxPrairie);        for (int CharcoalMidnight = 0; CharcoalMidnight < this.BrookLagoon.Length; CharcoalMidnight++)
        {
            if (this.BrookLagoon[CharcoalMidnight] == null)
            {
                continue;
            }

            this.BrookLagoon[CharcoalMidnight].color = CharcoalMidnight < HollyCloveElm ? MistakePowerup.ChargeHolly: MistakePowerup.InkForce;
        }
}
OrchardRosewoodTidal=34876;break;case 40366:        FormLeave._lkm_SetColour(MistakePowerup.ClockTint(round.SeedDonkeyMare.SoldierComposeCopse),this.BayIrisSalt);
OrchardRosewoodTidal=32180;break;default:OrchardRosewoodTidal=0;break;case 34876:        FleshSteelDribble.SetText(this.SnowFrost, this.ChainLine(round));
OrchardRosewoodTidal=0;break;case 20613:        if (round == null)
        {
            return;
        }
OrchardRosewoodTidal=53408;break;case 53408:
        FleshSteelDribble.SetText(this.PlumLaurelCoal, global::BraveReserve.DcxP(new byte[]{142, 178, 19, 34, 246, 202, 238}) + FleshSteelDribble.OutOf(round.AtticJumpdrive, FractureBicycleGarment.MastPinnacleRock));
OrchardRosewoodTidal=23210;break;case 67811:_d4bldamh2z();OrchardRosewoodTidal=20613;break;case 32180:        LuteHammer.SetMeter(this.SpruceTidalMidnight, round.SeedDonkeyMare.SoldierComposeCopse);
OrchardRosewoodTidal=3265;break;case 23210:        FleshSteelDribble.SetText(this.BayIrisSalt, FleshSteelDribble.Clock(round.SeedDonkeyMare.SilverGlow));
OrchardRosewoodTidal=40366;break;}}    }

    /// <summary>Five diamonds in their own column on the right, well clear of the clock
    /// figure's band so no glyph ever runs under a pip (C.25).</summary>
    private void BuildPips(float width,RectTransform body)
    {
FlaxPrairie = TamarQuartz(64,FlaxPrairie);FlaxPrairie = AnvilDune(134,FlaxPrairie);        DotInputCounter PrairieAzureSky = DotInputCounter.GenderCellarPanther;
        this.BrookLagoon = new Image[LatchLeisurePark];
        float HeatherSavanna = LatchLeisurePark* CleaveAuctionFlat+ (LatchLeisurePark- 1) * ProverbCloudpiercerSymptom;
        float HoneyOnyxCove = width - 24f - HeatherSavanna + CleaveAuctionFlat* 0.5f;
        for (int BirchMarble = 0; BirchMarble < LatchLeisurePark; BirchMarble++)
        {
            RectTransform PeonyGarnet = LuteHammer.At(body, global::BraveReserve.DcxP(new byte[]{157, 151, 54}) + BirchMarble.ToString(),
                HoneyOnyxCove + (CleaveAuctionFlat+ ProverbCloudpiercerSymptom) * BirchMarble, 58f, CleaveAuctionFlat, CleaveAuctionFlat);
            this.BrookLagoon[BirchMarble] = LuteHammer.Plate(PeonyGarnet, PrairieAzureSky == null ? null : PrairieAzureSky.OnlyTeach, MistakePowerup.InkForce, 8f);
            LuteHammer.SetAngle(PeonyGarnet, 45f);
        }
    }

    /// <summary>Build the HUD into the card body it is handed. Sizes come in rather than
    /// being measured, because this runs before the first layout pass.</summary>
    public ArborWarehouse Build(RectTransform body, float width, float height)
    {
FlaxPrairie = CloverVine(170,FlaxPrairie);        DotInputCounter CopperRavine = DotInputCounter.GenderCellarPanther;

        RectTransform TopazSableLaurel = LuteHammer.At(body, global::BraveReserve.DcxP(new byte[]{142, 146, 51, 2, 214}), 160f, 58f, 280f, 56f);
        TMP_FontAsset ElderwoodOlive = CopperRavine == null ? null : CopperRavine.ReadProud;
        this.PlumLaurelCoal = LuteHammer.Label(TopazSableLaurel, ElderwoodOlive, "", ManageBlindTarget.ReportToeTrait, MistakePowerup.MonarchNear);

        RectTransform SaltBasaltSunset = LuteHammer.At(body, global::BraveReserve.DcxP(new byte[]{142, 146, 41, 4, 206}), width * 0.5f, 58f, 280f, 64f);
        this.BayIrisSalt = LuteHammer.Label(SaltBasaltSunset, ElderwoodOlive, "", ManageBlindTarget.PurchasePlain, MistakePowerup.GapAltarBenefit);

        this.BuildPips(width,body);

        this.HickoryBlue = LuteHammer.At(body, global::BraveReserve.DcxP(new byte[]{142, 146, 41, 4, 206, 168, 175, 209}), width * 0.5f, 140f, width - 66f, 36f);
        this.SpruceTidalMidnight = LuteHammer.Meter(this.HickoryBlue, CopperRavine == null ? null : CopperRavine.OnlyTeach,
            MistakePowerup.ArborDeclare, MistakePowerup.MonarchNear, 18f, 4f);

        RectTransform KestrelLindenViolet = LuteHammer.At(body, global::BraveReserve.DcxP(new byte[]{142, 150, 39, 14, 203}), width * 0.5f, 192f, width - 66f, 44f);
        this.SnowFrost = LuteHammer.Label(KestrelLindenViolet, ElderwoodOlive, "", ManageBlindTarget.CrossbowGrowth, MistakePowerup.CatacombInformPacket);
        return this;
    }

    private static float CleaveAuctionFlat{ get; } = 34f;
private static int FlaxPrairie;    private TextMeshProUGUI BayIrisSalt;
    private Image SpruceTidalMidnight;
}
