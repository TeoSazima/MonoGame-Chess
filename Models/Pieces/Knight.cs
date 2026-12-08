using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Chess.Models.Pieces;

public class Knight : ChessPiece
{

    public Knight(Vector2 position, bool isWhite, Texture2D texture) : base(position, isWhite, texture)
    {
        Value = 3;

    }

    
    
    public override List<Vector2> GetPossibleMoves(ChessPiece[,] grid)
    {
        var moves  = new List<Vector2>();

        // VERTICAL
        for (int i = -1; i < 2; i++)
        {
            if (i == 0) continue;
            
            // VERTICAL MOVEMENT - TOP
            if((Position.X + i <= 7 && Position.X + i >= 0) && Position.Y - 2 >= 0)
                if(grid[(int)Position.X + i, (int)Position.Y - 2] == null || grid[(int)Position.X + i, (int)Position.Y - 2].IsWhite != IsWhite)
                    moves.Add(new Vector2(Position.X + i, Position.Y - 2));
            // VERTICAL MOVEMENT - DOWN
            if((Position.X + i <= 7 && Position.X + i >= 0) && Position.Y + 2 <= 7)
                if(grid[(int)Position.X + i, (int)Position.Y + 2] == null || grid[(int)Position.X + i, (int)Position.Y + 2].IsWhite != IsWhite)
                    moves.Add(new Vector2(Position.X + i, Position.Y + 2));
            
            // HORIZONTAL MOVEMENT - LEFT
            if(Position.X - 2 >= 0 && (Position.Y + i <= 7 && Position.Y + i >= 0))
                if(grid[(int)Position.X - 2, (int)Position.Y + i] == null || grid[(int)Position.X - 2, (int)Position.Y + i].IsWhite != IsWhite)
                    moves.Add(new Vector2(Position.X - 2, Position.Y + i));
            // VERTICAL MOVEMENT - RIGHT
            if(Position.X + 2 <= 7 && (Position.Y + i <= 7 && Position.Y + i >= 0))
                if(grid[(int)Position.X + 2, (int)Position.Y + i] == null || grid[(int)Position.X + 2, (int)Position.Y + i].IsWhite != IsWhite)
                    moves.Add(new Vector2(Position.X + 2, Position.Y + i));
        }
        
        

        return moves;
    }
}