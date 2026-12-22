using Ember.Core.Common;

namespace Ember.Core;

public static class Attacks
{
    private static readonly Bitboard[] KingTable = BuildKingTable();

    public static Bitboard King(Square square) => KingTable[(int)square];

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
}
