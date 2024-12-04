using System;
using System.Numerics;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Schloss.visual_logic_layer;

namespace Schloss;

public class Cast : Item
{
    public CastType CastType;
    public float angle = 0f;
    public Vector2 position = new Vector2(0, 0);
    public int _damage;
    public int _range;
    public AttackSpeed _attackSpeed;
    public int _coolDownTime = 3;
    public bool canCast = true;     // indicates whether the Spell is ready to be cast after the cool down.
    

    public enum AttackSpeed
    {
        Fast, Slow, Medium
    }

    public Cast(CastType castType, ContentManager content, Vector2 itemPosition, ItemType itemType) : base(itemPosition, itemType)
    {
        CastType = castType;
        ItemType = ItemType.Cast;

        switch (CastType)
        {
            case CastType.None:
                _damage = 0;
                _attackSpeed = AttackSpeed.Slow;
                _range = 0;
                break;
            case CastType.Fire:
                _damage = 100;
                _attackSpeed = AttackSpeed.Slow;
                _range = 10;
                position = new Vector2(48f, 32f);
                break;
            case CastType.Ice:
                _damage = 5;
                _attackSpeed = AttackSpeed.Slow;
                _range = 15;
                position = new Vector2(80f, 30f);
                angle = 0.9f;
                break;
            case CastType.Ghost:
                _damage = 10;
                _attackSpeed = AttackSpeed.Fast;
                _range = 10;
                position = new Vector2(25f, 25f); 
                break;
        }

        ItemTexture = GetCastTexture(content);
    }

    public Texture2D GetCastTexture(ContentManager content)
    {
        switch (CastType)
        {
            case CastType.Fire:
                return content.Load<Texture2D>("Projektil");
            case CastType.Ice:
                return content.Load<Texture2D>("castIce");
            case CastType.Ghost:
                return content.Load<Texture2D>("castGhost");
            default:
                return content.Load<Texture2D>("emptyWeaponDrink_placeholder");
        }
    }
    
    public bool Attack(RoomScene roomScene, bool attacking)
    {
        switch (CastType)
        {
            case CastType.None:
                return false;
            case CastType.Fire:
                return AttackFire(roomScene, attacking);
            case CastType.Ice:
                return AttackIce(roomScene, attacking);
            case CastType.Ghost:
                return AttackGhost(attacking);
        }

        return false;
    }

    public bool AttackFire(RoomScene roomScene, bool attacking)
    {
        if (!attacking) return false;
        
        var enemiesInRange = roomScene.GetEnemiesInRange(roomScene.GetPlayerPosition(), _range);

        foreach (var enemy in enemiesInRange)
        {
            enemy.lifePoints -= _damage;
            Console.WriteLine($"Enemy at {enemy.position} took {_damage} flame damage!");
        }

        return true;
    }

    public bool AttackIce(RoomScene roomScene, bool attacking)
    {
        if (!attacking) return false;

        var enemiesInRange = roomScene.GetEnemiesInRange(roomScene.GetPlayerPosition(), _range);

        if (enemiesInRange.Count == 0)
        {
            Console.WriteLine("No enemies in range to freeze.");
            return false;
        }

        /*
        foreach (var enemy in enemiesInRange)
        {
            if (!enemy.IsFrozen) // Check if enemy is already frozen
            {
                roomScene.FrozenEnemies[enemy] = 5f; // Freeze for 5 seconds
                Console.WriteLine($"Enemy at {enemy.position} is now frozen!");
            }
        } 
        */

        return true;
    }
    
    public bool AttackGhost(bool attacking)
    {
        // erhöht die Krit der Waffe
        return true;
    }
}