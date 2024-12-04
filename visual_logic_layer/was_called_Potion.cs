using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Schloss.logic_layer;

namespace Schloss.visual_logic_layer;

public class was_called_Potion : CollidingObject
{
    public EntityType Type { get; }
    public Vector2 Position { get; set; } // Aktuelle Position
    public Texture2D Texture; // Bild des Tranks
    public bool InInventar; // whether it can be used or not
    
    // constructor
    public was_called_Potion(Texture2D texture, Vector2 position)
    {
        Type = EntityType.Potion;
        Texture = texture;
        Position = position;
        InInventar = false; // has to be collected before being in inventar
 

    }
    
}

