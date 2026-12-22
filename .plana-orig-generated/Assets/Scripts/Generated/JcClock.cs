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
public sealed class JcClock
{
    private float _start;
    private float _ceiling;
    private float _remaining;
    private bool _held;

    public float Start
    {
        get { return this._start; }
    }

    public float Remaining
    {
        get { return this._remaining; }
    }

    /// <summary>How much of the case's own clock is left, 0..1 - what the bar is drawn at
    /// and what decides whether it reads gold or crimson. A clock bought past its start
    /// reads as a full bar rather than one that overflows its track.</summary>
    public float Share
    {
        get
        {
            if (this._start <= 0f)
            {
                return 0f;
            }

            return Mathf.Clamp01(this._remaining / this._start);
        }
    }

    public bool Expired
    {
        get { return this._remaining <= 0f; }
    }

    public bool Held
    {
        get { return this._held; }
    }

    /// <summary>Start a case. The ceiling is the most the clock can ever hold: the case's
    /// own clock plus every second its marks, links and discards can pay out, so time bought
    /// is time the room really had and the figure can still move after a good run.</summary>
    public JcClock Init(float seconds, float ceiling)
    {
        this._start = Mathf.Max(1f, seconds);
        this._ceiling = Mathf.Max(this._start, ceiling);
        this._remaining = this._start;
        this._held = false;
        return this;
    }

    /// <summary>Stop the clock without ending the case: what the pause card does.</summary>
    public void Hold()
    {
        this._held = true;
    }

    public void Resume()
    {
        this._held = false;
    }

    /// <summary>One frame of the case. A held clock does not move at all, so a pause of any
    /// length costs nothing and RESUME restores the exact figure the player left.</summary>
    public void Tick(float delta)
    {
        if (this._held || this.Expired)
        {
            return;
        }

        this._remaining = Mathf.Max(0f, this._remaining - Mathf.Max(0f, delta));
    }

    /// <summary>Buy time, never past the case's ceiling.</summary>
    public void Add(float seconds)
    {
        this._remaining = Mathf.Clamp(this._remaining + seconds, 0f, this._ceiling);
    }

    /// <summary>Spend time. It can reach zero, which is how a case is lost.</summary>
    public void Spend(float seconds)
    {
        this._remaining = Mathf.Max(0f, this._remaining - Mathf.Max(0f, seconds));
    }

    /// <summary>Whole seconds left, which is what the score is paid on - so the figure on
    /// the result card is the figure the player last saw on the bar.</summary>
    public int WholeLeft
    {
        get { return Mathf.Max(0, Mathf.FloorToInt(this._remaining)); }
    }
}
