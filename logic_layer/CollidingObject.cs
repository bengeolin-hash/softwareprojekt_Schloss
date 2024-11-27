using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Numerics;

namespace Schloss.logic_layer;

public interface CollidingObject
{

        EntityType Type { get; } // "player", "enemy", etc.
        //Microsoft.Xna.Framework.Vector2 Position { get; }     // x-ycoordinate
        //float Width { get; } // Object width?
        //float Height { get; } // Object height?


}