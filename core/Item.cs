using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
// using Vector2 = System.Numerics.Vector2; // DAS HIER BRAUCHEN WIR NICHT! Sollten Microsoft.Xna.Framework nutzen

namespace Schloss;

public class Item
{
    public ItemType ItemType;
    public Texture2D ItemTexture;
    public Vector2 ItemPosition;
    public bool PickedUp = false;

    public Item(Vector2 itemPosition, ItemType itemType)
    {
        ItemPosition = itemPosition;
        ItemType = itemType;
    }

    public void Draw()
    {
        
    }
}