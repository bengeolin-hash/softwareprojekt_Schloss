using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;


namespace Schloss;

/* all Coordinates are absolute Coordinates not World
 */

public class Enemy : Entity
{
    public Texture2D _enemySpriteSheet;
    int _enemyType;
    protected int _speed;
    public int _damage;
    public int attackRange = 100;
    public float attackCooldown;
    public float attackTimer = 0f;
    protected int framesPerMove = 0;
    
    public bool IsFrozen = false;
    protected float _freezeTimer = 0f;
    
    public bool IsBurning = false;
    protected float _timeSinceLastDamage = 0f;
    protected float _burnDuration = 0f;
    protected float _burnInterval = 0.5f;
    protected float _burnTimer = 0f;

    protected int _burningDamage = 0;
    
    public bool IsDead = false;
    
    protected int _lastMove = 0;
    protected Vector2 _lwp = new Vector2();
    protected List<Vector2> _path = new List<Vector2>();
    public bool WillBeKilledNextUpdate = false; // Wenn True, dann wird dieser Gegener im nächsten Update entfernt (brauche ich, wenn die Geister ihn töten).

    public Enemy(Rectangle roomArea, int enemyType, int level):
        base( 4, 1, 0.2f)
    {
        Type = EntityType.Enemy;
        _enemyType = enemyType;
        switch (_enemyType)
        {
            case 0:
                SpriteSheet = Globals.Content.Load<Texture2D>("enemySprites");
                maxLifePoints = 100 * level;
                _speed = 2;
                attackRange = 100;
                _damage = 9;
                attackCooldown = 0.5f;
                break;
            case 1:
                SpriteSheet = Globals.Content.Load<Texture2D>("enemyDoctor");
                maxLifePoints = 50 * level;
                attackRange = 100;
                _speed = 3;
                _damage = 15;
                attackCooldown = 0.5f;
                break;
            case 2:
                SpriteSheet = Globals.Content.Load<Texture2D>("enemyDemon");
                maxLifePoints = 150 * level;
                _speed = 2;
                attackRange = 100;
                _damage = 6;
                attackCooldown = 0.25f;
                break;
            case 3:
                SpriteSheet = Globals.Content.Load<Texture2D>("enemyTroll");
                maxLifePoints = 250 * level;
                _speed = 1;
                attackRange = 100;
                _damage = 80;
                attackCooldown = 1.5f;
                break;
            case 4:
                SpriteSheet = Globals.Content.Load<Texture2D>("enemySkeleton");
                maxLifePoints = 100 * level;
                _speed = 0;
                attackRange = 0;
                _damage = 0;
                attackCooldown = 0;
                break;
        }

        lifePoints = maxLifePoints;
        healthBar = new StatusBar(50, 5);
        
        Initialize();
        // random x, y for enemy spawn
        Random rnd = new Random();
        roomArea.Width -= frameWidth * scale;
        roomArea.Height -= frameHeight * scale;
        int i = 0, x = 0, y = 0;
        while (i < 100)
        {
            x = rnd.Next(roomArea.X, roomArea.Width / 2);
            if (x > (roomArea.X + roomArea.Width) / 4) x += roomArea.Width / 2;
            y = rnd.Next(roomArea.Y, roomArea.Height);
            if (!Globals.TileManager.checkCollision(new Rectangle(x, y, frameWidth * scale, frameHeight * scale),this))
                break;
            i++;
        }
        //System.Diagnostics.Debug.WriteLine("spawned at "+ x +", "+ y +" after "+ i +" attempts");
        position = new Vector2(x, y);
    }

    public void Freeze(float duration)
    {
        IsFrozen = true;
        _freezeTimer = duration;
    }

    public void Burn(int damage, float duration)
    {
        IsBurning = true;
        _timeSinceLastDamage = 0;
        _burnTimer = duration;
        _burningDamage = damage;
    }
    
    public virtual void Update(TileManager tileManager, Rectangle roomRect)
    {
        if (lifePoints <= 0)
        {
            IsDead = true;
            return;
        }
        
        
        if (IsFrozen)
        {
            _freezeTimer -= (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
            if (_freezeTimer <= 0)
            {
                IsFrozen = false; // Unfreeze after timer ends
            }
            return; // Skip normal updates if frozen
        }

        if (IsBurning)
        {
            _timeSinceLastDamage += (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
            _burnTimer -= (float)Globals.GameTime.ElapsedGameTime.TotalSeconds;
            if (_timeSinceLastDamage >= _burnInterval)
            {
                lifePoints -= _burningDamage;
                Console.WriteLine("Burning");
                _timeSinceLastDamage = 0f;
            }

            if (_burnTimer <= 0)
            {
                IsBurning = false;
            }
        }
        
        base.Update();
        if (framesPerMove-- < 0)
        {
            if ((_lwp - Globals.World.position).Length() > 25) _path = new List<Vector2>();
            framesPerMove = 2;
            if (_path == null)
            {
                int dx = (position.X < Globals.Player.position.X + Globals.World.position.X) ? _speed : -_speed;
                int dy = (position.Y < Globals.Player.position.Y + Globals.World.position.Y) ? _speed : -_speed;
                bool possible = moveIfPossible(dx, dy, Globals.World, tileManager);
                if (!possible) _path = new List<Vector2>();
            }
            else
            {
                if (_path.Count == 0)
                {
                    _path = new AStar(roomRect, getRealWorldBbox(), tileManager, this, Globals.Player)
                    .MakePath(Globals.Player.getWorldBBox().Location.ToVector2(), position);
                    _lwp = Globals.World.position;
                }
                if (_path == null) return;
                if (_path.Count == 0) return;
                Vector2 toMove = _path[0] - position;
                Vector2 step = Vector2.Normalize(toMove) * _speed;
                if (toMove.Length() < 0.5 || toMove.Length() < step.Length())
                {
                    step = toMove;
                    _path.RemoveAt(0);
                }
                bool possible = moveIfPossible((int)step.X, (int)step.Y, Globals.World, tileManager);
                if (!possible) _path = new List<Vector2>();
            }
        }
    }

    public bool AttackingThePlayer(Vector2 playerPosition)
    {
        if (MathUtils.GetDistance(playerPosition, position) < attackRange)
        {
            return false;
        }

        return false;
    }

    public void Draw(SpriteBatch spriteBatch, Vector2 worldPosition)
    {
        int columns = SpriteSheet.Width / frameWidth;
        int row = currentFrame / columns;
        int column = currentFrame % columns;
        drawDebugBox();

        var healthBarPosition = new Vector2(position.X - Globals.World.position.X, position.Y - Globals.World.position.Y - 20);
        healthBar.Draw(lifePoints, maxLifePoints, Color.Red, healthBarPosition);
        
        // bereich f�r aktuellen Frame berechnen
        Rectangle sourceRectangle = new Rectangle(column * frameWidth, row * frameHeight, frameWidth, frameHeight);
        var origin = new Vector2(sourceRectangle.Width / 2f, sourceRectangle.Height / 2f);
        spriteBatch.Draw(SpriteSheet, position - worldPosition, sourceRectangle, Color.White, 0f, Vector2.Zero, 
                        scale, goLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None, 0f);
        // debug pathfinding
        if (_path != null && _path.Count > 0)
        {
            Vector2 p = position;
            foreach (Vector2 vec in _path)
            {
                DrawLine(spriteBatch, p, vec);
                p = vec;
            }
        }
    }

    protected Rectangle toRect(Vector2 a, Vector2 b)
    {
        //we need to figure out the top left and bottom right coordinates
        //we need to account for the fact that a and b could be any two opposite points of a rectangle, not always coming into this method as topleft and bottomright already.
        int smallestX = (int)Math.Min(a.X, b.X); //Smallest X
        int smallestY = (int)Math.Min(a.Y, b.Y); //Smallest Y
        int largestX = (int)Math.Max(a.X, b.X);  //Largest X
        int largestY = (int)Math.Max(a.Y, b.Y);  //Largest Y

        //calc the width and height
        int width = largestX - smallestX;
        int height = largestY - smallestY;

        //assuming Y is small at the top of screen
        return new Rectangle(smallestX, smallestY, width, height);
    }

    protected void DrawLine(SpriteBatch spriteBatch, Vector2 from, Vector2 to)
    {
        Rectangle r2;
        r2 = toRect(to, from);
        if (r2.Width == 0) r2.Width = 2;
        if (r2.Height == 0) r2.Height = 2;
        r2.X -= (int) Globals.World.position.X;
        r2.Y -= (int) Globals.World.position.Y;
        spriteBatch.Draw(_pixel, r2, new Color(200, 200, 0, 128));
    }

    public override void moveBy(int dx, int dy)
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
        currentBbox = getWorldBBox();
    }

    public override Rectangle getWorldBBox()
    {
        Rectangle r = new Rectangle((int)position.X, (int)position.Y, frameWidth * scale, frameHeight * scale);
        r.X += r.Width/10;
        r.Y += r.Height/10;
        r.Width -= r.Width/5;
        r.Height -= r.Height/5;
        return r;
    }

    protected Rectangle getRealWorldBbox() { return new Rectangle((int)position.X, (int)position.Y, frameWidth * scale, frameHeight * scale); }
}