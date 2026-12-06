using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Chess.Models.Pieces;

public class Queen : ChessPiece
{
    public Queen(Vector2 position, bool isWhite, Texture2D texture) : base(position, isWhite, texture)
    {
        
    }
    

    public override List<Vector2> GetPossibleMoves()
    {
    List<Vector2> moves = new();
        #region Horizontal movement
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
            #endregion

            #region Diagonal Movement

            // DIAGONAL  UP-LEFT
            for (int i = 1; i < 7; i++)
            {
                if (Position.X - i >= 0 && Position.Y - i >= 0)
                {
                    if (Board.Grid[(int)Position.X - i, (int)Position.Y - i]?.IsWhite == IsWhite) break;
                    
                    if (Board.Grid[(int)Position.X - i, (int)Position.Y - i]?.IsWhite != IsWhite && Board.Grid[(int)Position.X - i, (int)Position.Y - i] != null)
                    {
                        moves.Add(new Vector2(Position.X - i, Position.Y - i));
                        break;
                    }
                    moves.Add(new Vector2(Position.X - i, Position.Y - i));
                }
            }   
        
            // DIAGONAL UP-RIGHT
            for (int i = 1; i < 7; i++)
            {
                if (Position.X + i <= 7 && Position.Y - i >= 0)
                {
                    if (Board.Grid[(int)Position.X + i, (int)Position.Y - i]?.IsWhite == IsWhite) break;
                
                    if (Board.Grid[(int)Position.X + i, (int)Position.Y - i]?.IsWhite != IsWhite && Board.Grid[(int)Position.X + i, (int)Position.Y - i] != null)
                    {
                        moves.Add(new Vector2(Position.X + i, Position.Y - i));
                        break;
                    }
                    moves.Add(new Vector2(Position.X + i, Position.Y - i));
                }
            }
        
            // DIAGONAL DOWN-LEFT
            for (int i = 1; i < 7; i++)
            {
                if (Position.X - i >= 0 && Position.Y + i <= 7)
                {
                    if (Board.Grid[(int)Position.X - i, (int)Position.Y + i]?.IsWhite == IsWhite) break;
                
                    if (Board.Grid[(int)Position.X - i, (int)Position.Y + i]?.IsWhite != IsWhite && Board.Grid[(int)Position.X + i, (int)Position.Y + i] != null)
                    {
                        moves.Add(new Vector2(Position.X - i, Position.Y + i));
                        break;
                    }
                
                    moves.Add(new Vector2(Position.X - i, Position.Y + i));
                }

            }
        
        
            // DIAGONAL DOWN-RIGHT
            for (int i = 1; i < 7; i++) 
            {
                if (Position.X + i <= 7 && Position.Y + i <= 7)
                {
                    if (Board.Grid[(int)Position.X + i, (int)Position.Y + i]?.IsWhite == IsWhite) break;
                
                    if (Board.Grid[(int)Position.X + i, (int)Position.Y + i]?.IsWhite != IsWhite && Board.Grid[(int)Position.X + i, (int)Position.Y + i] != null)
                    {
                        moves.Add(new Vector2(Position.X + i, Position.Y + i));
                        break;
                    }
                
                    moves.Add(new Vector2(Position.X + i, Position.Y + i));
                }

            }

            #endregion
            
            return moves;
    }
}