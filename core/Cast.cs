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
    
    // Animations
    private Texture2D fireCastSprite;
    private Texture2D iceCastSprite;
    private Rectangle[] fireCastFrames;
    private Rectangle[] iceCastFrames;
    private int currentFrame = 0;
    private double frameTime = 100; // Zeit pro Frame in Millisekunden
    private double elapsedTime = 0;
    
    Rectangle bloodthirstRectangle;
    
    public readonly float CastDuration;
    public readonly int CooldownDuration; // Cooldown duration in seconds
    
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
                _range = 300;
                CastDuration = 5f;
                CooldownDuration = 10;
                Position = new Vector2(48f, 32f);
                break;
            case CastType.Ice:
                _damage = 5;
                _range = 300;
                Position = new Vector2(80f, 30f);
                CastDuration = 5f;
                CooldownDuration = 10;
                Angle = 0.9f;
                break;
            case CastType.Bloodthirst:
                _damage = 10;
                _range = 10;
                CastDuration = 10f;
                CooldownDuration = 10;
                Position = new Vector2(25f, 25f); 
                break;
        }

        ItemTexture = GetCastTexture();
        LoadAnimation();

        ItemRectangle = new Rectangle((int)itemPosition.X,(int) itemPosition.Y, GetCastRectangle().Width, GetCastRectangle().Height);
    }
    private void LoadAnimation()
    {
        if (CastType == CastType.Fire)
        {
            frameTime = 100;
            fireCastSprite = Globals.Content.Load<Texture2D>("FireCastExplosion_96x96");
            int frameWidth = 96;//fireCastSprite.Width / 30; // 31 Frames
            int frameHeight = 96;//fireCastSprite.Height;

            fireCastFrames = new Rectangle[30];
            for (int i = 0; i < 30; i++)
            {
                fireCastFrames[i] = new Rectangle(i * frameWidth, 0, frameWidth, frameHeight);
            }
        }
        if (CastType == CastType.Ice)
        {
            frameTime = 500;
            iceCastSprite = Globals.Content.Load<Texture2D>("iceEffect");
            int frameWidth = iceCastSprite.Width / 4; // 30 Frames
            int frameHeight = iceCastSprite.Height;

            iceCastFrames = new Rectangle[4];
            for (int i = 0; i < 4; i++)
            {
                iceCastFrames[i] = new Rectangle(i * frameWidth, 0, frameWidth, frameHeight);
            }
        }
        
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
                CooldownTimer = CooldownDuration;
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
        
        IsCastActive = true;
        AbilityTimer = CastDuration; // Start the ability duration time

        Globals.IsCastAnimationActive = true;
        currentFrame = 0;
        
        // Check if any enemy is in range
        foreach (var enemy in Globals.InGameScene.ListOfEnemies)
        {
                if (InGameScene.IsEnemyInRange(_range, enemy.CurrentBbox))
                {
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

        if (InGameScene.IsEnemyInRange(_range, Globals.Trude.GetBoundingBox()))
        {
            if (CastType == CastType.Fire)
            {
                Globals.Trude.Burn(_damage, CastDuration);
            }
            else if (CastType == CastType.Ice)
            {
                Globals.Trude.Freeze(CastDuration);
            }
        }
        
        // Bloodthirst soll auch funktionieren, wenn die Gegner nicht in der nähe sind
        if (CastType == CastType.Bloodthirst)
        {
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

    public void DrawAnimation()
    {
        if (Globals.IsCastAnimationActive)
        {
            // Console.WriteLine("Animation started");

            if (CastType == CastType.Fire && fireCastSprite != null)
            {
                elapsedTime += Globals.GameTime.ElapsedGameTime.TotalMilliseconds;
                if (elapsedTime >= frameTime)
                {
                    currentFrame = (currentFrame + 1) % fireCastFrames.Length;
                    elapsedTime = 0;
                }
                Console.WriteLine("drawing FIRE animation\n");
                Position = new Vector2(
                    Globals.Player.Position.X-48f*2, 
                    Globals.Player.Position.Y-48f*2
                );
                
                Globals.SpriteBatch.Draw(fireCastSprite, Position, fireCastFrames[currentFrame], Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                // wenn letzter frame = animation ist vorbei, stoppen
                if (currentFrame == fireCastFrames.Length - 1)
                {
                    Globals.IsCastAnimationActive = false;
                }

            }

            if (CastType == CastType.Ice && iceCastSprite != null)
            {
                elapsedTime += Globals.GameTime.ElapsedGameTime.TotalMilliseconds;
                if (elapsedTime >= frameTime)
                {
                    currentFrame = (currentFrame + 1) % iceCastFrames.Length;
                    elapsedTime = 0;
                }

                Console.WriteLine("drawing ICE animation\n");
                Position = new Vector2(
                    Globals.Player.Position.X - 32f,
                    Globals.Player.Position.Y - 32f
                );

                Globals.SpriteBatch.Draw(iceCastSprite, Position, iceCastFrames[currentFrame], Color.White, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
                

            if (currentFrame == iceCastFrames.Length - 1)
                {
                    Globals.IsCastAnimationActive = false;
                }

            }
        }
    }
}
