using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Chess.Models.Pieces;


public class Button
{

    public bool IsWhite { get; set; }
    public Texture2D Texture { get; set; }
    public Rectangle Bounds { get; set; }
    
    public Button(bool isWhite, Texture2D texture)
    {
        IsWhite = isWhite;
        Texture = texture;
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(Texture, Bounds, Color.White);
    }
}