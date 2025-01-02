using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Input;


namespace Schloss.data_layer;

public class PuzzleScene
{
    private GraphicsDeviceManager _graphics;
    
    private Texture2D _puzzleBackgroundTexture;
    private float _stretchBackgroundBy = 1;
    private List<PuzzleTile> _tiles = new List<PuzzleTile>();
    private int _numberOfTilesInPuzzle = 10;
    private Random _random = new Random();

    public void Update()
    {
        //..
    }

    public PuzzleScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        _puzzleBackgroundTexture = content.Load<Texture2D>("PuzzleSceneBackground");
        
        Console.WriteLine($"items in tiles {_tiles.Count} is ");
        
        for (int i = 0; i < _numberOfTilesInPuzzle; i++)
        {
            var tile = new PuzzleTile(content, TileId.Tile1, false); // Create a new tile
            GetPuzzlePosition(tile); 
            CreateRandomPuzzleTile(tile);
            _tiles.Add(tile);
        }
        Console.WriteLine($"items in tiles {_tiles.Count} is ");
    }

    // Sets the postion of a tile to a random position on the screen.
    public void GetPuzzlePosition(PuzzleTile tile)
    {
        int screenWidth = _graphics.GraphicsDevice.Viewport.Width;
        int screenHeight = _graphics.GraphicsDevice.Viewport.Height;
        
        int x = _random.Next(0 , screenWidth);
        int y = _random.Next(0 , screenHeight);
        
        tile.PositionScreen = new Vector2(x, y);
    }
    
    public void CreateRandomPuzzleTile(PuzzleTile tile)
    {
        // Randomize ID
        Array tileIds = Enum.GetValues(typeof(TileId));
        TileId randomTileId = (TileId)tileIds.GetValue(_random.Next(tileIds.Length));
        tile.TileId = randomTileId;

        // Randomize Rotation
        

    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_puzzleBackgroundTexture, new Vector2(0, 0), Color.White);
        //_puzzleTile.Draw(spriteBatch);
        
        
        foreach (var tile in _tiles)
        {
            tile.Draw(spriteBatch);
        }
    }
}

