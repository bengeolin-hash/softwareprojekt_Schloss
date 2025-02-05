using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Vector2 = Microsoft.Xna.Framework.Vector2;
using Microsoft.Xna.Framework.Content;


namespace Schloss;

public enum TileId
{
    None,
    Tile1,
    Tile2,
    Tile3,
    Tile4,
    Tile5,
    Tile6,
    Tile7,
    Tile8,
    Tile9
}

public enum Rotation
{
    
}
        
public class PuzzleTile
{
    private Texture2D _tileTexture;
    public readonly float HeightTile;
    public readonly float WidthTile;
    public TileId TileId { get; set; }         // Jedes Design hat einen id jeweils. Für die Kontrolle später wichtig.
    public Vector2 PositionScreen { get; set; }
    private float _positionRotation;
    private readonly Vector2 _rotationOrigin;

    private readonly float _scaling = 2;
    
    public float Scaling = 1;
    private readonly ContentManager _content;

    public PuzzleTile(ContentManager content, TileId tileId)
    {
        _content = content;
        TileId = tileId;
        LoadTexture();
        
        HeightTile= _tileTexture.Height;
        WidthTile = _tileTexture.Width;
        _rotationOrigin = new Vector2(_tileTexture.Height/ _scaling, _tileTexture.Width/ _scaling);
    }
    
    public static void Update()
    {
        //..
    }

    public void Draw(SpriteBatch spriteBatch)
    { 
        spriteBatch.Draw(_tileTexture, PositionScreen, null, Color.White, _positionRotation, _rotationOrigin, Scaling, SpriteEffects.None, 0);
    }

    public void LoadTexture()
    {
        switch (TileId)
        {
            case TileId.Tile1:
                _tileTexture = _content.Load<Texture2D>("Tile1");
                break;
            case TileId.Tile2:
                _tileTexture = _content.Load<Texture2D>("Tile2");
                break;
            case TileId.Tile3:
                _tileTexture = _content.Load<Texture2D>("Tile3");
                break;
            case TileId.Tile4:
                _tileTexture = _content.Load<Texture2D>("Tile4");
                break;
            case TileId.Tile5:
                _tileTexture = _content.Load<Texture2D>("Tile5");
                break;
            case TileId.Tile6:
                _tileTexture = _content.Load<Texture2D>("Tile6");
                break;
            case TileId.Tile7:
                _tileTexture = _content.Load<Texture2D>("Tile7");
                break;
            case TileId.Tile8:
                _tileTexture = _content.Load<Texture2D>("Tile8");
                break;
            case TileId.Tile9:
                _tileTexture = _content.Load<Texture2D>("Tile9");
                break;
        }
    }
    public void DrawList(SpriteBatch spriteBatch, List<PuzzleTile> list)
    {
        // Draws the list. 
    }
}