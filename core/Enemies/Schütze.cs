using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Schütze : Enemy
{
    private float _shootTimer = 0f;
    private readonly float _shootInterval = 2f;
    private readonly List<Arrow> _arrows = new List<Arrow>();
    private readonly Texture2D bowTexture;
    private bool bowStatus;

    private float _shootingAnimationTimer = 0f;
    private float _shootingAnimationDuration = 1f;

    
    private List<Rectangle> _bowRects =
    [
        new(287, 195, 16, 24),
        new(305, 195, 14, 26)
    ];

    private Rectangle currentBoxRect;
    
    public Schütze(Rectangle roomArea) : base(roomArea)
    {
        SpriteSheet = Globals.Content.Load<Texture2D>("enemyDoctor");
        bowTexture = Globals.Content.Load<Texture2D>("allSprites");

        MaxLifePoints = 50 * Globals.Level;
        attackRange = 100;
        _speed = 3;
        _damage = 10;
        attackCooldown = 0.5f;
        _speed = 2;
        attackRange = 100;
        bowStatus = false;
        
        Initialize();
    }


    public override void Update()
    {
        base.Update();
        _shootTimer += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;

        // Check if it's time to shoot
        if (_shootTimer >= _shootInterval)
        {
            Shoot(); // Trigger shooting logic
            _shootTimer = 0f; // Reset the timer
        }
        
        // Handle bow texture reset after animation duration
        if (bowStatus)
        {
            _shootingAnimationTimer += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
            if (_shootingAnimationTimer >= _shootingAnimationDuration)
            {
                bowStatus = false;
                _shootingAnimationTimer = 0f; // Reset the animation timer
            }
        }
        
        foreach (var arrow in _arrows)
        {
            arrow.Update();
        }
        
        _arrows.RemoveAll(arrow => arrow.Collided == true);
    }

    private void Shoot()
    {
        Arrow arrow = new Arrow(Position, new Vector2(1, 1), 10);
        bowStatus = true;
        _arrows.Add(arrow);
    }

    public override void Draw()
    {
        base.Draw();
        
        // Draw Bow
        currentBoxRect = bowStatus ? _bowRects[0] : _bowRects[1];
        Globals.SpriteBatch.Draw(bowTexture, Position - Globals.World.position, currentBoxRect, Color.White, 0f, Vector2.Zero, 3.5f, SpriteEffects.None, 0f);
        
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
        currentBbox = new Rectangle((int)_position.X, (int)_position.Y, _arrowRectangle.Width, _arrowRectangle.Height);
        CalculateRotation();
        Globals.TileManager.Register(this);
    }

    private void CalculateRotation()
    {
        // Calculate the direction to the player
        Vector2 direction = Globals.Player.Position + Globals.World.position - _position;

        // Normalize the direction vector
        if (direction != Vector2.Zero)
            direction.Normalize();

        // Set velocity based on the normalized direction
        _velocity = direction;

        // Calculate the rotation (angle in radians) based on the direction vector
        _rotation = (float)Math.Atan2(direction.Y, direction.X) - MathHelper.PiOver2; // Subtract Pi/2 because the texture points up
    }

    public void Update()
    {
        // Move the arrow
        _position += _velocity * (float)Globals.GameTime.ElapsedGameTime.TotalSeconds * 600f; // Adjust speed multiplier as needed

        // Check for collisions
        Colliding();
    }

    public void Draw()
    {
        Globals.SpriteBatch.Draw(
            _texture,
            _position - Globals.World.position,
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
        if (Globals.TileManager.checkCollision(Globals.Player.currentBbox, this))
        {
            Console.WriteLine("Player Hit");
            Collided = true;
            Globals.Player.LifePoints -= _damage;
            Globals.TileManager.Unregister(this);
        }

        // TODO: Check collision with walls and pillars
    }
}