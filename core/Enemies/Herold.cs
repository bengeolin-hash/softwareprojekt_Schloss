using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Herold : Enemy
{
    private Texture2D _portalTexture;
    private float _teleportCooldown = 5f;     // Time between Teleports
    private float _teleportTimer;
    private bool _aboutToTeleport;

    private float _rangedAttackCooldown = 5f;
    private float _rangedAttackTimer;
    private Projectile _projectile;
    private Texture2D _projectileTexture;

    public Herold(Rectangle roomArea) : base(roomArea)
    {
        SpriteSheet = Globals.Content.Load<Texture2D>("enemySkeleton");
        _portalTexture = Globals.Content.Load<Texture2D>("portal");
        _projectileTexture = Globals.Content.Load<Texture2D>("bone");
        
        FrameColumns = 8;
        FrameRate = 0.1f;
        
        //Stats
        MaxLifePoints = 150 * Globals.Level;
        Speed = 2;
        Damage = 6;
        AttackRange = 200; // Demon has a ranged attack
        AttackCooldown = 0.25f;
        
        LifePoints = MaxLifePoints;

        Initialize();
    }

    public override void Update()
    {        
        base.Update();
        
        // Update timers
        _teleportTimer += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
        _rangedAttackTimer += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
        
        // Teleport if the Cooldown is over
        if (_teleportTimer >= _teleportCooldown)
        {
            Teleport(RoomArea);
            _teleportTimer = 0f;
        }

        if (_projectile != null)
        {
            _projectile.Update(Globals.GameTime);
        }
        
        // Perform ranged attack if the cooldown is over and the player is within range.
        if (_rangedAttackTimer >= _rangedAttackCooldown)
        {
            RangeAttack();
            _rangedAttackTimer = 0f;
        }
    }

    public void Teleport(Rectangle roomArea)
    {
        Random rnd = new Random();

        for (int i = 0; i < 100; i++)
        {
            int x = rnd.Next(roomArea.X, roomArea.Width);
            int y = rnd.Next(roomArea.Y, roomArea.Height);

            if (!Globals.TileManager.checkCollision(new Rectangle(x, y, FrameWidth * Scale, FrameHeight * Scale), this))
            {
                Position = new Vector2(x, y);
                break;
            }
        }
    }

    public void RangeAttack()
    {
        _projectile = new Projectile(Globals.World, _projectileTexture, Position - Globals.World.Position, Globals.Player.Position, 1, 2f);
        _projectile.IsSpinning = true;
        //_projectile.CurrentBbox = new Rectangle((int)Position.X, (int)Position.Y, _portalTexture.Width * _projectile.Scaling, _portalTexture.Height * _projectile.Scaling);
        //Globals.TileManager.Register(_projectile);
        
        if (Globals.TileManager.checkCollision(Globals.Player.CurrentBbox, _projectile))
        {
            Globals.Player.LifePoints -= Damage;
            Globals.TileManager.Unregister(this);
            Console.WriteLine("Player Hit by Herold");
        }
    }

    public override void Draw()
    {
        base.Draw();

        if (_projectile != null)
        {
            _projectile.Draw(Globals.SpriteBatch);
        }
        
        /*Globals.SpriteBatch.Draw(
            _portalTexture,
            new Vector2(Position.X, Position.Y + 100) - Globals.World.position,
            null,
            Color.White,
            0, // Apply rotation
            Vector2.Zero,
            2f, // Scale
            SpriteEffects.None,
            0f
        );*/    
    }
}