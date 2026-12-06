using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Chess.Models.Pieces;

public class Rook : ChessPiece
{
    public Rook(Vector2 position, bool isWhite, Texture2D texture) : base(position, isWhite, texture)
    {
    }

    public override List<Vector2> GetPossibleMoves()
    {
        List<Vector2> moves = new();
        
        // HORIZONTAL MOVEMENT
            // LEFT
            for (int i = 1; i < 7; i++)
            {
                if (Position.X - i >= 0)
                {
                    if (Board.Grid[(int)Position.X - i, (int)Position.Y]?.IsWhite == IsWhite) break;

                    if (Board.Grid[(int)Position.X - i, (int)Position.Y]?.IsWhite != IsWhite && Board.Grid[(int)Position.X - i, (int)Position.Y] != null)
                    {
                        moves.Add(new Vector2(Position.X - i, Position.Y));
                        break;
                    }
                    moves.Add(new Vector2(Position.X - i, Position.Y));
                }
            }
           
            
            // RIGHT
                    for (int i = 1; i <= 7; i++)
                    {
                        if (Position.X + i <= 7)
                        {
                            if (Board.Grid[(int)Position.X + i, (int)Position.Y]?.IsWhite == IsWhite) break;
        
                            if (Board.Grid[(int)Position.X + i, (int)Position.Y]?.IsWhite != IsWhite && Board.Grid[(int)Position.X + i, (int)Position.Y] != null)
                            {
                                moves.Add(new Vector2(Position.X + i, Position.Y));
                                break;
                            }
                            moves.Add(new Vector2(Position.X + i, Position.Y));
                        }
                    }
        
        
        
        // VERTICAL MOVEMENT
        
            // UP
            for (int i = 1; i < 7; i++)
            {
                if (Position.Y - i >= 0)
                {
                    if (Board.Grid[(int)Position.X, (int)Position.Y - i]?.IsWhite == IsWhite) break;
        
                    if (Board.Grid[(int)Position.X, (int)Position.Y - i]?.IsWhite != IsWhite && Board.Grid[(int)Position.X, (int)Position.Y - i] != null)
                    {
                        moves.Add(new Vector2(Position.X, Position.Y - i));
                        break;
                    }
                    moves.Add(new Vector2(Position.X, Position.Y - i));
                }
            }
            
            // DOWN
            
            for (int i = 1; i < 7; i++)
            {
                if (Position.Y + i <= 7)
                {
                    if (Board.Grid[(int)Position.X, (int)Position.Y + i]?.IsWhite == IsWhite) break;
        
                    if (Board.Grid[(int)Position.X, (int)Position.Y + i]?.IsWhite != IsWhite && Board.Grid[(int)Position.X, (int)Position.Y + i] != null)
                    {
                        moves.Add(new Vector2(Position.X, Position.Y + i));
                        break;
                    }
                    moves.Add(new Vector2(Position.X, Position.Y + i));
                }
            }
        return moves;
    }
    
}