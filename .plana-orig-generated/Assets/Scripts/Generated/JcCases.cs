using UnityEngine;

/// <summary>
/// The six rooms, and the dials that make each one harder than the last.
///
/// Only the DIALS live here - how long the clock runs, how many plants are in the room, how
/// many lens charges the inspector carries. Everything the player sees placed, the clue
/// cells, the plant cells, the chain order and the dressing of the room, comes out of the
/// generator on the seed of the attempt, so no two attempts at the same room are the same
/// room twice.
///
/// The clock figures are the floor of the C.5 proof: the shortest case runs 120 seconds
/// with no input at all, and a run of nothing but misses still takes (120 / 3) * 1.8 = 72
/// seconds to drain. Lowering a clock here means re-deriving that line.
/// </summary>
public static class JcCases
{
    public static int Count { get; } = 6;

    public static int CluesPerCase { get; } = 5;

    public static int LinksPerCase
    {
        get { return CluesPerCase - 1; }
    }

    private static string[] Names { get; } = new string[]
    {
        "THE PARLOUR TRICK",
        "THE GALLERY OF FOOLS",
        "THE LOCKED VAULT",
        "THE SECOND CURTAIN",
        "THE CRACKED DOME",
        "THE LAST WALTZ",
    };

    private static string[] Rooms { get; } = new string[]
    {
        "A TOPPLED TEA TROLLEY, A CURTAIN LEFT OPEN",
        "AN EMPTY FRAME AND A VELVET ROPE CUT",
        "A DOOR THAT OPENED FROM THE INSIDE",
        "A DRESSING MIRROR, A ROPE STILL SWINGING",
        "A TELESCOPE AIMED AT THE WRONG WINDOW",
        "CONFETTI OVER A CHAIR NOBODY SAT IN",
    };

    /// <summary>Seconds on the clock when the case opens. Also the ceiling a gain can
    /// refill it to, so time bought is time the room really had.</summary>
    private static int[] Clocks { get; } = new int[] { 150, 150, 135, 135, 120, 120 };

    private static int[] Plants { get; } = new int[] { 2, 2, 3, 3, 3, 3 };

    private static int[] Lenses { get; } = new int[] { 3, 3, 2, 2, 2, 2 };

    /// <summary>Seconds a found mark pays back. Deliberately LESS than the time a careful
    /// look costs, so a case drains while it is being worked and the gains slow the fall
    /// rather than reverse it.</summary>
    private static int[] ClueGains { get; } = new int[] { 4, 4, 4, 4, 3, 3 };

    /// <summary>What a rank A on each case adds to the vault, and what a rank B adds. Both
    /// are named here so the collection and the result card cannot disagree about what was
    /// just unlocked.</summary>
    private static string[] Artefacts { get; } = new string[]
    {
        "THE BENT KING",
        "THE CRACKED MONOCLE",
        "THE JESTER'S BELL",
        "THE TORN TICKET",
        "THE STOPPED WATCH",
        "THE WAX SEAL",
    };

    private static string[] Pages { get; } = new string[]
    {
        "DOSSIER PAGE ONE",
        "DOSSIER PAGE TWO",
        "DOSSIER PAGE THREE",
        "DOSSIER PAGE FOUR",
        "DOSSIER PAGE FIVE",
        "DOSSIER PAGE SIX",
    };

    public static string Name(int index)
    {
        return Names[Clamp(index)];
    }

    public static string Room(int index)
    {
        return Rooms[Clamp(index)];
    }

    public static float Clock(int index)
    {
        return Clocks[Clamp(index)];
    }

    public static int PlantCount(int index)
    {
        return Plants[Clamp(index)];
    }

    public static int LensCharges(int index)
    {
        return Lenses[Clamp(index)];
    }

    public static float ClueGain(int index)
    {
        return ClueGains[Clamp(index)];
    }

    public static float LinkGain(int index)
    {
        return 3f;
    }

    public static float BinGain(int index)
    {
        return 3f;
    }

    /// <summary>The most the clock of this case can ever hold: its own clock plus every
    /// second the room can pay out. It is bounded by construction - a case has five clues,
    /// four links and at most three plants - so the figure can rise on a good run without
    /// ever running away.</summary>
    public static float ClockCeiling(int index)
    {
        return Clock(index)
             + CluesPerCase * ClueGain(index)
             + LinksPerCase * LinkGain(index)
             + PlantCount(index) * BinGain(index);
    }

    public static string Artefact(int index)
    {
        return Artefacts[Clamp(index)];
    }

    public static string Page(int index)
    {
        return Pages[Clamp(index)];
    }

    /// <summary>How the file is referred to in a heading: a number, not a name, so the
    /// heading is the same width on every case.</summary>
    public static string Label(int index)
    {
        return "CASE " + (Clamp(index) + 1).ToString();
    }

    public static int Clamp(int index)
    {
        if (index < 0)
        {
            return 0;
        }

        if (index >= Count)
        {
            return Count - 1;
        }

        return index;
    }
}
