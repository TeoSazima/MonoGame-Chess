using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Chess.Models.Pieces;

public class Knight : ChessPiece
{
    public Knight(Vector2 position, bool isWhite, Texture2D texture) : base(position, isWhite, texture)
    {
    }

    public override List<Vector2> GetPossibleMoves(ChessPiece[,] grid)
    {
        //throw new System.NotImplementedException();
        return new List<Vector2>();
    }
}