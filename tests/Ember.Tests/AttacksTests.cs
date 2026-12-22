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

    [Fact]
    public void Knight_AttacksJumpSquares()
    {
        Assert.Equal(
            Bb(Square.D2, Square.F2, Square.C3, Square.G3, Square.C5, Square.G5, Square.D6, Square.F6),
            Attacks.Knight(Square.E4));

        Assert.Equal(Bb(Square.C2, Square.B3), Attacks.Knight(Square.A1));
        Assert.Equal(Bb(Square.F2, Square.G3), Attacks.Knight(Square.H1));
        Assert.Equal(Bb(Square.B6, Square.C7), Attacks.Knight(Square.A8));
        Assert.Equal(Bb(Square.G6, Square.F7), Attacks.Knight(Square.H8));

        Assert.Equal(Bb(Square.A2, Square.C2, Square.D3, Square.D5, Square.A6, Square.C6), Attacks.Knight(Square.B4));
        Assert.Equal(Bb(Square.F2, Square.H2, Square.E3, Square.E5, Square.F6, Square.H6), Attacks.Knight(Square.G4));
    }

    [Fact]
    public void Pawn_AttacksForwardDiagonals()
    {
        Assert.Equal(Bb(Square.D5, Square.F5), Attacks.Pawn(Square.E4, Color.White));
        Assert.Equal(Bb(Square.D3, Square.F3), Attacks.Pawn(Square.E4, Color.Black));

        Assert.Equal(Bb(Square.B3), Attacks.Pawn(Square.A2, Color.White));
        Assert.Equal(Bb(Square.G3), Attacks.Pawn(Square.H2, Color.White));
        Assert.Equal(Bb(Square.B6), Attacks.Pawn(Square.A7, Color.Black));
        Assert.Equal(Bb(Square.G6), Attacks.Pawn(Square.H7, Color.Black));

        Assert.Equal(0UL, Attacks.Pawn(Square.E8, Color.White));
        Assert.Equal(0UL, Attacks.Pawn(Square.E1, Color.Black));
    }

    private static ulong Bb(params Square[] squares) =>
        squares.Aggregate(0UL, (bb, square) => bb | 1UL << (int)square);
}
