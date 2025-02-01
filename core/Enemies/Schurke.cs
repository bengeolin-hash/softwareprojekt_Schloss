using System;
using System.Collections.Generic;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Schurke : Enemy
{
    private bool _isExploding = false;
    private Texture2D _explosionTexture;
    private float _explosionTimer = 1f;
    private int _explosionFrame = 0;
    private int _explosionFrameCount = 11; // Number of frames in explosion sprite sheet
    private float _frameTime = 0.1f; // Time per frame
    private float _frameTimer = 0.0f;

    public Schurke(Rectangle roomArea) : base(roomArea)
    {
        SpriteSheet = Globals.Content.Load<Texture2D>("enemyDemon");
        _explosionTexture = Globals.Content.Load<Texture2D>("explosionSchurke");

        MaxLifePoints = 150 * Globals.Level;
        Speed = 2;
        Damage = 10;
        AttackRange = 10;   // Damage in this radius
        
        LifePoints = MaxLifePoints;
        
        Initialize();
    }

    public override void Update()
    {
        if (LifePoints <= 0 && !_isExploding)
        {
            StartExplosion();
        }

        if (_isExploding)
        {
            _frameTimer += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
            if (_frameTimer >= _frameTime)
            {
                _frameTimer = 0f;
                _explosionFrame++;
                
                if (_explosionFrame >= _explosionFrameCount)
                {
                    IsDead = true; // Remove enemy after explosion
                }
            }
            return;
        }
        
        base.Update();
    }

    public override void Draw()
    {
        if (_isExploding)
        {
            int frameWidth = _explosionTexture.Width / _explosionFrameCount;
            Rectangle sourceRect = new Rectangle(frameWidth * _explosionFrame, 0, frameWidth, _explosionTexture.Height);
            Vector2 explosionPosition = Position - Globals.World.Position;

            Globals.SpriteBatch.Draw(_explosionTexture, explosionPosition, sourceRect, Color.White);
        }
        else
        {
            base.Draw();
        }
    }

    private void StartExplosion()
    {
        _isExploding = true;
        _explosionFrame = 0;
    }

    public bool IsPlayerInRange(float range, Rectangle object2, Vector2? object1 = null)
    {
        Vector2 rangeCenter;
            
        // Calculate the center of the range (player position adjusted for world position)
        if (object1 == null)
            rangeCenter = Position + Globals.World.Position;
        else
            rangeCenter = (Vector2)object1;
            

        // Check each corner of the rectangle to see if it lies within the circle
        Vector2[] corners = new Vector2[]
        {
            new Vector2(object2.Left, object2.Top),    // Top-left
            new Vector2(object2.Right, object2.Top),   // Top-right
            new Vector2(object2.Left, object2.Bottom), // Bottom-left
            new Vector2(object2.Right, object2.Bottom) // Bottom-right
        };

        // Check if any corner is within the range
        foreach (Vector2 corner in corners)
        {
            if (MathUtils.GetDistance(corner, rangeCenter) <= range)
            {
                return true;
            }
        }

        // Check if the circle overlaps the rectangle's edges or is completely inside the rectangle
        if (rangeCenter.X >= object2.Left && rangeCenter.X <= object2.Right &&
            rangeCenter.Y >= object2.Top && rangeCenter.Y <= object2.Bottom)
        {
            return true;
        }

        return false; // No overlap
    }
}