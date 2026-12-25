using Ember.Core.Common;

namespace Ember.Core;

public readonly record struct Move(Square From, Square To, MoveFlag Flag = MoveFlag.Quiet)
{
    public bool IsCapture => (Flag & MoveFlag.Capture) != 0;

    public bool IsPromotion => (Flag & MoveFlag.KnightPromotion) != 0;

    public PieceType? PromotionType => Flag switch
    {
        MoveFlag.KnightPromotion or MoveFlag.KnightPromotionCapture => PieceType.Knight,
        MoveFlag.BishopPromotion or MoveFlag.BishopPromotionCapture => PieceType.Bishop,
        MoveFlag.RookPromotion or MoveFlag.RookPromotionCapture => PieceType.Rook,
        MoveFlag.QueenPromotion or MoveFlag.QueenPromotionCapture => PieceType.Queen,
        _ => null
    };

    public override string ToString()
    {
        var squares = $"{From}{To}".ToLowerInvariant();
        
        return PromotionType switch
        {
            PieceType.Knight => squares + 'n',
            PieceType.Bishop => squares + 'b',
            PieceType.Rook => squares + 'r',
            PieceType.Queen => squares + 'q',
            _ => squares
        };
    }
}
