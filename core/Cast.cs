using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Vector2 = System.Numerics.Vector2;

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
    
    // 
    public int EnemyFreezingDuration;
    public int EnemyBurningDuration;

    
    
    

    public enum AttackSpeed
    {
        Fast, Slow, Medium
    }

    public Cast(CastType castType, Vector2 itemPosition, ItemType itemType) : base(itemPosition, itemType)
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
                _damage = 10;
                _attackSpeed = AttackSpeed.Slow;
                _range = 300;
                position = new Vector2(48f, 32f);
                EnemyBurningDuration = 3; // Sekunden
                break;
            case CastType.Ice:
                _damage = 5;
                _attackSpeed = AttackSpeed.Slow;
                _range = 300;
                position = new Vector2(80f, 30f);
                angle = 0.9f;
                EnemyFreezingDuration = 2;
                break;
            case CastType.Bloodthirst:
                _damage = 10;
                _attackSpeed = AttackSpeed.Fast;
                _range = 10;
                position = new Vector2(25f, 25f); 
                break;
        }

        ItemTexture = GetCastTexture();
        ItemRectangle = new Rectangle((int)itemPosition.X,(int) itemPosition.Y, GetCastRectangle().Width, GetCastRectangle().Height);
    }

    void Update()
    {
        
    }

    void IceCast()
    {
        
    }
    
    void FireCast()
    {
        
    }

    private void BloodthirstCast()
    {
        
    }

    private Rectangle GetCastRectangle()
    {
        switch (CastType)
        {
            case CastType.Fire: 
                return new Rectangle(0, 0, ItemTexture.Width, ItemTexture.Height);
            case CastType.Ice:
                return new Rectangle(0, 0, ItemTexture.Width, ItemTexture.Height);
            default:
                return new Rectangle(0, 0, ItemTexture.Width, ItemTexture.Height);
        }
    } 
    
    public Texture2D GetCastTexture()
    {
        switch (CastType)
        {
            case CastType.Fire:
                return Globals.Content.Load<Texture2D>("Projektil");
            case CastType.Ice:
                return Globals.Content.Load<Texture2D>("castIce");
            default:
                return Globals.Content.Load<Texture2D>("emptyWeaponDrink_placeholder");
        }
    }
    
    // We might need this later.
    /*public bool Attack(RoomScene roomScene)
    {
        switch (CastType)
        {
            case CastType.None:
                return false;
            case CastType.Fire:
                return AttackFire(roomScene);
            case CastType.Ice:
                return AttackIce(roomScene);
            case CastType.Ghost:
                return AttackGhost();
        }

        return false;
    }*/
    
    // Reduces the life points and returns the list of enemies that are dead.
    public int AttackFire(Enemy affectedEnemy)
    {   
        Console.WriteLine($"Enemy at {affectedEnemy.position} took {_damage} Fire Damage");
        affectedEnemy.lifePoints -= _damage;
        return affectedEnemy.lifePoints;

    }

    public void AttackIce(Enemy affectedEnemy, float duration)
    {
        affectedEnemy.Freeze(duration);
    }
    
    public bool AttackGhost()
    {
        // erhöht die Krit der Waffe
        return true;
    }
}