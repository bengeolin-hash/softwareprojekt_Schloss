using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Potion : Item
{
    public PotionType PotionType;
    public float angle = 0f;
    public Vector2 position = new Vector2(0, 0);
    public int _damage;
    public int _range;
    public int _coolDownTime = 3;

    public enum AttackSpeed
    {
        Fast, Slow, Medium
    }

    public Potion(PotionType potionType, ContentManager content, Vector2 itemPosition, ItemType itemType) : base(itemPosition, itemType)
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
                _damage = 5;
                _range = 10;
                position = new Vector2(48f, 32f);
                break;
            case PotionType.Flame:
                _damage = 5;
                _range = 10;
                position = new Vector2(48f, 32f);
                break;
            case PotionType.Ice:
                _damage = 5;
                _range = 10;
                position = new Vector2(48f, 32f);
                break;
            case PotionType.BloodThirst:
                _damage = 5;
                _range = 10;
                position = new Vector2(48f, 32f);
                break;
        }

        ItemTexture = GetPotionTexture(content);
    }

    public Texture2D GetPotionTexture(ContentManager content)
    {
        switch (PotionType)
        {
            case PotionType.Healing:
                return content.Load<Texture2D>("potionHealing");
            case PotionType.Flame:
                return content.Load<Texture2D>("potionFlame");
            case PotionType.Ice:
                return content.Load<Texture2D>("potionIce");
            case PotionType.BloodThirst:
                return content.Load<Texture2D>("potionBloodThirst");
            default:
                return content.Load<Texture2D>("emptyWeaponDrink_placeholder");
        }
    }

    public void UseHealing()
    {
        // Healing the player
        // ...
    }

    public void UseFlame()
    {
        // Burn all the Enemies in range
    }

    public void UseIce()
    {
        // Freeze all Enemies in range
    }

    public void UseBloodThirst()
    {
        // 
    }
}