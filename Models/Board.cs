using System;using System.Collections.Generic;using System.ComponentModel.Design;
using System.Linq;
using System.Numerics;
using Chess.Models.Pieces;
using Microsoft.Xna.Framework;using Microsoft.Xna.Framework.Graphics;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace Chess.Models;

public static class Board{

#nullable enable 
    public static ChessPiece?[,] Grid = new ChessPiece[8, 8];

    public static List<ChessPiece> AllChessPieces = new();
    public static List<ShadowPiece> AllShadowPieces = new();

    public static ChessPiece?[,] FutureGrid = new ChessPiece[8, 8];
    public static List<ChessPiece> FutureAllChessPieces = new();


    
    public static bool IsWhiteTurn { get; set; }


    // POS OF [0,0] ON THE BOARD IN PIXELS
    public static readonly Vector2 TOPLEFT = new Vector2((1920-512)/2 , (1080-512)/2 );
    
    public static ChessPiece CurrentlySelectedPiece { get; set; } = null!;


    public static List<Vector2> PossibleMoves { get; set; } = new();
    public static Texture2D texture;


    private static bool[,] underAttackByWhite = new bool[8, 8];
    private static bool[,] underAttackByBlack = new bool[8, 8];


    public static bool whiteKingUnderCheck(List<ChessPiece> ChessPieces)
    {

        ChessPiece? whiteKing = ChessPieces.FirstOrDefault(p => p is King && p.IsWhite);
        if (whiteKing == null) return false;

        if (underAttackByWhite[(int)whiteKing.Position.X, (int)whiteKing.Position.Y])
            return true;

        return false;
    }

    public static bool blackKingUnderCheck(List<ChessPiece> ChessPieces)
    {


        ChessPiece? blackKing = ChessPieces.FirstOrDefault(p => p is King && p.IsWhite);
        if (blackKing == null) return false;

            if (underAttackByWhite[(int)blackKing.Position.X, (int)blackKing.Position.Y])
                return true;

            return false;
            
    }

    public static bool GetAttackStatus(Vector2 pos, bool isWhite)
    {
        return isWhite ? underAttackByBlack[(int)pos.X, (int)pos.Y] : underAttackByWhite[(int)pos.X, (int)pos.Y];
    }

    public static void UpdateAttackStatus()
    {

        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                underAttackByWhite[j, i] = false;
                underAttackByBlack[j, i] = false;   
            }
        }
        
        
        foreach (var p in AllChessPieces)
        {
            List<Vector2> moves = p.GetSquaresUnderAttack();

            switch (p.IsWhite)
            {
                case true:
                    foreach (var move in moves)
                    {
                        underAttackByWhite[(int)move.X,(int)move.Y] = true;
                    }
                    break;
                
                case false:
                    foreach (var move in moves)
                    {
                        underAttackByBlack[(int)move.X,(int)move.Y] = true;
                    }
                    break;
                
            }
        }
    } 





    public static void DrawAllPieces(SpriteBatch spriteBatch)
    {
        foreach (var p in AllChessPieces)
        {
            p.DrawPiece(spriteBatch);
        }
    }

    public static void DrawAllShadowPieces(SpriteBatch spriteBatch)
    {
        foreach (var sp in AllShadowPieces)
        {
            sp.Draw(spriteBatch);
        }
    }
    
    public static void DrawAllShadowPiecesHitboxes(SpriteBatch spriteBatch)
    {
        foreach (var sp in AllShadowPieces)
        { 
            sp.DrawHitbox(spriteBatch);
        }
    }
    
    public static void DrawBoard(SpriteBatch spriteBatch, GraphicsDeviceManager graphics)
    {
        spriteBatch.Draw(texture, new Vector2((graphics.PreferredBackBufferWidth - 512) / 2f, (graphics.PreferredBackBufferHeight - 512) / 2f), null, Color.White, 0f, Vector2.Zero, 2.0f, SpriteEffects.None, 0f);
    }


    public static void EraseHitboxes(SpriteBatch spriteBatch)
    {
        foreach (var p in AllChessPieces)
        {
            p.EraseHitbox(spriteBatch);
        }

    }


}