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
        var expectedBitboard = expected.Aggregate(0UL, (bb, square) => bb | 1UL << (int)square);

        Assert.Equal(expectedBitboard, Attacks.King(from));
    }
}
