// using Microsoft.Xna.Framework;

using System.Collections.Generic;
using System.Net.Mime;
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
        
public class PuzzleTile
{
    public Texture2D TileTexture;
    public float HeightTile;
    public float WidthTile;
    public bool IsMoveable;     //unterscheidet zwischen Beispiel Reihe und Player Reihe
    public TileId TileId;         // Jedes Design hat einen id jeweils. Für die Kontrolle später wichtig.
    public Vector2 PositionScreen = new Vector2(0,0);      //Postion am Bildschirm
    public float PostionRotation = 0f;      // Bei Uhrzeigersinn wird +1 und Gegenuhrzeigersinn wird -1 dazugerechnet. 0 ist der Anfangswert, wo der Tile gerade ist. 
    public int PostionList; // Position in der Liste. -> unsicher ob es ein Attribut sein soll?
    public int Scaling;

    public PuzzleTile(ContentManager content, TileId tileId, bool isMoveable)
    {
        this.IsMoveable = isMoveable;
        this.TileId = tileId;
        
        switch (tileId)
        {
            case TileId.Tile1:
                this.TileTexture = content.Load<Texture2D>("Tile1");
                break;
            case TileId.Tile2:
                this.TileTexture = content.Load<Texture2D>("Tile2");
                break;
            case TileId.Tile3:
                this.TileTexture = content.Load<Texture2D>("Tile3");
                break;
            case TileId.Tile4:
                this.TileTexture = content.Load<Texture2D>("Tile4");
                break;
            case TileId.Tile5:
                this.TileTexture = content.Load<Texture2D>("Tile5");
                break;
            case TileId.Tile6:
                this.TileTexture = content.Load<Texture2D>("Tile6");
                break;
            case TileId.Tile7:
                this.TileTexture = content.Load<Texture2D>("Tile7");
                break;
            case TileId.Tile8:
                this.TileTexture = content.Load<Texture2D>("Tile8");
                break;
            case TileId.Tile9:
                this.TileTexture = content.Load<Texture2D>("Tile9");
                break;
        }
    }

    public void Update()
    {
        //..
    }

    public void Draw(SpriteBatch spriteBatch, PuzzleTile tile)
    { 
        spriteBatch.Draw(tile.TileTexture, tile.PositionScreen, null, Color.White, tile.PostionRotation, new Vector2(tile.TileTexture.Width / 2, tile.TileTexture.Height / 2), tile.Scaling, SpriteEffects.None, 0f);
    }

    public void RandomizedList(PuzzleTile tile, int listSize)
    {
        // Creates a random list of tiles with the given listSize.
    }

    public void DrawList(SpriteBatch spriteBatch, List<PuzzleTile> list)
    {
        // Draws the list. 
    }
}