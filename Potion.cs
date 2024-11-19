using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Potion
{
    public Vector2 Position; // Aktuelle Position
    public Texture2D Texture; // Bild des Tranks
    public bool InInventar; // whether it can be used or not
    
    // constructor
    public Potion(Texture2D texture, Vector2 position)
    {
        Texture = texture;
        Position = position;
        InInventar = false; // has to be collected before being in inventar
 

    }
    
}

