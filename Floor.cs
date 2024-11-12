using System.Numerics;
using Issue75;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace Issue75;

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