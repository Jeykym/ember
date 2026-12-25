using System.Numerics;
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

        if (!position.HasOneKing(Color.White) || !position.HasOneKing(Color.Black))
            throw new FormatException($"Each side needs exactly one king: '{fen}'");

        position.SetSideToMove(char.Parse(parts[1]));
        position.SetCastlingRights(parts[2]);
        position.SetEnPassantSquare(parts[3]);
        
        position.HalfmoveClock =  int.Parse(parts[4]);
        position.FullmoveClock = int.Parse(parts[5]);
        
        return position;
    }

    public Piece? PieceAt(Square square) => _board[(int)square];

    public Bitboard Occupied() => _byColor[(int)Color.White] | _byColor[(int)Color.Black];

    public Bitboard Pieces(PieceType type) => _byType[(int)type];
    
    public Bitboard Pieces(Color color) => _byColor[(int)color];
    
    public Bitboard Pieces(PieceType type, Color color) => _byType[(int)type] & _byColor[(int)color];

    public bool IsAttacked(Square square, Color by)
    {
        var occupied = Occupied();

        var king = Attacks.King(square) & Pieces(PieceType.King, by);
        var knights = Attacks.Knight(square) & Pieces(PieceType.Knight, by);
        var bishops = Attacks.Bishop(square, occupied) & Pieces(PieceType.Bishop, by);
        var rooks = Attacks.Rook(square, occupied) & Pieces(PieceType.Rook, by);
        var queens = Attacks.Queen(square, occupied) & Pieces(PieceType.Queen, by);

        // Looking back from the target, so pawns use the opposite color's direction.
        var pawns = Attacks.Pawn(square, by.Opposite()) & Pieces(PieceType.Pawn, by);

        return (king | knights | bishops | rooks | queens | pawns) != 0;
    }

    public bool IsInCheck(Color color)
    {
        var king = Pieces(PieceType.King, color);
        var square = king.FirstSquare();

        return IsAttacked(square, color.Opposite());
    }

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

    private bool HasOneKing(Color color) => BitOperations.PopCount(Pieces(PieceType.King, color)) == 1;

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
        var mask = square.ToBitboard();
        
        _board[(int)square] = piece;
        _byType[(int)piece.Type] |= mask;
        _byColor[(int)piece.Color] |= mask;
    }
}
