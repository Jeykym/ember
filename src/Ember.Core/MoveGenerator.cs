using Ember.Core.Common;

namespace Ember.Core;

public static class MoveGenerator
{
    // Pseudo-legal: moves may leave the own king in check.
    public static List<Move> Generate(Position position)
    {
        var moves = new List<Move>();
        var color = position.SideToMove;
        var ownPieces = position.Pieces(color);
        var opponentPieces = position.Pieces(color.Opposite());
        var occupied = position.Occupied();
        var promotionRank = color == Color.White ? 6 : 1;
        var remaining = ownPieces;

        while (remaining != 0)
        {
            var from = remaining.FirstSquare();
            var type = position.PieceAt(from)!.Value.Type;

            var attacks = type switch
            {
                PieceType.Pawn => Attacks.Pawn(from, color),
                PieceType.Knight => Attacks.Knight(from),
                PieceType.Bishop => Attacks.Bishop(from, occupied),
                PieceType.Rook => Attacks.Rook(from, occupied),
                PieceType.Queen => Attacks.Queen(from, occupied),
                PieceType.King => Attacks.King(from),
                _ => throw new InvalidOperationException($"Unexpected piece type {type}")
            };

            var captures = attacks & opponentPieces;

            if (type == PieceType.Pawn)
            {
                if (from.Rank() == promotionRank)
                {
                    AddPromotions(from, captures, MoveFlag.Capture, moves);
                    AddPromotions(from, SinglePush(from, color, occupied), MoveFlag.Quiet, moves);
                }
                else
                {
                    AddMoves(from, captures, MoveFlag.Capture, moves);
                    AddMoves(from, SinglePush(from, color, occupied), MoveFlag.Quiet, moves);
                    AddMoves(from, DoublePush(from, color, occupied), MoveFlag.DoublePush, moves);
                    // No en passant square gives an empty bitboard, so no move is added.
                    AddMoves(from, EnPassant(attacks, position.EnPassantSquare), MoveFlag.EnPassant, moves);
                }
            }
            else
            {
                AddMoves(from, captures, MoveFlag.Capture, moves);
                AddMoves(from, attacks & ~occupied, MoveFlag.Quiet, moves);
            }

            remaining &= remaining - 1;
        }

        return moves;
    }

    private static Bitboard SinglePush(Square from, Color color, Bitboard occupied) =>
        Forward(from.ToBitboard(), color) & ~occupied;

    private static Bitboard DoublePush(Square from, Color color, Bitboard occupied)
    {
        var startRank = color == Color.White ? 1 : 6;

        if (from.Rank() != startRank) return 0;

        return Forward(SinglePush(from, color, occupied), color) & ~occupied;
    }

    private static Bitboard EnPassant(Bitboard attacks, Square? target) =>
        target is { } square ? attacks & square.ToBitboard() : 0;

    private static Bitboard Forward(Bitboard b, Color color) => color == Color.White ? b.North() : b.South();

    private static void AddPromotions(Square from, Bitboard targets, MoveFlag flag, List<Move> moves)
    {
        AddMoves(from, targets, flag | MoveFlag.KnightPromotion, moves);
        AddMoves(from, targets, flag | MoveFlag.BishopPromotion, moves);
        AddMoves(from, targets, flag | MoveFlag.RookPromotion, moves);
        AddMoves(from, targets, flag | MoveFlag.QueenPromotion, moves);
    }

    private static void AddMoves(Square from, Bitboard targets, MoveFlag flag, List<Move> moves)
    {
        while (targets != 0)
        {
            moves.Add(new Move(from, targets.FirstSquare(), flag));

            targets &= targets - 1;
        }
    }
}
