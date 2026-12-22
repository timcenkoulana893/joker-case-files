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
public static class JcTags
{
    public static int Count { get; } = 8;

    private static string[] Words { get; } = new string[]
    {
        "MOTIVE", "MEANS", "WINDOW", "WITNESS", "ALIBI", "TRACE", "LETTER", "VERDICT",
    };

    /// <summary>One short line per tag: what that piece of evidence actually is. The
    /// corkboard has room for it under the word, and it is what turns eight labels into
    /// eight things.</summary>
    private static string[] Notes { get; } = new string[]
    {
        "WHY IT WAS DONE", "HOW IT WAS DONE", "THE WAY IN", "WHO SAW IT",
        "WHO WAS ELSEWHERE", "WHAT WAS LEFT", "WHAT WAS SENT", "WHO ANSWERS FOR IT",
    };

    /// <summary>Eight plate fills, far enough apart in hue to be told apart on a 190-unit
    /// card. These are FILLS: the word on top of them is always paper, because the shared
    /// outline is ink and a coloured caption on a coloured plate would smudge.</summary>
    private static Color[] Tints { get; } = new Color[]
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

    public static string Word(int tag)
    {
        return Words[Clamp(tag)];
    }

    public static string Note(int tag)
    {
        return Notes[Clamp(tag)];
    }

    public static Color Tint(int tag)
    {
        return Tints[Clamp(tag)];
    }

    /// <summary>The single letter the sweep tray and the chain recap show, so a strip of
    /// eight slots does not have to carry eight whole words.</summary>
    public static string Letter(int tag)
    {
        return Words[Clamp(tag)].Substring(0, 1);
    }

    public static int Clamp(int tag)
    {
        if (tag < 0)
        {
            return 0;
        }

        if (tag >= Count)
        {
            return Count - 1;
        }

        return tag;
    }
}
