using Ember.Core;
using Ember.Core.Common;

namespace Ember.Tests;

public class MoveGeneratorTests
{
    [Theory]
    [InlineData("7k/8/8/8/4K3/8/8/8 w - - 0 1", Square.E4, "e4d3 e4d4 e4d5 e4e3 e4e5 e4f3 e4f4 e4f5")]
    [InlineData("7k/8/8/8/8/8/8/K7 w - - 0 1", Square.A1, "a1a2 a1b1 a1b2")]
    [InlineData("7k/8/8/8/8/8/PP6/K7 w - - 0 1", Square.A1, "a1b1")]
    [InlineData("k7/8/8/8/8/8/8/7K b - - 0 1", Square.A8, "a8a7 a8b7 a8b8")]
    public void Generate_KingMoves(string fen, Square king, string expected)
    {
        Assert.Equal(expected, MovesFrom(fen, king));
    }

    [Theory]
    [InlineData("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1", Square.B1, "b1a3 b1c3")]
    [InlineData("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1", Square.G1, "g1f3 g1h3")]
    [InlineData("k7/8/8/8/8/8/8/N6K w - - 0 1", Square.A1, "a1b3 a1c2")]
    public void Generate_KnightMoves(string fen, Square knight, string expected)
    {
        Assert.Equal(expected, MovesFrom(fen, knight));
    }

    // Each slider is blocked by an own piece and can capture an enemy one.
    [Theory]
    [InlineData("k7/8/1p6/8/3B4/2P5/8/7K w - - 0 1", Square.D4, "d4b6 d4c5 d4e3 d4e5 d4f2 d4f6 d4g1 d4g7 d4h8")]
    [InlineData("k7/8/8/8/p7/8/8/R1K5 w - - 0 1", Square.A1, "a1a2 a1a3 a1a4 a1b1")]
    [InlineData("k7/8/8/8/8/2p5/P7/Q1K5 w - - 0 1", Square.A1, "a1b1 a1b2 a1c3")]
    public void Generate_SliderMoves(string fen, Square slider, string expected)
    {
        Assert.Equal(expected, MovesFrom(fen, slider));
    }

    [Theory]
    [InlineData("k7/8/8/8/8/8/4P3/K7 w - - 0 1", Square.E2, "e2e3 e2e4")]
    [InlineData("k7/4p3/8/8/8/8/8/K7 b - - 0 1", Square.E7, "e7e5 e7e6")]
    [InlineData("k7/8/8/8/8/4P3/8/K7 w - - 0 1", Square.E3, "e3e4")]
    [InlineData("k7/8/4p3/8/8/8/8/K7 b - - 0 1", Square.E6, "e6e5")]
    [InlineData("k7/8/8/8/8/4n3/4P3/K7 w - - 0 1", Square.E2, "")]
    [InlineData("k7/8/8/8/4n3/8/4P3/K7 w - - 0 1", Square.E2, "e2e3")]
    public void Generate_PawnPushes(string fen, Square pawn, string expected)
    {
        Assert.Equal(expected, MovesFrom(fen, pawn));
    }

    [Theory]
    [InlineData("k7/8/8/3ppp2/4P3/8/8/K7 w - - 0 1", Square.E4, "e4d5 e4f5")]
    [InlineData("k7/8/8/4p3/3PPP2/8/8/K7 b - - 0 1", Square.E5, "e5d4 e5f4")]
    [InlineData("k7/8/8/3P1P2/4P3/8/8/K7 w - - 0 1", Square.E4, "e4e5")]
    public void Generate_PawnCaptures(string fen, Square pawn, string expected)
    {
        Assert.Equal(expected, MovesFrom(fen, pawn));
    }

    [Fact]
    public void Generate_FlagsPawnCaptures()
    {
        var moves = MoveGenerator.Generate(Position.FromFen("k7/8/8/3p4/4P3/8/8/K7 w - - 0 1"));

        Assert.Contains(new Move(Square.E4, Square.D5, MoveFlag.Capture), moves);
        Assert.Contains(new Move(Square.E4, Square.E5), moves);
    }

    [Theory]
    [InlineData("k7/8/8/3PpP2/8/8/8/K7 w - e6 0 1", Square.D5, Square.F5, Square.E6)]
    [InlineData("k7/8/8/8/3pPp2/8/8/K7 b - e3 0 1", Square.D4, Square.F4, Square.E3)]
    public void Generate_EnPassant_FromBothSides(string fen, Square left, Square right, Square target)
    {
        var enPassants = MoveGenerator.Generate(Position.FromFen(fen))
            .Where(move => move.Flag == MoveFlag.EnPassant);

        Assert.Equal(
            [new Move(left, target, MoveFlag.EnPassant), new Move(right, target, MoveFlag.EnPassant)],
            enPassants);
    }

    [Theory]
    [InlineData("k7/8/8/3Pp3/8/8/8/K7 w - - 0 1")]
    [InlineData("k7/8/8/1P2p3/8/8/8/K7 w - e6 0 1")]
    public void Generate_NoEnPassant(string fen)
    {
        Assert.DoesNotContain(MoveGenerator.Generate(Position.FromFen(fen)), move => move.Flag == MoveFlag.EnPassant);
    }

    [Theory]
    [InlineData("3n4/4P3/8/8/8/8/8/k6K w - - 0 1", Square.E7, "e7d8b e7d8n e7d8q e7d8r e7e8b e7e8n e7e8q e7e8r")]
    [InlineData("k7/8/8/8/8/8/4p3/K2N4 b - - 0 1", Square.E2, "e2d1b e2d1n e2d1q e2d1r e2e1b e2e1n e2e1q e2e1r")]
    [InlineData("4n3/4P3/8/8/8/8/8/k6K w - - 0 1", Square.E7, "")]
    public void Generate_Promotions(string fen, Square pawn, string expected)
    {
        Assert.Equal(expected, MovesFrom(fen, pawn));
    }

    [Fact]
    public void Generate_FlagsPromotions()
    {
        var moves = MoveGenerator.Generate(Position.FromFen("3n4/4P3/8/8/8/8/8/k6K w - - 0 1"));

        Assert.Contains(new Move(Square.E7, Square.E8, MoveFlag.QueenPromotion), moves);
        Assert.Contains(new Move(Square.E7, Square.D8, MoveFlag.QueenPromotionCapture), moves);
    }

    [Fact]
    public void Generate_FlagsDoublePush()
    {
        var moves = MoveGenerator.Generate(Position.FromFen("k7/8/8/8/8/8/4P3/K7 w - - 0 1"));

        Assert.Contains(new Move(Square.E2, Square.E3), moves);
        Assert.Contains(new Move(Square.E2, Square.E4, MoveFlag.DoublePush), moves);
    }

    [Theory]
    [InlineData("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR w KQkq - 0 1")]
    [InlineData("rnbqkbnr/pppppppp/8/8/8/8/PPPPPPPP/RNBQKBNR b KQkq - 0 1")]
    public void Generate_StartingPosition_Has20Moves(string fen)
    {
        Assert.Equal(20, MoveGenerator.Generate(Position.FromFen(fen)).Count);
    }

    [Fact]
    public void Generate_FlagsKingCaptures()
    {
        var position = Position.FromFen("7k/8/8/8/8/8/1r6/K7 w - - 0 1");

        var moves = MoveGenerator.Generate(position);

        Assert.Equal(3, moves.Count);
        Assert.Contains(new Move(Square.A1, Square.B2, MoveFlag.Capture), moves);
        Assert.Contains(new Move(Square.A1, Square.A2), moves);
        Assert.Contains(new Move(Square.A1, Square.B1), moves);
    }

    [Fact]
    public void Generate_OnlyMovesSideToMove()
    {
        var position = Position.FromFen("k7/8/8/8/8/8/8/7K b - - 0 1");

        Assert.All(MoveGenerator.Generate(position), move => Assert.Equal(Square.A8, move.From));
    }

    [Theory]
    [InlineData("r3k2r/8/8/8/8/8/8/R3K2R w KQkq - 0 1", "e1c1 e1g1")]
    [InlineData("r3k2r/8/8/8/8/8/8/R3K2R b KQkq - 0 1", "e8c8 e8g8")]
    [InlineData("r3k2r/8/8/8/8/8/8/R3K2R w Kkq - 0 1", "e1g1")]
    [InlineData("r3k2r/8/8/8/8/8/8/R3K2R b KQq - 0 1", "e8c8")]
    [InlineData("r3k2r/8/8/8/8/8/8/R3K2R w kq - 0 1", "")]
    public void Generate_Castling_NeedsRights(string fen, string expected)
    {
        Assert.Equal(expected, CastlingMoves(fen));
    }

    [Theory]
    [InlineData("7k/8/8/8/8/8/8/R3KB1R w KQ - 0 1", "e1c1")]
    [InlineData("7k/8/8/8/8/8/8/R3K1NR w KQ - 0 1", "e1c1")]
    [InlineData("7k/8/8/8/8/8/8/RN2K2R w KQ - 0 1", "e1g1")]
    [InlineData("7k/8/8/8/8/8/8/R1B1K2R w KQ - 0 1", "e1g1")]
    [InlineData("7k/8/8/8/8/8/8/R2QK2R w KQ - 0 1", "e1g1")]
    [InlineData("rn2k1nr/8/8/8/8/8/8/K7 b kq - 0 1", "")]
    public void Generate_Castling_NeedsEmptySquares(string fen, string expected)
    {
        Assert.Equal(expected, CastlingMoves(fen));
    }

    // One rook attacks along each file from B to G. Only B is allowed.
    [Theory]
    [InlineData("1r5k/8/8/8/8/8/8/R3K2R w KQ - 0 1", "e1c1 e1g1")]
    [InlineData("2r4k/8/8/8/8/8/8/R3K2R w KQ - 0 1", "e1g1")]
    [InlineData("3r3k/8/8/8/8/8/8/R3K2R w KQ - 0 1", "e1g1")]
    [InlineData("4r2k/8/8/8/8/8/8/R3K2R w KQ - 0 1", "")]
    [InlineData("k4r2/8/8/8/8/8/8/R3K2R w KQ - 0 1", "e1c1")]
    [InlineData("k5r1/8/8/8/8/8/8/R3K2R w KQ - 0 1", "e1c1")]
    [InlineData("r3k2r/8/8/8/8/8/8/K4R2 b kq - 0 1", "e8c8")]
    [InlineData("r3k2r/8/8/8/8/8/8/3R3K b kq - 0 1", "e8g8")]
    public void Generate_Castling_NeedsSafeKingPath(string fen, string expected)
    {
        Assert.Equal(expected, CastlingMoves(fen));
    }

    [Fact]
    public void Generate_FlagsCastling()
    {
        var moves = MoveGenerator.Generate(Position.FromFen("r3k2r/8/8/8/8/8/8/R3K2R w KQkq - 0 1"));

        Assert.Contains(new Move(Square.E1, Square.G1, MoveFlag.KingCastle), moves);
        Assert.Contains(new Move(Square.E1, Square.C1, MoveFlag.QueenCastle), moves);
    }

    private static string CastlingMoves(string fen)
    {
        var moves = MoveGenerator.Generate(Position.FromFen(fen))
            .Where(move => move.Flag is MoveFlag.KingCastle or MoveFlag.QueenCastle)
            .Select(move => move.ToString())
            .Order(StringComparer.Ordinal);

        return string.Join(' ', moves);
    }

    private static string MovesFrom(string fen, Square from)
    {
        var moves = MoveGenerator.Generate(Position.FromFen(fen))
            .Where(move => move.From == from)
            .Select(move => move.ToString())
            .Order(StringComparer.Ordinal);

        return string.Join(' ', moves);
    }
}
