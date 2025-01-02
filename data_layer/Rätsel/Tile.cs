// using Microsoft.Xna.Framework;

using System;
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
    public float HeightTile;
    public float WidthTile;
    public bool IsMoveable;     //unterscheidet zwischen Beispiel Reihe und Player Reihe
    public TileId TileId;         // Jedes Design hat einen id jeweils. Für die Kontrolle später wichtig.
    public Vector2 PositionScreen;
    public float PositionRotation;
    public Vector2 RotationOrigin;
    
    public int Scaling = 1;
    private Random _random = new Random();

    public PuzzleTile(ContentManager content, TileId tileId, bool isMoveable)
    {
        IsMoveable = isMoveable;
        TileId = tileId;
        PositionScreen = new Vector2(250,250);
        PositionRotation = MathHelper.ToRadians(0);
        
        switch (tileId)
        {
            case TileId.Tile1:
                _tileTexture = content.Load<Texture2D>("Tile1");
                break;
            case TileId.Tile2:
                _tileTexture = content.Load<Texture2D>("Tile2");
                break;
            case TileId.Tile3:
                _tileTexture = content.Load<Texture2D>("Tile3");
                break;
            case TileId.Tile4:
                _tileTexture = content.Load<Texture2D>("Tile4");
                break;
            case TileId.Tile5:
                _tileTexture = content.Load<Texture2D>("Tile5");
                break;
            case TileId.Tile6:
                _tileTexture = content.Load<Texture2D>("Tile6");
                break;
            case TileId.Tile7:
                _tileTexture = content.Load<Texture2D>("Tile7");
                break;
            case TileId.Tile8:
                _tileTexture = content.Load<Texture2D>("Tile8");
                break;
            case TileId.Tile9:
                _tileTexture = content.Load<Texture2D>("Tile9");
                break;
        }
        
        HeightTile= _tileTexture.Height;
        WidthTile = _tileTexture.Width;
        RotationOrigin = new Vector2(_tileTexture.Height/2f, _tileTexture.Width/2f);
    }
    
    public void Update()
    {
        //..
    }

    public void Draw(SpriteBatch spriteBatch)
    { 
        spriteBatch.Draw(_tileTexture, PositionScreen, null, Color.White, PositionRotation, RotationOrigin, Scaling, SpriteEffects.None, 0);
    }
    
    
    public void DrawList(SpriteBatch spriteBatch, List<PuzzleTile> list)
    {
        // Draws the list. 
    }
}