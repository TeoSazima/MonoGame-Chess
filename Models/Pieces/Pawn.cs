using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Chess.Models.Pieces;

public class Pawn : ChessPiece
{
    private bool _isFirstMove = true;
    public Pawn(Vector2 position, bool isWhite, Texture2D texture) : base(position, isWhite, texture)
    {
        Value = 1;
    }

    public override List<Vector2> GetPossibleMoves(ChessPiece[,] grid)
    {
        var moves = new List<Vector2>();

        switch (IsWhite)
        {
            case true:
                // MOVEMENT FORWARD
                if (grid[(int)Position.X, (int)Position.Y - 1] == null)
                    moves.Add(new Vector2((int)Position.X, (int)Position.Y - 1));
                if(_isFirstMove)
                    if (grid[(int)Position.X, (int)Position.Y - 2] == null && grid[(int)Position.X, (int)Position.Y - 1] == null) 
                        moves.Add(new Vector2((int)Position.X, (int)Position.Y - 2));

                // MOVEMENT FOR TAKING ANOTHER PIECE
                if(Position.X is > 0 and <= 7) // CHECKS ONLY INSIDE THE BOARD
                    if(grid[(int)Position.X - 1, (int)Position.Y - 1] != null && IsWhite != grid[(int)Position.X - 1, (int)Position.Y - 1]?.IsWhite)
                        moves.Add(new Vector2((int)Position.X - 1, (int)Position.Y - 1));
                
                if(Position.X is >= 0 and < 7) // CHECKS ONLY INSIDE THE BOARD
                    if (grid[(int)Position.X + 1, (int)Position.Y - 1] != null && IsWhite != grid[(int)Position.X + 1, (int)Position.Y - 1]?.IsWhite) 
                        moves.Add(new Vector2((int)Position.X + 1, (int)Position.Y - 1));
                
                // EN PASSANT MOVE LEFT
                if(Position.X is > 0 and <= 7)
                    if(grid[(int)Position.X - 1, (int)Position.Y] is Pawn && grid[(int)Position.X - 1, (int)Position.Y].HasMovedTwoAhead && grid[(int)Position.X - 1, (int)Position.Y].IsWhite != IsWhite)
                        moves.Add(new Vector2(Position.X - 1, (int)Position.Y - 1));
                
                // EN PASSANT MOVE RIGHT
                if(Position.X is >= 0 and < 7)
                    if(grid[(int)Position.X + 1, (int)Position.Y] is Pawn && grid[(int)Position.X + 1, (int)Position.Y].HasMovedTwoAhead && grid[(int)Position.X + 1, (int)Position.Y].IsWhite != IsWhite)
                        moves.Add(new Vector2(Position.X + 1, (int)Position.Y - 1));
                
                
                break;
            
            case false:
                // MOVEMENT FORWARD
                if(grid[(int)Position.X, (int)Position.Y+1] == null) 
                    moves.Add(new Vector2((int)Position.X, (int)Position.Y + 1)); 
                if(_isFirstMove)
                    if(grid[(int)Position.X, (int)Position.Y+2] == null && grid[(int)Position.X, (int)Position.Y + 1] == null) 
                        moves.Add(new Vector2((int)Position.X, (int)Position.Y + 2)); 
                
                // MOVEMENT FOR TAKING ANOTHER PIECE
                if(Position.X is > 0 and <= 7) // CHECKS ONLY INSIDE THE BOARD
                    if(grid[(int)Position.X - 1, (int)Position.Y + 1] != null && IsWhite != grid[(int)Position.X - 1, (int)Position.Y + 1]?.IsWhite)
                        moves.Add(new Vector2((int)Position.X - 1, (int)Position.Y + 1));
                
                if(Position.X is >= 0 and < 7) // CHECKS ONLY INSIDE THE BOARD
                    if (grid[(int)Position.X + 1, (int)Position.Y + 1] != null && IsWhite != grid[(int)Position.X + 1, (int)Position.Y + 1]?.IsWhite)
                        moves.Add(new Vector2((int)Position.X + 1, (int)Position.Y + 1));
                
                // EN PASSANT MOVE LEFT
                if(Position.X is > 0 and <= 7)
                    if(grid[(int)Position.X - 1, (int)Position.Y] is Pawn && grid[(int)Position.X - 1, (int)Position.Y].HasMovedTwoAhead && grid[(int)Position.X - 1, (int)Position.Y].IsWhite != IsWhite)
                        moves.Add(new Vector2(Position.X - 1, (int)Position.Y + 1));
                
                // EN PASSANT MOVE RIGHT
                if(Position.X is >= 0 and < 7)
                    if(grid[(int)Position.X + 1, (int)Position.Y] is Pawn && grid[(int)Position.X + 1, (int)Position.Y].HasMovedTwoAhead && grid[(int)Position.X + 1, (int)Position.Y].IsWhite != IsWhite)
                        moves.Add(new Vector2(Position.X + 1, (int)Position.Y + 1));
                
                break;
        }
        return moves;
    }

    public override List<Vector2> GetSquaresUnderAttack(ChessPiece[,] grid)
    {
        List<Vector2> moves = new();
        
        switch (IsWhite)
        {
            case true:
                if(Position.X > 0)
                    moves.Add(new Vector2(Position.X - 1, Position.Y - 1));
                if(Position.X < 7)
                    moves.Add(new Vector2(Position.X + 1, Position.Y - 1));
                break;
            
            case false:
                if(Position.X > 0)
                    moves.Add(new Vector2(Position.X - 1, Position.Y + 1));
                if(Position.X < 7)
                    moves.Add(new Vector2(Position.X + 1, Position.Y + 1));
                break;
        }
        
        return moves;
    }
    
    public override void Move(Vector2 newPosition)
    {
        base.Move(newPosition);
        
        
        _isFirstMove = false;
    }
}