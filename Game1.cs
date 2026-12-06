using System.Collections.Generic;
using System.Linq;
using System.Net.Mime;
using Chess.Models;
using Chess.Models.Pieces;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
 
namespace Chess;
 
public class Game1 : Game
{

    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    
    // INPUT CHECK
    private ButtonState _previousMouseState;
    
    private Texture2D _boardTexture;
    
    private Texture2D _whiteKingTexture;
    private Texture2D _whiteQueenTexture;
    private Texture2D _whiteRookTexture;
    private Texture2D _whiteBishopTexture;
    private Texture2D _whiteKnightTexture;
    private Texture2D _whitePawnTexture;
    
    private Texture2D _blackQueenTexture;
    private Texture2D _blackKingTexture;
    private Texture2D _blackRookTexture;
    private Texture2D _blackBishopTexture;
    private Texture2D _blackKnightTexture;
    private Texture2D _blackPawnTexture;
 
    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        _graphics.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
        _graphics.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
        //_graphics.IsFullScreen = true;
        _graphics.ApplyChanges();
    }
 
    protected override void Initialize()
    {

        // TODO: Add your initialization logic here

 
 
        base.Initialize();
    }
 
    protected override void LoadContent()
    {

        
        
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        _boardTexture = Content.Load<Texture2D>("Textures/Boards/Board_256x256");
        Board.texture = _boardTexture;
        Board.IsWhiteTurn = true;
 
        #region WHITE PIECES INITIALIZATION 

        // TEXTURES INIT
        _whiteKingTexture = Content.Load<Texture2D>("Textures/Figures/White/king");
        _whiteQueenTexture = Content.Load<Texture2D>("Textures/Figures/White/queen");
        _whiteRookTexture = Content.Load<Texture2D>("Textures/Figures/White/rook");
        _whiteBishopTexture = Content.Load<Texture2D>("Textures/Figures/White/bishop");
        _whiteKnightTexture = Content.Load<Texture2D>("Textures/Figures/White/knight");
        _whitePawnTexture = Content.Load<Texture2D>("Textures/Figures/White/pawn");

        King WKing = new King(new Vector2(4, 7), true, _whiteKingTexture);
        Board.Grid[4, 7] = WKing;
        Board.AllChessPieces.Add(WKing);

        Queen WQueen = new Queen(new Vector2(3, 7), true, _whiteQueenTexture);
        Board.Grid[3, 7] = WQueen;
        Board.AllChessPieces.Add(WQueen);

        // ROOKS

        Rook WRookLeft = new Rook(new Vector2(0, 7), true, _whiteRookTexture);
        Board.Grid[0, 7] = WRookLeft;
        Board.AllChessPieces.Add(WRookLeft);

        Rook WRookRight = new Rook(new Vector2(7, 7), true, _whiteRookTexture);
        Board.Grid[7, 7] = WRookRight;
        Board.AllChessPieces.Add(WRookRight);

        // KNIGHTS

        Knight WKnightLeft = new Knight(new Vector2(1, 7), true, _whiteKnightTexture);
        Board.Grid[1, 7] = WKnightLeft;
        Board.AllChessPieces.Add(WKnightLeft);

        Knight WKnightRight = new Knight(new Vector2(6, 7), true, _whiteKnightTexture);
        Board.Grid[6, 7] = WKnightRight;
        Board.AllChessPieces.Add(WKnightRight);

        // BISHOPS

        Bishop WBishopLeft = new Bishop(new Vector2(2, 7), true, _whiteBishopTexture);
        Board.Grid[2, 7] = WBishopLeft;
        Board.AllChessPieces.Add(WBishopLeft);

        Bishop WBishopRight = new Bishop(new Vector2(5, 7), true, _whiteBishopTexture);
        Board.Grid[5, 7] = WBishopRight;
        Board.AllChessPieces.Add(WBishopRight);

        // PAWNS
        for (int i = 0; i < 8; i++)
        {
            Pawn WPawn = new Pawn(new Vector2(i, 6), true, _whitePawnTexture);
            Board.Grid[i, 6] = WPawn;
            Board.AllChessPieces.Add(WPawn);
        }

        

        #endregion
 
        #region BLACK PIECES INIT
 
        // BLACK PIECES

        _blackKingTexture = Content.Load<Texture2D>("Textures/Figures/Black/king");
        _blackQueenTexture = Content.Load<Texture2D>("Textures/Figures/Black/queen");
        _blackRookTexture = Content.Load<Texture2D>("Textures/Figures/Black/rook");
        _blackBishopTexture = Content.Load<Texture2D>("Textures/Figures/Black/bishop");
        _blackKnightTexture = Content.Load<Texture2D>("Textures/Figures/Black/knight");
        _blackPawnTexture = Content.Load<Texture2D>("Textures/Figures/Black/pawn");
 
        King BKing = new King(new Vector2(4, 0), false, _blackKingTexture);
        Board.Grid[4, 0] = BKing;
        Board.AllChessPieces.Add(BKing);
 
        Queen BQueen = new Queen(new Vector2(3, 0), false, _blackQueenTexture);
        Board.Grid[3, 0] = BQueen;
        Board.AllChessPieces.Add(BQueen);
 
        // ROOKS

        Rook BRookLeft = new Rook(new Vector2(0, 0), false, _blackRookTexture);
        Board.Grid[0, 0] = BRookLeft;
        Board.AllChessPieces.Add(BRookLeft);
 
        Rook BRookRight = new Rook(new Vector2(7, 0), false, _blackRookTexture);
        Board.Grid[7, 0] = BRookRight;
        Board.AllChessPieces.Add(BRookRight);
 
        // KNIGHTS

        Knight BKnightLeft = new Knight(new Vector2(1, 0), false, _blackKnightTexture);
        Board.Grid[1, 0] = BKnightLeft;
        Board.AllChessPieces.Add(BKnightLeft);
 
        Knight BKnightRight = new Knight(new Vector2(6, 0), false, _blackKnightTexture);
        Board.Grid[6, 0] = BKnightRight;
        Board.AllChessPieces.Add(BKnightRight);
 
        // BISHOPS

        Bishop BBishopLeft = new Bishop(new Vector2(2, 0), false, _blackBishopTexture);
        Board.Grid[2, 0] = BBishopLeft;
        Board.AllChessPieces.Add(BBishopLeft);
 
        Bishop BBishopRight = new Bishop(new Vector2(5, 0), false, _blackBishopTexture);
        Board.Grid[5, 0] = BBishopRight;
        Board.AllChessPieces.Add(BBishopRight);
 
        // PAWNS
        
        for (int i = 0; i < 8; i++)
        {
            Pawn BPawn = new Pawn(new Vector2(i, 1), false, _blackPawnTexture);
            Board.Grid[i, 1] = BPawn;
            Board.AllChessPieces.Add(BPawn);
        }
 
        #endregion
        
        // TEST 
        Rook TESTROOK = new Rook(new Vector2(3, 3), false, _blackRookTexture); 
        Board.Grid[3, 3] = TESTROOK;
        Board.AllChessPieces.Add(TESTROOK);
 
 
 
        // TODO: use this.Content to load your game content here
    }
 
    protected override void Update(GameTime gameTime)
    {

        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        ButtonState currentMouse = Mouse.GetState().LeftButton;
        
        if (currentMouse == ButtonState.Pressed && _previousMouseState == ButtonState.Released )
        {

            Vector2 mousePosition = Mouse.GetState().Position.ToVector2();

            foreach(var sp in Board.AllShadowPieces)
            {

                if (sp.Bounds.Contains(mousePosition))
                {
                    Vector2 piece = Board.CurrentlySelectedPiece.Position;
                    
                    Board.AllChessPieces.RemoveAll(x => x.Position == sp.Position);
                    Board.CurrentlySelectedPiece.Move(sp.Position);
                    
                    Board.Grid[(int)sp.Position.X, (int)sp.Position.Y] = Board.CurrentlySelectedPiece;
                    Board.Grid[(int)piece.X, (int)piece.Y] = null;

                    
                    Board.AllShadowPieces.Clear();
                    Board.CurrentlySelectedPiece = null;
                    
                    Board.IsWhiteTurn = !Board.IsWhiteTurn;
                    return;

                }
            }

            foreach (var piece in Board.AllChessPieces)
            {
                if (piece.IsWhite == Board.IsWhiteTurn)
                {
                    if (piece.Bounds.Contains(mousePosition))
                    {
                        _spriteBatch.Begin();
                        Board.EraseHitboxes(_spriteBatch);
                        _spriteBatch.End();
                        Board.CurrentlySelectedPiece = piece;
                        Board.AllShadowPieces.Clear();

                        foreach (var move in Board.CurrentlySelectedPiece.GetPossibleMoves())
                        {

                            ChessPiece movingPiece = Board.CurrentlySelectedPiece;
                            Vector2 oldPos = Board.CurrentlySelectedPiece.Position;
                            ChessPiece? takenPiece = Board.Grid[(int)move.X, (int)move.Y];

                            Board.FutureGrid = (ChessPiece?[,])Board.Grid.Clone();
                            Board.FutureAllChessPieces = Board.AllChessPieces.ToList();

                            Board.FutureGrid[(int)oldPos.X, (int)oldPos.Y] = null;
                            
                            Board.FutureGrid[(int)move.X, (int)move.Y] = movingPiece;

                            Board.FutureAllChessPieces.RemoveAll(x => x.Position == oldPos);
                            Board.FutureAllChessPieces.RemoveAll(x => x.Position == move);
                            Board.FutureAllChessPieces.Add(movingPiece);
                            
                            
                            
                            bool ownKingUnderCheck = Board.IsWhiteTurn
                                ? Board.whiteKingUnderCheck(Board.FutureAllChessPieces)
                                : Board.blackKingUnderCheck(Board.FutureAllChessPieces);
                            
                            if (ownKingUnderCheck) continue;


                            Board.AllShadowPieces.Add(new ShadowPiece(Board.CurrentlySelectedPiece, move));
                        }
                    }
                }
            }


        }

        
        // UPDATING UNDER ATTACK STATUSES

        
        
        
        

        // TODO: Add your update logic here
        _previousMouseState = currentMouse;
        base.Update(gameTime);
    }
 
    protected override void Draw(GameTime gameTime)
    {

        // TODO: Add your drawing code here

        GraphicsDevice.Clear(Color.Black);
        _spriteBatch.Begin();
 
        // DRAW BOARD AND ALL PIECES
        Board.DrawBoard(_spriteBatch, _graphics);
        Board.DrawAllPieces(_spriteBatch);
        
        // DRAW SELECTED PIECE AND ITS POSSIBLE MOVES
        Board.CurrentlySelectedPiece?.DrawHitbox(_spriteBatch);
        Board.DrawAllShadowPieces(_spriteBatch);
 
        _spriteBatch.End();
 
        base.Draw(gameTime);

    }

}
 