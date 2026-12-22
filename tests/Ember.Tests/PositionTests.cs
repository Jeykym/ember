using Ember.Core;
using Ember.Core.Common;

namespace Ember.Tests;

public class PositionTests
{
    [Fact]
    public void FromFen_ReadsAllParts()
    {
        var position = Position.FromFen("rnbqkbnr/pp1ppppp/8/2p5/4P3/8/PPPP1PPP/RNBQKBNR w Kq c6 0 2");

        Assert.Equal(new Piece(PieceType.Rook, Color.White), position.PieceAt(Square.A1));
        Assert.Equal(new Piece(PieceType.King, Color.White), position.PieceAt(Square.E1));
        Assert.Equal(new Piece(PieceType.Pawn, Color.White), position.PieceAt(Square.E4));
        Assert.Equal(new Piece(PieceType.Pawn, Color.Black), position.PieceAt(Square.C5));
        Assert.Equal(new Piece(PieceType.Queen, Color.Black), position.PieceAt(Square.D8));
        Assert.Equal(new Piece(PieceType.Knight, Color.Black), position.PieceAt(Square.G8));
        Assert.Null(position.PieceAt(Square.E2));
        Assert.Null(position.PieceAt(Square.C7));

        Assert.Equal(Color.White, position.SideToMove);
        Assert.Equal(CastlingRights.WhiteKingside | CastlingRights.BlackQueenside, position.CastlingRights);
        Assert.Equal(Square.C6, position.EnPassantSquare);
        Assert.Equal(0, position.HalfmoveClock);
        Assert.Equal(2, position.FullmoveClock);
    }

    [Fact]
    public void FromFen_BlackToMove_NoCastlingOrEnPassant()
    {
        var position = Position.FromFen("8/2p5/3p4/KP5r/1R3p1k/8/4P1P1/8 b - - 0 1");

        Assert.Equal(Color.Black, position.SideToMove);
        Assert.Equal(CastlingRights.None, position.CastlingRights);
        Assert.Null(position.EnPassantSquare);
    }

    [Theory]
    [InlineData("")]
    [InlineData("8/8/8/8/8/8/8/8")]
    [InlineData("7k/8/8/8/8/8/K7 w - - 0 1")]
    [InlineData("7k/7/8/8/8/8/8/K7 w - - 0 1")]
    [InlineData("7k/ppppppppp/8/8/8/8/8/K7 w - - 0 1")]
    [InlineData("7k/7x/8/8/8/8/8/K7 w - - 0 1")]
    [InlineData("7k/8/8/8/8/8/8/K7 x - - 0 1")]
    [InlineData("7k/8/8/8/8/8/8/K7 w X - 0 1")]
    [InlineData("7k/8/8/8/8/8/8/K7 w - e4 0 1")]
    [InlineData("7k/8/8/8/8/8/8/8 w - - 0 1")]
    [InlineData("8/8/8/8/8/8/8/K7 w - - 0 1")]
    [InlineData("7k/8/8/8/8/8/8/KK6 w - - 0 1")]
    [InlineData("6kk/8/8/8/8/8/8/K7 w - - 0 1")]
    public void FromFen_InvalidFen_Throws(string fen)
    {
        Assert.Throws<FormatException>(() => Position.FromFen(fen));
    }

    [Fact]
    public void OccupiedAndPieces_StartPosition()
    {
        var position = Position.FromFen("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1");

        Assert.Equal(0xFFFF00000000FFFF, position.Occupied());
        Assert.Equal(1UL << (int)Square.B1 | 1UL << (int)Square.G1, position.Pieces(PieceType.Knight, Color.White));
        Assert.Equal(1UL << (int)Square.D8, position.Pieces(PieceType.Queen, Color.Black));
    }

    [Theory]
    [InlineData("7k/8/5n2/8/8/8/8/K7", true)]
    [InlineData("7k/8/8/4n3/8/8/8/K7", false)]
    [InlineData("8/8/8/3k4/8/8/8/K7", true)]
    [InlineData("8/8/3k4/8/8/8/8/K7", false)]
    public void IsAttacked_ByKnightOrKing(string placement, bool expected)
    {
        Assert.Equal(expected, IsAttacked(placement, Square.E4, Color.Black));
    }

    [Theory]
    [InlineData("7k/1b6/8/8/8/8/8/K7", true)]
    [InlineData("7k/1b6/8/3P4/8/8/8/K7", false)]
    [InlineData("4b2k/8/8/8/8/8/8/K7", false)]
    [InlineData("4r2k/8/8/8/8/8/8/K7", true)]
    [InlineData("4r2k/8/4p3/8/8/8/8/K7", false)]
    [InlineData("7k/1q6/8/8/8/8/8/K7", true)]
    [InlineData("7k/8/8/8/q7/8/8/K7", true)]
    [InlineData("7k/8/5q2/8/8/8/8/K7", false)]
    public void IsAttacked_BySlider(string placement, bool expected)
    {
        Assert.Equal(expected, IsAttacked(placement, Square.E4, Color.Black));
    }

    [Theory]
    [InlineData("7k/8/8/3p4/8/8/8/K7", Square.E4, Color.Black, true)]
    [InlineData("7k/8/8/5p2/8/8/8/K7", Square.E4, Color.Black, true)]
    [InlineData("7k/8/8/4p3/8/8/8/K7", Square.E4, Color.Black, false)]
    [InlineData("7k/8/8/8/8/3p4/8/K7", Square.E4, Color.Black, false)]
    [InlineData("7k/8/8/8/8/3P4/8/K7", Square.E4, Color.White, true)]
    [InlineData("7k/8/8/8/8/5P2/8/K7", Square.E4, Color.White, true)]
    [InlineData("7k/8/8/3P4/8/8/8/K7", Square.E4, Color.White, false)]
    [InlineData("7k/8/8/1p6/8/8/8/K7", Square.A4, Color.Black, true)]
    [InlineData("7k/8/8/7p/8/8/8/K7", Square.A4, Color.Black, false)]
    [InlineData("7k/8/8/6p1/8/8/8/K7", Square.H4, Color.Black, true)]
    [InlineData("7k/8/8/p7/8/8/8/K7", Square.H4, Color.Black, false)]
    public void IsAttacked_ByPawn(string placement, Square square, Color by, bool expected)
    {
        Assert.Equal(expected, IsAttacked(placement, square, by));
    }

    [Fact]
    public void IsAttacked_IgnoresOtherColor()
    {
        Assert.False(IsAttacked("4r2k/8/8/8/8/8/8/K7", Square.E4, Color.White));
    }

    [Theory]
    [InlineData("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR", false, false)]
    [InlineData("k3r3/8/8/8/8/8/8/4K3", true, false)]
    [InlineData("k3r3/8/8/8/8/8/4P3/4K3", false, false)]
    [InlineData("4k3/8/8/8/8/8/8/K3R3", false, true)]
    [InlineData("4k3/4p3/8/8/8/8/8/K3R3", false, false)]
    [InlineData("4k3/8/8/8/8/8/3p4/4K3", true, false)]
    [InlineData("4k3/3P4/8/8/8/8/8/4K3", false, true)]
    public void IsInCheck_ChecksOpponentAttacks(string placement, bool white, bool black)
    {
        var position = Position.FromFen($"{placement} w - - 0 1");

        Assert.Equal(white, position.IsInCheck(Color.White));
        Assert.Equal(black, position.IsInCheck(Color.Black));
    }

    private static bool IsAttacked(string placement, Square square, Color by) =>
        Position.FromFen($"{placement} w - - 0 1").IsAttacked(square, by);
}
