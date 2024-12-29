using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Schloss.logic_layer;

namespace Schloss;

/* all Coordinates are absolute Coordinates not World
 */

public class Enemy : Entity
{
    public Texture2D _enemySpriteSheet;
    int _enemyType;
    int _speed;
    int _damage;
    private int framesPerX = 0;
    private int framesPerY = 0;
    public bool IsFrozen = false;
    private float _freezeTimer = 0f;
    public bool WillBeKilledNextUpdate = false; // Wenn True, dann wird dieser Gegener im nächsten Update entfernt (brauche ich, wenn die Geister ihn töten).

    public Enemy(ContentManager content,  GraphicsDeviceManager graphics, Rectangle roomArea, int enemyType, int level):
        base( 4, 1, content, graphics, 0.2f)
    {
        Type = EntityType.Enemy;
        _enemyType = enemyType;
        switch (_enemyType)
        {
            case 0:
                SpriteSheet = content.Load<Texture2D>("enemySprites");
                lifePoints = 100 * level;
                _speed = 2;
                _damage = 0;
                break;
            case 1:
                SpriteSheet = content.Load<Texture2D>("enemyDoctor");
                lifePoints = 50 * level;
                _speed = 3;
                _damage = 0;
                break;
            case 2:
                SpriteSheet = content.Load<Texture2D>("enemyDemon");
                lifePoints = 150 * level;
                _speed = 2;
                _damage = 0;
                break;
            case 3:
                SpriteSheet = content.Load<Texture2D>("enemyTroll");
                lifePoints = 250 * level;
                _speed = 1;
                _damage = 0;
                break;
        }

        // random x, y for enemy spawn
        Random rnd = new Random();
        int x = rnd.Next(roomArea.X, roomArea.Width / 2);
        if (x > (roomArea.X + roomArea.Width) / 4) x += roomArea.Width / 2;
        int y = rnd.Next(roomArea.Y, roomArea.Height);
        position = new Vector2(x, y);
        Initialize();
    }

    public void Freeze(float duration)
    {
        IsFrozen = true;
        _freezeTimer = duration;
    }

    public void Update(GameTime gameTime, World world, TileManager tileManager)
    {
        if (IsFrozen)
        {
            _freezeTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (_freezeTimer <= 0)
            {
                IsFrozen = false; // Unfreeze after timer ends
            }
            return; // Skip normal updates if frozen
        }
        
        base.Update(gameTime);
        if (framesPerX-- < 0) {
            if (position.X < 375 + world.position.X) moveIfPossible(_speed, 0, tileManager); else moveIfPossible(-_speed, 0, tileManager);
            framesPerX = 2;
        }
        if (framesPerY-- < 0) {
            if (position.Y < 215 + world.position.Y) moveIfPossible(0, _speed, tileManager); else moveIfPossible(0, -_speed, tileManager);
            framesPerY = 2;
        }
    }

    public void moveIfPossible(int dx, int dy, TileManager tileManager)
    {
        Rectangle r = this.getBoundingBox();
        Rectangle rNew = r; // value copy
        rNew.Offset(dx, dy);
        if (tileManager.checkCollision(rNew, this)) return;
        Vector2 p = position;
        p.X += dx;
        p.Y += dy;
        position = p;
        // if (dx != 0) _player.goLeft = dx < 0;
        if (tileManager.NeedRegister(r, rNew) || (dx == 0 && dy == 0))
        {
            tileManager.Unregister(this);
            tileManager.Register(rNew, this);
        }
        currentBbox = rNew;
    }
}