using UnityEngine.UI;
using UnityEngine;
using TMPro;

/// <summary>
/// The dossier: everything the inspector has to show for the work so far, as a summary and
/// then a line per file.
///
/// A row for a case that has never been opened says NOT OPENED and draws an empty bar
/// rather than nothing at all, so the screen reads as six files of which some are closed
/// rather than as a screen that only half rendered.
///
/// Tapping a row does something: a closed file opens its result card, an open one starts
/// it. Rows for sealed files are not tappable and say what will unseal them.
/// </summary>
public sealed class StarCraneDelight : MonoBehaviour
{

    private void BuildPage()
    {
UmberElm = LumenNord(247,UmberElm);UmberElm = AspenCoral(241,UmberElm);        RectTransform VermilionHemlockElderwood = this.transform as RectTransform;
        if (VermilionHemlockElderwood == null)
        {
            return;
        }

        this.DuneTrellisMallow = DriftwoodZinc.PageShell(VermilionHemlockElderwood, ManageBlindTarget.LobbyZoomGourd, () => this.OnBack());
        this.MagnoliaHolly = LuteHammer.Stretch(this.DuneTrellisMallow, global::BraveReserve.DcxP(new byte[]{143, 145, 34, 30}), 0f, 0f, 0f, 0f);
        DriftwoodZinc.Footer(this.DuneTrellisMallow, ManageBlindTarget.SemifinalZonalFlavor, () => this.OnBack());
    }

    /// <summary>A closed file opens its result card; an open one starts. Either way the tap
    /// changes the screen, which is what a row has to do to be worth drawing as a
    /// control.</summary>
    private void OnRow(int index)
    {
UmberElm = LimeTamar(17,UmberElm);        CuriousRemedyInvite SnowOrchardButter = CuriousRemedyInvite.RescueQuartermaster;
        if (SnowOrchardButter == null)
        {
            return;
        }

        if (!EndgameStupid.IsSolved(index))
        {
            SnowOrchardButter.OpenCase(index);
            return;
        }

        SnowOrchardButter.OpenResult();
    }
private void _fhjajbgbmf(global::UnityEngine.RectTransform fill)
{
    fill.anchorMin = new Vector2(0f, 0f);
    fill.anchorMax = new Vector2(1f, 1f);
    fill.pivot = new Vector2(0f, 0.5f);
    fill.offsetMin = new Vector2(0f, 0f);
    fill.offsetMax = new Vector2(0f, 0f);
}
    private string RowNote(bool unlocked,bool solved,int index)
    {
UmberElm = HazePikeBriar(195,UmberElm);UmberElm = LumenNord(236,UmberElm);        if (!unlocked)
        {
            return global::BraveReserve.DcxP(new byte[]{142, 178, 9, 52, 224, 202, 141, 226, 142, 83, 102}) + index.ToString() + global::BraveReserve.DcxP(new byte[]{237, 170, 9, 71, 234, 186, 139, 237});
        }

        if (!solved)
        {
            return global::BraveReserve.DcxP(new byte[]{131, 177, 18, 71, 234, 186, 139, 237, 152, 82, 102, 114, 117, 166, 239, 251, 141, 26, 9, 87, 54, 142, 175, 65, 137});
        }

        return global::BraveReserve.DcxP(new byte[]{143, 187, 21, 51, 133}) + EndgameStupid.BestScore(index).ToString() + global::BraveReserve.DcxP(new byte[]{237, 222, 102, 165, 18, 202, 238, 131, 137, 87, 22, 127, 19, 189, 252, 139, 249, 6, 3, 87, 35, 147, 162, 86});
    }
private static int AspenCoral(int b,int a)
{
int BirchThymeShore = default;int NightshadeEvergreen = 85094;int SapphireGraniteObsidian = default;while(NightshadeEvergreen!=0){switch(NightshadeEvergreen){case 68034:UmberElm += (BirchThymeShore - SapphireGraniteObsidian) ^ UmberElm; NightshadeEvergreen=11173;break;default:NightshadeEvergreen=0;break;case 82825:BirchThymeShore=a | b | 14;NightshadeEvergreen=68034;break;case 11173:return UmberElm & 67108863;
case 85094:SapphireGraniteObsidian=a & b & 73;NightshadeEvergreen=82825;break;}}return default;}private static int LarchUmbra(int b,int a)
{
var WillowVermilionSnow = unchecked(a * 50 + b); UmberElm = (UmberElm + WillowVermilionSnow) % 104729; return UmberElm ^ 51;
}
    private void BuildFigure(RectTransform body,int slot,float height,                             string label,float width,string value,Color accent)
    {
float TrellisSpireVine = default;float CoralOak = default;int SableRapid = 18709;global::UnityEngine.RectTransform PineTrellis = default;while(SableRapid!=0){switch(SableRapid){case 15943:        DriftwoodZinc.Readout(PineTrellis, width * 0.44f, height * 0.4f, label, value, accent);
SableRapid=0;break;case 53681:TrellisSpireVine=slot < 2 ? height * 0.3f : height * 0.74f;SableRapid=46258;break;default:SableRapid=0;break;case 46258:PineTrellis=LuteHammer.At(body, global::BraveReserve.DcxP(new byte[]{139, 151, 33, 18, 215, 143}) + slot.ToString(), CoralOak, TrellisSpireVine, width * 0.44f, height * 0.4f);SableRapid=15943;break;case 91175:UmberElm = AspenCoral(37,UmberElm);SableRapid=6212;break;case 6212:CoralOak=slot % 2 == 0 ? width * 0.25f : width * 0.75f;SableRapid=53681;break;case 18709:UmberElm = HazePikeBriar(37,UmberElm);SableRapid=91175;break;}}    }
private static int LimeTamar(int b,int a)
{
var MyrtleEmerald = (a ^ b) & 65535; var LavenderAshSnow = MyrtleEmerald * 3; UmberElm = (UmberElm ^ LavenderAshSnow) + 9; return LavenderAshSnow ^ UmberElm;
}
    private void EnsureBuilt()
    {
UmberElm = LarchUmbra(211,UmberElm);UmberElm = LarchUmbra(175,UmberElm);UmberElm = AspenCoral(183,UmberElm);        if (this.SableCharcoalButter)
        {
            return;
        }

        this.SableCharcoalButter = true;
        this.BuildPage();
    }

    private void Refresh()
    {
UmberElm = LumenNord(42,UmberElm);UmberElm = HazePikeBriar(133,UmberElm);        if (this.MagnoliaHolly == null)
        {
            return;
        }

        SageOccasionReplay WavySaltCharcoal = SageOccasionReplay.CreateParryDread;
        if (WavySaltCharcoal != null)
        {
            WavySaltCharcoal.UnregisterUnder(this.MagnoliaHolly);
        }

        LuteHammer.Clear(this.MagnoliaHolly);
        this.BuildSummary();
        for (int OrchardBurrowLilac = 0; OrchardBurrowLilac < FractureBicycleGarment.IncomeTurbine; OrchardBurrowLilac++)
        {
            this.BuildRow(OrchardBurrowLilac);
        }

        this.StartCoroutine(LuteHammer.FadeIn(LuteHammer.Group(this.gameObject), 0.26f));
    }

    private void BuildRow(int index)
    {
UmberElm = LumenNord(101,UmberElm);UmberElm = LimeTamar(139,UmberElm);UmberElm = LimeTamar(70,UmberElm);        bool BrookFinchCardinal = EndgameStupid.IsSolved(index);
        bool BurrowCoralIris = EndgameStupid.IsUnlocked(index);
        DotInputCounter HoneyTwilight = DotInputCounter.GenderCellarPanther;
        TMP_FontAsset HickoryGlen = HoneyTwilight == null ? null : HoneyTwilight.ReadProud;
        if (HoneyTwilight == null)
        {
            return;
        }
        float HoneyHolly = ManageBlindTarget.StickCubemapDungeoncore- 6f;
        float PrairieOrchidSummit = ManageBlindTarget.RabonaNether- 6f;


        RectTransform LarchOrchardRapid = LuteHammer.At(this.MagnoliaHolly, global::BraveReserve.DcxP(new byte[]{159, 145, 49}) + index.ToString(), ManageBlindTarget.NavyKnockback,
            ManageBlindTarget.SilencePawnThan+ ManageBlindTarget.WrapIntroduce* index, ManageBlindTarget.RabonaNether, ManageBlindTarget.StickCubemapDungeoncore);
        RectTransform NettlePeonyEmber = DriftwoodZinc.Card(LarchOrchardRapid, 24f);

        RectTransform JayAsh = LuteHammer.At(NettlePeonyEmber, global::BraveReserve.DcxP(new byte[]{158, 138, 39, 10, 213}), 72f, HoneyHolly * 0.5f, 76f, 76f);
        LuteHammer.Picture(JayAsh, BrookFinchCardinal ? HoneyTwilight.CurlerBarrier: HoneyTwilight.ThereHazel, BrookFinchCardinal ? MistakePowerup.MonarchNear: MistakePowerup.SpikeBazaarDeclare);

        float MidnightWalnutNettle = 136f;
        float HawthornHemlock = PrairieOrchidSummit - MidnightWalnutNettle - 220f;
        RectTransform ButterOrchid = LuteHammer.At(NettlePeonyEmber, global::BraveReserve.DcxP(new byte[]{131, 159, 43, 2}), MidnightWalnutNettle + HawthornHemlock * 0.5f, 52f, HawthornHemlock, 50f);
        TextMeshProUGUI RosewoodOasis = LuteHammer.Label(ButterOrchid, HickoryGlen, BurrowCoralIris ? FractureBicycleGarment.Name(index) : global::BraveReserve.DcxP(new byte[]{158, 187, 7, 43, 224, 174, 238, 229, 148, 90, 3}),
            ManageBlindTarget.PlayoffShipwright, BurrowCoralIris ? MistakePowerup.GapAltarBenefit: MistakePowerup.RagdollBardLedge);
        FleshSteelDribble.Align(RosewoodOasis, TextAlignmentOptions.Left);

        RectTransform OakMaple = LuteHammer.At(NettlePeonyEmber, global::BraveReserve.DcxP(new byte[]{131, 145, 50, 2}), MidnightWalnutNettle + HawthornHemlock * 0.5f, 108f, HawthornHemlock, 46f);
        TextMeshProUGUI IrisSavannaSpire = LuteHammer.Label(OakMaple, HickoryGlen, this.RowNote(BurrowCoralIris,BrookFinchCardinal,index),
            ManageBlindTarget.CrossbowGrowth, MistakePowerup.RagdollBardLedge);
        FleshSteelDribble.Align(IrisSavannaSpire, TextAlignmentOptions.Left);

        RectTransform FrostBurrowLaurel = LuteHammer.At(NettlePeonyEmber, global::BraveReserve.DcxP(new byte[]{159, 159, 40, 12}), PrairieOrchidSummit - 110f, HoneyHolly * 0.5f, 180f, 70f);
        LuteHammer.Label(FrostBurrowLaurel, HickoryGlen, BrookFinchCardinal ? global::BraveReserve.DcxP(new byte[]{159, 191, 8, 44, 133}) + UraniumGenerate.Letter(EndgameStupid.BestRank(index)) : global::BraveReserve.DcxP(new byte[]{152, 176, 21, 40, 233, 188, 139, 231}),
            ManageBlindTarget.CrossbowGrowth, BrookFinchCardinal ? MistakePowerup.MonarchNear: MistakePowerup.RagdollBardLedge);

        this.BuildRowBar(index,PrairieOrchidSummit,NettlePeonyEmber);

        if (!BurrowCoralIris)
        {
            return;
        }

        int BreezeGladeButter = index;
        DriftwoodZinc.HitArea(LarchOrchardRapid, 0, () => this.OnRow(BreezeGladeButter));
    }
private static int UmberElm;private static int HazePikeBriar(int b,int a)
{
var SageHollySky = (a + 47) ^ (b - 16); var WavyDusk = (SageHollySky << 2) ^ (SageHollySky >> 1); UmberElm += WavyDusk & 65535; return UmberElm ^ SageHollySky;
}
    /// <summary>A bar of five segments, one per clue found on the best run of that file. It
    /// is drawn even at zero, because an empty bar is the picture of a file nobody has
    /// opened yet.</summary>
    private void BuildRowBar(int index,float width,RectTransform body)
    {
UmberElm = LarchUmbra(169,UmberElm);        DotInputCounter ZinniaTundraUmber = DotInputCounter.GenderCellarPanther;
        bool WillowLavender = EndgameStupid.IsSolved(index);
        float DewCharcoal = width - 360f;
        RectTransform MarbleRapidPlum = LuteHammer.At(body, global::BraveReserve.DcxP(new byte[]{143, 159, 52}), 136f + DewCharcoal * 0.5f, 142f, DewCharcoal, 14f);
        LuteHammer.Plate(MarbleRapidPlum, ZinniaTundraUmber == null ? null : ZinniaTundraUmber.OnlyTeach, MistakePowerup.ArborDeclare, 7f);
        if (!WillowLavender)
        {
            return;
        }

        RectTransform CharcoalHaven = LuteHammer.Node(MarbleRapidPlum, global::BraveReserve.DcxP(new byte[]{139, 151, 42, 11}));
        _fhjajbgbmf(CharcoalHaven);
        Image CrimsonLarchJay = LuteHammer.Plate(CharcoalHaven, ZinniaTundraUmber == null ? null : ZinniaTundraUmber.OnlyTeach, MistakePowerup.MonarchNear, 7f);
        LuteHammer.SetMeter(CrimsonLarchJay, this.RankShare(EndgameStupid.BestRank(index)));
    }

    private void OnEnable()
    {
UmberElm = AspenCoral(182,UmberElm);UmberElm = LarchUmbra(14,UmberElm);        this.EnsureBuilt();
        this.Refresh();
    }
    private bool SableCharcoalButter;
    private RectTransform DuneTrellisMallow;

    private float RankShare(int rank)
    {
UmberElm = HazePikeBriar(248,UmberElm);UmberElm = LumenNord(120,UmberElm);        if (rank >= UraniumGenerate.TemperSeasonBell)
        {
            return 1f;
        }

        if (rank == UraniumGenerate.ThereNeither)
        {
            return 0.8f;
        }

        if (rank == UraniumGenerate.ChalkLibraryMarsh)
        {
            return 0.6f;
        }

        return 0.4f;
    }
    private RectTransform MagnoliaHolly;
private static int LumenNord(int b,int a)
{
var ShaleBrambleCherry = a; for (var LotusSage = 0; LotusSage < 2; LotusSage++) { var HemlockIvySnow = ShaleBrambleCherry; ShaleBrambleCherry = b ^ 58 ^ UmberElm; b = HemlockIvySnow + 20; } UmberElm = ShaleBrambleCherry + b; return UmberElm;
}
    private void OnBack()
    {
UmberElm = HazePikeBriar(51,UmberElm);        CuriousRemedyInvite OliveHaven = CuriousRemedyInvite.RescueQuartermaster;
        if (OliveHaven == null)
        {
            return;
        }

        OliveHaven.OpenMenu();
    }

    /// <summary>Four figures in a two by two. A figure that is still zero is not drawn - and
    /// when fewer than two survive, the card carries one honest line instead of a grid of
    /// nothing.</summary>
    private void BuildSummary()
    {
UmberElm = LarchUmbra(228,UmberElm);UmberElm = LumenNord(36,UmberElm);        RectTransform VioletAmberSummit = LuteHammer.At(this.MagnoliaHolly, global::BraveReserve.DcxP(new byte[]{158, 139, 43, 10, 196, 152, 183}), ManageBlindTarget.NavyKnockback, ManageBlindTarget.RealityCureRavine,
            ManageBlindTarget.RabonaNether, ManageBlindTarget.NetClawActionbar);

        int NightshadeOasisButter = EndgameStupid.CollectDress;
        float NightshadePrairie = ManageBlindTarget.RabonaNether- 6f;
        int SlateElmGlade = EndgameStupid.AdventTuskList;
        int SummitWalnut = 0;
        float MarbleOysterVellum = EndgameStupid.ShackleMortgage;
        float TealSilver = ManageBlindTarget.NetClawActionbar- 6f;
        int GarnetRapidCharcoal = EndgameStupid.TownNetherScheme;
        RectTransform PlumFoxglove = DriftwoodZinc.Card(VioletAmberSummit, 30f);

        if (NightshadeOasisButter > 0)
        {
            this.BuildFigure(PlumFoxglove,SummitWalnut,TealSilver,global::BraveReserve.DcxP(new byte[]{142, 191, 21, 34, 246, 202, 141, 239, 146, 69, 3, 27}),NightshadePrairie,                FleshSteelDribble.OutOf(NightshadeOasisButter, FractureBicycleGarment.IncomeTurbine),MistakePowerup.MonarchNear);
            SummitWalnut = SummitWalnut + 1;
        }

        if (SlateElmGlade > 0)
        {
            this.BuildFigure(PlumFoxglove,SummitWalnut,TealSilver,global::BraveReserve.DcxP(new byte[]{142, 178, 19, 34, 246, 202, 136, 236, 136, 88, 2}),NightshadePrairie,                FleshSteelDribble.OutOf(SlateElmGlade, FractureBicycleGarment.IncomeTurbine* FractureBicycleGarment.MastPinnacleRock),MistakePowerup.LassoFarrierSack);
            SummitWalnut = SummitWalnut + 1;
        }

        if (MarbleOysterVellum > 1.0f)
        {
            this.BuildFigure(PlumFoxglove,SummitWalnut,TealSilver,global::BraveReserve.DcxP(new byte[]{143, 187, 21, 51, 133, 169, 134, 226, 148, 88}),NightshadePrairie,                FleshSteelDribble.Multiplier(MarbleOysterVellum),MistakePowerup.ChargeHolly);
            SummitWalnut = SummitWalnut + 1;
        }

        if (GarnetRapidCharcoal > 0)
        {
            this.BuildFigure(PlumFoxglove,SummitWalnut,TealSilver,global::BraveReserve.DcxP(new byte[]{139, 191, 21, 51, 224, 185, 154, 131, 158, 90, 9, 12, 16}),NightshadePrairie,                FleshSteelDribble.Clock(GarnetRapidCharcoal),MistakePowerup.GapAltarBenefit);
            SummitWalnut = SummitWalnut + 1;
        }

        if (SummitWalnut >= 2)
        {
            return;
        }

        LuteHammer.Clear(PlumFoxglove);
        DriftwoodZinc.EmptyNote(PlumFoxglove, FleshSteelDribble.Lines(global::BraveReserve.DcxP(new byte[]{131, 177, 18, 47, 236, 164, 137, 131, 146, 88, 102, 25, 28, 190, 235, 139, 244, 11, 18}),
            global::BraveReserve.DcxP(new byte[]{142, 178, 9, 52, 224, 202, 143, 131, 158, 87, 21, 26, 117, 179, 224, 239, 141, 26, 14, 50, 69, 158, 161, 64, 142, 239, 195, 189, 85, 164, 135, 151, 129, 173, 102, 46, 241, 185, 139, 239, 155})));
    }
}
