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
    private bool _playerAttacked = false;

    public Schurke(Rectangle roomArea) : base(roomArea)
    {
        SpriteSheet = Globals.Content.Load<Texture2D>("enemyDemon");
        _explosionTexture = Globals.Content.Load<Texture2D>("explosionSchurke");

        MaxLifePoints = 150 * Globals.Level;
        Speed = 2;
        Damage = 10;
        AttackRange = 50;   // Damage in this radius
        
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
            
            
            if (InGameScene.IsEnemyInRange(AttackRange, Globals.Player.CurrentBbox, Position) && !_playerAttacked)
            {
                Globals.Player.LifePoints -= Damage;
                _playerAttacked = true;
                Console.WriteLine("Player is in range of attack (Schurke).");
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
    
    public bool IsPlayerInRange(float range, Vector2 playerPosition, Vector2 enemyPosition)
    {
        float distanceSquared = Vector2.DistanceSquared(playerPosition, enemyPosition);
        Console.WriteLine($"Player: {Globals.Player.Position}, Enemy: {Position}, Distance: {distanceSquared}, Range: {range*range}");

        return distanceSquared <= range * range;
    }
}