using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Herold : Enemy
{
    private Texture2D _portalTexture;
    private float _teleportCooldown = 3f;     // Time between Teleports
    private float _teleportTimer;

    private float _rangedAttackCooldown;
    private float _rangedAttackTimer;

    public Herold(Rectangle roomArea) : base(roomArea)
    {
        SpriteSheet = Globals.Content.Load<Texture2D>("enemySkeleton");
        _portalTexture = Globals.Content.Load<Texture2D>("portal");
        
        FrameColumns = 8;
        FrameRate = 0.1f;
        
        //Stats
        MaxLifePoints = 150 * Globals.Level;
        _speed = 2;
        _damage = 6;
        attackRange = 200; // Demon has a ranged attack
        attackCooldown = 0.25f;
        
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
        
        // Perform ranged attack if the cooldown is over and the player is within range.
        if (_rangedAttackTimer >= _rangedAttackCooldown)
        {
            //..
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

    public override void Draw()
    {
        base.Update();
        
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