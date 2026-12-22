namespace Ember.Core.Common;

public readonly record struct Piece(PieceType Type, Color Color)
{
    public static Piece FromChar(char c)
    {
        var color = char.IsUpper(c) ? Color.White : Color.Black;

        var type = char.ToLowerInvariant(c) switch
        {
            'p' => PieceType.Pawn,
            'n' => PieceType.Knight,
            'b' => PieceType.Bishop,
            'r' => PieceType.Rook,
            'q' => PieceType.Queen,
            'k' => PieceType.King,
            _ => throw new FormatException($"Unknown piece '{c}'")
        };

        return new Piece(type, color);
    }

    public char ToChar()
    {
        var c = "PNBRQK"[(int)Type];
        return Color == Color.Black ? char.ToLowerInvariant(c) : c;
    }
}
