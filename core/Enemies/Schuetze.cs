using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Schuetze : Enemy
{
    private float _shootTimer = 0f;
    private readonly float _shootInterval = 10f;
    private readonly List<Arrow> _arrows = new List<Arrow>();
    private readonly Texture2D _bowTexture;
    private bool _bowStatus;

    private float _shootingAnimationTimer = 0f;
    private readonly float _shootingAnimationDuration = 1f;

    
    private List<Rectangle> _bowRects =
    [
        new(287, 195, 16, 24),
        new(305, 195, 14, 26)
    ];

    private Rectangle _currentBowRect;
    
    public Schuetze(Rectangle roomArea) : base(roomArea)
    {
        SpriteSheet = Globals.Content.Load<Texture2D>("enemyDoctor");
        _bowTexture = Globals.Content.Load<Texture2D>("allSprites");

        MaxLifePoints = 75 * Globals.Level;
        AttackRange = 100;
        Speed = 3;
        Damage = 10;
        AttackCooldown = 0.5f;
        Speed = 2;
        _bowStatus = false;
        
        Initialize();
        InitializeEnemyStats();
    }


    public override void Update()
    {
        base.Update();
    
        // Mindest- und Maximaldistanz
        float minDistance = 400f; // Nicht näher als 200 Pixel
        float maxDistance = 400f; // Falls er weiter als 400 Pixel weg ist, bewegt er sich wieder
    
        // Berechne die Entfernung zum Spieler
        float distanceToPlayer = Vector2.Distance(Position, Globals.Player.Position + Globals.World.Position);
    
        // Falls er zu nah dran ist, stoppt er die Bewegung
        if (distanceToPlayer < minDistance)
        {
            Speed = 0;
        }
        else if (distanceToPlayer > maxDistance)
        {
            Speed = 2; // Setze normale Geschwindigkeit wieder
        }

        _shootTimer += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;

        // Schießen nur nach Intervall
        if (_shootTimer >= _shootInterval)
        {
            if (InGameScene.IsEnemyInRange(minDistance, CurrentBbox))
                Shoot();
            _shootTimer = 0f;
        }

        foreach (var arrow in _arrows)
        {
            arrow.Update();
        }

        _arrows.RemoveAll(arrow => arrow.Collided == true);
    }
    
    private void Shoot()
    {
        var arrow = new Arrow(Position, new Vector2(0.25f, 0.25f), 10);
        _bowStatus = true;
        _arrows.Add(arrow);
    }

    public override void Draw()
    {
        base.Draw();
        
        // Draw Bow
        _currentBowRect = _bowStatus ? _bowRects[0] : _bowRects[1];
        Globals.SpriteBatch.Draw(_bowTexture, Position - Globals.World.Position, _currentBowRect, Color.White, 0f, Vector2.Zero, 3.5f, SpriteEffects.None, 0f);
        
        foreach (var arrow in _arrows)
        {
            arrow.Draw();
        }
    }
}

public class Arrow : Collidable
{
    private Vector2 _position;
    private Vector2 _velocity;
    private readonly int _damage;
    private readonly Texture2D _texture = Globals.Content.Load<Texture2D>("allSprites");
    public bool Collided = false;
    private readonly Rectangle _arrowRectangle = new(324, 202, 7, 21);
    private float _rotation; // Rotation angle of the arrow (in radians)

    public Arrow(Vector2 position, Vector2 velocity, int damage)
    {
        _position = position;
        _velocity = velocity;
        _damage = damage;
        CalculateRotation();
        CurrentBbox = new Rectangle((int)_position.X, (int)_position.Y, _arrowRectangle.Width, _arrowRectangle.Height);

        Globals.TileManager.Register(this);
    }

    private void CalculateRotation()
    {
        // Calculate the direction to the player
        Vector2 direction = Globals.Player.Position +  Globals.World.Position - _position;

        var random = new Random(); // Zufallsgenerator nur einmal erstellen

        // 20 Grad abweichung, wenn man versucht zu treffen
        var abweichungsWinkel = MathHelper.ToRadians((float)random.NextDouble() * 40f - 20f); 

        // Normalisiere die Richtung
        if (direction != Vector2.Zero)
        {
            direction.Normalize();

            // Drehe die Richtung zufällig nach links oder rechts
            float cos = (float)Math.Cos(abweichungsWinkel);
            float sin = (float)Math.Sin(abweichungsWinkel);
        
            direction = new Vector2(
                direction.X * cos - direction.Y * sin,
                direction.X * sin + direction.Y * cos
            );
        }

        // Set velocity based on the normalized direction
        _velocity = direction;

        // Calculate the rotation (angle in radians) based on the direction vector
        _rotation = (float)Math.Atan2(direction.Y, direction.X) - MathHelper.PiOver2; // Subtract Pi/2 because the texture points up
    }

    public void Update()
    {
        // Move the arrow
        _position += _velocity * (float)Globals.GameTime.ElapsedGameTime.TotalSeconds * 600f; // Adjust speed multiplier as needed
        CurrentBbox = new Rectangle((int)_position.X, (int)_position.Y, _arrowRectangle.Width, _arrowRectangle.Height);
        
        // Check for collisions
        Colliding();
    }

    public void Draw()
    {
        Globals.SpriteBatch.Draw(
            _texture,
            _position - Globals.World.Position,
            _arrowRectangle,
            Color.White,
            -_rotation, // Apply rotation
            new Vector2(_arrowRectangle.Width / 2f, _arrowRectangle.Height / 2f), // Origin (center of the arrow)
            2f, // Scale
            SpriteEffects.None,
            0f
        );
    }

    private void Colliding()
    {
        if (CollisonManager.CheckCollisionRectangle(CurrentBbox, Globals.Player.CurrentBbox))
        {
            Collided = true;
            Globals.Player.LifePoints -= _damage;
            Globals.TileManager.Unregister(this);
        }

        foreach (var pillar in RoomScene._pillars)
        {
            if (CollisonManager.CheckCollisionRectangle(CurrentBbox, pillar.CurrentBbox))
            {
                Collided = true;
                Globals.TileManager.Unregister(this);
            }

        }
    }
}