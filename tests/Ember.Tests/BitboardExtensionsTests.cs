using Ember.Core;
using Ember.Core.Common;

namespace Ember.Tests;

public class BitboardExtensionsTests
{
    [Fact]
    public void North_MovesOneRankUp()
    {
        Assert.Equal(Bb(Square.E5), Bb(Square.E4).North());
        Assert.Equal(0UL, Bb(Square.E8).North());
    }

    [Fact]
    public void South_MovesOneRankDown()
    {
        Assert.Equal(Bb(Square.E3), Bb(Square.E4).South());
        Assert.Equal(0UL, Bb(Square.E1).South());
    }

    [Fact]
    public void East_DoesNotWrap()
    {
        Assert.Equal(Bb(Square.F4), Bb(Square.E4).East());
        Assert.Equal(0UL, Bb(Square.H4).East());
    }

    [Fact]
    public void West_DoesNotWrap()
    {
        Assert.Equal(Bb(Square.D4), Bb(Square.E4).West());
        Assert.Equal(0UL, Bb(Square.A4).West());
    }

    [Fact]
    public void Diagonals_StopAtEdges()
    {
        Assert.Equal(0UL, Bb(Square.H4, Square.E8).NorthEast());
        Assert.Equal(0UL, Bb(Square.A4, Square.E8).NorthWest());
        Assert.Equal(0UL, Bb(Square.H4, Square.E1).SouthEast());
        Assert.Equal(0UL, Bb(Square.A4, Square.E1).SouthWest());
    }

    [Fact]
    public void Shift_MovesEveryBit()
    {
        Assert.Equal(Bb(Square.B2, Square.F6), Bb(Square.A2, Square.E6, Square.H7).East());
    }

    private static ulong Bb(params Square[] squares)
    {
        var result = 0UL;

        foreach (var square in squares)
            result |= 1UL << (int)square;

        return result;
    }
}
