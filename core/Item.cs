using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
// using Vector2 = System.Numerics.Vector2; // DAS HIER BRAUCHEN WIR NICHT! Sollten Microsoft.Xna.Framework nutzen

namespace Schloss;

public class Item
{
    public ItemType ItemType;
    public Texture2D ItemTexture;
    public Vector2 ItemPosition;
    public bool PickedUp = false;
    protected Texture2D spriteSheet;
    public Rectangle ItemRectangle;


    public Item(Vector2 itemPosition, ItemType itemType)
    {
        ItemPosition = itemPosition;
        ItemType = itemType;
        
        spriteSheet = Globals.Content.Load<Texture2D>("allSprites");
    }
}