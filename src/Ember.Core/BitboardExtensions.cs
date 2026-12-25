using System.Numerics;
using Ember.Core.Common;

namespace Ember.Core;

public static class BitboardExtensions
{
    private const Bitboard FileA = 0x0101010101010101;
    private const Bitboard FileH = FileA << 7;

    public static Bitboard North(this Bitboard b) => b << 8;
    public static Bitboard South(this Bitboard b) => b >> 8;
    public static Bitboard East(this Bitboard b) => (b << 1) & ~FileA;
    public static Bitboard West(this Bitboard b) => (b >> 1) & ~FileH;

    public static Bitboard NorthEast(this Bitboard b) => b.North().East();
    public static Bitboard NorthWest(this Bitboard b) => b.North().West();
    public static Bitboard SouthEast(this Bitboard b) => b.South().East();
    public static Bitboard SouthWest(this Bitboard b) => b.South().West();

    public static Square FirstSquare(this Bitboard b) => (Square)BitOperations.TrailingZeroCount(b);
    public static Bitboard ToBitboard(this Square square) => 1UL << (int)square;
    public static int Rank(this Square square) => (int)square / 8;
}
