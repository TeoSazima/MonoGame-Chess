using System;using System.Collections.Generic;using System.ComponentModel.Design;
using System.Linq;
using System.Numerics;
using Chess.Models.Pieces;
using Microsoft.Xna.Framework;using Microsoft.Xna.Framework.Graphics;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace Chess.Models;

public static class Board
{

#nullable enable
    public static ChessPiece?[,] Grid = new ChessPiece[8, 8];

    public static ShadowPiece?[,] ShadowGrid = new ShadowPiece[8, 8];

    public static ChessPiece?[,] FutureGrid = new ChessPiece[8, 8];



    public static bool CurrentlyChoosingPawnPromotion { get; set; }

    public static Button[] whitePawnPromotionMenu = new Button[4];
    public static Button[] blackPawnPromotionMenu = new Button[4];
    
    
    public static bool IsWhiteTurn { get; set; }
    public static bool gameOver { get; set; } = false;
    public static bool staleMate { get; set; } = false;
    public static int movesWithoutTakingAnyPieceOrMakingCheck = 0;


    // POS OF [0,0] ON THE BOARD IN PIXELS
    public static readonly Vector2 TopLeft = new Vector2((1920 - 512) / 2, (1080 - 512) / 2);
    public static readonly Vector2 BottomLeft = new Vector2(TopLeft.X, TopLeft.Y + 8 * 64);


    public static ChessPiece? CurrentlySelectedPiece { get; set; } = null!;


    public static List<Vector2> PossibleMoves { get; set; } = new();
    public static Texture2D texture;
    
    
    // THESE FRAMES ARE USED FOR PAWN PROMOTION SELECTION
    public static Texture2D whiteFrame;
    public static Texture2D blackFrame;


    private static bool[,] _underAttackByWhite = new bool[8, 8];
    private static bool[,] _underAttackByBlack = new bool[8, 8];

    #region HELP METHODS

    public static void Clear(ChessPiece[,] Grid) // FOR FUTURE-GRID 
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Grid[x, y] = null;
            }
        }
    }

    public static void Clear(ShadowPiece[,] Grid) // FOR SHADOW-GRID
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Grid[x, y] = null;
            }
        }
    }

    #endregion

    public static Vector2 GetKingPos(ChessPiece[,] grid, bool isWhite)
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                if (grid[x, y] is King && grid[x, y].IsWhite == isWhite)
                    return new Vector2(x, y);
            }
        }

        return Vector2.Zero;
    }

    public static bool OwnKingUnderCheck(ChessPiece[,] grid, bool isWhite)
    {
        Vector2 kingPos = Board.GetKingPos(grid, isWhite);

        return GetAttackStatus(kingPos, isWhite);
    }


    public static bool GetAttackStatus(Vector2 kingPos, bool isWhite)
    {
        return isWhite
            ? _underAttackByBlack[(int)kingPos.X, (int)kingPos.Y]
            : _underAttackByWhite[(int)kingPos.X, (int)kingPos.Y];
    }

    public static void UpdateAttackStatus(ChessPiece[,] grid)
    {

        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                _underAttackByWhite[j, i] = false;
                _underAttackByBlack[j, i] = false;
            }
        }

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                if (grid[x, y] != null)
                {
                    List<Vector2> moves = grid[x, y].GetSquaresUnderAttack(grid);

                    switch (grid[x, y].IsWhite)
                    {
                        case true:
                            foreach (var move in moves)
                            {
                                _underAttackByWhite[(int)move.X, (int)move.Y] = true;
                            }

                            break;

                        case false:
                            foreach (var move in moves)
                            {
                                _underAttackByBlack[(int)move.X, (int)move.Y] = true;
                            }

                            break;

                    }
                }
            }
        }
    }




    #region DRAW METHODS




    public static void DrawAllPieces(SpriteBatch spriteBatch)
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Grid[x, y]?.DrawPiece(spriteBatch);
            }
        }
    }

    public static void DrawAllShadowPieces(SpriteBatch spriteBatch)
    {

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                ShadowGrid[x, y]?.Draw(spriteBatch);
            }
        }
    }

    public static void DrawAllShadowPiecesHitboxes(SpriteBatch spriteBatch)
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                ShadowGrid[x, y]?.DrawHitbox(spriteBatch);
            }
        }
    }

    public static void DrawBoard(SpriteBatch spriteBatch, GraphicsDeviceManager graphics)
    {
        spriteBatch.Draw(texture,
            new Vector2((graphics.PreferredBackBufferWidth - 512) / 2f,
                (graphics.PreferredBackBufferHeight - 512) / 2f), null, Color.White, 0f, Vector2.Zero, 2.0f,
            SpriteEffects.None, 0f);
    }


    public static void EraseHitboxes(SpriteBatch spriteBatch)
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                Grid[x, y]?.EraseHitbox(spriteBatch);
            }
        }
    }

    #endregion

    public static void DrawBoardPositionIndicators(SpriteBatch spriteBatch, SpriteFont font)
    {
        // NUMBERS - VERTICAL 
        int number = 0;
        for (int y = 8; y > 0; y--)
        {
            number++;
            spriteBatch.DrawString(font, $"{number}", new Vector2(TopLeft.X - 30, (TopLeft.Y + 16 + (64 * y)) - 64),
                Color.White);
        }

        // LETTERS - HORIZONTAL
        char[] letters = new[] { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H' };
        for (int y = 0; y < 8; y++)
        {
            number++;
            spriteBatch.DrawString(font, $"{letters[y]}",
                new Vector2(BottomLeft.X + 20 + (64 * y), (BottomLeft.Y + 20)), Color.White);
        }
    }

    public static void DrawGameOver(SpriteBatch spriteBatch, SpriteFont font, bool? isWhite)
    {

        Vector2 pos = new Vector2(TopLeft.X + 160, TopLeft.Y - 90);
        spriteBatch.DrawString(font, "GAME OVER", pos, Color.Crimson);

        switch (isWhite)
        {
            case true:
                spriteBatch.DrawString(font, "WHITE WON", pos, Color.White);
                break;
            case false:
                spriteBatch.DrawString(font, "BLACK WON", pos, Color.White);
                break;
            default:
                spriteBatch.DrawString(font, "DRAW", pos, Color.White);
                break;


        }
    }

    public static void DrawWhoIsOnTurn(SpriteBatch spriteBatch, SpriteFont font, bool isWhiteTurn)
    {
        switch (isWhiteTurn)
        {
            case true:
                spriteBatch.DrawString(font, "CURRENTLY PLAYING: WHITE", new Vector2(0), Color.White);
                break;
            case false:
                spriteBatch.DrawString(font, "CURRENTLY PLAYING: BLACK", new Vector2(0), Color.White);
                break;
        }
    }

    public static void DrawPawnPromotionChoseMenu(SpriteBatch spriteBatch, Vector2 mousePos, bool? isWhite)
    {
        Texture2D frameTexture;
        Vector2 pos = new Vector2(TopLeft.X + 80, TopLeft.Y - 100);
        
        const int pieceWidth = 64;
        const int pieceHeight = 64;

        const int spaceBetweenEachPiece = 18;
                
        switch (isWhite)
        {
            case true:
                frameTexture = whiteFrame;
                
                spriteBatch.Draw(frameTexture,pos,null, Color.White);
                for(int i = 0; i<4; i++)
                {
                    whitePawnPromotionMenu[i].Bounds = new Rectangle((int)pos.X + i * pieceWidth + spaceBetweenEachPiece + i * spaceBetweenEachPiece, (int)pos.Y + 8, pieceWidth, pieceHeight);
                    whitePawnPromotionMenu[i].Draw(spriteBatch);
                }
                break;
            case false:
                frameTexture = blackFrame;
                spriteBatch.Draw(frameTexture,pos,null, Color.White);
                
                for(int i = 0; i<4; i++)
                {
                    blackPawnPromotionMenu[i].Bounds = new Rectangle((int)pos.X + i * pieceWidth + spaceBetweenEachPiece + i * spaceBetweenEachPiece, (int)pos.Y + 8, pieceWidth, pieceHeight);
                    blackPawnPromotionMenu[i].Draw(spriteBatch);
                }
                break;
            default:
                return;
        }

        

        
    }


}