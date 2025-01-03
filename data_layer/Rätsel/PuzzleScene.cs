using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;
//using Microsoft.Xna.Framework.Input;


namespace Schloss.data_layer;

public class PuzzleScene
{
    private GraphicsDeviceManager _graphics;
    private ContentManager _content;
    
    private Texture2D _puzzleBackgroundTexture;
    //private float _stretchBackgroundBy = 1;

    private List<TileId> _validTileIds = new List<TileId>();
    private List<PuzzleTile> _exampleTiles = new List<PuzzleTile>();
    private List<PuzzleTile> _playerTiles = new List<PuzzleTile>();
    private int _numberOfTilesInPuzzle = 12;
    
    private Random _random = new Random();
    private int _screenWidth;
    private int _screenHeight;

    public PuzzleScene(ContentManager content, GraphicsDeviceManager graphics, ScenesClass activeScene)
    {
        _graphics = graphics;
        _content = content;
        _puzzleBackgroundTexture = content.Load<Texture2D>("PuzzleSceneBackground");
        _screenWidth = _graphics.GraphicsDevice.Viewport.Width;
        _screenHeight = _graphics.GraphicsDevice.Viewport.Height;

        // Valid Tiles excluding None
        Array tileIds = Enum.GetValues(typeof(TileId));
        _validTileIds = tileIds.Cast<TileId>().Where(id => id != TileId.None).ToList();
        
        float exampleTilePosition = _screenHeight / 2f - 50;
        float playerTilePosition = _screenHeight / 2f + 50;
        
        CreatePuzzleLine(_exampleTiles, exampleTilePosition, 20f);
        CreatePuzzleLine(_playerTiles, playerTilePosition, 20f);
        
    }


    public void CreatePuzzleLine(List<PuzzleTile> listName ,float positionYAxis, float padding)
    {
        // creating n many instances of tiles, with random positions and IDs. 
        for (int i = 0; i < _numberOfTilesInPuzzle; i++)
        {
            var tile = new PuzzleTile(_content, TileId.Tile5, false); // Create a new tile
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
    
    
    // Sets the postion of a tile to a random position on the screen.
    public void GetTilePosition(PuzzleTile tile, int index, float padding, float positionYAxis, int numberOfTiles, int screenWidth, int screenHeight)
    {
        // Calculate the total space available for tiles (excluding padding)
        float totalPadding = padding * (numberOfTiles + 1);
        float availableWidth = screenWidth - totalPadding;
        
        // Calculate the maximum width each tile can occupy.
        float tileWidth = availableWidth / numberOfTiles;
        
        // Calculate Scaling Factor
        float scale = tileWidth / tile.WidthTile;
        
        //Calculate postion for the given tile
        float x = padding + index * (tileWidth + padding) + tileWidth / 2; // Center of the tile
        float y = positionYAxis;
        //float y = screenHeight / 2f; // Centered vertically
        
        // Update the tile's position and scaling
        tile.PositionScreen = new Vector2(x, y);
        tile.Scaling = scale;
    }
    
    public void CreateRandomPuzzleTile(PuzzleTile tile, List<TileId> validTileIds)
    {
        // Randomize ID
        tile.TileId = validTileIds[_random.Next(validTileIds.Count)];
        tile.LoadTexture();

        // Randomize Rotation
        
    }
    
    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(_puzzleBackgroundTexture, new Vector2(0, 0), Color.White);
        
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
    }
    
    public void Update()
    {
        //..
    }
}

