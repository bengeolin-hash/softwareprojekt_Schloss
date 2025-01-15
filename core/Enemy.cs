using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;


namespace Schloss;

/* all Coordinates are absolute Coordinates not World
 */

public class Enemy : Entity
{
    public Texture2D _enemySpriteSheet;
    int _enemyType;
    int _speed;
    public int _damage;
    public int attackRange = 100;
    public float attackCooldown;
    public float attackTimer = 0f;
    private int framesPerX = 0;
    private int framesPerY = 0;
    public bool IsFrozen = false;
    private float _freezeTimer = 0f;
    private int _lastMove = 0;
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
                attackRange = 100;
                _damage = 9;
                attackCooldown = 0.5f;
                break;
            case 1:
                SpriteSheet = content.Load<Texture2D>("enemyDoctor");
                lifePoints = 50 * level;
                attackRange = 100;
                _speed = 3;
                _damage = 15;
                attackCooldown = 0.5f;
                break;
            case 2:
                SpriteSheet = content.Load<Texture2D>("enemyDemon");
                lifePoints = 150 * level;
                _speed = 2;
                attackRange = 100;
                _damage = 6;
                attackCooldown = 0.25f;
                break;
            case 3:
                SpriteSheet = content.Load<Texture2D>("enemyTroll");
                lifePoints = 250 * level;
                _speed = 1;
                attackRange = 100;
                _damage = 80;
                attackCooldown = 1.5f;
                break;
        }

        Initialize();
        // random x, y for enemy spawn
        Random rnd = new Random();
        roomArea.Width -= frameWidth * scale;
        roomArea.Height -= frameHeight * scale;
        int x = rnd.Next(roomArea.X, roomArea.Width / 2);
        if (x > (roomArea.X + roomArea.Width) / 4) x += roomArea.Width / 2;
        int y = rnd.Next(roomArea.Y, roomArea.Height);
        position = new Vector2(x, y);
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
            if (position.X < 375 + world.position.X) moveIfPossible(_speed, 0, world, tileManager); else moveIfPossible(-_speed, 0, world, tileManager);
            framesPerX = 2;
        }
        if (framesPerY-- < 0) {
            if (position.Y < 215 + world.position.Y) moveIfPossible(0, _speed, world, tileManager); else moveIfPossible(0, -_speed, world, tileManager);
            framesPerY = 2;
        }
    }

    public bool attackingThePlayer(Vector2 playerPosition)
    {
        if (MathUtils.GetDistance(playerPosition, position) < attackRange)
        {
            return true;
        }

        return false;
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 worldPosition)
    {
        int columns = SpriteSheet.Width / frameWidth;
        int row = currentFrame / columns;
        int column = currentFrame % columns;
        drawDebugBox(worldPosition, spriteBatch);
        // bereich f�r aktuellen Frame berechnen
        Rectangle sourceRectangle = new Rectangle(column * frameWidth, row * frameHeight, frameWidth, frameHeight);
        spriteBatch.Draw(SpriteSheet, position - worldPosition, sourceRectangle, Color.White, 0f, Vector2.Zero,
                        scale, goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
    }

    public override void moveBy(int dx, int dy, World world)
    {
        Vector2 p = position;
        p.X += dx;
        p.Y += dy;
        position = p;
        if (dx != 0)
        {
            goLeft = dx < 0 && _lastMove < 0;
            _lastMove = dx;
        }
        currentBbox = getWorldBBox(world);
    }

    public override Rectangle getWorldBBox(World world)
    {
        Rectangle r = new Rectangle((int)position.X, (int)position.Y, frameWidth * scale, frameHeight * scale);
        r.X += r.Width/10;
        r.Y += r.Height/10;
        r.Width -= r.Width/5;
        r.Height -= r.Height/5;
        return r;
    }
}