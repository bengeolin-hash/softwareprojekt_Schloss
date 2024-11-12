using System.Numerics;
using Schloss;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Vector2 = Microsoft.Xna.Framework.Vector2;

namespace Schloss;

public class World
{
    public Vector2 position;

    public World(Vector2 position)
    {
        this.position = position;
    }

    public Vector2 DrawObjectToWorld(Vector2 xyWhereToDraw)
    {
        xyWhereToDraw.X = xyWhereToDraw.X + this.position.X;
        xyWhereToDraw.Y = xyWhereToDraw.Y + this.position.Y;
        return xyWhereToDraw;
    }
}