using System.Collections.Generic;using Microsoft.Xna.Framework;using Microsoft.Xna.Framework.Graphics;

namespace Chess.Models;

public enum PieceType
{
    King,
    Queen,
    Rook,
    Knight,
    Bishop,
    Pawn
}
#nullable enable
public abstract class ChessPiece
{
    public PieceType Type { get; set; }
    public Vector2 Position { get; set; }
    public bool IsWhite { get; set; }
    public Texture2D Texture { get; set; }
    public Rectangle Bounds { get; set; }
    public int Value { get; set; }
    public bool HasMoved {get; set; } // FOR KING, CHECKING IF CASTLE IS POSSIBLE
    public bool HasMovedTwoAhead { get; set; } // FOR EN PASSANT PAWN TAKING

    private  readonly Vector2 TOPLEFT = new Vector2((1920 - 512) / 2, (1080 - 512) / 2);



    protected ChessPiece( Vector2 position, bool isWhite, Texture2D texture)
    {
        Position = position;
        IsWhite = isWhite;
        Texture = texture;
        Bounds = new Rectangle((int)TOPLEFT.X + (int)Position.X * 64, (int)TOPLEFT.Y + (int)Position.Y * 64, 64, 64);
    }

    public virtual void Move(Vector2 newPosition)
    {
        Position = newPosition;
        Bounds = new Rectangle((int)TOPLEFT.X + (int)Position.X * 64, (int)TOPLEFT.Y + (int)Position.Y * 64, 64, 64);
    }

    public virtual List<Vector2> GetSquaresUnderAttack(ChessPiece[,] grid)
    {
        return GetPossibleMoves(grid);
    }

    public abstract List<Vector2> GetPossibleMoves(ChessPiece[,] grid);

    public void DrawHitbox(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Texture, Bounds, Color.Red * 0.5f);
    }


    public void EraseHitbox(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Texture, Bounds, Color.White);
    }
    
    public void DrawPiece(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Texture, new Vector2(TOPLEFT.X + 64 * Position.X, TOPLEFT.Y + 64 * Position.Y), null, Color.White, 0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0f);
    }
}