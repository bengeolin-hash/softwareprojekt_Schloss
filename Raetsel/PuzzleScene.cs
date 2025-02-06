using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input;


namespace Schloss;

public class PuzzleScene: InGameScene
{
    private readonly GraphicsDeviceManager _graphics;
    private readonly ContentManager _content;
    private readonly StatisticsScene _statisticsScene;
    private readonly AchievementsScene _achievementsScene;
    private readonly Game1 _game;
    private bool _musicPlaying = false;
    
    private readonly Texture2D _puzzleBackgroundTexture;
    private readonly Texture2D _bannerTexture;
    private readonly float _scaling = 2;

    private readonly List<TileId> _validTileIds;
    private readonly List<PuzzleTile> _exampleTiles = new List<PuzzleTile>();
    private readonly List<PuzzleTile> _playerTiles = new List<PuzzleTile>();
    private readonly int _numberOfTilesInPuzzle = 12;
    public bool PuzzleIsSolved = false;
    
    //Screen Variables
    private float _exampleTilePosition;
    private float _playerTilePosition;
    private readonly Random _random = new Random();
    private int _screenWidth;
    private int _screenHeight;
    private int _previousScreenWidth;
    private int _previousScreenHeight;
    private const float Padding = 10f;
    private const float TileDistance = 100;

    // Input Handling
    private int _selectedTileIndex;
    private KeyboardState _previousKeyboardState;
    
    // Draw Cursor around selected tiles
    private readonly Texture2D _glowTexture;
    // private readonly int _lineThickness = 3;
    private Color _glowColor = Color.Yellow;
    
    // Timer
    private float _timeRemaining;
    private bool _isGameOver;
    private const float _maxTime = 45f;
    private readonly SpriteFont _font;
    
    public PuzzleScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene, StatisticsScene statistics, AchievementsScene achievementsScene, Game1 game)
    {
        _content = content;
        _graphics = graphics;
        _statisticsScene = statistics;
        _achievementsScene = achievementsScene;
        _game = game;
        
        _puzzleBackgroundTexture = content.Load<Texture2D>("PuzzleSceneBackground");
        _bannerTexture = content.Load<Texture2D>("TimerBackgroundNeuErstellt");
        _font = content.Load<SpriteFont>("JerseyRegularFont");
        _screenWidth = _graphics.GraphicsDevice.Viewport.Width;
        _screenHeight = _graphics.GraphicsDevice.Viewport.Height;
        _glowTexture = new Texture2D(_graphics.GraphicsDevice, 1, 1);
        _glowTexture.SetData(new[] { Color.BlueViolet });       // Create a yellow glow around the selected tiles.

        _previousScreenHeight = _screenHeight;
        _previousScreenWidth = _screenWidth;
        
        // Timer
        _timeRemaining = _maxTime;
        _isGameOver = false;

        // Valid Tiles excluding None
        Array tileIds = Enum.GetValues(typeof(TileId));
        _validTileIds = tileIds.Cast<TileId>().Where(id => id != TileId.None).ToList();
        
        // position of both rows on the  y-axis
        _exampleTilePosition = _screenHeight / _scaling;
        _playerTilePosition = _screenHeight / _scaling + TileDistance;
        
        //_exampleTilePosition = 300f;
        //_playerTilePosition = 350f;
        
        // Create example Line
        CreateRandomPuzzleLine(_exampleTiles, _exampleTilePosition, Padding);
        
        // Create the Line players will have to modify. Randomizes the example line.
        List<PuzzleTile> randomList = _exampleTiles.OrderBy(x => _random.Next()).ToList();
        foreach (PuzzleTile tile in randomList)
        {
            var newTile = new PuzzleTile(_content, tile.TileId);
            GetTilePosition(newTile, randomList.IndexOf(tile), Padding, _playerTilePosition);
            _playerTiles.Add(newTile);
        }
    }
    
    
    public void CreateRandomPuzzleLine(List<PuzzleTile> listName ,float positionYAxis, float padding)
    {
        // creating n many instances of tiles, with random positions and IDs. 
        for (int i = 0; i < _numberOfTilesInPuzzle; i++)
        {
            var tile = new PuzzleTile(_content, TileId.Tile5); // Create a new tile, this tile will be overwritten
            GetTilePosition(tile, i, padding, positionYAxis); 
            CreateRandomPuzzleTile(tile, _validTileIds);
            listName.Add(tile);
        }
    }
    
    
    // Overhead for the GetPuzzlePosition, to avoid a long list of parameters
    public void GetTilePosition(PuzzleTile tile, int index, float padding, float positionYAxis)
    {
        GetTilePosition(tile, index, padding, positionYAxis, _numberOfTilesInPuzzle, _screenWidth, _screenHeight);
    }
    
   
    public void GetTilePosition(PuzzleTile tile, int index, float padding, float positionYAxis, int numberOfTiles, int screenWidth, int screenHeight)
    {
        screenWidth = _graphics.GraphicsDevice.Viewport.Width;
        
        // Calculate the total space available for tiles (excluding padding)
        float totalPadding = padding * (numberOfTiles + 1);
        float availableWidth = screenWidth - totalPadding;
        
        // Calculate the maximum width each tile can occupy.
        float tileWidth = availableWidth / numberOfTiles;
        
        // Ensure the tile doesn't exceed screen limits
        tileWidth = Math.Min(tileWidth, tile.WidthTile * 2f); // Limit the tile width
        
        // Calculate Scaling Factor
        float scale = tileWidth / tile.WidthTile;
        
        //Calculate postion for the given tile
        float x = padding + index * (tileWidth + padding) + tileWidth / 2; // Center of the tile
        float y = positionYAxis;
        //float y = screenHeight / 2f; // Centered vertically
        
        // Update the tile's position and scaling
        tile.PositionScreen = new Vector2(x, positionYAxis);
        tile.Scaling = scale;
    }
    
    public void CreateRandomPuzzleTile(PuzzleTile tile, List<TileId> validTileIds)
    {
        // Randomize ID
        tile.TileId = validTileIds[_random.Next(validTileIds.Count)];
        tile.LoadTexture();

        // Randomize Rotation
        
    }

    public bool Check()
    {
        for (int i = 0; i < _numberOfTilesInPuzzle; i++)
        {
            if (_exampleTiles[i].TileId != _playerTiles[i].TileId)
            {
                return false;
            }
        }
        return true;
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        // Hintergrund
        Globals.Graphics.GraphicsDevice.Clear(Color.Black);

        // Ziel und Startrechteck bestimmen (soll am ende Bildschirm füllen)
        Microsoft.Xna.Framework.Rectangle sourceRectangle = new Microsoft.Xna.Framework.Rectangle(0, 0, _puzzleBackgroundTexture.Width, _puzzleBackgroundTexture.Height);

        // Zeichne das Bild
        spriteBatch.Draw(_puzzleBackgroundTexture, ScreenManager.currentScreen, sourceRectangle, Color.WhiteSmoke);
        
        
        // Draw Example Tiles
        foreach (var tile in _exampleTiles)
        {
            tile.Draw(spriteBatch);
        }

        // Draw Player Tiles 
        foreach (var tile in _playerTiles)
        {
            tile.Draw(spriteBatch);
        }
        
        // Draw Rectangle around the selected tiles.
        if (_selectedTileIndex >= 0 && _selectedTileIndex < _playerTiles.Count)
        {
            var selectedTile = _playerTiles[_selectedTileIndex];
            Rectangle glowRectangle = new Rectangle(
                (int)(selectedTile.PositionScreen.X - selectedTile.WidthTile/2),
                (int)(selectedTile.PositionScreen.Y), 
                (int)(selectedTile.WidthTile*selectedTile.Scaling*2),
                (int)(selectedTile.HeightTile*selectedTile.Scaling) 
            );
            // Draw the glow texture
            spriteBatch.Draw(_glowTexture, glowRectangle, Color.Yellow * 0.5f); // Semi-transparent yellow
        }
        
        // Draw Timer
        Vector2 bannerPosition = new Vector2(325, 10);
        spriteBatch.Draw(_bannerTexture, bannerPosition, Color.White);
        
        if (_timeRemaining > 0 && !PuzzleIsSolved)
        {
            string timerText = ($"Timer: {Math.Ceiling(_timeRemaining)} Sekunden");
            spriteBatch.DrawString(_font, timerText, new Vector2(360, 30), Color.Black);

        }
        else if (PuzzleIsSolved)
        {
            string timerText = ($"Puzzle is solved!");
            spriteBatch.DrawString(_font, timerText, new Vector2(360, 30), Color.Black);

        }
        else if (_isGameOver)
        {
            string timerText = ($"Game over!");     // the spacing doesn't look right.
            spriteBatch.DrawString(_font, timerText, new Vector2(360, 30), Color.Black);
        }
        else
        {
            string timerText = ($"Zeit ist abgelaufen");
            spriteBatch.DrawString(_font, timerText, new Vector2(360, 30), Color.Black);

        }
        
        
    }
    
    private void DrawRectangleFrame(SpriteBatch spriteBatch, Rectangle rectangle, int thickness, Color color)
    {
        // Top line
        spriteBatch.Draw(_glowTexture, new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, thickness), color);
        // Bottom line
        spriteBatch.Draw(_glowTexture, new Rectangle(rectangle.X, rectangle.Y + rectangle.Height - thickness, rectangle.Width, thickness), color);
        // Left line
        spriteBatch.Draw(_glowTexture, new Rectangle(rectangle.X, rectangle.Y, thickness, rectangle.Height), color);
        // Right line
        spriteBatch.Draw(_glowTexture, new Rectangle(rectangle.X + rectangle.Width - thickness, rectangle.Y, thickness, rectangle.Height), color);
    }
    
    public void Update(GameTime gameTime)
    {
        /*
        // Musik abspielen:
        if (!_musicPlaying)
        {
            Globals.PlayMusicFittingTheScene();
            _musicPlaying = true;
        }
        */
        
        // Stops updating if the puzzle is complete.
        //if (PuzzleIsSolved || _isGameOver) return;
        
        // Readjust Tiles when the screen gets larger
        if (_screenWidth != _graphics.GraphicsDevice.Viewport.Width || 
            _screenHeight != _graphics.GraphicsDevice.Viewport.Height)
        {
            UpdateTileScalingAndPositions();
        }
        
        if (Globals.CurrentlyActiveScene.activeScene == Scenes.PUZZLE && Globals.PuzzleScene.PuzzleIsSolved)
        {
            //Globals.LevelScene.AdjustLevel();
            Globals.CurrentlyActiveScene.activeScene = Scenes.LEVEL;
            Globals.InGameScene = Globals.LevelScene;
            ResetTimer();
        }
        
        // Decrement timer
        _timeRemaining -= (float)gameTime.ElapsedGameTime.TotalSeconds;
        
        // Check if timer has run out
        if (_timeRemaining <= 0)
        {
            _isGameOver = true;
            _game.GameOver();
            return;
        }
        
        KeyboardState currentKeyboardState = Keyboard.GetState();
        
        // Move Selection Left
        if (currentKeyboardState.IsKeyDown(Keys.Left) && !_previousKeyboardState.IsKeyDown(Keys.Left))
        {
            _selectedTileIndex = Math.Max(0, _selectedTileIndex - 1);
        }
        
        // Move selection right
        if (currentKeyboardState.IsKeyDown(Keys.Right) && _previousKeyboardState.IsKeyUp(Keys.Right))
        {
            _selectedTileIndex = Math.Min(_playerTiles.Count - 1, _selectedTileIndex + 1);
        }
        
        // Swap tiles with up arrow
        if (currentKeyboardState.IsKeyDown(Keys.Up) && _previousKeyboardState.IsKeyUp(Keys.Up))
        {
            SwapWithNeighbor();
        }

        _previousKeyboardState = currentKeyboardState;

        if (Check())
        {
            PuzzleIsSolved = true;
            // Statistiken erhöhen:
            _statisticsScene.RaiseStatistic(1, StatisticsScene.StatisticType.RaetselDone);
            // Achievements erhöhen:
            _achievementsScene.RaiseRaetselGeloest(1);
            Console.Write("You have finished the puzzle successfully");
        }
    }

    private void SwapWithNeighbor()
    {
        if (_selectedTileIndex > 0)
        {
            // Swap the selected tile with the one before it
            (_playerTiles[_selectedTileIndex], _playerTiles[_selectedTileIndex - 1]) = 
                (_playerTiles[_selectedTileIndex - 1], _playerTiles[_selectedTileIndex]);
            
            // Update the selection index to the swapped tile - this makes so the swapped tile stays selected. But we don't want that. 
            //_selectedTileIndex--;
            
            //Update Player Position after Swap
            UpdatePlayerTilePositions();
        }
    }

    private void UpdatePlayerTilePositions()
    {
        for (int i = 0; i < _numberOfTilesInPuzzle; i++)
        {
            GetTilePosition(_playerTiles[i], i, Padding, _playerTilePosition);
        }
    }

    private void UpdateTileScalingAndPositions()
    {
        // Aktualisiere die Bildschirmgröße
        _screenWidth = _graphics.GraphicsDevice.Viewport.Width;
        _screenHeight = _graphics.GraphicsDevice.Viewport.Height;

        /*// Aktualisiere die Y-Positionen
        _exampleTilePosition = _screenHeight / _scaling;
        _playerTilePosition = _screenHeight / _scaling + TileDistance;*/
        
        // Adjust Y positions dynamically
        float tileHeight = _playerTiles.First().HeightTile * _playerTiles.First().Scaling; 
        _exampleTilePosition = _screenHeight * 0.3f; // 30% of the screen height
        _playerTilePosition = _exampleTilePosition + tileHeight + TileDistance; // Ensure spacing

        // Aktualisiere die Position und Skalierung der Tiles
        for (int i = 0; i < _numberOfTilesInPuzzle; i++)
        {
            GetTilePosition(_exampleTiles[i], i, Padding, _exampleTilePosition);
            GetTilePosition(_playerTiles[i], i, Padding, _playerTilePosition);
        }
    }
}
