using System.Linq;
using InvectorModKit.Charting;

namespace InvectorModKit.Charting.Tests;

/// <summary>
/// The game gives 25% boost when the player catches the note marked last of a star set, unless a note with the
/// same set number was missed (BattleHandler.SucceedStarPickupStreak). A set without a last note never pays, and a
/// last note in the middle of a set pays before the set is done. The chart reader keeps one last note per set:
/// its latest note.
/// </summary>
public class StarSetTests
{
    private static Chart Read(string ultraNotes) =>
        ChartJson.Deserialize("{ \"format\": 1, \"bpm\": 120, \"end\": 100, \"notes\": { \"Ultra\": [ " + ultraNotes + " ] } }");

    private static string Marks(Chart chart) =>
        string.Join(" ", chart[Difficulty.Ultra].Select(n => n.StarSet == 0 ? "-" : n.StarSet + (n.LastInSet ? "!" : "")));

    [Fact]
    public void SetWithoutLastNote_GetsItsLatestNoteMarked()
    {
        var chart = Read("{ \"t\": 1.0, \"set\": 5 }, { \"t\": 1.5, \"set\": 5 }, { \"t\": 2.0, \"set\": 5 }, { \"t\": 2.5 }");

        Assert.Equal("5 5 5! -", Marks(chart));
    }

    [Fact]
    public void LastMarkBeforeTheEndOfTheSet_MovesToItsLatestNote()
    {
        var chart = Read("{ \"t\": 1.0, \"set\": 2, \"last\": true }, { \"t\": 1.5, \"set\": 2 }, { \"t\": 2.0, \"set\": 2 }");

        Assert.Equal("2 2 2!", Marks(chart));
    }

    [Fact]
    public void SeveralLastMarksInOneSet_LeaveOne()
    {
        var chart = Read("{ \"t\": 1.0, \"set\": 7, \"last\": true }, { \"t\": 1.5, \"set\": 7, \"last\": true }, { \"t\": 2.0, \"set\": 7, \"last\": true }");

        Assert.Equal("7 7 7!", Marks(chart));
    }

    [Fact]
    public void LastMarkWithoutASet_IsDropped()
    {
        var chart = Read("{ \"t\": 1.0, \"last\": true }");

        Assert.False(chart[Difficulty.Ultra][0].LastInSet);
    }

    [Fact]
    public void WellFormedSets_AreUntouched()
    {
        var chart = Read("{ \"t\": 1.0, \"set\": 1 }, { \"t\": 1.5, \"set\": 1, \"last\": true }, { \"t\": 2.0 }, { \"t\": 2.5, \"set\": 2 }, { \"t\": 3.0, \"set\": 2, \"last\": true }");

        Assert.Equal("1 1! - 2 2!", Marks(chart));
    }
}
