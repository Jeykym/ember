using Ember.Core.Common;

namespace Ember.Core;

public static class Attacks
{
    private static readonly Bitboard[] KingTable = BuildKingTable();
    private static readonly Bitboard[] KnightTable = BuildKnightTable();

    public static Bitboard King(Square square) => KingTable[(int)square];
    public static Bitboard Knight(Square square) => KnightTable[(int)square];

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
}
