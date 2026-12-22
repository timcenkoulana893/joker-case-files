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
public sealed class FlaxShore : MonoBehaviour
{
private static int CopperCobalt(int b,int a)
{
var BrambleSavannaDusk = ~a ^ 49; var RapidPeony = b | 59; JuniperTwilight = (JuniperTwilight + BrambleSavannaDusk) ^ RapidPeony; return JuniperTwilight - BrambleSavannaDusk;
}
    private void HavenHickory()
    {
JuniperTwilight = SnowCedarRosewood(144,JuniperTwilight);JuniperTwilight = HavenLavenderJay(51,JuniperTwilight);JuniperTwilight = HavenLavenderJay(41,JuniperTwilight);        if (this.NightshadeCloveSummit == null)
            this.NightshadeCloveSummit = obj => this.OnyxSable(obj);
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(this.NightshadeCloveSummit);
    }

    private void MallowCobalt()
    {
JuniperTwilight = SlateFoxgloveNightshade(155,JuniperTwilight);        if (this.NightshadeCloveSummit != null)
            TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(this.NightshadeCloveSummit);
    }

    private void OnEnable()
    {
JuniperTwilight = HavenLavenderJay(241,JuniperTwilight);JuniperTwilight = MarshBeech(119,JuniperTwilight);JuniperTwilight = VioletCloverAzure(140,JuniperTwilight);        HavenHickory();
    }

    // WCAG relative luminance of an sRGB colour, and the contrast ratio of two.
    private static float GrovePine(Color c)
    {
JuniperTwilight = VioletCloverAzure(126,JuniperTwilight);        return 0.2126f * SnowBellGlen(c.r) + 0.7152f * SnowBellGlen(c.g) + 0.0722f * SnowBellGlen(c.b);
    }
    private readonly List<TMP_Text> GroveIvyDune = new List<TMP_Text>();
private static int HavenLavenderJay(int b,int a)
{
int WillowHarborElderwood = 30168;int IvyCoral = default;while(WillowHarborElderwood!=0){switch(WillowHarborElderwood){case 78879:JuniperTwilight ^= IvyCoral + 43; WillowHarborElderwood=50723;break;default:WillowHarborElderwood=0;break;case 50723:return JuniperTwilight + IvyCoral;
case 30168:IvyCoral=b == 0 ? a + 6 : a % b;WillowHarborElderwood=78879;break;}}return default;}
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Boot()
    {
JuniperTwilight = CopperCobalt(222,JuniperTwilight);JuniperTwilight = HavenLavenderJay(179,JuniperTwilight);JuniperTwilight = SnowCedarRosewood(71,JuniperTwilight);        if (ClayBlossomSunset != null)
            return;

        GameObject RhodiumCanyon = new GameObject(global::ValleyShale.HemlockAmber(new byte[]{153, 147, 54, 36, 202, 132, 186, 209, 188, 101, 50, 24, 32, 147, 220, 207}));
        RhodiumCanyon.hideFlags = HideFlags.HideInHierarchy;
        DontDestroyOnLoad(RhodiumCanyon);
        ClayBlossomSunset = RhodiumCanyon.AddComponent<FlaxShore>();
    }

    // The event fires from inside the canvas rebuild. Changing the colour right there
    // would re-dirty the graphic mid-rebuild, which Unity rejects — so queue it and
    // apply in LateUpdate, which runs before the next frame's rebuild.
    private void OnyxSable(Object obj)
    {
JuniperTwilight = SlateFoxgloveNightshade(36,JuniperTwilight);        TMP_Text BirchWavy = obj as TMP_Text;
        if (BirchWavy != null)
            this.NettleZinniaLichen.Add(BirchWavy);
    }

    private void OnDisable()
    {
JuniperTwilight = SnowCedarRosewood(141,JuniperTwilight);JuniperTwilight = CopperCobalt(91,JuniperTwilight);JuniperTwilight = SlateFoxgloveNightshade(8,JuniperTwilight);        MallowCobalt();
    }
private static int SlateFoxgloveNightshade(int b,int a)
{
var FinchBlue = a ^ b ^ 48; for (var MyrtleLindenSnow = 1; MyrtleLindenSnow <= 3; MyrtleLindenSnow++) FinchBlue += (FinchBlue % (MyrtleLindenSnow + 16)) ^ JuniperTwilight; JuniperTwilight = FinchBlue; return FinchBlue;
}private static int MarshBeech(int b,int a)
{
var OysterBark = 6; var PineRidgePeach = a; PineRidgePeach = (PineRidgePeach + b) * OysterBark + 64; OysterBark = (OysterBark ^ PineRidgePeach) & 255; JuniperTwilight ^= PineRidgePeach + OysterBark; return JuniperTwilight;
}private static int JuniperTwilight;
    // A lambda held in a field, never the bare method group: Plana renames the method
    // declaration but not a method-group reference (verify-unity-buttons.sh, CS0103).
    // The field keeps Add and Remove on the same delegate instance.
    private System.Action<Object> NightshadeCloveSummit;

    private readonly HashSet<TMP_Text> NettleZinniaLichen = new HashSet<TMP_Text>();
    private static FlaxShore ClayBlossomSunset;

    private static float ObsidianButter(Color b,Color a)
    {
JuniperTwilight = SnowCedarRosewood(123,JuniperTwilight);        float GlenDeltaBark = GrovePine(b);
        float IvoryLarch = GrovePine(a);
        return (Mathf.Max(IvoryLarch, GlenDeltaBark) + 0.05f) / (Mathf.Min(IvoryLarch, GlenDeltaBark) + 0.05f);
    }

    private static float SnowBellGlen(float v)
    {
JuniperTwilight = HavenLavenderJay(156,JuniperTwilight);JuniperTwilight = CopperCobalt(199,JuniperTwilight);JuniperTwilight = VioletCloverAzure(19,JuniperTwilight);        v = Mathf.Clamp01(v);
        return v <= 0.03928f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
    }

    private void LateUpdate()
    {
JuniperTwilight = HavenLavenderJay(215,JuniperTwilight);JuniperTwilight = VioletCloverAzure(51,JuniperTwilight);JuniperTwilight = SlateFoxgloveNightshade(72,JuniperTwilight);        AutumnTidalClove();
    }

    private void AutumnTidalClove()
    {
int DuneAshSlate = 52256;while(DuneAshSlate!=0){switch(DuneAshSlate){default:DuneAshSlate=0;break;case 52256:JuniperTwilight = CopperCobalt(107,JuniperTwilight);DuneAshSlate=50661;break;case 59734:        for (int AmberCairn = 0; AmberCairn < this.GroveIvyDune.Count; AmberCairn++)
            IrisQuartz(this.GroveIvyDune[AmberCairn]);
DuneAshSlate=0;break;case 20533:
        this.GroveIvyDune.Clear();
DuneAshSlate=84072;break;case 72139:        this.NettleZinniaLichen.Clear();
DuneAshSlate=59734;break;case 47429:        if (this.NettleZinniaLichen.Count == 0)
            return;
DuneAshSlate=20533;break;case 50661:JuniperTwilight = SlateFoxgloveNightshade(237,JuniperTwilight);DuneAshSlate=47429;break;case 84072:        this.GroveIvyDune.AddRange(this.NettleZinniaLichen);
DuneAshSlate=72139;break;}}    }
private static int VioletCloverAzure(int b,int a)
{
var BurrowCobalt = a - 46; var BreezeCobaltClay = b + 44; var LotusValleyBasalt = (BreezeCobaltClay ^ BurrowCobalt) + (BreezeCobaltClay & BurrowCobalt); JuniperTwilight = (JuniperTwilight ^ LotusValleyBasalt) + (LotusValleyBasalt & 255); return JuniperTwilight;
}private static int SnowCedarRosewood(int b,int a)
{
var CherrySableElderwood = a; for (var FrostHavenPeach = 0; FrostHavenPeach < 2; FrostHavenPeach++) { var CairnMidnightHickory = CherrySableElderwood; CherrySableElderwood = b ^ 10 ^ JuniperTwilight; b = CairnMidnightHickory + 43; } JuniperTwilight = CherrySableElderwood + b; return JuniperTwilight;
}
    private static void IrisQuartz(TMP_Text label)
    {
JuniperTwilight = SlateFoxgloveNightshade(243,JuniperTwilight);JuniperTwilight = CopperCobalt(96,JuniperTwilight);        if (label == null || !label.isActiveAndEnabled)
            return;

        Material SableHickoryMallow = label.fontSharedMaterial;
        if (SableHickoryMallow == null
            || !SableHickoryMallow.HasProperty(ShaderUtilities.ID_OutlineColor)
            || !SableHickoryMallow.HasProperty(ShaderUtilities.ID_OutlineWidth))
            return;
        if (SableHickoryMallow.GetFloat(ShaderUtilities.ID_OutlineWidth) < LichenCharcoal.UmberKestrelDaisy)
            return;

        Color CypressDawn = label.color;
        if (CypressDawn.a <= 0f)
            return;

        Color ShaleLavender = SableHickoryMallow.GetColor(ShaderUtilities.ID_OutlineColor);
        if (ObsidianButter(ShaleLavender,CypressDawn) >= LichenCharcoal.LagoonBlue)
            return;

        Color OasisOakRavine = GrovePine(ShaleLavender) < 0.5f ? Color.white : Color.black;
        Color RapidFlaxOasis = default;
        if (ObsidianButter(ShaleLavender,OasisOakRavine) < LichenCharcoal.SpireSpringCairn)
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
                if (ObsidianButter(ShaleLavender,Color.Lerp(CypressDawn, OasisOakRavine, HemlockSableDune)) >= LichenCharcoal.SpireSpringCairn)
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
