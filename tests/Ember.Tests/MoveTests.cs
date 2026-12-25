using Ember.Core;
using Ember.Core.Common;

namespace Ember.Tests;

public class MoveTests
{
    [Theory]
    [InlineData(MoveFlag.Quiet, false, null)]
    [InlineData(MoveFlag.DoublePush, false, null)]
    [InlineData(MoveFlag.KingCastle, false, null)]
    [InlineData(MoveFlag.QueenCastle, false, null)]
    [InlineData(MoveFlag.Capture, true, null)]
    [InlineData(MoveFlag.EnPassant, true, null)]
    [InlineData(MoveFlag.KnightPromotion, false, PieceType.Knight)]
    [InlineData(MoveFlag.BishopPromotion, false, PieceType.Bishop)]
    [InlineData(MoveFlag.RookPromotion, false, PieceType.Rook)]
    [InlineData(MoveFlag.QueenPromotion, false, PieceType.Queen)]
    [InlineData(MoveFlag.KnightPromotionCapture, true, PieceType.Knight)]
    [InlineData(MoveFlag.BishopPromotionCapture, true, PieceType.Bishop)]
    [InlineData(MoveFlag.RookPromotionCapture, true, PieceType.Rook)]
    [InlineData(MoveFlag.QueenPromotionCapture, true, PieceType.Queen)]
    public void Flag_DescribesMove(MoveFlag flag, bool isCapture, PieceType? promotionType)
    {
        var move = new Move(Square.A7, Square.B8, flag);

        Assert.Equal(isCapture, move.IsCapture);
        Assert.Equal(promotionType is not null, move.IsPromotion);
        Assert.Equal(promotionType, move.PromotionType);
    }

    [Theory]
    [InlineData(Square.E2, Square.E4, MoveFlag.DoublePush, "e2e4")]
    [InlineData(Square.E1, Square.G1, MoveFlag.KingCastle, "e1g1")]
    [InlineData(Square.E5, Square.D6, MoveFlag.EnPassant, "e5d6")]
    [InlineData(Square.E7, Square.E8, MoveFlag.QueenPromotion, "e7e8q")]
    [InlineData(Square.A2, Square.B1, MoveFlag.KnightPromotionCapture, "a2b1n")]
    public void ToString_ReturnsUciNotation(Square from, Square to, MoveFlag flag, string expected)
    {
        Assert.Equal(expected, new Move(from, to, flag).ToString());
    }
}
