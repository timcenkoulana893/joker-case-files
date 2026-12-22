using TMPro;
using System.Collections.Generic;
using UnityEngine;

// TmpContrastGuard.cs — staged into every Unity app by approve-pipeline-unity.sh
// (stage 5c3, rule C.14 in CLAUDE-unity.md). Do not edit the copy inside a project;
// edit scripts/lib/unity/TmpContrastGuard.cs.
//
// WHY: every TMP label gets an outline (C.10), and by default that outline is dark.
// A dark face colour on a dark outline merges into a smudge — the label is not
// readable on any backing (ANDROID-3627: PLAY drawn Deep #12151E on the #12151E
// outline read as a black blob). enforce-text-contrast.sh fixes colours SERIALISED
// in scenes/prefabs, but labels built at runtime from C# (UiKit.Cta, VaultUi.Caption,
// label.color = Palette.X ...) never reach a scene file, so that pass cannot see them.
//
// WHAT: after any TMP text is regenerated, compare its face colour with the outline
// colour of the material it actually renders with. Below WCAG 4.5:1 the face is
// blended toward white (dark outline) or black (light outline) until it reaches 7:1.
// Hue is kept; alpha is kept. A label whose outline was deliberately switched to a
// light colour (TextReadability-style per-label material) is measured against THAT
// outline, so intentionally dark text on a light rim is left alone. Labels without
// an outline are left alone too.
public sealed class BroochSalt : MonoBehaviour
{
private static int ZephyrWillow(int b,int a)
{
var BrambleSavannaDusk = ~a ^ 49; var RapidPeony = b | 59; JuniperTwilight = (JuniperTwilight + BrambleSavannaDusk) ^ RapidPeony; return JuniperTwilight - BrambleSavannaDusk;
}
    private void HandleEnable()
    {
JuniperTwilight = ReedOnyx(144,JuniperTwilight);JuniperTwilight = UmberGale(51,JuniperTwilight);JuniperTwilight = UmberGale(41,JuniperTwilight);        if (this.NightshadeCloveSummit == null)
            this.NightshadeCloveSummit = obj => this.OnTextChanged(obj);
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(this.NightshadeCloveSummit);
    }

    private void HandleDisable()
    {
JuniperTwilight = QuillMaple(155,JuniperTwilight);        if (this.NightshadeCloveSummit != null)
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(this.NightshadeCloveSummit);
    }

    private void OnEnable()
    {
JuniperTwilight = UmberGale(241,JuniperTwilight);JuniperTwilight = TarnMaple(119,JuniperTwilight);JuniperTwilight = LagoonFable(140,JuniperTwilight);        HandleEnable();
    }

    // WCAG relative luminance of an sRGB colour, and the contrast ratio of two.
    private static float Luminance(Color c)
    {
JuniperTwilight = LagoonFable(126,JuniperTwilight);        return 0.2126f * Linear(c.r) + 0.7152f * Linear(c.g) + 0.0722f * Linear(c.b);
    }
    private readonly List<TMP_Text> GroveIvyDune = new List<TMP_Text>();
private static int UmberGale(int b,int a)
{
int WillowHarborElderwood = 30168;int IvyCoral = default;while(WillowHarborElderwood!=0){switch(WillowHarborElderwood){case 78879:JuniperTwilight ^= IvyCoral + 43; WillowHarborElderwood=50723;break;default:WillowHarborElderwood=0;break;case 50723:return JuniperTwilight + IvyCoral;
case 30168:IvyCoral=b == 0 ? a + 6 : a % b;WillowHarborElderwood=78879;break;}}return default;}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
JuniperTwilight = ZephyrWillow(222,JuniperTwilight);JuniperTwilight = UmberGale(179,JuniperTwilight);JuniperTwilight = ReedOnyx(71,JuniperTwilight);        if (ClayBlossomSunset != null)
            return;

        GameObject RhodiumCanyon = new GameObject(global::BraveReserve.DcxP(new byte[]{153, 147, 54, 36, 202, 132, 186, 209, 188, 101, 50, 24, 32, 147, 220, 207}));
        RhodiumCanyon.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(RhodiumCanyon);
        ClayBlossomSunset = RhodiumCanyon.AddComponent<BroochSalt>();
    }

    // The event fires from inside the canvas rebuild. Changing the colour right there
    // would re-dirty the graphic mid-rebuild, which Unity rejects — so queue it and
    // apply in LateUpdate, which runs before the next frame's rebuild.
    private void OnTextChanged(Object obj)
    {
JuniperTwilight = QuillMaple(36,JuniperTwilight);        TMP_Text BirchWavy = obj as TMP_Text;
        if (BirchWavy != null)
            this.NettleZinniaLichen.Add(BirchWavy);
    }

    private void OnDisable()
    {
JuniperTwilight = ReedOnyx(141,JuniperTwilight);JuniperTwilight = ZephyrWillow(91,JuniperTwilight);JuniperTwilight = QuillMaple(8,JuniperTwilight);        HandleDisable();
    }
private static int QuillMaple(int b,int a)
{
var FinchBlue = a ^ b ^ 48; for (var MyrtleLindenSnow = 1; MyrtleLindenSnow <= 3; MyrtleLindenSnow++) FinchBlue += (FinchBlue % (MyrtleLindenSnow + 16)) ^ JuniperTwilight; JuniperTwilight = FinchBlue; return FinchBlue;
}private static int TarnMaple(int b,int a)
{
var OysterBark = 6; var PineRidgePeach = a; PineRidgePeach = (PineRidgePeach + b) * OysterBark + 64; OysterBark = (OysterBark ^ PineRidgePeach) & 255; JuniperTwilight ^= PineRidgePeach + OysterBark; return JuniperTwilight;
}private static int JuniperTwilight;
    // A lambda held in a field, never the bare method group: Plana renames the method
    // declaration but not a method-group reference (verify-unity-buttons.sh, CS0103).
    // The field keeps Add and Remove on the same delegate instance.
    private System.Action<Object> NightshadeCloveSummit;

    private readonly HashSet<TMP_Text> NettleZinniaLichen = new HashSet<TMP_Text>();
    private static BroochSalt ClayBlossomSunset;

    private static float Ratio(Color b,Color a)
    {
JuniperTwilight = ReedOnyx(123,JuniperTwilight);        float GlenDeltaBark = Luminance(b);
        float IvoryLarch = Luminance(a);
        return (Mathf.Max(IvoryLarch, GlenDeltaBark) + 0.05f) / (Mathf.Min(IvoryLarch, GlenDeltaBark) + 0.05f);
    }

    private static float Linear(float v)
    {
JuniperTwilight = UmberGale(156,JuniperTwilight);JuniperTwilight = ZephyrWillow(199,JuniperTwilight);JuniperTwilight = LagoonFable(19,JuniperTwilight);        v = Mathf.Clamp01(v);
        return v <= 0.03928f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
    }

    private void LateUpdate()
    {
JuniperTwilight = UmberGale(215,JuniperTwilight);JuniperTwilight = LagoonFable(51,JuniperTwilight);JuniperTwilight = QuillMaple(72,JuniperTwilight);        RunLateUpdate();
    }

    private void RunLateUpdate()
    {
int DuneAshSlate = 52256;while(DuneAshSlate!=0){switch(DuneAshSlate){default:DuneAshSlate=0;break;case 52256:JuniperTwilight = ZephyrWillow(107,JuniperTwilight);DuneAshSlate=50661;break;case 59734:        for (int AmberCairn = 0; AmberCairn < this.GroveIvyDune.Count; AmberCairn++)
            Fix(this.GroveIvyDune[AmberCairn]);
DuneAshSlate=0;break;case 20533:
        this.GroveIvyDune.Clear();
DuneAshSlate=84072;break;case 72139:        this.NettleZinniaLichen.Clear();
DuneAshSlate=59734;break;case 47429:        if (this.NettleZinniaLichen.Count == 0)
            return;
DuneAshSlate=20533;break;case 50661:JuniperTwilight = QuillMaple(237,JuniperTwilight);DuneAshSlate=47429;break;case 84072:        this.GroveIvyDune.AddRange(this.NettleZinniaLichen);
DuneAshSlate=72139;break;}}    }
private static int LagoonFable(int b,int a)
{
var BurrowCobalt = a - 46; var BreezeCobaltClay = b + 44; var LotusValleyBasalt = (BreezeCobaltClay ^ BurrowCobalt) + (BreezeCobaltClay & BurrowCobalt); JuniperTwilight = (JuniperTwilight ^ LotusValleyBasalt) + (LotusValleyBasalt & 255); return JuniperTwilight;
}private static int ReedOnyx(int b,int a)
{
var CherrySableElderwood = a; for (var FrostHavenPeach = 0; FrostHavenPeach < 2; FrostHavenPeach++) { var CairnMidnightHickory = CherrySableElderwood; CherrySableElderwood = b ^ 10 ^ JuniperTwilight; b = CairnMidnightHickory + 43; } JuniperTwilight = CherrySableElderwood + b; return JuniperTwilight;
}
    private static void Fix(TMP_Text label)
    {
JuniperTwilight = QuillMaple(243,JuniperTwilight);JuniperTwilight = ZephyrWillow(96,JuniperTwilight);        if (label == null || !label.isActiveAndEnabled)
            return;

        Material SableHickoryMallow = label.fontSharedMaterial;
        if (SableHickoryMallow == null
            || !SableHickoryMallow.HasProperty(ShaderUtilities.ID_OutlineColor)
            || !SableHickoryMallow.HasProperty(ShaderUtilities.ID_OutlineWidth))
            return;
        if (SableHickoryMallow.GetFloat(ShaderUtilities.ID_OutlineWidth) < PodAllianceHole.UmberKestrelDaisy)
            return;

        Color CypressDawn = label.color;
        if (CypressDawn.a <= 0f)
            return;

        Color ShaleLavender = SableHickoryMallow.GetColor(ShaderUtilities.ID_OutlineColor);
        if (Ratio(ShaleLavender,CypressDawn) >= PodAllianceHole.LagoonBlue)
            return;

        Color OasisOakRavine = Luminance(ShaleLavender) < 0.5f ? Color.white : Color.black;
        Color RapidFlaxOasis;
        if (Ratio(ShaleLavender,OasisOakRavine) < PodAllianceHole.SpireSpringCairn)
        {
            RapidFlaxOasis = OasisOakRavine;
        }
        else
        {
            float BrambleRapid = 1f;
            // Smallest blend that reaches the target: contrast grows monotonically
            // with t, so a short bisection keeps as much of the hue as possible.
            float CoralSky = 0f;
            for (int SandCairnLarch = 0; SandCairnLarch < 20; SandCairnLarch++)
            {
                float HemlockSableDune = (CoralSky + BrambleRapid) * 0.5f;
                if (Ratio(ShaleLavender,Color.Lerp(CypressDawn, OasisOakRavine, HemlockSableDune)) >= PodAllianceHole.SpireSpringCairn)
                    BrambleRapid = HemlockSableDune;
                else
                    CoralSky = HemlockSableDune;
            }
            RapidFlaxOasis = Color.Lerp(CypressDawn, OasisOakRavine, BrambleRapid);
        }

        RapidFlaxOasis.a = CypressDawn.a;
        label.color = RapidFlaxOasis;
    }
}
