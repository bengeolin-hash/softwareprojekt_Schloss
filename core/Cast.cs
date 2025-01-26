using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.JavaScript;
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
    
    // 
    public float CastDuration = 2f;
    public int _cooldown = 4; // Cooldown duration in seconds
    
    public double abilityTimer = 0.0; // Timer for the active ability
    public double cooldownTimer = 0.0; // Timer for the cooldown

    public bool isCastActive = false;
    public bool IsOnCooldown = false;

    public Cast(CastType castType, Vector2 itemPosition, ItemType itemType) : base(itemPosition, itemType)
    {
        CastType = castType;
        ItemType = ItemType.Cast;

        switch (CastType)
        {
            case CastType.None:
                _damage = 0;
                _range = 0;
                break;
            case CastType.Fire:
                _damage = 10;
                _range = 150;
                position = new Vector2(48f, 32f);
                break;
            case CastType.Ice:
                _damage = 5;
                _range = 200;
                position = new Vector2(80f, 30f);
                angle = 0.9f;
                break;
            case CastType.Bloodthirst:
                _damage = 10;
                _range = 10;
                position = new Vector2(25f, 25f); 
                break;
        }

        ItemTexture = GetCastTexture();
        ItemRectangle = new Rectangle((int)itemPosition.X,(int) itemPosition.Y, GetCastRectangle().Width, GetCastRectangle().Height);
    }

    public void Update()
    {
        double deltaTime = Globals.GameTime.ElapsedGameTime.TotalSeconds;
        
        if (isCastActive)
        {
            abilityTimer -= deltaTime;
            if (abilityTimer <= 0)
            {
                isCastActive = false;
                IsOnCooldown = true;
                cooldownTimer = _cooldown;
            }
        }
        else if (IsOnCooldown)
        {
            cooldownTimer -= deltaTime;
            if (cooldownTimer <= 0)
            {
                IsOnCooldown = false;
            }
        }
        
    }
    
    public void ActivateAbility()
    {
        if (IsOnCooldown || isCastActive)
        {
            Console.WriteLine("Ability is either on cooldown or already active.");
            return;
        }

        // TODO: Check if Tude is in Range
        
        // Check if any enemy is in range

        foreach (var enemyList in Globals.InGameScene.Enemies)
        {
            foreach (var enemy in enemyList)
            {
                if (InGameScene.IsEnemyInRange(_range, enemy.currentBbox))
                {
                    isCastActive = true;    // Activate the ability
                    abilityTimer = CastDuration; // Start the ability duration time

                    if (CastType == CastType.Fire)
                    {
                        enemy.Burn(_damage, CastDuration);
                    }
                    else if (CastType == CastType.Ice)
                    {
                        enemy.Freeze(CastDuration);
                    }
                }
            }
        }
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