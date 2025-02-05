using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Herold : Enemy
{
    private Texture2D _portalTexture;
    private float _teleportCooldown = 15f;     // Time between Teleports
    private float _teleportTimer;
    private bool _aboutToTeleport;

    private float _rangedAttackCooldown = 3f;
    private float _rangedAttackTimer;
    private Projectile _projectile;
    private Texture2D _projectileTexture;
    private bool _attacked;

    public Herold(Rectangle roomArea) : base(roomArea)
    {
        SpriteSheet = Globals.Content.Load<Texture2D>("enemySkeleton");
        _portalTexture = Globals.Content.Load<Texture2D>("portal");
        _projectileTexture = Globals.Content.Load<Texture2D>("bone");
        
        FrameColumns = 8;
        FrameRate = 0.2f;
        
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
        
        // Check Collision with projectile

        if (CheckCollision() && _attacked is false)
        {
            Globals.Player.LifePoints -= Damage;
            if (_projectile != null){Globals.TileManager.Unregister(_projectile);}
            _attacked = true;   // verhindert, dass man von dem selben projektil mehrmals getroffen wird.
            Console.WriteLine("Player Hit by Herold");
        }
        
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

        roomArea.Width -= FrameWidth * Scale;
        roomArea.Height -= FrameHeight * Scale;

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

    public void SetPosition(Vector2 pos)
    {
        Position = pos;
    }
    
    public void RangeAttack()
    {
        _projectile = new Projectile(Globals.World, _projectileTexture, Position - Globals.World.Position, Globals.Player.Position, 1, 2f);
        _projectile.IsSpinning = true;
        _attacked = false;
    }

    public bool CheckCollision()
    {
        if (_projectile != null)
        {
            return InGameScene.IsEnemyInRange(10, Globals.Player.CurrentBbox, _projectile.Position);
        }
        else return false;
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