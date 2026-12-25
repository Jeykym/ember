using Ember.Core.Common;

namespace Ember.Core;

public static class Attacks
{
    private static readonly Bitboard[] KingTable = BuildKingTable();
    private static readonly Bitboard[] KnightTable = BuildKnightTable();
    private static readonly Bitboard[] WhitePawnTable = BuildWhitePawnTable();
    private static readonly Bitboard[] BlackPawnTable = BuildBlackPawnTable();

    public static Bitboard King(Square square) => KingTable[(int)square];
    public static Bitboard Knight(Square square) => KnightTable[(int)square];

    public static Bitboard Pawn(Square square, Color color) =>
        color == Color.White ? WhitePawnTable[(int)square] : BlackPawnTable[(int)square];

    public static Bitboard Bishop(Square square, Bitboard occupied)
    {
        var bishop = square.ToBitboard();

        return Ray(bishop, occupied, BitboardExtensions.NorthEast) |
               Ray(bishop, occupied, BitboardExtensions.NorthWest) |
               Ray(bishop, occupied, BitboardExtensions.SouthEast) |
               Ray(bishop, occupied, BitboardExtensions.SouthWest);
    }

    public static Bitboard Rook(Square square, Bitboard occupied)
    {
        var rook = square.ToBitboard();

        return Ray(rook, occupied, BitboardExtensions.North) |
               Ray(rook, occupied, BitboardExtensions.South) |
               Ray(rook, occupied, BitboardExtensions.East) |
               Ray(rook, occupied, BitboardExtensions.West);
    }

    public static Bitboard Queen(Square square, Bitboard occupied) =>
        Bishop(square, occupied) | Rook(square, occupied);

    private static Bitboard Ray(Bitboard from, Bitboard occupied, Func<Bitboard, Bitboard> step)
    {
        var attacks = 0UL;
        var current = step(from);

        while (current != 0)
        {
            attacks |= current;
            
            if ((current & occupied) != 0)
            {
                break;
            }
            
            current = step(current);
        }

        return attacks;
    }

    private static Bitboard[] BuildKingTable()
    {
        var table = new Bitboard[64];

        for (var i = 0; i < 64; i++)
        {
            var king = 1UL << i;

            table[i] = king.North() | king.South() | king.East() | king.West() | king.NorthEast() | king.NorthWest() |
                       king.SouthEast() | king.SouthWest();
        }

        return table;
    }

    private static Bitboard[] BuildKnightTable()
    {
        var table = new Bitboard[64];

        for (var i = 0; i < 64; i++)
        {
            var knight = 1UL << i;

            table[i] = knight.North().NorthEast() | knight.North().NorthWest() |
                       knight.South().SouthEast() | knight.South().SouthWest() |
                       knight.East().NorthEast() | knight.East().SouthEast() |
                       knight.West().NorthWest() | knight.West().SouthWest();
        }

        return table;
    }

    private static Bitboard[] BuildWhitePawnTable()
    {
        var table = new Bitboard[64];

        for (var i = 0; i < 64; i++)
        {
            var pawn = 1UL << i;

            table[i] = pawn.NorthEast() | pawn.NorthWest();
        }

        return table;
    }

    private static Bitboard[] BuildBlackPawnTable()
    {
        var table = new Bitboard[64];

        for (var i = 0; i < 64; i++)
        {
            var pawn = 1UL << i;

            table[i] = pawn.SouthEast() | pawn.SouthWest();
        }

        return table;
    }
}
