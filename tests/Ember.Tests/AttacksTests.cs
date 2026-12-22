using Ember.Core;
using Ember.Core.Common;

namespace Ember.Tests;

public class AttacksTests
{
    [Theory]
    [InlineData(Square.E4, new[] { Square.D3, Square.E3, Square.F3, Square.D4, Square.F4, Square.D5, Square.E5, Square.F5 })]
    [InlineData(Square.A1, new[] { Square.B1, Square.A2, Square.B2 })]
    [InlineData(Square.H1, new[] { Square.G1, Square.G2, Square.H2 })]
    [InlineData(Square.A8, new[] { Square.A7, Square.B7, Square.B8 })]
    [InlineData(Square.H8, new[] { Square.G7, Square.H7, Square.G8 })]
    [InlineData(Square.A4, new[] { Square.A3, Square.B3, Square.B4, Square.A5, Square.B5 })]
    [InlineData(Square.H4, new[] { Square.G3, Square.H3, Square.G4, Square.G5, Square.H5 })]
    public void King_AttacksAdjacentSquares(Square from, Square[] expected)
    {
        Assert.Equal(Bb(expected), Attacks.King(from));
    }

    [Theory]
    [InlineData(Square.E4, new[] { Square.D2, Square.F2, Square.C3, Square.G3, Square.C5, Square.G5, Square.D6, Square.F6 })]
    [InlineData(Square.A1, new[] { Square.C2, Square.B3 })]
    [InlineData(Square.H1, new[] { Square.F2, Square.G3 })]
    [InlineData(Square.A8, new[] { Square.B6, Square.C7 })]
    [InlineData(Square.H8, new[] { Square.G6, Square.F7 })]
    [InlineData(Square.B4, new[] { Square.A2, Square.C2, Square.D3, Square.D5, Square.A6, Square.C6 })]
    [InlineData(Square.G4, new[] { Square.F2, Square.H2, Square.E3, Square.E5, Square.F6, Square.H6 })]
    public void Knight_AttacksJumpSquares(Square from, Square[] expected)
    {
        Assert.Equal(Bb(expected), Attacks.Knight(from));
    }

    private static ulong Bb(Square[] squares) =>
        squares.Aggregate(0UL, (bb, square) => bb | 1UL << (int)square);
}
