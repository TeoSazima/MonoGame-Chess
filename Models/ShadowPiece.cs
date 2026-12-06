using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Chess.Models;

public class ShadowPiece
{
    // POS OF [0,0] ON THE BOARD IN PIXELS
    public readonly Vector2 TOPLEFT = new Vector2((1920-512)/2 , (1080-512)/2 );
    
    public PieceType Type { get; set; }
    public Vector2 Position { get; set; }
    public bool IsWhite { get; set; }
    public Texture2D Texture { get; set; }
    public Rectangle Bounds { get; set; }

    public ShadowPiece(ChessPiece chessPiece, Vector2 position)
    {
        Type = chessPiece.Type;
        Position = position;
        IsWhite = chessPiece.IsWhite;
        Texture = chessPiece.Texture;
        Bounds = new Rectangle((int)TOPLEFT.X + (int)position.X * 64, (int)TOPLEFT.Y + (int)position.Y * 64, 64, 64);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Texture, new Vector2(TOPLEFT.X + 64 * Position.X, TOPLEFT.Y + 64 * Position.Y), null, Color.SpringGreen, 0f, Vector2.Zero, 1.0f, SpriteEffects.None, 0f);
    }
    
    public void DrawHitbox(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Texture, Bounds, Color.Red * 0.5f);
    }
}