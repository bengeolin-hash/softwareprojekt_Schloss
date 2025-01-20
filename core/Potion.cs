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

    public enum AttackSpeed
    {
        Fast, Slow, Medium
    }

    public Potion(PotionType potionType, ContentManager content, Vector2 itemPosition, ItemType itemType) : base(itemPosition, itemType, content)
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

        ItemTexture = GetPotionTexture(content);
    }

    public Texture2D GetPotionTexture(ContentManager content)
    {
        switch (PotionType)
        {
            case PotionType.Healing:
                return content.Load<Texture2D>("potionHealing");
            default:
                return content.Load<Texture2D>("emptyWeaponDrink_placeholder");
        }
    }

    // Adds a set number of life.Points 
    public void UseHealing(Player player)
    {
        player.lifePoints += 20;

        if (player.lifePoints > player.maxLifePoints)
        {
            player.lifePoints = player.maxLifePoints;
        }
        
    }
}