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
    
    // HELPING VARIABLE IN PROMOTING
    private Vector2 posOfFuturePawnPromotion;
    
    private Texture2D boardTexture;
    
    private Texture2D whiteKingTexture;
    private Texture2D whiteQueenTexture;
    private Texture2D whiteRookTexture;
    private Texture2D whiteBishopTexture;
    private Texture2D whiteKnightTexture;
    private Texture2D whitePawnTexture;
    
    private Texture2D blackQueenTexture;
    private Texture2D blackKingTexture;
    private Texture2D blackRookTexture;
    private Texture2D blackBishopTexture;
    private Texture2D blackKnightTexture;
    private Texture2D blackPawnTexture;
 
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
        boardTexture = Content.Load<Texture2D>("Textures/Boards/Board_256x256");
        Board.texture = boardTexture;
        Board.IsWhiteTurn = true;

        Board.whiteFrame = Content.Load<Texture2D>("Textures/Frames/white/frame");
        Board.blackFrame = Content.Load<Texture2D>("Textures/Frames/black/frame");

        font = Content.Load<SpriteFont>("Fonts/mainfont");
 
        #region WHITE PIECES INIT

        // TEXTURES INIT
        whiteKingTexture = Content.Load<Texture2D>("Textures/Figures/White/king");
        whiteQueenTexture = Content.Load<Texture2D>("Textures/Figures/White/queen");
        whiteRookTexture = Content.Load<Texture2D>("Textures/Figures/White/rook");
        whiteBishopTexture = Content.Load<Texture2D>("Textures/Figures/White/bishop");
        whiteKnightTexture = Content.Load<Texture2D>("Textures/Figures/White/knight");
        whitePawnTexture = Content.Load<Texture2D>("Textures/Figures/White/pawn");

        King wKing = new King(new Vector2(4, 7), true, whiteKingTexture);
        Board.Grid[4, 7] = wKing;

        Queen wQueen = new Queen(new Vector2(3, 7), true, whiteQueenTexture);
        Board.Grid[3, 7] = wQueen;

        // ROOKS

        Rook wRookLeft = new Rook(new Vector2(0, 7), true, whiteRookTexture);
        Board.Grid[0, 7] = wRookLeft;

        Rook wRookRight = new Rook(new Vector2(7, 7), true, whiteRookTexture);
        Board.Grid[7, 7] = wRookRight;

        // KNIGHTS

        Knight wKnightLeft = new Knight(new Vector2(1, 7), true, whiteKnightTexture);
        Board.Grid[1, 7] = wKnightLeft;

        Knight wKnightRight = new Knight(new Vector2(6, 7), true, whiteKnightTexture);
        Board.Grid[6, 7] = wKnightRight;

        // BISHOPS

        Bishop wBishopLeft = new Bishop(new Vector2(2, 7), true, whiteBishopTexture);
        Board.Grid[2, 7] = wBishopLeft;

        Bishop wBishopRight = new Bishop(new Vector2(5, 7), true, whiteBishopTexture);
        Board.Grid[5, 7] = wBishopRight;

        // PAWNS
        for (int i = 0; i < 8; i++)
        {
            Pawn wPawn = new Pawn(new Vector2(i, 6), true, whitePawnTexture);
            Board.Grid[i, 6] = wPawn;
        }

        

        #endregion
        #region BLACK PIECES INIT
 
        // BLACK PIECES

        blackKingTexture = Content.Load<Texture2D>("Textures/Figures/Black/king");
        blackQueenTexture = Content.Load<Texture2D>("Textures/Figures/Black/queen");
        blackRookTexture = Content.Load<Texture2D>("Textures/Figures/Black/rook");
        blackBishopTexture = Content.Load<Texture2D>("Textures/Figures/Black/bishop");
        blackKnightTexture = Content.Load<Texture2D>("Textures/Figures/Black/knight");
        blackPawnTexture = Content.Load<Texture2D>("Textures/Figures/Black/pawn");
 
        King bKing = new King(new Vector2(4, 0), false, blackKingTexture);
        Board.Grid[4, 0] = bKing;
 
        Queen bQueen = new Queen(new Vector2(3, 0), false, blackQueenTexture);
        Board.Grid[3, 0] = bQueen;
 
        // ROOKS

        Rook bRookLeft = new Rook(new Vector2(0, 0), false, blackRookTexture);
        Board.Grid[0, 0] = bRookLeft;
 
        Rook bRookRight = new Rook(new Vector2(7, 0), false, blackRookTexture);
        Board.Grid[7, 0] = bRookRight;
 
        // KNIGHTS

        Knight bKnightLeft = new Knight(new Vector2(1, 0), false, blackKnightTexture);
        Board.Grid[1, 0] = bKnightLeft;
 
        Knight bKnightRight = new Knight(new Vector2(6, 0), false, blackKnightTexture);
        Board.Grid[6, 0] = bKnightRight;
 
        // BISHOPS

        Bishop bBishopLeft = new Bishop(new Vector2(2, 0), false, blackBishopTexture);
        Board.Grid[2, 0] = bBishopLeft;
 
        Bishop bBishopRight = new Bishop(new Vector2(5, 0), false, blackBishopTexture);
        Board.Grid[5, 0] = bBishopRight;
 
        // PAWNS
        
        for (int i = 0; i < 8; i++)
        {
            Pawn bPawn = new Pawn(new Vector2(i, 1), false, blackPawnTexture);
            Board.Grid[i, 1] = bPawn;
        }
 
        #endregion

        // PAWN PROMOTION MENU BUTTONS INIT
        Board.whitePawnPromotionMenu[0] = new Button(true, whiteQueenTexture);
        Board.whitePawnPromotionMenu[1] = new Button(true, whiteRookTexture);
        Board.whitePawnPromotionMenu[2] = new Button(true, whiteBishopTexture);
        Board.whitePawnPromotionMenu[3] = new Button(true, whiteKnightTexture);
        
        Board.blackPawnPromotionMenu[0] = new Button(false, blackQueenTexture);
        Board.blackPawnPromotionMenu[1] = new Button(false, blackRookTexture);
        Board.blackPawnPromotionMenu[2] = new Button(false, blackBishopTexture);
        Board.blackPawnPromotionMenu[3] = new Button(false, blackKnightTexture);
        
        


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

            for(int i = 0; i < 4; i++)
            {
                if(Board.CurrentlySelectedPiece != null)
                    if (Board.whitePawnPromotionMenu[i].Bounds.Contains(mousePosition) || Board.blackPawnPromotionMenu[i].Bounds.Contains(mousePosition) && Board.CurrentlyChoosingPawnPromotion)
                    {
                        Board.CurrentlyChoosingPawnPromotion = false;

                        // POSITING OF PAWN WHICH IS CURRENTLY PROMOTING
                        Vector2 pawnPos = Board.CurrentlySelectedPiece.Position;
                        
                        
                        // ACTUAL POSITION OF PAWN PROMOTING
                        Vector2 pos = posOfFuturePawnPromotion;
                        if (Board.CurrentlySelectedPiece.IsWhite)
                        {
                            switch(i)
                            {
                                case 0:
                                    Board.Grid[(int)pos.X,(int)pos.Y] = new Queen(new Vector2(pos.X, pos.Y), true, whiteQueenTexture);
                                    break; 
                                case 1: 
                                    Board.Grid[(int)pos.X, (int)pos.Y] = new Rook(new Vector2(pos.X, pos.Y), true, whiteRookTexture);
                                    break;
                                case 2:
                                    Board.Grid[(int)pos.X,(int)pos.Y] = new Bishop(new Vector2(pos.X, pos.Y), true, whiteBishopTexture);
                                    break;
                                case 3: 
                                    Board.Grid[(int)pos.X,(int)pos.Y] = new Knight(new Vector2(pos.X, pos.Y), true, whiteKnightTexture);
                                break;
                            }
                        }
                        else
                        { 
                            switch(i)
                            {
                                case 0:
                                    Board.Grid[(int)pos.X,(int)pos.Y] =  new Queen(new Vector2(pos.X, pos.Y), false, blackQueenTexture);
                                    break; 
                                case 1:
                                    Board.Grid[(int)pos.X, (int)pos.Y] = new Rook(new Vector2(pos.X, pos.Y), false, blackRookTexture);
                                    break;
                                case 2:
                                    Board.Grid[(int)pos.X,(int)pos.Y] =  new Bishop(new Vector2(pos.X, pos.Y), false, blackBishopTexture);
                                    break;
                                case 3: 
                                    Board.Grid[(int)pos.X,(int)pos.Y] =  new Knight(new Vector2(pos.X, pos.Y), false, blackKnightTexture);
                                    break;
                            }
                        }

                        // REMOVING CURRENTLY SELECTED PIECE
                        Board.CurrentlySelectedPiece = null;
                        // CLOSING THE MENU
                        Board.CurrentlyChoosingPawnPromotion = false;
                        
                        // LETTING OTHER PLAYER TO PLAY
                        Board.IsWhiteTurn = !Board.IsWhiteTurn;
                        
                        // DELETING THE PAWN 
                        Board.Grid[(int)pawnPos.X,(int)pawnPos.Y] = null;
                        
                        // CLEARING SHADOW BOARD
                        Board.Clear(Board.ShadowGrid);
                        
                        

                    }
            }
            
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
                        
                        
                        // CHECKS IF PAWN IS ABOUT TO PROMOTE & OR STILL PROMOTING
                        if ((movingPiece is Pawn && movingPiece.IsWhite && y == 0) || (movingPiece is Pawn && movingPiece.IsWhite == false && y == 7) || Board.CurrentlyChoosingPawnPromotion)
                        {
                            Board.CurrentlyChoosingPawnPromotion = true;
                            posOfFuturePawnPromotion = new Vector2(x, y);
                            continue;
                        }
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

                        // CHECKING IF PAWN WANTS TO PERFORM EN PASSANT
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
                        if (Board.Grid[x, y] != null) Board.movesWithoutTakingAnyPieceOrMakingCheck = 0;
                        Board.Grid[x, y] = null;
                        
                        // MOVING SELECTED PIECE
                        Board.CurrentlySelectedPiece.Move(new Vector2(x,y)); 
                        Board.Grid[x,y] = movingPiece;
                        Board.movesWithoutTakingAnyPieceOrMakingCheck++;

                        if (Board.OwnKingUnderCheck(Board.Grid, true) || Board.OwnKingUnderCheck(Board.Grid, false))
                            Board.movesWithoutTakingAnyPieceOrMakingCheck = 0;
                        
                        // REMOVING THE PIECE FROM ITS OLD POSITION
                        Board.Grid[(int)oldPos.X, (int)oldPos.Y] = null; 
                            
                        // CLEARING ALL SHADOW PIECE SUGGESTS
                        Board.Clear(Board.ShadowGrid);
                        Board.CurrentlySelectedPiece = null;
                    
                        // CHANGING PLAYER ON TURN 
                        Board.IsWhiteTurn = !Board.IsWhiteTurn;

                        // CHECKMATE & STALEMATE CHECKING
                        List<Vector2> legalMoves = new();
                        for (int i = 0; i < 8; i++)
                        {
                            for (int j = 0; j < 8; j++)
                            {
                                if(Board.Grid[i,j] == null) continue;
                                foreach (var move in Board.Grid[i,j].GetPossibleMoves(Board.Grid))
                                {
                                    ChessPiece piece = Board.Grid[i,j];
                                    Vector2 mpOldPos = piece.Position;
                                    
                                    // CHECKING ONLY PIECE OF SAME COLOR THAT IS ON PLAY
                                    if (piece.IsWhite != Board.IsWhiteTurn) continue;
                                    
                                    // MAKING COPY OF THE GRID TO CHECK IF KING IS UNDER CHECK AFTER MOVE
                                    Board.FutureGrid = (ChessPiece?[,])Board.Grid.Clone();

                                    // REMOVING THE PIECE FROM ITS OLD POSITION AND PLACING IT IN THE NEW ONE
                                    Board.FutureGrid[(int)mpOldPos.X, (int)mpOldPos.Y] = null;
                                    Board.FutureGrid[(int)move.X, (int)move.Y] = piece;
                                
                                    // UPDATING ATTACK STATUS OF THE FUTURE GRID
                                    Board.UpdateAttackStatus(Board.FutureGrid);

                                    // IF THE KING IS UNDER CHECK AFTER THIS MOVE, WE DONT ADD THIS MOVE TO THE POSSIBLE MOVES
                                    if (Board.OwnKingUnderCheck(Board.FutureGrid, piece.IsWhite)) continue;


                                    legalMoves.Add(move);
                                }
                            }
                        }
                        
                        // UPDATING UNDER ATTACK STATUSES
                        Board.UpdateAttackStatus(Board.Grid);

                        if (legalMoves.Count == 0)
                        {
                            // IF THERE ISNT ANY LEGAL MOVE AND KING IS UNDER CHECK ITS CHECKMATE
                            if (Board.OwnKingUnderCheck(Board.Grid, Board.IsWhiteTurn))
                            {

                                Board.gameOver = true;
                            }
                            // IF KING ISNT UDNER CHECK ITS STALEMATE
                            else
                            {
                                // STALEMATE
                                Board.staleMate = true;
                                Board.gameOver = true;
                            }
                        }

                        // STALEMATE (50 50 RULE)
                        if (Board.movesWithoutTakingAnyPieceOrMakingCheck == 100)
                        {
                            Board.staleMate = true;
                            Board.gameOver = true;
                        }
                    }
                }
            }

            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    if (Board.Grid[x, y]?.IsWhite == Board.IsWhiteTurn && !Board.CurrentlyChoosingPawnPromotion)
                    {
                        // CLICKING ON PIECE, WILL SHOW ALL POSSIBLE SHADOW PIECES
                        // IN CASE, ITS PINNED OR THE KING IS UNDER CHECK IT WILL NOTo SHOW ANYTHING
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

        if (!Board.gameOver)
        {
            GraphicsDevice.Clear(Color.Black);
            _spriteBatch.Begin();

            // DRAW INFORMATION ABOUT PLAYER WHO IS ON TURN 
            Board.DrawWhoIsOnTurn(_spriteBatch, font, Board.IsWhiteTurn);
            
            // DRAW BOARD AND ALL PIECES
            Board.DrawBoard(_spriteBatch, _graphics);
            Board.DrawAllPieces(_spriteBatch);

            // DRAW SELECTED PIECE AND ITS POSSIBLE MOVES
            Board.CurrentlySelectedPiece?.DrawHitbox(_spriteBatch);
            Board.DrawAllShadowPieces(_spriteBatch);

            // IF ANY PLAYER IS CHOSING A PAWN PROMOTION THE MENU WILL BE DRAWED
            if(Board.CurrentlyChoosingPawnPromotion)
                Board.DrawPawnPromotionChoseMenu(_spriteBatch, Vector2.Zero, Board.CurrentlySelectedPiece?.IsWhite);

            // DRAWING LETTERS AND NUMBERS AROUND BOARD
            Board.DrawBoardPositionIndicators(_spriteBatch, font);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
        else
        {
            GraphicsDevice.Clear(Color.Black);
            _spriteBatch.Begin();
         
            // DRAW BOARD AND ALL PIECES
            Board.DrawBoard(_spriteBatch, _graphics);
            Board.DrawAllPieces(_spriteBatch);

            // DRAW SELECTED PIECE AND ITS POSSIBLE MOVES
            Board.CurrentlySelectedPiece?.DrawHitbox(_spriteBatch);
            Board.DrawAllShadowPieces(_spriteBatch);

            // DRAWING LETTERS AND NUMBERS AROUND BOARD
            Board.DrawBoardPositionIndicators(_spriteBatch, font);
            
            if(Board.staleMate)
                Board.DrawGameOver(_spriteBatch, font, null);
            else
                Board.DrawGameOver(_spriteBatch, font, !Board.IsWhiteTurn);

            _spriteBatch.End();
        }

    }
}

