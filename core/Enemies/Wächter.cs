using System.Drawing;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Color = Microsoft.Xna.Framework.Color;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace Schloss;

public class Wächter : Enemy
{
    private Texture2D _weaponTexture;
    private Rectangle _wepaonRectangle;

    private float _hittingTimer = 0f;
    private float _hittingInterval = 2f;

    
    private float _weaponRotation = 0f; // Current rotation of the weapon
    private bool _isAttacking = false; // Whether the attack animation is active
    private float _attackAnimationTimer = 0f; // Timer for attack animation
    private readonly float _attackAnimationDuration = 0.5f; // Duration of attack animation (e.g., 0.5 seconds)

    
    public Wächter(Rectangle roomArea) : base(roomArea)
    {
        SpriteSheet = Globals.Content.Load<Texture2D>("enemyTroll");
        _weaponTexture = Globals.Content.Load<Texture2D>("allSprites");

        _wepaonRectangle = new Rectangle(287, 195, 16, 24);
        
        MaxLifePoints = 150 * Globals.Level;
        attackRange = 200;
        _speed = 1;
        _damage = 20;
        attackCooldown = 3;
        
        Initialize();
    }

    public override void Update()
    {
        base.Update();
        _hittingTimer += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;

        if (_hittingTimer >= _hittingInterval)
        {
            Attack();
            _hittingTimer = 0f;
        }
        
        // Handle attack animation
        if (_isAttacking)
        {
            _attackAnimationTimer += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;

            // Rotate the weapon during the attack
            _weaponRotation = MathHelper.Lerp(0f, MathHelper.PiOver4, _attackAnimationTimer / _attackAnimationDuration);

            if (_attackAnimationTimer >= _attackAnimationDuration)
            {
                // Reset attack animation
                _isAttacking = false;
                _attackAnimationTimer = 0f;
                _weaponRotation = 0f;
            }
        }
    }

    void Attack()
    {
        if (InGameScene.IsEnemyInRange(attackRange, Globals.Player.currentBbox, Position))
        {
            Globals.Player.LifePoints -= _damage;
            _isAttacking = true; // Start the attack animation
        }
    }

    public override void Draw()
    {
        base.Draw();
        
        // Draw weapon of Akhi
        
        _wepaonRectangle = new(323, 41, 14, 22);
        var weaponPosition = new Vector2(Position.X - Globals.World.position.X + 45, Position.Y - Globals.World.position.Y + 90);
        Globals.SpriteBatch.Draw(_weaponTexture, weaponPosition, _wepaonRectangle, Color.White, _weaponRotation, new (_wepaonRectangle.Width / 2f, _wepaonRectangle.Height - 2), 4f, SpriteEffects.None, 0f);
    }
}