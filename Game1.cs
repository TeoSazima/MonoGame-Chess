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

    private SpriteFont font;
    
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

        font = Content.Load<SpriteFont>("Fonts/mainfont");
 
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

        Queen WQueen = new Queen(new Vector2(3, 7), true, _whiteQueenTexture);
        Board.Grid[3, 7] = WQueen;

        // ROOKS

        Rook WRookLeft = new Rook(new Vector2(0, 7), true, _whiteRookTexture);
        Board.Grid[0, 7] = WRookLeft;

        Rook WRookRight = new Rook(new Vector2(7, 7), true, _whiteRookTexture);
        Board.Grid[7, 7] = WRookRight;

        // KNIGHTS

        Knight WKnightLeft = new Knight(new Vector2(1, 7), true, _whiteKnightTexture);
        Board.Grid[1, 7] = WKnightLeft;

        Knight WKnightRight = new Knight(new Vector2(6, 7), true, _whiteKnightTexture);
        Board.Grid[6, 7] = WKnightRight;

        // BISHOPS

        Bishop WBishopLeft = new Bishop(new Vector2(2, 7), true, _whiteBishopTexture);
        Board.Grid[2, 7] = WBishopLeft;

        Bishop WBishopRight = new Bishop(new Vector2(5, 7), true, _whiteBishopTexture);
        Board.Grid[5, 7] = WBishopRight;

        // PAWNS
        for (int i = 0; i < 8; i++)
        {
            Pawn WPawn = new Pawn(new Vector2(i, 6), true, _whitePawnTexture);
            Board.Grid[i, 6] = WPawn;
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
 
        Queen BQueen = new Queen(new Vector2(3, 0), false, _blackQueenTexture);
        Board.Grid[3, 0] = BQueen;
 
        // ROOKS

        Rook BRookLeft = new Rook(new Vector2(0, 0), false, _blackRookTexture);
        Board.Grid[0, 0] = BRookLeft;
 
        Rook BRookRight = new Rook(new Vector2(7, 0), false, _blackRookTexture);
        Board.Grid[7, 0] = BRookRight;
 
        // KNIGHTS

        Knight BKnightLeft = new Knight(new Vector2(1, 0), false, _blackKnightTexture);
        Board.Grid[1, 0] = BKnightLeft;
 
        Knight BKnightRight = new Knight(new Vector2(6, 0), false, _blackKnightTexture);
        Board.Grid[6, 0] = BKnightRight;
 
        // BISHOPS

        Bishop BBishopLeft = new Bishop(new Vector2(2, 0), false, _blackBishopTexture);
        Board.Grid[2, 0] = BBishopLeft;
 
        Bishop BBishopRight = new Bishop(new Vector2(5, 0), false, _blackBishopTexture);
        Board.Grid[5, 0] = BBishopRight;
 
        // PAWNS
        
        for (int i = 0; i < 8; i++)
        {
            Pawn BPawn = new Pawn(new Vector2(i, 1), false, _blackPawnTexture);
            Board.Grid[i, 1] = BPawn;
        }
 
        #endregion
        
        // TODO: use this.Content to load your game content here
    }
 
    protected override void Update(GameTime gameTime)
    {
        // ESC FOR EXITING THE GAME
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        ButtonState currentMouse = Mouse.GetState().LeftButton;
        
        if (currentMouse == ButtonState.Pressed && _previousMouseState == ButtonState.Released )
        {

            Vector2 mousePosition = Mouse.GetState().Position.ToVector2();


            for (int x = 0; x < 8; x++)
            {

                for (int y = 0; y < 8; y++)
                {
                    // CLICKING ON ONE OF THE POSSIBLE SHADOW PIECES
                    if (Board.ShadowGrid[x, y]?.Bounds.Contains(mousePosition) == true)
                    {
                        ChessPiece movingPiece = Board.CurrentlySelectedPiece;
                        Vector2 oldPos = Board.CurrentlySelectedPiece.Position;
                        movingPiece.HasMoved = true;

                        // CHECKS IF KING WANTS TO CASTLE 
                        // IF SO, ROCK HAVE TO MOVE TOO
                        if (movingPiece is King)
                        {
                            if ((int)oldPos.X + 2 == x)
                            {
                                // CHANGING POSITION OF RIGHT ROOK
                                Board.Grid[7,y]?.Move(new Vector2(5,y));
                                Board.Grid[5, y] = Board.Grid[7, y];
                                Board.Grid[7, y] = null;
                            }

                            if ((int)oldPos.X - 2 == x)
                            {
                                // CHANGING POSITION OF LEFT ROOK
                                Board.Grid[0,y]?.Move(new Vector2(3,y));
                                Board.Grid[3, y] = Board.Grid[0, y];
                                Board.Grid[0, y] = null;
                            }
                        }
                        
                        
                        // CHECK IS PAWN HAS MOVED FOR 2 AHEAD
                        if (movingPiece is Pawn)
                        {
                            if ((int)oldPos.Y - 2 == y || (int)oldPos.Y + 2 == y)
                            {
                                movingPiece.HasMovedTwoAhead = true;
                            }
                        }

                        if (movingPiece is Pawn)
                        {
                            switch (Board.Grid[(int)oldPos.X,(int)oldPos.Y]?.IsWhite)
                            {
                                case true:
                                    // EN PASSANT LEFT
                                    if((int)oldPos.X - 1 == x && (int)oldPos.Y - 1 == y)
                                        if(Board.Grid[(int)oldPos.X - 1,(int)oldPos.Y] is Pawn)
                                            if (Board.Grid[(int)oldPos.X - 1, (int)oldPos.Y]?.HasMovedTwoAhead == true)
                                                Board.Grid[(int)oldPos.X - 1, (int)oldPos.Y] = null;
                                    
                                    // EN PASSANT RIGHT
                                    if((int)oldPos.X + 1 == x && (int)oldPos.Y - 1 == y)
                                        if(Board.Grid[(int)oldPos.X + 1,(int)oldPos.Y] is Pawn)
                                            if (Board.Grid[(int)oldPos.X + 1, (int)oldPos.Y]?.HasMovedTwoAhead == true)
                                                Board.Grid[(int)oldPos.X + 1, (int)oldPos.Y] = null;
                                    break;
                                
                                case false:
                                    // EN PASSANT LEFT
                                    if((int)oldPos.X + 1 == x && (int)oldPos.Y + 1 == y)
                                        if(Board.Grid[(int)oldPos.X + 1,(int)oldPos.Y] is Pawn)
                                            if (Board.Grid[(int)oldPos.X + 1, (int)oldPos.Y]?.HasMovedTwoAhead == true)
                                                Board.Grid[(int)oldPos.X + 1, (int)oldPos.Y] = null;
                                    
                                    // EN PASSANT RIGHT
                                    if((int)oldPos.X - 1 == x && (int)oldPos.Y + 1 == y)
                                        if(Board.Grid[(int)oldPos.X - 1,(int)oldPos.Y] is Pawn)
                                            if (Board.Grid[(int)oldPos.X - 1, (int)oldPos.Y]?.HasMovedTwoAhead == true)
                                                Board.Grid[(int)oldPos.X - 1, (int)oldPos.Y] = null;
                                    break;
                                
                                    
                            }

                            
                                    

                        }


                        // DELETING IN CASE THERE WAS ANY PIECE, FOR TAKING 
                        Board.Grid[x, y] = null;
                        
                        // MOVING SELECTED PIECE
                        Board.CurrentlySelectedPiece.Move(new Vector2(x,y)); 
                        Board.Grid[x,y] = movingPiece;
                        
                        // REMOVING THE PIECE FROM ITS OLD POSITION
                        Board.Grid[(int)oldPos.X, (int)oldPos.Y] = null; 
                            
                        // CLEARING ALL SHADOW PIECE SUGGESTS
                        Board.Clear(Board.ShadowGrid);
                        Board.CurrentlySelectedPiece = null;
                    
                        // CHANGING PLAYER ON TURN 
                        Board.IsWhiteTurn = !Board.IsWhiteTurn;
                        return;

                    }
                }
            }

            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    if (Board.Grid[x, y]?.IsWhite == Board.IsWhiteTurn)
                    {
                        // CLICKING ON PIECE, WILL SHOW ALL POSSIBLE SHADOW PIECES
                        // IN CASE, ITS PINNED OR THE KING IS UNDER CHECK IT WONT SHOW ANYTHING
                        if (Board.Grid[x, y]?.Bounds.Contains(mousePosition) == true)
                        {
                            _spriteBatch.Begin();
                            Board.EraseHitboxes(_spriteBatch);
                            _spriteBatch.End();
                            Board.CurrentlySelectedPiece = Board.Grid[x,y];

                            Board.Clear(Board.ShadowGrid);

                            foreach (var move in Board.CurrentlySelectedPiece.GetPossibleMoves(Board.Grid))
                            {

                                ChessPiece movingPiece = Board.CurrentlySelectedPiece;
                                Vector2 oldPos = movingPiece.Position;

                                // MAKING COPY OF THE GRID TO CHECK IF KING IS UNDER CHECK AFTER MOVE
                                Board.FutureGrid = (ChessPiece?[,])Board.Grid.Clone();

                                // REMOVING THE PIECE FROM ITS OLD POSITION AND PLACING IT IN THE NEW ONE
                                Board.FutureGrid[(int)oldPos.X, (int)oldPos.Y] = null;
                                Board.FutureGrid[(int)move.X, (int)move.Y] = movingPiece;


                                // UPDATING ATTACK STATUS OF THE FUTURE GRID
                                Board.UpdateAttackStatus(Board.FutureGrid);

                                // IF THE KING IS UNDER CHECK AFTER THIS MOVE, WE DONT ADD THIS MOVE TO THE POSSIBLE MOVES
                                if (Board.OwnKingUnderCheck(Board.FutureGrid, movingPiece.IsWhite)) continue;


                                var sp = new ShadowPiece(movingPiece, move);
                                Board.ShadowGrid[(int)move.X, (int)move.Y] = sp;
                            }
                        }
                    }
                }
            }
        }

        
        // UPDATING UNDER ATTACK STATUSES
        Board.UpdateAttackStatus(Board.Grid);
        
        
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
 
        
        Board.DrawBoardPositionIndicators(_spriteBatch, font);
        _spriteBatch.End();
 
        base.Draw(gameTime);

    }

}