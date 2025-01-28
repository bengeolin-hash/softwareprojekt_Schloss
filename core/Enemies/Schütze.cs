using System.Collections.Generic;
using System.Data;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Schloss;

public class Schütze : Enemy
{
    private float _shootTimer = 0f;
    private readonly float _shootInterval = 2f;
    private readonly List<Arrow> _arrows = new List<Arrow>();

    
    public Schütze(Rectangle roomArea) : base(roomArea)
    {
        SpriteSheet = Globals.Content.Load<Texture2D>("enemyDoctor");
        MaxLifePoints = 50 * Globals.Level;
        attackRange = 100;
        _speed = 3;
        _damage = 0;
        attackCooldown = 0.5f;
        _speed = 2;
        attackRange = 100;
        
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
        
        foreach (var arrow in _arrows)
        {
            arrow.Update();
        }
        
        _arrows.RemoveAll(arrow => arrow.Collided == true);
    }

    private void Shoot()
    {
        Arrow arrow = new Arrow(Position, new Vector2(1, 1), 10);
        _arrows.Add(arrow);
    }

    public override void Draw()
    {
        base.Draw();
        foreach (var arrow in _arrows)
        {
            arrow.Draw();
        }
    }
}

public class Arrow(Vector2 position, Vector2 velocity, int damage)
{
    private readonly Vector2 _position = position;
    private readonly Texture2D _texture = Globals.Content.Load<Texture2D>("allSprites");
    public bool Collided = false;
    private readonly Rectangle _arrowRectangle = new(288, 167, 16, 24);

    public void Update()
    {
        // _position += velocity * (float)Globals.GameTime.ElapsedGameTime.TotalSeconds * 1; // Example speed
        Colliding();
    }

    public void Draw()
    {
        Globals.SpriteBatch.Draw(_texture,_position, _arrowRectangle, Color.White);
    }

    private void Colliding()
    {
        // Kollision mit Spieler
        if (InGameScene.IsEnemyInRange(0, Globals.Player.currentBbox))
        {
            // Globals.Player.LifePoints -= damage;
            Collided = true;
        }
        
        
        // Kollision mit den Wänden und Säulen
    }
}