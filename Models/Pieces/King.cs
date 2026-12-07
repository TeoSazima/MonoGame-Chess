using Microsoft.Xna.Framework;using System.Collections.Generic;using Microsoft.Xna.Framework.Graphics;

namespace Chess.Models.Pieces;

public class King : ChessPiece{

    public King( Vector2 position,bool isWhite, Texture2D texture) : base( position, isWhite, texture)
    {
        Type = PieceType.King;
        Position = position;
        IsWhite = isWhite;
        Texture = texture;
    }




    public override List<Vector2> GetPossibleMoves(ChessPiece[,] grid)
    {
        var moves = new List<Vector2>();
        
        for (int i = (int)Position.X - 1; i <= (int)Position.X + 1; i++)
        {

            if (i < 0 || i > 7) continue;

            for (int j = (int)Position.Y - 1; j <= (int)Position.Y + 1; j++)
            {
                if  (j < 0 || j > 7) continue;

                // CHECKS FOR CURRENT POSITION DUPLICATE
                if(j == (int)Position.Y && i == (int)Position.X) continue;
                
                // CHECKS FOR PIECE OF SAME COLOR
                if(grid[i, j] != null && grid[i, j].IsWhite == IsWhite) continue;
                

                // CHECKS FOR POSITON UNDER CHECK
                if (Board.GetAttackStatus(new Vector2(i,j), IsWhite)) continue;
                
                // ADDING POSSIBLE MOVE TO A LIST
                moves.Add(new Vector2(i, j));
                

            }

        }
        
        return moves;

    }



}