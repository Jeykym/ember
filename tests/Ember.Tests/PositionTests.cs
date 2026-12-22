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
    [InlineData("8/8/8/8/8/8/8 w - - 0 1")]
    [InlineData("8/7/8/8/8/8/8/8 w - - 0 1")]
    [InlineData("ppppppppp/8/8/8/8/8/8/8 w - - 0 1")]
    [InlineData("7x/8/8/8/8/8/8/8 w - - 0 1")]
    [InlineData("8/8/8/8/8/8/8/8 x - - 0 1")]
    [InlineData("8/8/8/8/8/8/8/8 w X - 0 1")]
    [InlineData("8/8/8/8/8/8/8/8 w - e4 0 1")]
    public void FromFen_InvalidFen_Throws(string fen)
    {
        Assert.Throws<FormatException>(() => Position.FromFen(fen));
    }
}
