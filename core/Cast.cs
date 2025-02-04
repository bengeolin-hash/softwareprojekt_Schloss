using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Vector2 = System.Numerics.Vector2;

namespace Schloss;

public class Cast : Item
{
    public CastType CastType;
    public float Angle = 0f;
    public Vector2 Position = new Vector2(0, 0);
    private readonly int _damage;
    private readonly int _range;
    
    Rectangle bloodthirstRectangle;
    
    public readonly float CastDuration = 2f;
    public readonly int Cooldown = 4; // Cooldown duration in seconds
    
    public double AbilityTimer = 0.0; // Timer for the active ability
    public double CooldownTimer = 0.0; // Timer for the cooldown

    public bool IsCastActive = false;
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
                Position = new Vector2(48f, 32f);
                break;
            case CastType.Ice:
                _damage = 5;
                _range = 200;
                Position = new Vector2(80f, 30f);
                Angle = 0.9f;
                break;
            case CastType.Bloodthirst:
                _damage = 10;
                _range = 10;
                Position = new Vector2(25f, 25f); 
                break;
        }

        ItemTexture = GetCastTexture();
        ItemRectangle = new Rectangle((int)itemPosition.X,(int) itemPosition.Y, GetCastRectangle().Width, GetCastRectangle().Height);
    }

    public void Update()
    {
        double deltaTime = Globals.GameTime.ElapsedGameTime.TotalSeconds;
        
        if (IsCastActive)
        {
            AbilityTimer -= deltaTime;
            if (AbilityTimer <= 0)
            {
                IsCastActive = false;
                IsOnCooldown = true;
                CooldownTimer = Cooldown;
            }
        }
        else if (IsOnCooldown)
        {
            CooldownTimer -= deltaTime;
            if (CooldownTimer <= 0)
            {
                IsOnCooldown = false;
            }
        }
        
    }
    
    public void ActivateAbility()
    {
        if (IsOnCooldown || IsCastActive)
        {
            Console.WriteLine("Ability is either on cooldown or already active.");
            return;
        }

        // TODO: Check if Tude is in Range
        
        // Check if any enemy is in range
        foreach (var enemy in Globals.InGameScene.ListOfEnemies)
        {
                if (InGameScene.IsEnemyInRange(_range, enemy.CurrentBbox))
                {
                    IsCastActive = true;    // Activate the ability
                    AbilityTimer = CastDuration; // Start the ability duration time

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
        
        // Bloodthirst soll auch funktionieren, wenn die Gegner nicht in der nähe sind
        if (CastType == CastType.Bloodthirst)
        {
            IsCastActive = true;    // Activate the ability
            AbilityTimer = CastDuration; // Start the ability duration time
            Globals.Inventory.CurrentWeapon.BloodThirst(CastDuration);
        }
    }

    private Rectangle GetCastRectangle()
    {
        return CastType switch
        {
            CastType.Fire => new Rectangle(0, 0, ItemTexture.Width, ItemTexture.Height),
            CastType.Ice => new Rectangle(0, 0, ItemTexture.Width, ItemTexture.Height),
            CastType.Bloodthirst => new Rectangle(0, 0, ItemTexture.Width, ItemTexture.Height),
            _ => new Rectangle(0, 0, ItemTexture.Width, ItemTexture.Height)
        };
    }

    private Texture2D GetCastTexture()
    {
        return CastType switch
        {
            CastType.Fire => Globals.Content.Load<Texture2D>("Projektil"),
            CastType.Ice => Globals.Content.Load<Texture2D>("castIce"),
            CastType.Bloodthirst => Globals.Content.Load<Texture2D>("potionBloodThirst"),
            _ => Globals.Content.Load<Texture2D>("emptyWeaponDrink_placeholder")
        };
    }
}