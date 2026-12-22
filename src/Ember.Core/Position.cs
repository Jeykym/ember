using System.Text;
using Ember.Core.Common;

namespace Ember.Core;

public class Position
{
    private readonly Bitboard[] _byType = new Bitboard[6];
    private readonly Bitboard[] _byColor = new Bitboard[2];
    private readonly Piece?[] _board = new Piece?[64];

    public Color SideToMove { get; private set; }
    public CastlingRights CastlingRights { get; private set; }
    public Square? EnPassantSquare { get; private set; }
    public int HalfmoveClock { get; private set; }
    public int FullmoveClock { get; private set; }

    public static Position FromFen(string fen)
    {
        var parts = fen.Split(' ');

        if (parts.Length != 6 || !HasValidRows(parts[0]))
            throw new FormatException($"Invalid FEN structure: '{fen}'");

        var position = new Position();

        position.PlacePieces(parts[0]);
        position.SetSideToMove(char.Parse(parts[1]));
        position.SetCastlingRights(parts[2]);
        position.SetEnPassantSquare(parts[3]);
        
        position.HalfmoveClock =  int.Parse(parts[4]);
        position.FullmoveClock = int.Parse(parts[5]);
        
        return position;
    }

    public Piece? PieceAt(Square square) => _board[(int)square];

    public override string ToString()
    {
        var sb = new StringBuilder();

        for (var rank = 7; rank >= 0; rank--)
        {
            sb.Append(rank + 1).Append(' ');

            for (var file = 0; file < 8; file++)
            {
                var piece = _board[rank * 8 + file];
                sb.Append(' ').Append(piece?.ToChar() ?? '.');
            }

            sb.AppendLine();
        }

        sb.AppendLine();
        sb.AppendLine("   a b c d e f g h");
        sb.AppendLine();
        sb.AppendLine($"Side to move: {SideToMove}");
        sb.AppendLine($"Castling:     {CastlingRights}");
        sb.AppendLine($"En passant:   {EnPassantSquare?.ToString() ?? "-"}");
        sb.AppendLine($"Halfmove:     {HalfmoveClock}");
        sb.AppendLine($"Fullmove:     {FullmoveClock}");

        return sb.ToString();
    }

    private static bool HasValidRows(string placement)
    {
        var rows = placement.Split('/');
        if (rows.Length != 8) return false;

        foreach (var row in rows)
        {
            var squares = 0;

            foreach (var c in row)
            {
                if (char.IsAsciiDigit(c))
                    squares += c - '0';
                else
                    squares++;
            }

            if (squares != 8) return false;
        }

        return true;
    }

    private void PlacePieces(string placement)
    {
        var rank = 7;
        var file = 0;

        foreach (var c in placement)
        {
            if (c == '/')
            {
                rank--;
                file = 0;
            } 
            else if (char.IsAsciiDigit(c))
            {
                file += c - '0';
            }
            else
            {
                var square = (Square)(rank * 8 + file);
                Put(Piece.FromChar(c), square);
                file++;
            }
        }
    }

    private void SetSideToMove(char side)
    {
        SideToMove = side switch
        {
            'w' => Color.White,
            'b' => Color.Black,
            _ => throw new FormatException($"Unknown side to move '{side}'")
        };
    }

    private void SetCastlingRights(string rights)
    {
        if (rights == "-") return;

        foreach (var c in rights)
        {
            CastlingRights |= c switch
            {
                'K' => CastlingRights.WhiteKingside,
                'Q' => CastlingRights.WhiteQueenside,
                'k' => CastlingRights.BlackKingside,
                'q' => CastlingRights.BlackQueenside,
                _ => throw new FormatException($"Unknown castling right '{c}'")
            };
        }
    }

    private void SetEnPassantSquare(string square)
    {
        if (square == "-") return;

        if (square.Length != 2 || square[0] is < 'a' or > 'h' || square[1] is not ('3' or '6'))
            throw new FormatException($"Invalid en passant square '{square}'");

        var file = square[0] - 'a';
        var rank = square[1] - '1';

        EnPassantSquare = (Square)(rank * 8 + file);
    }

    private void Put(Piece piece, Square square)
    {
        var mask = 1UL << (int)square;
        
        _board[(int)square] = piece;
        _byType[(int)piece.Type] |= mask;
        _byColor[(int)piece.Color] |= mask;
    }
}
