using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Item
{
    public ItemType ItemType;
    public Texture2D ItemTexture;
    public Vector2 ItemPosition;
    public bool PickedUp = false;
    protected readonly Texture2D SpriteSheet;
    public Rectangle ItemRectangle;


    public Item(Vector2 itemPosition, ItemType itemType)
    {
        ItemPosition = itemPosition;
        ItemType = itemType;
        
        SpriteSheet = Globals.Content.Load<Texture2D>("allSprites");
    }
}