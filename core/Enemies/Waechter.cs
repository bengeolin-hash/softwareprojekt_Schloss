using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Color = Microsoft.Xna.Framework.Color;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace Schloss;

public class Waechter : Enemy
{
    private const float HittingInterval = 3f;
    private const float AttackAnimationDuration = 1f;

    private readonly Texture2D _weaponTexture;
    private readonly Rectangle _weaponRectangle;

    private float _hittingTimer = 0f;
    private float _weaponRotation = 0f;
    private bool _isAttacking = false;
    private float _attackAnimationTimer = 0f;
    
    private Vector2 _previousPosition;

    public Waechter(Rectangle roomArea) : base(roomArea)
    {
        SpriteSheet = Globals.Content.Load<Texture2D>("enemyTroll");
        _weaponTexture = Globals.Content.Load<Texture2D>("allSprites");

        _weaponRectangle = new Rectangle(320, 40, 16, 24);

        MaxLifePoints =  300 * (Globals.Level);
        AttackRange = 50;
        Speed = 2;
        Damage = 20;

        // Initialisiere _previousPosition mit der Startposition
        _previousPosition = Position;


        Initialize();
        InitializeEnemyStats();
    }

    public override void Update()
    {
        base.Update();

        // Vergleiche die aktuelle Position mit der vorherigen Position
        if (Position.X < _previousPosition.X) // Bewegt sich nach links
        {
            IsFacingLeft = true;
        }
        else if (Position.X > _previousPosition.X) // Bewegt sich nach rechts
        {
            IsFacingLeft = false;
        }

        // Speichere die aktuelle Position für den nächsten Frame
        _previousPosition = Position;

        // Rest der Update-Logik (Angriff, Timer usw.)
        _hittingTimer += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;

        if (_hittingTimer >= HittingInterval)
        {
            if (InGameScene.IsEnemyInRange(AttackRange, Globals.Player.CurrentBbox, Position + Globals.World.Position))
            {
                Attack();
            }
            _hittingTimer = 0f;
        }

        if (_isAttacking)
        {
            _attackAnimationTimer += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
            _weaponRotation = MathHelper.Lerp(0f, MathHelper.PiOver4, _attackAnimationTimer / AttackAnimationDuration);

            if (_attackAnimationTimer >= AttackAnimationDuration)
            {
                _isAttacking = false;
                _attackAnimationTimer = 0f;
                _weaponRotation = 0f;
            }
        }
    }
    
    private void Attack()
    {
        Globals.Player.LifePoints -= Damage;
        _isAttacking = true;
    }

    public override void Draw()
    {
        base.Draw();

        // Bestimme den SpriteEffect basierend auf der Bewegungsrichtung
        SpriteEffects spriteEffect = IsFacingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

        // Zeichne den Wächter
        // Globals.SpriteBatch.Draw(SpriteSheet, Position, null, Color.White, 0f, Vector2.Zero, 1f, spriteEffect, 0f);

        // Zeichne die Waffe
        var weaponPosition = new Vector2(Position.X - Globals.World.Position.X + 45, Position.Y - Globals.World.Position.Y + 90);
        Globals.SpriteBatch.Draw(_weaponTexture, weaponPosition, _weaponRectangle, Color.White, -_weaponRotation,
            new Vector2(_weaponRectangle.Width / 2f, _weaponRectangle.Height - 2), 4f, SpriteEffects.None, 0f);
    }
}