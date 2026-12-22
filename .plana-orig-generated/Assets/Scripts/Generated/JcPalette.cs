using UnityEngine;

/// <summary>
/// The one colour table of the app: cold ink and lamplight, a very dark room with one gold
/// thread of truth running through it.
///
/// This palette is DARK, and that decides how text works here. The whole app shares ONE
/// font material carrying ONE outline, and that outline is the near-black Outline below -
/// so every word in the game is LIGHT and reads against it. Each text colour is measured
/// against that outline and nothing below 4.5:1 is ever handed to a label: Paper 17.4:1,
/// Gold 8.7:1, Lilac 8.1:1, Muted 5.6:1, Crimson 5.3:1.
///
/// Violet measures 4.0:1 and is therefore a FILL colour only - it is the button face, the
/// lens sweep and the pin head, and it never writes a word.
/// </summary>
public static class JcPalette
{
    /// <summary>Near-black ink. The page ground, the scrims, the darkest surface.</summary>
    public static Color Deep { get; } = new Color(0.066667f, 0.066667f, 0.078431f, 1f);

    /// <summary>Inner fills, wells, the evidence tray bed.</summary>
    public static Color Surface { get; } = new Color(0.094118f, 0.094118f, 0.109804f, 1f);

    /// <summary>Cards, pops, HUD plates - the raised surface everything is read off.</summary>
    public static Color Raised { get; } = new Color(0.121569f, 0.121569f, 0.141176f, 1f);

    /// <summary>Secondary button faces, locked tiles, unlit props.</summary>
    public static Color Alt { get; } = new Color(0.145098f, 0.145098f, 0.188235f, 1f);

    /// <summary>The two-to-three unit rim every card and key carries.</summary>
    public static Color Border { get; } = new Color(0.227451f, 0.207843f, 0.313725f, 1f);

    /// <summary>Royal violet. The primary key face, the lens sweep, the pin heads.
    /// FILL ONLY - it measures 4.0:1 against the shared outline and never writes.</summary>
    public static Color Violet { get; } = new Color(0.423529f, 0.360784f, 0.905882f, 1f);

    /// <summary>The pressed and shadowed side of the violet.</summary>
    public static Color VioletDeep { get; } = new Color(0.341176f, 0.290196f, 0.760784f, 1f);

    /// <summary>Lilac. Secondary captions, glyph tints, the B rank.</summary>
    public static Color Lilac { get; } = new Color(0.635294f, 0.607843f, 0.996078f, 1f);

    /// <summary>Clue gold - the one bright accent. Markers, yarn, the clock fill, rank S.</summary>
    public static Color Gold { get; } = new Color(0.850980f, 0.643137f, 0.254902f, 1f);

    /// <summary>A paler gold for a gold caption laid over a gold plate.</summary>
    public static Color GoldSoft { get; } = new Color(0.909804f, 0.780392f, 0.478431f, 1f);

    /// <summary>Evidence crimson. Plants, suspicion pips, a wrong link, a dying clock.</summary>
    public static Color Crimson { get; } = new Color(0.878431f, 0.337255f, 0.419608f, 1f);

    /// <summary>Headings, values and key captions. 17.4:1 against the outline.</summary>
    public static Color Paper { get; } = new Color(0.949020f, 0.941176f, 0.968627f, 1f);

    /// <summary>Captions and sub-lines. 8.1:1.</summary>
    public static Color PaperSoft { get; } = new Color(0.658824f, 0.643137f, 0.721569f, 1f);

    /// <summary>Hints, locked captions and the caption of a key that cannot be used.
    /// 5.6:1 - the floor of what this app writes with.</summary>
    public static Color Muted { get; } = new Color(0.541176f, 0.525490f, 0.596078f, 1f);

    /// <summary>The near-black the shared font outline is set to. Every colour that writes
    /// a word in this game is measured against it.</summary>
    public static Color Outline { get; } = new Color(0.043137f, 0.043137f, 0.058824f, 1f);

    public static Color WithAlpha(Color source, float alpha)
    {
        return new Color(source.r, source.g, source.b, alpha);
    }

    /// <summary>Pull a colour toward the ink ground. A spent lens charge is the same violet
    /// as a held one with the light taken out, so the two read as one object in two states
    /// rather than as two different things.</summary>
    public static Color Drained(Color source, float amount)
    {
        float keep = Mathf.Clamp01(1f - amount);
        return new Color(source.r * keep + Deep.r * amount,
                         source.g * keep + Deep.g * amount,
                         source.b * keep + Deep.b * amount,
                         source.a);
    }

    /// <summary>Lift a colour toward paper, for a plate that has to read as lit.</summary>
    public static Color Lifted(Color source, float amount)
    {
        float keep = Mathf.Clamp01(1f - amount);
        return new Color(source.r * keep + Paper.r * amount,
                         source.g * keep + Paper.g * amount,
                         source.b * keep + Paper.b * amount,
                         source.a);
    }

    /// <summary>The colour of the case clock at a share of its start: gold while there is
    /// room, crimson once the trail is going cold. The clock is the one read-out a player
    /// checks without reading, so it answers in colour before it answers in length.</summary>
    public static Color ClockTint(float share)
    {
        if (share < 0.25f)
        {
            return Crimson;
        }

        return Gold;
    }

    /// <summary>The colour a rank letter is stamped in.</summary>
    public static Color RankTint(int rank)
    {
        if (rank == JcRank.RankS)
        {
            return Gold;
        }

        if (rank == JcRank.RankA)
        {
            return Lilac;
        }

        if (rank == JcRank.RankB)
        {
            return Paper;
        }

        if (rank == JcRank.RankC)
        {
            return Muted;
        }

        return Crimson;
    }
}
