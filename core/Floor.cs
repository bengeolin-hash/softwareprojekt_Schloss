using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Floor
{
    public int tileSize;
    public int viewDistance;
    public Texture2D tile;

    public Floor(int viewDistance, Texture2D tile)
    {
        this.viewDistance = viewDistance;
        this.tile = tile;
        tileSize = tile.Height;
    }

}