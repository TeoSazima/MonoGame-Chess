using Microsoft.Xna.Framework;using System.Collections.Generic;using Microsoft.Xna.Framework.Graphics;

namespace Chess.Models.Pieces;

public class King : ChessPiece
{


    public King( Vector2 position,bool isWhite, Texture2D texture) : base( position, isWhite, texture)
    {
        Type = PieceType.King;
        Position = position;
        IsWhite = isWhite;
        Texture = texture;

        HasMoved = false;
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
        
        // CASTLE 
        if (!HasMoved)
        {
            bool leftPathIsClear = grid[(int)Position.X - 1, (int)Position.Y] == null && grid[(int)Position.X - 2,(int)Position.Y] == null;
            bool leftPathUnderAttack = Board.GetAttackStatus(new Vector2(Position.X - 1,Position.Y), IsWhite) || Board.GetAttackStatus(new Vector2(Position.X - 2,Position.Y), IsWhite);
            bool leftRookOnStartPos = grid[0, (int)Position.Y]?.HasMoved == false;
            
            bool rightPathIsClear = grid[(int)Position.X + 1, (int)Position.Y] == null && grid[(int)Position.X + 2, (int)Position.Y] == null;
            bool rightPathUnderAttack = Board.GetAttackStatus(new Vector2(Position.X + 1,Position.Y), IsWhite) || Board.GetAttackStatus(new Vector2(Position.X + 2,Position.Y), IsWhite);
            bool rightRookOnStartPos = grid[7, (int)Position.Y]?.HasMoved == false;
            // LEFT 
            if (leftPathIsClear && !leftPathUnderAttack && leftRookOnStartPos)
            {
                moves.Add(new Vector2(Position.X - 2, Position.Y));
            }
            if (rightPathIsClear && !rightPathUnderAttack && rightRookOnStartPos)
            {
                moves.Add(new Vector2(Position.X + 2, Position.Y));
            }
        }
        
        return moves;

    }



}