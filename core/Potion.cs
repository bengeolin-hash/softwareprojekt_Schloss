using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Vector2 = System.Numerics.Vector2;

namespace Schloss;

public class Potion : Item
{
    public PotionType PotionType;
    public float angle = 0f;
    public Vector2 position = new Vector2(0, 0);
    public int _damage;
    public int _range;

    public enum AttackSpeed
    {
        Fast, Slow, Medium
    }

    public Potion(PotionType potionType, Vector2 itemPosition, ItemType itemType) : base(itemPosition, itemType)
    {
        PotionType = potionType;
        ItemType = ItemType.Potion;

        switch (PotionType)
        {
            case PotionType.None:
                _damage = 0;
                _range = 0;
                break;
            case PotionType.Healing:
                _damage = 0;    // not necessary 
                _range = 10;
                position = new Vector2(48f, 32f);
                break;
        }

        ItemTexture = GetPotionTexture();
        ItemRectangle = new Rectangle((int)itemPosition.X,(int) itemPosition.Y, getPotionRectangle().Width, getPotionRectangle().Height);
    }

    public Texture2D GetPotionTexture()
    {
        switch (PotionType)
        {
            case PotionType.Healing:
                return Globals.Content.Load<Texture2D>("potionHealing");
            default:
                return Globals.Content.Load<Texture2D>("emptyWeaponDrink_placeholder");
        }
    }

    public Microsoft.Xna.Framework.Rectangle getPotionRectangle()
    {
        Microsoft.Xna.Framework.Rectangle potionRectangle;

        switch (this.PotionType)
        {
            case PotionType.None:
                potionRectangle = new Microsoft.Xna.Framework.Rectangle(0, 0, 0, 0);
                break;
            default:
                potionRectangle = new Microsoft.Xna.Framework.Rectangle(291, 339, 10, 11);
                break;
        }
        
        return potionRectangle;
    }


    public void Draw(SpriteBatch spriteBatch, Vector2? position = null, Vector2? ItemOrigin = null,
        Vector2? scale = null, float? rotation = null, bool effects = false)
    {
        spriteBatch.Draw(
            spriteSheet,
            position ?? Vector2.Zero, // Use Vector2.Zero if position is null
            getPotionRectangle(),
            Color.White,
            angle,
            new Microsoft.Xna.Framework.Vector2(
                getPotionRectangle().Width / 2f,
                getPotionRectangle().Height / 2f
            ),
            new Vector2(3.0f, 3.0f),
            effects ? SpriteEffects.FlipHorizontally : SpriteEffects.None,
            0.5f
        );
    }
    
    // Adds a set number of life.Points 
    public void UseHealing()
    {
        Globals.Player.LifePoints += 40;

        if (Globals.Player.LifePoints > Globals.Player.MaxLifePoints)
        {
            Globals.Player.LifePoints = Globals.Player.MaxLifePoints;
        }
    }
}