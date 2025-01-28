using System.Drawing;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace Schloss;

public class Wächter : Enemy
{
    private Texture2D weaponTexture;
    private Rectangle wepaonRectangle;

    private float _hittingTimer = 0f;
    private float _hittingInterval = 2f;
    
    public Wächter(Rectangle roomArea) : base(roomArea)
    {
        SpriteSheet = Globals.Content.Load<Texture2D>("enemyTroll");
        weaponTexture = Globals.Content.Load<Texture2D>("allSprites");

        wepaonRectangle = new(287, 195, 16, 24);
        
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
    }

    void Attack()
    {
        if (InGameScene.IsEnemyInRange(attackRange, Globals.Player.currentBbox, Position))
        {
            Globals.Player.LifePoints -= _damage;
        }
    }

    public override void Draw()
    {
        base.Draw();
    }
}